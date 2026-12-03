using System;
using System.Collections.Generic;
using AccertOne.Audio;
using UnityEngine;

namespace AccertOne.Navigation
{
    public class NavigationManager : MonoBehaviour
    {
        public static NavigationManager Instance { get; private set; }

        private readonly Dictionary<LobbyScreenId, IScreenView> _views = new Dictionary<LobbyScreenId, IScreenView>();
        private readonly Stack<LobbyScreenId> _history = new Stack<LobbyScreenId>();

        public LobbyScreenId CurrentScreen { get; private set; } = LobbyScreenId.Home;
        public int HistoryCount => _history.Count;

        public event Action<LobbyScreenId, LobbyScreenId> OnScreenChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void RegisterView(IScreenView view)
        {
            if (view == null)
            {
                return;
            }
            _views[view.ScreenId] = view;
        }

        public void AutoDiscoverViews()
        {
            var allBehaviours = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var mb in allBehaviours)
            {
                if (mb is IScreenView view)
                {
                    _views[view.ScreenId] = view;
                }
            }
        }

        public void InitializeToHome()
        {
            AutoDiscoverViews();
            _history.Clear();
            foreach (var kv in _views)
            {
                if (kv.Key == LobbyScreenId.Home)
                {
                    kv.Value.Show(instant: true);
                }
                else
                {
                    kv.Value.Hide(instant: true);
                }
            }

            CurrentScreen = LobbyScreenId.Home;
            OnScreenChanged?.Invoke(LobbyScreenId.Home, LobbyScreenId.Home);
        }

        public void NavigateTopTab(LobbyScreenId target)
        {
            if (target == CurrentScreen)
            {
                return;
            }

            _history.Clear();
            if (target != LobbyScreenId.Home)
            {
                _history.Push(LobbyScreenId.Home);
            }

            SwitchScreen(target, playTabSound: true);
        }

        public void NavigateTo(LobbyScreenId target, bool pushCurrentToHistory = true)
        {
            if (target == CurrentScreen)
            {
                return;
            }

            if (pushCurrentToHistory)
            {
                _history.Push(CurrentScreen);
            }

            SwitchScreen(target, playTabSound: false);
        }

        public bool GoBack()
        {
            if (_views.TryGetValue(CurrentScreen, out var currentView) && currentView.HandleBackRequest())
            {
                AudioManager.Instance?.PlayBack();
                return true;
            }

            if (_history.Count > 0)
            {
                LobbyScreenId previous = _history.Pop();
                AudioManager.Instance?.PlayBack();
                SwitchScreen(previous, playTabSound: false, silentAudio: true);
                return true;
            }

            if (CurrentScreen != LobbyScreenId.Home)
            {
                AudioManager.Instance?.PlayBack();
                SwitchScreen(LobbyScreenId.Home, playTabSound: false, silentAudio: true);
                return true;
            }

            return false;
        }

        public static LobbyScreenId GetTopTabForScreen(LobbyScreenId id)
        {
            return id switch
            {
                LobbyScreenId.Home => LobbyScreenId.Home,
                LobbyScreenId.Garage => LobbyScreenId.Garage,
                LobbyScreenId.Career => LobbyScreenId.Career,
                LobbyScreenId.MultiplayerEntry => LobbyScreenId.MultiplayerEntry,
                LobbyScreenId.MultiplayerBrowser => LobbyScreenId.MultiplayerEntry,
                LobbyScreenId.MultiplayerCreate => LobbyScreenId.MultiplayerEntry,
                LobbyScreenId.MultiplayerRoom => LobbyScreenId.MultiplayerEntry,
                LobbyScreenId.Events => LobbyScreenId.Events,
                LobbyScreenId.SpecialDeals => LobbyScreenId.SpecialDeals,
                LobbyScreenId.Settings => LobbyScreenId.Settings,
                _ => LobbyScreenId.Home
            };
        }

        private void SwitchScreen(LobbyScreenId next, bool playTabSound, bool silentAudio = false)
        {
            LobbyScreenId prev = CurrentScreen;
            if (_views.TryGetValue(prev, out var prevView))
            {
                prevView.Hide(instant: false);
            }

            CurrentScreen = next;
            if (_views.TryGetValue(next, out var nextView))
            {
                nextView.Show(instant: false);
            }

            if (!silentAudio)
            {
                if (playTabSound)
                {
                    AudioManager.Instance?.PlayTabSwitch();
                }
                else
                {
                    AudioManager.Instance?.PlaySelect();
                }
            }

            OnScreenChanged?.Invoke(prev, next);
        }
    }
}
