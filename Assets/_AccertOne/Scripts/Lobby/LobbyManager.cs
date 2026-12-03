using AccertOne.Core;
using AccertOne.Navigation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AccertOne.Lobby
{
    public class LobbyManager : MonoBehaviour
    {
        public static LobbyManager Instance { get; private set; }

        [SerializeField] private LobbyCameraController cameraController;
        [SerializeField] private LobbyPostProcessController postProcessController;
        [SerializeField] private NavigationManager navigationManager;

        private static readonly LobbyScreenId[] TopTabs =
        {
            LobbyScreenId.Home,
            LobbyScreenId.Garage,
            LobbyScreenId.Career,
            LobbyScreenId.MultiplayerEntry,
            LobbyScreenId.Events,
            LobbyScreenId.SpecialDeals,
            LobbyScreenId.Settings
        };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            GameBootstrap.EnsureInitialized();

            if (cameraController == null) cameraController = FindFirstObjectByType<LobbyCameraController>(FindObjectsInactive.Include);
            if (postProcessController == null) postProcessController = FindFirstObjectByType<LobbyPostProcessController>(FindObjectsInactive.Include);
            if (navigationManager == null) navigationManager = FindFirstObjectByType<NavigationManager>(FindObjectsInactive.Include);
        }

        private void Start()
        {
            if (navigationManager != null)
            {
                navigationManager.OnScreenChanged += HandleScreenChanged;
                navigationManager.InitializeToHome();
            }

            cameraController?.SetMode(LobbyCameraMode.Home);
            postProcessController?.UpdateForScreen(LobbyScreenId.Home);
        }

        private void OnDestroy()
        {
            if (navigationManager != null)
            {
                navigationManager.OnScreenChanged -= HandleScreenChanged;
            }
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb == null || navigationManager == null)
            {
                return;
            }

            if (kb.escapeKey.wasPressedThisFrame)
            {
                navigationManager.GoBack();
                return;
            }

            // Do not hijack letter shortcuts if an input field is focused
            if (UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject != null &&
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<TMPro.TMP_InputField>() != null)
            {
                return;
            }

            if (kb.qKey.wasPressedThisFrame)
            {
                CycleTopTab(-1);
            }
            else if (kb.eKey.wasPressedThisFrame)
            {
                CycleTopTab(+1);
            }
            else if (kb.enterKey.wasPressedThisFrame && navigationManager.CurrentScreen == LobbyScreenId.Home)
            {
                navigationManager.NavigateTo(LobbyScreenId.PlayModes);
            }
            else if (kb.gKey.wasPressedThisFrame && navigationManager.CurrentScreen == LobbyScreenId.Home)
            {
                navigationManager.NavigateTopTab(LobbyScreenId.Garage);
            }
        }

        private void CycleTopTab(int dir)
        {
            LobbyScreenId currentTab = NavigationManager.GetTopTabForScreen(navigationManager.CurrentScreen);
            int idx = System.Array.IndexOf(TopTabs, currentTab);
            if (idx < 0) idx = 0;
            int next = (idx + dir + TopTabs.Length) % TopTabs.Length;
            navigationManager.NavigateTopTab(TopTabs[next]);
        }

        private void HandleScreenChanged(LobbyScreenId prev, LobbyScreenId next)
        {
            cameraController?.UpdateForScreen(next);
            postProcessController?.UpdateForScreen(next);
        }
    }
}
