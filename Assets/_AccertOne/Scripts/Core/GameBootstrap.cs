using System.Collections;
using AccertOne.Audio;
using AccertOne.Career;
using AccertOne.Events;
using AccertOne.Garage;
using AccertOne.Multiplayer;
using AccertOne.PlayModes;
using AccertOne.Profile;
using AccertOne.Settings;
using AccertOne.SpecialDeals;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace AccertOne.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        [Header("Bootstrap Scene UI (Optional)")]
        [SerializeField] private Slider progressBar;
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private bool autoLoadMainLobby = true;

        public static GameBootstrap EnsureInitialized()
        {
            if (Instance != null)
            {
                return Instance;
            }

            var existing = FindFirstObjectByType<GameBootstrap>(FindObjectsInactive.Include);
            if (existing != null)
            {
                existing.InitializeCoreSystems();
                return existing;
            }

            var go = new GameObject("[AccertOne_Services]");
            var boot = go.AddComponent<GameBootstrap>();
            boot.autoLoadMainLobby = false;
            boot.InitializeCoreSystems();
            return boot;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                if (autoLoadMainLobby && SceneManager.GetActiveScene().name == GameConstants.SceneBootstrap)
                {
                    Instance.TriggerBootstrapLoad(progressBar, statusLabel);
                }
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeCoreSystems();
        }

        public void TriggerBootstrapLoad(Slider bar, TMP_Text label)
        {
            progressBar = bar;
            statusLabel = label;
            StartCoroutine(LoadLobbyRoutine());
        }

        private void Start()
        {
            if (autoLoadMainLobby && SceneManager.GetActiveScene().name == GameConstants.SceneBootstrap)
            {
                StartCoroutine(LoadLobbyRoutine());
            }
        }

        public void InitializeCoreSystems()
        {
            EnsureManager<AudioManager>("AudioManager");
            EnsureManager<SettingsManager>("SettingsManager");
            EnsureManager<PlayerProfileManager>("PlayerProfileManager");
            EnsureManager<GarageManager>("GarageManager");
            EnsureManager<GameModeManager>("GameModeManager");
            EnsureManager<MultiplayerManager>("MultiplayerManager");
            EnsureManager<CareerManager>("CareerManager");
            EnsureManager<EventsManager>("EventsManager");
            EnsureManager<SpecialDealsManager>("SpecialDealsManager");
        }

        private T EnsureManager<T>(string childName) where T : Component
        {
            var found = FindFirstObjectByType<T>(FindObjectsInactive.Include);
            if (found != null)
            {
                return found;
            }

            var child = new GameObject(childName);
            child.transform.SetParent(transform, false);
            return child.AddComponent<T>();
        }

        private IEnumerator LoadLobbyRoutine()
        {
            if (statusLabel != null) statusLabel.text = "INITIALIZING WORKS HEADQUARTERS...";
            if (progressBar != null) progressBar.value = 0.25f;
            yield return new WaitForSecondsRealtime(0.25f);

            if (statusLabel != null) statusLabel.text = "LOADING GARAGE ENVIRONMENT...";
            AsyncOperation op = SceneManager.LoadSceneAsync(GameConstants.SceneMainLobby);
            if (op == null)
            {
                yield break;
            }

            while (!op.isDone)
            {
                if (progressBar != null)
                {
                    progressBar.value = Mathf.Clamp01(0.25f + op.progress * 0.75f);
                }
                yield return null;
            }
        }
    }
}
