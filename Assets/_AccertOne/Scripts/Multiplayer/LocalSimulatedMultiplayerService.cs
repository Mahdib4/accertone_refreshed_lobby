using System;
using System.Collections;
using System.Collections.Generic;
using AccertOne.Profile;
using UnityEngine;

namespace AccertOne.Multiplayer
{
    public class LocalSimulatedMultiplayerService : MonoBehaviour, IMultiplayerService
    {
        public bool IsSimulated => true;
        public string BackendSummary => "OFFLINE SIMULATION LAYER (NO LIVE BACKEND CONNECTED)";
        public string RequiredIntegrationNote =>
            "Real online multiplayer requires configuring Unity Gaming Services (Lobby + Relay) or Photon Fusion / Mirror + dedicated server / matchmaking backend, then implementing IMultiplayerService.";

        public LobbyRoomInfo CurrentRoom { get; private set; }

        private readonly List<LobbyRoomInfo> _rooms = new List<LobbyRoomInfo>();

        private void Awake()
        {
            SeedSimulatedRooms();
        }

        public static List<TrackInfo> GetAvailableTracks()
        {
            return new List<TrackInfo>
            {
                new TrackInfo { id = "monza", name = "AUTODROMO NAZIONALE MONZA", country = "ITALY", lengthLabel = "5.793 KM", turns = 11, artworkKey = "Track_Monza" },
                new TrackInfo { id = "spa", name = "CIRCUIT DE SPA-FRANCORCHAMPS", country = "BELGIUM", lengthLabel = "7.004 KM", turns = 19, artworkKey = "Track_Spa" },
                new TrackInfo { id = "baku", name = "BAKU CITY CIRCUIT", country = "AZERBAIJAN", lengthLabel = "6.003 KM", turns = 20, artworkKey = "Track_Baku" },
                new TrackInfo { id = "silverstone", name = "SILVERSTONE GP CIRCUIT", country = "UNITED KINGDOM", lengthLabel = "5.891 KM", turns = 18, artworkKey = "Track_Silverstone" },
                new TrackInfo { id = "suzuka", name = "SUZUKA INTERNATIONAL", country = "JAPAN", lengthLabel = "5.807 KM", turns = 18, artworkKey = "Track_Suzuka" },
            };
        }

        public static TrackInfo FindTrack(string id)
        {
            var tracks = GetAvailableTracks();
            foreach (var t in tracks)
            {
                if (t.id == id) return t;
            }
            return tracks[0];
        }

        public void RefreshRooms(LobbyFilterOptions filter, Action<List<LobbyRoomInfo>> onSuccess, Action<string> onError)
        {
            StartCoroutine(DelayedAction(0.18f, () =>
            {
                var results = new List<LobbyRoomInfo>();
                string q = (filter?.searchQuery ?? "").Trim().ToLowerInvariant();
                string trackFilter = filter?.trackFilterId ?? "ALL";

                foreach (var r in _rooms)
                {
                    if (filter != null && filter.hideFull && r.currentPlayers >= r.maxPlayers) continue;
                    if (filter != null && filter.publicOnly && r.hasPassword) continue;
                    if (!string.IsNullOrEmpty(trackFilter) && trackFilter != "ALL" && r.trackId != trackFilter) continue;
                    if (!string.IsNullOrEmpty(q) &&
                        !r.roomName.ToLowerInvariant().Contains(q) &&
                        !r.trackName.ToLowerInvariant().Contains(q) &&
                        !r.hostName.ToLowerInvariant().Contains(q))
                    {
                        continue;
                    }
                    results.Add(r);
                }

                onSuccess?.Invoke(results);
            }));
        }

        public void JoinRoom(string roomId, string passwordAttempt, Action<LobbyRoomInfo> onSuccess, Action<string> onError)
        {
            StartCoroutine(DelayedAction(0.22f, () =>
            {
                var room = _rooms.Find(x => x.roomId == roomId);
                if (room == null)
                {
                    onError?.Invoke("Room no longer exists in local simulation.");
                    return;
                }

                if (room.currentPlayers >= room.maxPlayers)
                {
                    onError?.Invoke("Room is full.");
                    return;
                }

                if (room.hasPassword && room.password != (passwordAttempt ?? ""))
                {
                    onError?.Invoke("Incorrect room password.");
                    return;
                }

                AddLocalPlayerToRoom(room, asHost: false);
                CurrentRoom = room;
                onSuccess?.Invoke(room);
            }));
        }

        public void CreateRoom(CreateLobbyConfig config, Action<LobbyRoomInfo> onSuccess, Action<string> onError)
        {
            if (config == null || string.IsNullOrWhiteSpace(config.roomName))
            {
                onError?.Invoke("Please enter a valid lobby name.");
                return;
            }

            StartCoroutine(DelayedAction(0.22f, () =>
            {
                TrackInfo track = FindTrack(config.trackId);
                string localName = PlayerProfileManager.Instance != null ? PlayerProfileManager.Instance.Profile.driverName : "DRIVER 01";
                var room = new LobbyRoomInfo
                {
                    roomId = "sim_" + Guid.NewGuid().ToString("N").Substring(0, 6),
                    roomName = config.roomName.Trim().ToUpperInvariant(),
                    hostName = localName,
                    trackId = track.id,
                    trackName = track.name,
                    sessionType = config.sessionType,
                    currentPlayers = 0,
                    maxPlayers = Mathf.Clamp(config.maxPlayers, 2, 22),
                    isPublic = config.isPublic,
                    hasPassword = !string.IsNullOrEmpty(config.password),
                    password = config.password ?? "",
                    laps = config.laps,
                    weather = config.weather,
                    pingMs = 0,
                    isSimulated = true,
                    players = new List<LobbyPlayerInfo>()
                };

                AddLocalPlayerToRoom(room, asHost: true);
                room.players.Add(new LobbyPlayerInfo
                {
                    playerId = "sim_ai_1",
                    displayName = "SIM_VERSTAP",
                    tag = "SIM-01",
                    driverNumber = 1,
                    isHost = false,
                    isReady = true,
                    isSimulated = true
                });
                room.currentPlayers = room.players.Count;

                _rooms.Insert(0, room);
                CurrentRoom = room;
                onSuccess?.Invoke(room);
            }));
        }

        public void LeaveRoom(Action onCompleted)
        {
            if (CurrentRoom != null)
            {
                CurrentRoom.players.RemoveAll(p => !p.isSimulated);
                CurrentRoom.currentPlayers = CurrentRoom.players.Count;
                CurrentRoom = null;
            }
            onCompleted?.Invoke();
        }

        public void ToggleLocalReady(Action<LobbyRoomInfo> onUpdated)
        {
            if (CurrentRoom == null) return;
            var local = CurrentRoom.players.Find(p => !p.isSimulated);
            if (local != null)
            {
                local.isReady = !local.isReady;
            }
            onUpdated?.Invoke(CurrentRoom);
        }

        public void RequestStartRace(Action<string> onNotice)
        {
            onNotice?.Invoke(
                "SIMULATED LOBBY READY: Race launch is disabled because no online transport or track gameplay scene is linked yet. " +
                RequiredIntegrationNote);
        }

        private void AddLocalPlayerToRoom(LobbyRoomInfo room, bool asHost)
        {
            room.players.RemoveAll(p => !p.isSimulated);
            var profile = PlayerProfileManager.Instance != null ? PlayerProfileManager.Instance.Profile : null;
            room.players.Insert(0, new LobbyPlayerInfo
            {
                playerId = "local_driver",
                displayName = profile != null ? profile.driverName : "DRIVER 01",
                tag = profile != null ? profile.driverTag : "ACC-01",
                driverNumber = profile != null ? profile.driverNumber : 14,
                isHost = asHost,
                isReady = asHost,
                isSimulated = false
            });
            room.currentPlayers = room.players.Count;
        }

        private IEnumerator DelayedAction(float sec, Action action)
        {
            yield return new WaitForSecondsRealtime(sec);
            action?.Invoke();
        }

        private void SeedSimulatedRooms()
        {
            _rooms.Clear();
            _rooms.Add(MakeSimRoom("sim_01", "[SIM] WORKS GRAND PRIX // EU-01", "SIM_LECLERC", "monza", "GRAND PRIX (15 LAPS)", 18, 20, false, "", 15, "DRY"));
            _rooms.Add(MakeSimRoom("sim_02", "[SIM] ARDENNES SPRINT CUP", "SIM_NORRIS", "spa", "SPRINT (8 LAPS)", 1, 2, false, "", 8, "OVERCAST"));
            _rooms.Add(MakeSimRoom("sim_03", "[SIM] STREET CIRCUIT QUALI", "SIM_SAINZ", "baku", "QUALIFYING + RACE", 7, 22, true, "accert", 12, "DUSK DRY"));
            _rooms.Add(MakeSimRoom("sim_04", "[SIM] SILVERSTONE ENDURANCE", "SIM_RUSSELL", "silverstone", "GRAND PRIX (20 LAPS)", 3, 20, false, "", 20, "LIGHT RAIN"));
            _rooms.Add(MakeSimRoom("sim_05", "[SIM] SUZUKA TIME TRIAL ROOM", "SIM_TSUNODA", "suzuka", "OPEN PRACTICE", 6, 10, false, "", 10, "DRY"));
        }

        private static LobbyRoomInfo MakeSimRoom(
            string id, string name, string host, string trackId, string session,
            int curCount, int maxCount, bool locked, string pwd, int laps, string weather)
        {
            var t = FindTrack(trackId);
            var room = new LobbyRoomInfo
            {
                roomId = id,
                roomName = name,
                hostName = host,
                trackId = t.id,
                trackName = t.name,
                sessionType = session,
                currentPlayers = curCount,
                maxPlayers = maxCount,
                isPublic = !locked,
                hasPassword = locked,
                password = pwd,
                laps = laps,
                weather = weather,
                pingMs = 0,
                isSimulated = true,
                players = new List<LobbyPlayerInfo>()
            };

            int roster = Math.Min(curCount, 6);
            string[] names = { host, "SIM_PIASTRI", "SIM_ALONSO", "SIM_HAMILTON", "SIM_GASLY", "SIM_ALBON" };
            for (int i = 0; i < roster; i++)
            {
                room.players.Add(new LobbyPlayerInfo
                {
                    playerId = $"{id}_p{i}",
                    displayName = names[i % names.Length],
                    tag = "SIM",
                    driverNumber = 10 + i * 3,
                    isHost = i == 0,
                    isReady = i != 2,
                    isSimulated = true
                });
            }
            return room;
        }
    }
}
