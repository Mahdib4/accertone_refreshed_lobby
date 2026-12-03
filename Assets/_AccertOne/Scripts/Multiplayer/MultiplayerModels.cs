using System;
using System.Collections.Generic;

namespace AccertOne.Multiplayer
{
    [Serializable]
    public class TrackInfo
    {
        public string id;
        public string name;
        public string country;
        public string lengthLabel;
        public int turns;
        public string artworkKey;
    }

    [Serializable]
    public class LobbyPlayerInfo
    {
        public string playerId;
        public string displayName;
        public string tag;
        public int driverNumber;
        public bool isHost;
        public bool isReady;
        public bool isSimulated;
    }

    [Serializable]
    public class LobbyRoomInfo
    {
        public string roomId;
        public string roomName;
        public string hostName;
        public string trackId;
        public string trackName;
        public string sessionType;
        public int currentPlayers;
        public int maxPlayers;
        public bool isPublic;
        public bool hasPassword;
        public string password;
        public int laps;
        public string weather;
        public int pingMs;
        public bool isSimulated;
        public List<LobbyPlayerInfo> players = new List<LobbyPlayerInfo>();
    }

    [Serializable]
    public class CreateLobbyConfig
    {
        public string roomName = "ACCERT WORKS GRAND PRIX";
        public bool isPublic = true;
        public int maxPlayers = 20;
        public string trackId = "monza";
        public string sessionType = "GRAND PRIX (10 LAPS)";
        public string weather = "DRY";
        public int laps = 10;
        public string password = "";
    }

    [Serializable]
    public class LobbyFilterOptions
    {
        public string searchQuery = "";
        public string trackFilterId = "ALL";
        public bool hideFull = false;
        public bool publicOnly = false;
    }
}
