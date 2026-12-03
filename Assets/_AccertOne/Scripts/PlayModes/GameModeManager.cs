using System;
using System.Collections.Generic;
using AccertOne.Core;
using AccertOne.Persistence;
using UnityEngine;

namespace AccertOne.PlayModes
{
    public enum RacingModeId
    {
        QuickMatch = 0,
        OnlineMultiplayer = 1,
        Career = 2,
        HotLap = 3,
        FreePractice = 4
    }

    [Serializable]
    public class GameModeDefinition
    {
        public RacingModeId id;
        public string title;
        public string subtitle;
        public string description;
        public string artworkKey;
        public bool isImplementedPlayable;
        public string integrationNote;
    }

    [Serializable]
    public class SessionConfigSaveData
    {
        public int selectedTrackIndex = 0;
        public int lapCount = 10;
        public int aiDifficultyPercent = 85;
        public int weatherIndex = 0; // 0 Dry, 1 Overcast, 2 Light Rain
        public int tyreIndex = 0;    // 0 Soft, 1 Medium, 2 Hard
    }

    public class GameModeManager : MonoBehaviour
    {
        public static GameModeManager Instance { get; private set; }

        public SessionConfigSaveData SessionConfig { get; private set; }
        public IReadOnlyList<GameModeDefinition> Modes => _modes;

        private readonly List<GameModeDefinition> _modes = CreateDefaultModes();

        public static List<GameModeDefinition> CreateDefaultModes() => new List<GameModeDefinition>
        {
            new GameModeDefinition
            {
                id = RacingModeId.QuickMatch,
                title = "QUICK MATCH",
                subtitle = "SINGLE-RACE AI GRID",
                description = "Configure circuit, lap count, weather, and AI pace for an instant 20-car Grand Prix session.",
                artworkKey = "Mode_QuickMatch",
                isImplementedPlayable = false,
                integrationNote = "Race track scene & AI race simulation are not yet mounted in this lobby build. Session parameters are persisted locally."
            },
            new GameModeDefinition
            {
                id = RacingModeId.OnlineMultiplayer,
                title = "ONLINE MULTIPLAYER",
                subtitle = "COMPETITIVE PADDOCK LOBBIES",
                description = "Browse public rooms, host custom race weekends, and coordinate grid readiness with online drivers.",
                artworkKey = "Mode_OnlineMultiplayer",
                isImplementedPlayable = false,
                integrationNote = "Opens the Accert One Multiplayer hub (currently backed by LocalSimulatedMultiplayerService pending UGS/Netcode integration)."
            },
            new GameModeDefinition
            {
                id = RacingModeId.Career,
                title = "CAREER",
                subtitle = "WORKS CHAMPIONSHIP SEASON",
                description = "Lead Accert Motorsport across a multi-round calendar, manage driver standing, and track season records.",
                artworkKey = "Mode_Career",
                isImplementedPlayable = false,
                integrationNote = "Opens the persistent local Career Hub. Track race launches await circuit gameplay scenes."
            },
            new GameModeDefinition
            {
                id = RacingModeId.HotLap,
                title = "HOT LAP",
                subtitle = "SOLO TIME ATTACK",
                description = "Push on low fuel and fresh soft compounds to set personal benchmark sector splits.",
                artworkKey = "Mode_HotLap",
                isImplementedPlayable = false,
                integrationNote = "Hot Lap configuration is saved locally. Track scene & telemetry timing loop will connect here."
            },
            new GameModeDefinition
            {
                id = RacingModeId.FreePractice,
                title = "FREE PRACTICE",
                subtitle = "TEST & SETUP VALIDATION",
                description = "Unrestricted pit-lane egress to validate aero balance, suspension stiffness, and brake bias.",
                artworkKey = "Mode_FreePractice",
                isImplementedPlayable = false,
                integrationNote = "Practice configuration is saved locally. Connect a circuit scene and vehicle physics prefab to launch."
            }
        };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            SessionConfig = SaveSystem.Load(GameConstants.SaveFileGameMode, () => new SessionConfigSaveData());
        }

        public void SaveSessionConfig()
        {
            SaveSystem.Save(GameConstants.SaveFileGameMode, SessionConfig);
        }
    }
}
