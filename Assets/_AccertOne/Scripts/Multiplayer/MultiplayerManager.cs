using System;
using System.Collections.Generic;
using UnityEngine;

namespace AccertOne.Multiplayer
{
    public class MultiplayerManager : MonoBehaviour
    {
        public static MultiplayerManager Instance { get; private set; }

        private IMultiplayerService _service;

        public bool IsSimulated => _service == null || _service.IsSimulated;
        public string BackendSummary => _service != null ? _service.BackendSummary : "NO SERVICE";
        public string RequiredIntegrationNote => _service != null ? _service.RequiredIntegrationNote : "";
        public LobbyRoomInfo CurrentRoom => _service?.CurrentRoom;

        public IReadOnlyList<LobbyRoomInfo> CachedRooms => _cachedRooms;
        private readonly List<LobbyRoomInfo> _cachedRooms = new List<LobbyRoomInfo>();

        public event Action<List<LobbyRoomInfo>> OnRoomsUpdated;
        public event Action<LobbyRoomInfo> OnCurrentRoomUpdated;
        public event Action<string> OnMultiplayerError;
        public event Action<string> OnMultiplayerNotice;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _service = GetComponent<IMultiplayerService>();
            if (_service == null)
            {
                _service = gameObject.AddComponent<LocalSimulatedMultiplayerService>();
            }
        }

        public void SetService(IMultiplayerService service)
        {
            _service = service;
        }

        public void RefreshRooms(LobbyFilterOptions filter)
        {
            _service?.RefreshRooms(
                filter,
                rooms =>
                {
                    _cachedRooms.Clear();
                    if (rooms != null) _cachedRooms.AddRange(rooms);
                    OnRoomsUpdated?.Invoke(_cachedRooms);
                },
                err => OnMultiplayerError?.Invoke(err));
        }

        public void JoinRoom(string roomId, string password, Action onSuccess = null)
        {
            _service?.JoinRoom(
                roomId,
                password,
                room =>
                {
                    OnCurrentRoomUpdated?.Invoke(room);
                    onSuccess?.Invoke();
                },
                err => OnMultiplayerError?.Invoke(err));
        }

        public void CreateRoom(CreateLobbyConfig config, Action onSuccess = null)
        {
            _service?.CreateRoom(
                config,
                room =>
                {
                    OnCurrentRoomUpdated?.Invoke(room);
                    onSuccess?.Invoke();
                },
                err => OnMultiplayerError?.Invoke(err));
        }

        public void LeaveRoom(Action onCompleted = null)
        {
            _service?.LeaveRoom(() =>
            {
                OnCurrentRoomUpdated?.Invoke(null);
                onCompleted?.Invoke();
            });
        }

        public void ToggleReady()
        {
            _service?.ToggleLocalReady(room => OnCurrentRoomUpdated?.Invoke(room));
        }

        public void RequestStartRace()
        {
            _service?.RequestStartRace(msg => OnMultiplayerNotice?.Invoke(msg));
        }
    }
}
