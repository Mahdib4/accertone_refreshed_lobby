using System.Collections.Generic;
using AccertOne.Core;
using AccertOne.Navigation;
using AccertOne.Settings;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class SettingsScreenView : BaseScreenView
    {
        [SerializeField] private RectTransform rowsContainer;
        [SerializeField] private TMP_Text statusNotice;
        [SerializeField] private List<MotorsportButton> categoryTabs = new List<MotorsportButton>();

        private int _activeCategory; // 0 Graphics, 1 Audio, 2 Controls, 3 Gameplay
        private int _rebindingIndex = -1;
        private TMP_Text _rebindingButtonText;
        private AccertUIAssets _assets;

        private static readonly (int w, int h)[] Resolutions = { (1920, 1080), (2560, 1440), (3840, 2160), (1600, 900) };

        public override LobbyScreenId ScreenId => LobbyScreenId.Settings;

        public void BuildUI(AccertUIAssets assets)
        {
            _assets = assets;
            var root = AccertUIFactory.StretchFull("Screen_Settings", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();

            var dim = AccertUIFactory.StretchFull("BackdropDim", root);
            AccertUIFactory.AddImage(dim, null, AccertTheme.WithAlpha(AccertTheme.ObsidianBg, 0.62f));

            AccertUIFactory.CreateHeaderBar(root, "SETTINGS", "ALL OPTIONS CONNECTED TO LIVE SYSTEMS", assets, out var backBtn, out statusNotice);
            backBtn.onClick.AddListener(CancelAndBack);

            // Category Strip
            var catBar = AccertUIFactory.CreateRect("SettingsCategoryBar", root, new Vector2(0, 1), new Vector2(1, 1), new Vector2(48, -184), new Vector2(-48, -136));
            var hlg = catBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;

            string[] cats = { "GRAPHICS", "AUDIO", "CONTROLS", "GAMEPLAY" };
            categoryTabs.Clear();
            for (int i = 0; i < cats.Length; i++)
            {
                var btn = AccertUIFactory.CreateButton("Cat_" + cats[i], catBar, cats[i], assets, primary: false, fontSize: 16f);
                int idx = i;
                btn.onClick.AddListener(() => { _activeCategory = idx; _rebindingIndex = -1; RebuildRows(); });
                categoryTabs.Add(btn);
            }

            // Main Settings Scroll Card
            var panel = AccertUIFactory.CreateRect("SettingsPanel", root, new Vector2(0, 0), new Vector2(1, 1), new Vector2(48, 108), new Vector2(-48, -200));
            AccertUIFactory.AddImage(panel, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.94f), Image.Type.Sliced);
            var wrap = AccertUIFactory.CreateRect("ScrollWrap", panel, Vector2.zero, Vector2.one, new Vector2(20, 18), new Vector2(-20, -18));
            AccertUIFactory.CreateVerticalScroll("SettingsScroll", wrap, assets, out rowsContainer);

            // Footer Actions: Reset / Cancel / Apply
            var footer = AccertUIFactory.CreateRect("SettingsFooter", root, new Vector2(0, 0), new Vector2(1, 0), new Vector2(48, 38), new Vector2(-48, 92));

            var resetBtn = AccertUIFactory.CreateButton("ResetBtn", footer, "RESET DEFAULTS", assets, primary: false, fontSize: 15f);
            var rrt = resetBtn.GetComponent<RectTransform>();
            rrt.anchorMin = new Vector2(0, 0);
            rrt.anchorMax = new Vector2(0, 1);
            rrt.offsetMin = Vector2.zero;
            rrt.offsetMax = new Vector2(220, 0);
            resetBtn.onClick.AddListener(HandleReset);

            var cancelBtn = AccertUIFactory.CreateButton("CancelBtn", footer, "CANCEL", assets, primary: false, fontSize: 15f);
            var crt = cancelBtn.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(1, 0);
            crt.anchorMax = new Vector2(1, 1);
            crt.offsetMin = new Vector2(-440, 0);
            crt.offsetMax = new Vector2(-232, 0);
            cancelBtn.onClick.AddListener(CancelAndBack);

            var applyBtn = AccertUIFactory.CreateButton("ApplyBtn", footer, "APPLY & SAVE", assets, primary: true, fontSize: 16f, icon: assets.GetSprite("Icon_Check"));
            var art = applyBtn.GetComponent<RectTransform>();
            art.anchorMin = new Vector2(1, 0);
            art.anchorMax = new Vector2(1, 1);
            art.offsetMin = new Vector2(-216, 0);
            art.offsetMax = Vector2.zero;
            applyBtn.onClick.AddListener(HandleApply);
        }

        protected override void OnBeforeShow()
        {
            if (_assets == null) _assets = AccertUIAssets.Instance;
            SettingsManager.Instance?.BeginEditing();
            _rebindingIndex = -1;
            RebuildRows();
        }

        private void Update()
        {
            if (_rebindingIndex < 0 || Keyboard.current == null || SettingsManager.Instance == null)
            {
                return;
            }

            foreach (var keyCtrl in Keyboard.current.allKeys)
            {
                if (keyCtrl != null && keyCtrl.wasPressedThisFrame)
                {
                    if (keyCtrl.keyCode == Key.Escape)
                    {
                        _rebindingIndex = -1;
                        RebuildRows();
                        return;
                    }

                    var binds = SettingsManager.Instance.Working.keybinds;
                    if (_rebindingIndex >= 0 && _rebindingIndex < binds.Count)
                    {
                        binds[_rebindingIndex].keyName = keyCtrl.displayName.ToUpperInvariant();
                        if (_rebindingButtonText != null) _rebindingButtonText.text = binds[_rebindingIndex].keyName;
                        if (statusNotice != null) statusNotice.text = $"REBOUND {binds[_rebindingIndex].actionLabel.ToUpperInvariant()} -> {binds[_rebindingIndex].keyName}";
                    }
                    _rebindingIndex = -1;
                    RebuildRows();
                    break;
                }
            }
        }

        public void HandleApply()
        {
            SettingsManager.Instance?.ApplyWorkingAndSave();
            if (statusNotice != null) statusNotice.text = "SETTINGS APPLIED & SAVED TO settings.json";
        }

        public void CancelAndBack()
        {
            _rebindingIndex = -1;
            SettingsManager.Instance?.CancelEditing();
            NavigationManager.Instance?.GoBack();
        }

        public void HandleReset()
        {
            _rebindingIndex = -1;
            SettingsManager.Instance?.ResetWorkingToDefaults();
            SettingsManager.Instance?.PreviewAudioLive();
            RebuildRows();
            if (statusNotice != null) statusNotice.text = "DEFAULTS LOADED (CLICK APPLY & SAVE TO PERSIST)";
        }

        private void RebuildRows()
        {
            if (SettingsManager.Instance == null || _assets == null) return;
            var w = SettingsManager.Instance.Working;

            for (int i = 0; i < categoryTabs.Count; i++)
            {
                categoryTabs[i].SetSelected(i == _activeCategory);
            }

            for (int i = rowsContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(rowsContainer.GetChild(i).gameObject);
            }

            if (_activeCategory == 0)
            {
                AddCycleSetting("RESOLUTION", $"{w.resolutionWidth} x {w.resolutionHeight}", () =>
                {
                    int cur = 0;
                    for (int i = 0; i < Resolutions.Length; i++)
                        if (Resolutions[i].w == w.resolutionWidth && Resolutions[i].h == w.resolutionHeight) cur = i;
                    int next = (cur + 1) % Resolutions.Length;
                    w.resolutionWidth = Resolutions[next].w;
                    w.resolutionHeight = Resolutions[next].h;
                    RebuildRows();
                });

                string[] dispNames = { "BORDERLESS WINDOW", "EXCLUSIVE FULLSCREEN", "WINDOWED" };
                AddCycleSetting("DISPLAY MODE", dispNames[Mathf.Clamp(w.displayMode, 0, 2)], () => { w.displayMode = (w.displayMode + 1) % 3; RebuildRows(); });
                AddCycleSetting("V-SYNC", w.vSync ? "ON" : "OFF", () => { w.vSync = !w.vSync; RebuildRows(); });
                AddCycleSetting("FRAME RATE LIMIT", w.vSync ? "V-SYNC LOCKED" : $"{w.targetFrameRate} FPS", () =>
                {
                    int[] fps = { 60, 90, 120, 144, 240 };
                    int idx = System.Array.IndexOf(fps, w.targetFrameRate);
                    w.targetFrameRate = fps[(idx + 1 + fps.Length) % fps.Length];
                    RebuildRows();
                });

                string[] qNames = { "LOW", "MEDIUM", "HIGH" };
                AddCycleSetting("GRAPHICS QUALITY", qNames[Mathf.Clamp(w.qualityLevel, 0, 2)], () => { w.qualityLevel = (w.qualityLevel + 1) % 3; RebuildRows(); });
                AddSliderSetting("URP RENDER SCALE", w.renderScale, 0.6f, 1.4f, v => $"{Mathf.RoundToInt(v * 100)}%", v => w.renderScale = v);
                AddCycleSetting("SHADOW QUALITY", qNames[Mathf.Clamp(w.shadowQuality, 0, 2)], () => { w.shadowQuality = (w.shadowQuality + 1) % 3; RebuildRows(); });
                string[] aaNames = { "OFF", "2X MSAA", "4X MSAA" };
                AddCycleSetting("ANTI-ALIASING", aaNames[Mathf.Clamp(w.antiAliasing, 0, 2)], () => { w.antiAliasing = (w.antiAliasing + 1) % 3; RebuildRows(); });
                AddSliderSetting("BRIGHTNESS (EXPOSURE EV)", w.brightness, -0.4f, 0.4f, v => $"{v:+0.00;-0.00;0.00} EV", v => w.brightness = v);
            }
            else if (_activeCategory == 1)
            {
                AddSliderSetting("MASTER VOLUME", w.masterVolume, 0f, 1f, v => $"{Mathf.RoundToInt(v * 100)}%", v => { w.masterVolume = v; SettingsManager.Instance.PreviewAudioLive(); });
                AddSliderSetting("ENGINE VOLUME", w.engineVolume, 0f, 1f, v => $"{Mathf.RoundToInt(v * 100)}%", v => { w.engineVolume = v; SettingsManager.Instance.PreviewAudioLive(); });
                AddSliderSetting("WORKSHOP & EFFECTS", w.effectsVolume, 0f, 1f, v => $"{Mathf.RoundToInt(v * 100)}%", v => { w.effectsVolume = v; SettingsManager.Instance.PreviewAudioLive(); });
                AddSliderSetting("MUSIC VOLUME", w.musicVolume, 0f, 1f, v => $"{Mathf.RoundToInt(v * 100)}%", v => { w.musicVolume = v; SettingsManager.Instance.PreviewAudioLive(); });
                AddSliderSetting("UI INTERACTION SOUNDS", w.uiVolume, 0f, 1f, v => $"{Mathf.RoundToInt(v * 100)}%", v => { w.uiVolume = v; SettingsManager.Instance.PreviewAudioLive(); });
            }
            else if (_activeCategory == 2)
            {
                AddInfoRow("CONTROLLER DETECTION", SettingsManager.Instance.GetActiveControllerSummary());
                AddSliderSetting("STEERING SENSITIVITY", w.steeringSensitivity, 0.2f, 1.5f, v => $"{v:0.00}", v => w.steeringSensitivity = v);
                AddSliderSetting("STEERING DEADZONE", w.steeringDeadzone, 0.0f, 0.25f, v => $"{Mathf.RoundToInt(v * 100)}%", v => w.steeringDeadzone = v);
                AddSliderSetting("THROTTLE SENSITIVITY", w.throttleSensitivity, 0.2f, 1.5f, v => $"{v:0.00}", v => w.throttleSensitivity = v);
                AddSliderSetting("BRAKE SENSITIVITY", w.brakeSensitivity, 0.2f, 1.5f, v => $"{v:0.00}", v => w.brakeSensitivity = v);
                AddCycleSetting("FORCE FEEDBACK", w.forceFeedback ? "ENABLED" : "DISABLED", () => { w.forceFeedback = !w.forceFeedback; RebuildRows(); });

                for (int i = 0; i < w.keybinds.Count; i++)
                {
                    int idx = i;
                    var kb = w.keybinds[i];
                    string val = _rebindingIndex == idx ? "PRESS ANY KEY..." : kb.keyName;
                    AddCycleSetting($"KEYBIND // {kb.actionLabel.ToUpperInvariant()}", val, () =>
                    {
                        _rebindingIndex = idx;
                        RebuildRows();
                    });
                }
            }
            else
            {
                AddCycleSetting("SPEED UNITS", w.speedUnit == 0 ? "KM/H" : "MPH", () => { w.speedUnit = (w.speedUnit + 1) % 2; RebuildRows(); });
                string[] huds = { "MINIMAL", "STANDARD", "FULL TELEMETRY" };
                AddCycleSetting("HUD PREFERENCE", huds[Mathf.Clamp(w.hudPreference, 0, 2)], () => { w.hudPreference = (w.hudPreference + 1) % 3; RebuildRows(); });
                string[] cams = { "NOSE CAM", "T-CAM", "CHASE CAM" };
                AddCycleSetting("DEFAULT DRIVING CAMERA", cams[Mathf.Clamp(w.cameraPreference, 0, 2)], () => { w.cameraPreference = (w.cameraPreference + 1) % 3; RebuildRows(); });
                AddSliderSetting("UI SCALE", w.uiScale, 0.85f, 1.15f, v => $"{Mathf.RoundToInt(v * 100)}%", v => w.uiScale = v);
                AddCycleSetting("ACCESSIBILITY // REDUCED MOTION", w.reducedMotion ? "ON" : "OFF", () => { w.reducedMotion = !w.reducedMotion; RebuildRows(); });
                AddCycleSetting("ACCESSIBILITY // HIGH CONTRAST", w.highContrastText ? "ON" : "OFF", () => { w.highContrastText = !w.highContrastText; RebuildRows(); });
            }
        }

        private void AddInfoRow(string label, string val)
        {
            var row = AccertUIFactory.CreateRect("Info_" + label, rowsContainer, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 52));
            AccertUIFactory.AddImage(row, _assets.panelChamfer, AccertTheme.ObsidianBg, Image.Type.Sliced);
            var k = AccertUIFactory.CreateRect("K", row, new Vector2(0, 0), new Vector2(0.45f, 1), new Vector2(18, 0), Vector2.zero);
            AccertUIFactory.AddText("KT", k, label, _assets.fontMono, 12f, AccertTheme.TextSecondary);
            var v = AccertUIFactory.CreateRect("V", row, new Vector2(0.45f, 0), new Vector2(1, 1), Vector2.zero, new Vector2(-18, 0));
            AccertUIFactory.AddText("VT", v, val, _assets.fontMono, 13f, AccertTheme.RacingRed, TextAlignmentOptions.MidlineRight);
        }

        private void AddCycleSetting(string label, string value, UnityEngine.Events.UnityAction onClick)
        {
            var row = AccertUIFactory.CreateRect("Opt_" + label, rowsContainer, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 56));
            AccertUIFactory.AddImage(row, _assets.panelChamfer, AccertTheme.ObsidianBg, Image.Type.Sliced);
            var k = AccertUIFactory.CreateRect("K", row, new Vector2(0, 0), new Vector2(0.55f, 1), new Vector2(18, 0), Vector2.zero);
            AccertUIFactory.AddText("KT", k, label, _assets.fontBodySemiBold, 15f, AccertTheme.TextPrimary);

            var btn = AccertUIFactory.CreateButton("ValBtn", row, value, _assets, primary: false, fontSize: 14f);
            var brt = btn.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(1, 0.5f);
            brt.anchorMax = new Vector2(1, 0.5f);
            brt.offsetMin = new Vector2(-280, -20);
            brt.offsetMax = new Vector2(-14, 20);
            btn.onClick.AddListener(onClick);
            _rebindingButtonText = btn.GetComponentInChildren<TMP_Text>();
        }

        private void AddSliderSetting(string label, float initial, float min, float max, System.Func<float, string> fmt, System.Action<float> onChanged)
        {
            var row = AccertUIFactory.CreateRect("Sld_" + label, rowsContainer, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 58));
            AccertUIFactory.AddImage(row, _assets.panelChamfer, AccertTheme.ObsidianBg, Image.Type.Sliced);
            var k = AccertUIFactory.CreateRect("K", row, new Vector2(0, 0), new Vector2(0.42f, 1), new Vector2(18, 0), Vector2.zero);
            AccertUIFactory.AddText("KT", k, label, _assets.fontBodySemiBold, 15f, AccertTheme.TextPrimary);

            var valRt = AccertUIFactory.CreateRect("Val", row, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-120, 0), new Vector2(-18, 0));
            var valTxt = AccertUIFactory.AddText("VT", valRt, fmt(initial), _assets.fontMono, 14f, AccertTheme.TextPrimary, TextAlignmentOptions.MidlineRight);

            var sldRt = AccertUIFactory.CreateRect("Slider", row, new Vector2(0.44f, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -4), new Vector2(-132, 4));
            var bgRt = AccertUIFactory.StretchFull("Bg", sldRt);
            AccertUIFactory.AddImage(bgRt, null, AccertTheme.Gunmetal, Image.Type.Simple);

            var fillArea = AccertUIFactory.StretchFull("FillArea", sldRt);
            var fillRt = AccertUIFactory.StretchFull("Fill", fillArea);
            AccertUIFactory.AddImage(fillRt, null, AccertTheme.RacingRed, Image.Type.Simple);

            var handleArea = AccertUIFactory.StretchFull("HandleArea", sldRt);
            var handleRt = AccertUIFactory.CreateRect("Handle", handleArea, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(-6, -11), new Vector2(6, 11));
            var handleImg = AccertUIFactory.AddImage(handleRt, null, AccertTheme.TextPrimary, Image.Type.Simple, raycast: true);

            var sld = sldRt.gameObject.AddComponent<Slider>();
            sld.minValue = min;
            sld.maxValue = max;
            sld.value = Mathf.Clamp(initial, min, max);
            sld.fillRect = fillRt;
            sld.handleRect = handleRt;
            sld.targetGraphic = handleImg;
            sld.onValueChanged.AddListener(v =>
            {
                onChanged?.Invoke(v);
                valTxt.text = fmt(v);
            });
        }
    }
}
