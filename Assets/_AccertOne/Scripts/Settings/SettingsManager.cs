using System;
using AccertOne.Audio;
using AccertOne.Core;
using AccertOne.Persistence;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace AccertOne.Settings
{
    public class SettingsManager : MonoBehaviour
    {
        public static SettingsManager Instance { get; private set; }

        public SettingsData Applied { get; private set; }
        public SettingsData Working { get; private set; }

        public event Action<SettingsData> OnSettingsApplied;
        public event Action<float> OnBrightnessChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            LoadFromDisk();
        }

        public void LoadFromDisk()
        {
            Applied = SaveSystem.Load(GameConstants.SaveFileSettings, SettingsData.CreateDefaults);
            if (Applied.keybinds == null || Applied.keybinds.Count == 0)
            {
                Applied.keybinds = SettingsData.CreateDefaults().keybinds;
            }

            Working = Applied.Clone();
            ApplyToRuntime(Applied);
        }

        public void BeginEditing()
        {
            Working = Applied.Clone();
        }

        public void ApplyWorkingAndSave()
        {
            Applied = Working.Clone();
            SaveSystem.Save(GameConstants.SaveFileSettings, Applied);
            ApplyToRuntime(Applied);
        }

        public void CancelEditing()
        {
            Working = Applied.Clone();
            ApplyToRuntime(Applied);
        }

        public void ResetWorkingToDefaults()
        {
            Working = SettingsData.CreateDefaults();
        }

        public void PreviewAudioLive()
        {
            if (AudioManager.Instance != null && Working != null)
            {
                AudioManager.Instance.SetVolumes(
                    Working.masterVolume,
                    Working.engineVolume,
                    Working.effectsVolume,
                    Working.musicVolume,
                    Working.uiVolume);
            }
        }

        public string GetActiveControllerSummary()
        {
            var pad = Gamepad.current;
            if (pad != null)
            {
                return $"ACTIVE GAMEPAD: {pad.displayName}";
            }

            return "INPUT DEVICE: KEYBOARD / MOUSE (NO GAMEPAD DETECTED)";
        }

        private void ApplyToRuntime(SettingsData s)
        {
            if (s == null)
            {
                return;
            }

            // 1. Graphics
            int targetQuality = Mathf.Clamp(s.qualityLevel, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
            if (QualitySettings.names.Length > 0 && QualitySettings.GetQualityLevel() != targetQuality)
            {
                QualitySettings.SetQualityLevel(targetQuality, true);
            }

            FullScreenMode mode = s.displayMode switch
            {
                (int)DisplayWindowMode.ExclusiveFullscreen => FullScreenMode.ExclusiveFullScreen,
                (int)DisplayWindowMode.Windowed => FullScreenMode.Windowed,
                _ => FullScreenMode.FullScreenWindow
            };

            if (!Application.isEditor)
            {
                Screen.SetResolution(Mathf.Max(1280, s.resolutionWidth), Mathf.Max(720, s.resolutionHeight), mode);
            }

            QualitySettings.vSyncCount = s.vSync ? 1 : 0;
            Application.targetFrameRate = s.vSync ? -1 : Mathf.Clamp(s.targetFrameRate, 30, 240);

            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                urp.renderScale = Mathf.Clamp(s.renderScale, 0.5f, 1.5f);
                urp.msaaSampleCount = s.antiAliasing switch
                {
                    0 => 1,
                    1 => 2,
                    _ => 4
                };
                urp.shadowDistance = s.shadowQuality switch
                {
                    0 => 20f,
                    1 => 35f,
                    _ => 55f
                };
            }

            OnBrightnessChanged?.Invoke(Mathf.Clamp(s.brightness, -0.5f, 0.5f));

            // 2. Audio
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetVolumes(
                    s.masterVolume,
                    s.engineVolume,
                    s.effectsVolume,
                    s.musicVolume,
                    s.uiVolume);
            }

            // 3. UI Scale
            var scalers = FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            float scaleClamp = Mathf.Clamp(s.uiScale, 0.85f, 1.15f);
            foreach (var scaler in scalers)
            {
                if (scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
                {
                    scaler.referenceResolution = new Vector2(1920f / scaleClamp, 1080f / scaleClamp);
                }
            }

            OnSettingsApplied?.Invoke(s);
        }
    }
}
