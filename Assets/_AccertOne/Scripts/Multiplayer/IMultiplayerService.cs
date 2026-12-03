using System;
using System.Collections.Generic;

namespace AccertOne.Multiplayer
{
    public interface IMultiplayerService
    {
        bool IsSimulated { get; }
        string BackendSummary { get; }
        string RequiredIntegrationNote { get; }
        LobbyRoomInfo CurrentRoom { get; }

        void RefreshRooms(LobbyFilterOptions filter, Action<List<LobbyRoomInfo>> onSuccess, Action<string> onError);
        void JoinRoom(string roomId, string passwordAttempt, Action<LobbyRoomInfo> onSuccess, Action<string> onError);
        void CreateRoom(CreateLobbyConfig config, Action<LobbyRoomInfo> onSuccess, Action<string> onError);
        void LeaveRoom(Action onCompleted);
        void ToggleLocalReady(Action<LobbyRoomInfo> onUpdated);
        void RequestStartRace(Action<string> onNotice);
    }
}
