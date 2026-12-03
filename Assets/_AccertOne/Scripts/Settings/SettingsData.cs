using System;
using System.Collections.Generic;

namespace AccertOne.Settings
{
    public enum DisplayWindowMode
    {
        FullscreenWindow = 0,
        ExclusiveFullscreen = 1,
        Windowed = 2
    }

    public enum SpeedUnitMode
    {
        KilometersPerHour = 0,
        MilesPerHour = 1
    }

    [Serializable]
    public class KeybindEntry
    {
        public string actionId;
        public string actionLabel;
        public string keyName;
    }

    [Serializable]
    public class SettingsData
    {
        // Graphics
        public int resolutionWidth = 1920;
        public int resolutionHeight = 1080;
        public int displayMode = (int)DisplayWindowMode.FullscreenWindow;
        public bool vSync = true;
        public int targetFrameRate = 120;
        public int qualityLevel = 2; // 0 Low, 1 Medium, 2 High
        public float renderScale = 1.0f;
        public int shadowQuality = 2; // 0 Low, 1 Medium, 2 High
        public int antiAliasing = 2;  // 0 Off, 1 2x, 2 4x
        public float brightness = 0.0f; // -0.5 to +0.5 EV

        // Audio
        public float masterVolume = 0.85f;
        public float engineVolume = 0.80f;
        public float effectsVolume = 0.75f;
        public float musicVolume = 0.65f;
        public float uiVolume = 0.80f;

        // Controls
        public float steeringSensitivity = 0.65f;
        public float steeringDeadzone = 0.06f;
        public float throttleSensitivity = 0.80f;
        public float brakeSensitivity = 0.80f;
        public bool forceFeedback = true;
        public List<KeybindEntry> keybinds = new List<KeybindEntry>();

        // Gameplay
        public int speedUnit = (int)SpeedUnitMode.KilometersPerHour;
        public int hudPreference = 1; // 0 Minimal, 1 Standard, 2 Full Telemetry
        public int cameraPreference = 1; // 0 Nose, 1 T-Cam, 2 Chase
        public float uiScale = 1.0f;
        public bool reducedMotion = false;
        public bool highContrastText = false;

        public static SettingsData CreateDefaults()
        {
            var data = new SettingsData();
            data.keybinds = new List<KeybindEntry>
            {
                new KeybindEntry { actionId = "accelerate", actionLabel = "Throttle", keyName = "W" },
                new KeybindEntry { actionId = "brake", actionLabel = "Brake / Reverse", keyName = "S" },
                new KeybindEntry { actionId = "steer_left", actionLabel = "Steer Left", keyName = "A" },
                new KeybindEntry { actionId = "steer_right", actionLabel = "Steer Right", keyName = "D" },
                new KeybindEntry { actionId = "shift_up", actionLabel = "Upshift", keyName = "E" },
                new KeybindEntry { actionId = "shift_down", actionLabel = "Downshift", keyName = "Q" },
                new KeybindEntry { actionId = "drs", actionLabel = "DRS Activation", keyName = "Space" },
                new KeybindEntry { actionId = "pit_limiter", actionLabel = "Pit Speed Limiter", keyName = "L" },
            };
            return data;
        }

        public SettingsData Clone()
        {
            var copy = (SettingsData)MemberwiseClone();
            copy.keybinds = new List<KeybindEntry>(keybinds.Count);
            foreach (var kb in keybinds)
            {
                copy.keybinds.Add(new KeybindEntry
                {
                    actionId = kb.actionId,
                    actionLabel = kb.actionLabel,
                    keyName = kb.keyName
                });
            }
            return copy;
        }
    }
}
