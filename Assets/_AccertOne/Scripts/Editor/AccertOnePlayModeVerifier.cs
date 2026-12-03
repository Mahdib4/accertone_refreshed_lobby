using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using AccertOne.Audio;
using AccertOne.Core;
using AccertOne.Events;
using AccertOne.Garage;
using AccertOne.Multiplayer;
using AccertOne.Navigation;
using AccertOne.Profile;
using AccertOne.Settings;
using AccertOne.UI.Screens;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace AccertOne.EditorTools
{
    public static class AccertOnePlayModeVerifier
    {
        private const string SessionKey = "AccertOne_RunPlayModeVerify";
        private static readonly string ScratchDir = @"C:\Users\mh916\.gemini\antigravity\brain\9eeac417-be08-4631-825e-72e535d0e745\scratch";
        private static readonly string ShotDir = Path.Combine(ScratchDir, "screenshots");
        private static readonly string ReportPath = Path.Combine(ScratchDir, "playmode_report.json");
        private static readonly string ProgressPath = Path.Combine(ScratchDir, "playmode_progress.txt");

        [MenuItem("AccertOne/Run Automated Play Mode Verification")]
        public static void StartVerification()
        {
            Directory.CreateDirectory(ShotDir);
            if (File.Exists(ReportPath)) File.Delete(ReportPath);
            if (File.Exists(ProgressPath)) File.Delete(ProgressPath);
            foreach (var f in Directory.GetFiles(ShotDir, "*.png"))
            {
                File.Delete(f);
            }

            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
            }

            SessionState.SetBool(SessionKey, true);
            EditorSceneManager.OpenScene("Assets/_AccertOne/Scenes/MainLobby.unity", OpenSceneMode.Single);
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        private static void HookPlayMode()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.update -= OnEditorTick;
            EditorApplication.update += OnEditorTick;
        }

        private static void OnEditorTick()
        {
            if (EditorApplication.isPlaying)
            {
                EditorApplication.QueuePlayerLoopUpdate();
            }
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(SessionKey, false))
            {
                SessionState.SetBool(SessionKey, false);
                Application.runInBackground = true;
                var go = new GameObject("[AccertOne_PlayModeVerifier]");
                UnityEngine.Object.DontDestroyOnLoad(go);
                var runner = go.AddComponent<PlayModeVerifierRunner>();
                runner.Begin(ShotDir, ReportPath, ProgressPath);
            }
        }
    }

    internal class PlayModeVerifierRunner : MonoBehaviour
    {
        private string _shotDir;
        private string _reportPath;
        private string _progressPath;
        private readonly List<string> _logs = new List<string>();
        private readonly List<string> _errors = new List<string>();

        private void LogStep(string msg)
        {
            if (!string.IsNullOrEmpty(_progressPath))
            {
                File.AppendAllText(_progressPath, $"[{DateTime.Now:HH:mm:ss.fff}] {msg}\n");
            }
        }

        public void Begin(string shotDir, string reportPath, string progressPath)
        {
            _shotDir = shotDir;
            _reportPath = reportPath;
            _progressPath = progressPath;
            LogStep("Begin called");
            Application.logMessageReceived += OnLog;
            StartCoroutine(RunAllChecks());
        }

        private void OnLog(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            {
                if (!condition.Contains("NoSubscription"))
                {
                    string entry = $"[{type}] {condition}";
                    _errors.Add(entry);
                    LogStep("ERROR: " + entry);
                }
            }
        }

        private IEnumerator RunAllChecks()
        {
            LogStep("Waiting initial 0.75s");
            yield return new WaitForSecondsRealtime(0.75f);
            LogStep("Woke up after initial wait");

            var nav = NavigationManager.Instance;
            Assert(nav != null, "NavigationManager.Instance initialized");
            var car = FindFirstObjectByType<CarPresentationController>(FindObjectsInactive.Include);
            Assert(car != null && !car.HasMountedVehicle, "Bay 01 CarPresentationController exists and HasMountedVehicle == false");
            Assert(AudioManager.Instance != null && AudioManager.Instance.IsAmbiencePlaying, "AudioManager ambience is playing");

            // 1. Home
            yield return CaptureFrame("01_Home.png");

            // 2. Garage
            nav.NavigateTopTab(LobbyScreenId.Garage);
            yield return new WaitForSecondsRealtime(0.55f);
            GarageManager.Instance.SelectPaint("gunmetal_titanium");
            yield return CaptureFrame("02_Garage.png");

            // 3. Play Modes
            nav.NavigateTo(LobbyScreenId.PlayModes);
            yield return new WaitForSecondsRealtime(0.55f);
            yield return CaptureFrame("03_PlayModes.png");

            // 4. Multiplayer Entry
            nav.NavigateTo(LobbyScreenId.MultiplayerEntry);
            yield return new WaitForSecondsRealtime(0.55f);
            yield return CaptureFrame("04_MultiplayerEntry.png");

            // 5. Multiplayer Browser + Search
            nav.NavigateTo(LobbyScreenId.MultiplayerBrowser);
            yield return new WaitForSecondsRealtime(0.55f);
            var browser = FindFirstObjectByType<MultiplayerBrowserView>(FindObjectsInactive.Include);
            browser.SetSearchQuery("MONZA");
            yield return new WaitForSecondsRealtime(0.45f);
            Assert(MultiplayerManager.Instance.CachedRooms.Count == 1, "Multiplayer search 'MONZA' filtered to 1 room");
            yield return CaptureFrame("05_MultiplayerBrowser.png");

            // 6. Multiplayer Create
            nav.NavigateTo(LobbyScreenId.MultiplayerCreate);
            yield return new WaitForSecondsRealtime(0.55f);
            yield return CaptureFrame("06_MultiplayerCreate.png");
            var creator = FindFirstObjectByType<MultiplayerCreateView>(FindObjectsInactive.Include);
            creator.HandleCreate();
            yield return new WaitForSecondsRealtime(0.55f);
            Assert(MultiplayerManager.Instance.CurrentRoom != null, "Created simulated multiplayer room");

            // 7. Multiplayer Room
            MultiplayerManager.Instance.ToggleReady();
            yield return CaptureFrame("07_MultiplayerRoom.png");
            nav.GoBack();
            yield return new WaitForSecondsRealtime(0.45f);
            Assert(nav.CurrentScreen == LobbyScreenId.MultiplayerEntry, "Back from MultiplayerRoom returned cleanly to MultiplayerEntry");

            // 8. Career
            nav.NavigateTopTab(LobbyScreenId.Career);
            yield return new WaitForSecondsRealtime(0.55f);
            yield return CaptureFrame("08_Career.png");

            // 9. Events
            nav.NavigateTopTab(LobbyScreenId.Events);
            yield return new WaitForSecondsRealtime(0.55f);
            EventsManager.Instance.ToggleRegistration("evt_monza_shakedown");
            yield return CaptureFrame("09_Events.png");

            // 10. Special Deals
            nav.NavigateTopTab(LobbyScreenId.SpecialDeals);
            yield return new WaitForSecondsRealtime(0.55f);
            yield return CaptureFrame("10_SpecialDeals.png");

            // 11. Profile
            nav.NavigateTo(LobbyScreenId.Profile);
            yield return new WaitForSecondsRealtime(0.55f);
            PlayerProfileManager.Instance.UpdateDriverIdentity("TEST_PILOT", 77, "ACCERT TEST", 2);
            yield return CaptureFrame("11_Profile.png");

            // 12. Settings + Disk Persistence
            nav.NavigateTopTab(LobbyScreenId.Settings);
            yield return new WaitForSecondsRealtime(0.55f);
            var sm = SettingsManager.Instance;
            sm.BeginEditing();
            sm.Working.renderScale = 0.85f;
            sm.Working.brightness = 0.15f;
            sm.Working.uiVolume = 0.65f;
            sm.ApplyWorkingAndSave();
            sm.LoadFromDisk();
            Assert(Mathf.Abs(sm.Applied.renderScale - 0.85f) < 0.01f && Mathf.Abs(sm.Applied.uiVolume - 0.65f) < 0.01f, "Settings persisted and reloaded cleanly from settings.json");
            yield return CaptureFrame("12_Settings.png");

            // Restore defaults & test Back to Home
            sm.ResetWorkingToDefaults();
            sm.ApplyWorkingAndSave();
            PlayerProfileManager.Instance.UpdateDriverIdentity("DRIVER 01", 14, "WORKS ACADEMY", 0);
            nav.GoBack();
            yield return new WaitForSecondsRealtime(0.45f);
            Assert(nav.CurrentScreen == LobbyScreenId.Home, "Back from Settings returned to Home");

            // Test Bootstrap -> MainLobby auto-load
            SceneManager.LoadScene(GameConstants.SceneBootstrap);
            yield return new WaitForSecondsRealtime(1.6f);
            Assert(SceneManager.GetActiveScene().name == GameConstants.SceneMainLobby, "Bootstrap auto-loaded MainLobby cleanly");

            Finish();
        }

        private IEnumerator CaptureFrame(string fileName)
        {
            LogStep($"CaptureFrame wait: {fileName}");
            yield return null;
            yield return new WaitForSecondsRealtime(0.25f);
            string path = Path.Combine(_shotDir, fileName);
            try
            {
                CaptureComposite1080p(path);
                LogStep($"CaptureFrame done: {fileName}");
            }
            catch (Exception ex)
            {
                string err = $"Capture exception ({fileName}): {ex.GetType().Name}: {ex.Message}";
                _errors.Add(err);
                LogStep("ERROR: " + err);
            }
        }

        private static void SetLayerRecursively(GameObject obj, int layer)
        {
            if (obj == null) return;
            obj.layer = layer;
            Transform t = obj.transform;
            for (int i = 0; i < t.childCount; i++)
            {
                SetLayerRecursively(t.GetChild(i).gameObject, layer);
            }
        }

        private void CaptureComposite1080p(string path)
        {
            const int width = 1920;
            const int height = 1080;
            const int uiLayer = 5;

            Camera mainCam = Camera.main != null ? Camera.main : FindFirstObjectByType<Camera>();
            Canvas canvas = GameObject.Find("LobbyCanvas")?.GetComponent<Canvas>() ?? FindFirstObjectByType<Canvas>();

            if (mainCam == null)
            {
                _errors.Add($"FAIL: Camera.main missing during capture of {Path.GetFileName(path)}");
                return;
            }

            if (canvas != null)
            {
                SetLayerRecursively(canvas.gameObject, uiLayer);
            }

            int origMask = mainCam.cullingMask;
            RenderTexture origTarget = mainCam.targetTexture;

            var rtWorld = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            {
                antiAliasing = 4
            };
            rtWorld.Create();

            var rtUi = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            {
                antiAliasing = 4
            };
            rtUi.Create();

            var worldTex = new Texture2D(width, height, TextureFormat.RGBA32, false, false);
            var uiTex = new Texture2D(width, height, TextureFormat.RGBA32, false, false);
            var outTex = new Texture2D(width, height, TextureFormat.RGBA32, false, false);

            GameObject uiCamGo = null;
            RenderMode origRenderMode = RenderMode.ScreenSpaceOverlay;
            Camera origWorldCam = null;
            float origPlaneDist = 100f;

            try
            {
                mainCam.cullingMask = origMask & ~(1 << uiLayer);
                mainCam.targetTexture = rtWorld;
                mainCam.Render();

                RenderTexture prevActive = RenderTexture.active;
                RenderTexture.active = rtWorld;
                worldTex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                worldTex.Apply(false, false);

                if (canvas != null)
                {
                    origRenderMode = canvas.renderMode;
                    origWorldCam = canvas.worldCamera;
                    origPlaneDist = canvas.planeDistance;

                    uiCamGo = new GameObject("[TempUICaptureCamera]");
                    var uiCam = uiCamGo.AddComponent<Camera>();
                    uiCam.orthographic = true;
                    uiCam.orthographicSize = 5f;
                    uiCam.nearClipPlane = 0.1f;
                    uiCam.farClipPlane = 20f;
                    uiCam.cullingMask = 1 << uiLayer;
                    uiCam.clearFlags = CameraClearFlags.SolidColor;
                    uiCam.backgroundColor = new Color(0f, 0f, 0f, 0f);
                    uiCam.targetTexture = rtUi;

                    var uiCamData = uiCam.GetUniversalAdditionalCameraData();
                    if (uiCamData != null)
                    {
                        uiCamData.renderPostProcessing = false;
                        uiCamData.antialiasing = AntialiasingMode.None;
                    }

                    canvas.renderMode = RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera = uiCam;
                    canvas.planeDistance = 1f;
                    Canvas.ForceUpdateCanvases();

                    uiCam.Render();

                    RenderTexture.active = rtUi;
                    uiTex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                    uiTex.Apply(false, false);

                    Color[] wp = worldTex.GetPixels();
                    Color[] up = uiTex.GetPixels();
                    Color[] op = new Color[wp.Length];
                    for (int i = 0; i < wp.Length; i++)
                    {
                        Color u = up[i];
                        if (u.a <= 0.0005f)
                        {
                            op[i] = wp[i];
                            op[i].a = 1f;
                        }
                        else if (u.a >= 0.9995f)
                        {
                            op[i] = new Color(u.r, u.g, u.b, 1f);
                        }
                        else
                        {
                            Color wl = wp[i].linear;
                            Color ul = u.linear;
                            Color blended = new Color(
                                wl.r * (1f - u.a) + ul.r,
                                wl.g * (1f - u.a) + ul.g,
                                wl.b * (1f - u.a) + ul.b,
                                1f
                            );
                            op[i] = blended.gamma;
                        }
                    }
                    outTex.SetPixels(op);
                    outTex.Apply(false, false);
                }
                else
                {
                    outTex.SetPixels(worldTex.GetPixels());
                    outTex.Apply(false, false);
                }

                RenderTexture.active = prevActive;
                File.WriteAllBytes(path, outTex.EncodeToPNG());
                _logs.Add($"CAPTURED: {Path.GetFileName(path)}");
            }
            finally
            {
                if (canvas != null)
                {
                    canvas.renderMode = origRenderMode;
                    canvas.worldCamera = origWorldCam;
                    canvas.planeDistance = origPlaneDist;
                    Canvas.ForceUpdateCanvases();
                }

                if (uiCamGo != null) DestroyImmediate(uiCamGo);

                mainCam.cullingMask = origMask;
                mainCam.targetTexture = origTarget;

                rtWorld.Release();
                rtUi.Release();
                DestroyImmediate(rtWorld);
                DestroyImmediate(rtUi);
                DestroyImmediate(worldTex);
                DestroyImmediate(uiTex);
                DestroyImmediate(outTex);
            }
        }

        private void Assert(bool cond, string desc)
        {
            if (cond) _logs.Add("PASS: " + desc);
            else _errors.Add("FAIL: " + desc);
        }

        private void Finish()
        {
            Application.logMessageReceived -= OnLog;
            var report = new Report
            {
                passed = _errors.Count == 0,
                passCount = _logs.Count,
                errorCount = _errors.Count,
                logs = _logs,
                errors = _errors
            };
            File.WriteAllText(_reportPath, JsonUtility.ToJson(report, true));
            Debug.Log($"[AccertOnePlayModeVerifier] Finished. Passed={report.passCount}, Errors={report.errorCount}");
            EditorApplication.isPlaying = false;
        }

        [Serializable]
        private class Report
        {
            public bool passed;
            public int passCount;
            public int errorCount;
            public List<string> logs;
            public List<string> errors;
        }
    }
}
