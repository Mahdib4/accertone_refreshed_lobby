using AccertOne.Core;
using AccertOne.Multiplayer;
using AccertOne.Navigation;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class MultiplayerCreateView : BaseScreenView
    {
        [SerializeField] private TMP_InputField lobbyNameInput;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private TMP_Text visibilityText;
        [SerializeField] private TMP_Text maxPlayersText;
        [SerializeField] private TMP_Text trackText;
        [SerializeField] private TMP_Text sessionTypeText;
        [SerializeField] private TMP_Text weatherText;
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private Image trackPreviewImage;

        private readonly CreateLobbyConfig _config = new CreateLobbyConfig();
        private int _trackIdx;
        private int _sessionIdx;
        private int _weatherIdx;

        private static readonly string[] SessionTypes = { "GRAND PRIX (15 LAPS)", "SPRINT (8 LAPS)", "QUALIFYING + RACE", "OPEN PRACTICE" };
        private static readonly string[] Weathers = { "DRY", "OVERCAST", "LIGHT RAIN" };

        public override LobbyScreenId ScreenId => LobbyScreenId.MultiplayerCreate;

        public void BuildUI(AccertUIAssets assets)
        {
            var root = AccertUIFactory.StretchFull("Screen_MultiplayerCreate", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();

            var dim = AccertUIFactory.StretchFull("BackdropDim", root);
            AccertUIFactory.AddImage(dim, null, AccertTheme.WithAlpha(AccertTheme.ObsidianBg, 0.56f));

            AccertUIFactory.CreateHeaderBar(root, "MULTIPLAYER // CREATE LOBBY", "CONFIGURE SIMULATED HOST ROOM", assets, out var backBtn, out statusLabel);
            backBtn.onClick.AddListener(() => NavigationManager.Instance?.GoBack());

            // Left Form Card
            var form = AccertUIFactory.CreateRect("ConfigForm", root, new Vector2(0, 0), new Vector2(1, 1), new Vector2(48, 42), new Vector2(-510, -142));
            AccertUIFactory.AddImage(form, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.94f), Image.Type.Sliced);

            var vlg = form.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(28, 28, 24, 24);
            vlg.spacing = 14f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;

            AddFieldLabel(form, "LOBBY NAME", assets);
            lobbyNameInput = AccertUIFactory.CreateInputField("LobbyNameInput", form, "Enter room name...", assets);
            lobbyNameInput.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 46);

            visibilityText = AddCycleRow(form, "VISIBILITY", "PUBLIC", assets, () =>
            {
                _config.isPublic = !_config.isPublic;
                visibilityText.text = _config.isPublic ? "PUBLIC" : "PRIVATE";
            });

            maxPlayersText = AddCycleRow(form, "MAX CAPACITY", "20 DRIVERS", assets, () =>
            {
                int[] caps = { 4, 8, 12, 16, 20, 22 };
                int idx = System.Array.IndexOf(caps, _config.maxPlayers);
                _config.maxPlayers = caps[(idx + 1 + caps.Length) % caps.Length];
                maxPlayersText.text = $"{_config.maxPlayers} DRIVERS";
            });

            trackText = AddCycleRow(form, "CIRCUIT", "MONZA (ITALY)", assets, CycleTrack);
            sessionTypeText = AddCycleRow(form, "SESSION FORMAT", SessionTypes[0], assets, () =>
            {
                _sessionIdx = (_sessionIdx + 1) % SessionTypes.Length;
                _config.sessionType = SessionTypes[_sessionIdx];
                _config.laps = _sessionIdx == 1 ? 8 : 15;
                sessionTypeText.text = _config.sessionType;
            });
            weatherText = AddCycleRow(form, "WEATHER", Weathers[0], assets, () =>
            {
                _weatherIdx = (_weatherIdx + 1) % Weathers.Length;
                _config.weather = Weathers[_weatherIdx];
                weatherText.text = _config.weather;
            });

            AddFieldLabel(form, "OPTIONAL PASSWORD", assets);
            passwordInput = AccertUIFactory.CreateInputField("PasswordInput", form, "Leave empty for open room...", assets);
            passwordInput.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 46);

            // Right Preview + Create CTA
            var preview = AccertUIFactory.CreateRect("TrackPreviewCard", root, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-484, 42), new Vector2(-48, -142));
            AccertUIFactory.AddImage(preview, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.94f), Image.Type.Sliced);

            var imgRt = AccertUIFactory.CreateRect("TrackArt", preview, new Vector2(0, 1), new Vector2(1, 1), new Vector2(16, -264), new Vector2(-16, -16));
            trackPreviewImage = AccertUIFactory.AddImage(imgRt, assets.GetSprite("Track_Monza"), Color.white);
            trackPreviewImage.preserveAspect = false;

            var noteRt = AccertUIFactory.CreateRect("SimNote", preview, new Vector2(0, 0), new Vector2(1, 1), new Vector2(22, 110), new Vector2(-22, -284));
            AccertUIFactory.AddText(
                "Txt",
                noteRt,
                "CREATE ROOM ARCHITECTURE\n\nRooms created here run inside LocalSimulatedMultiplayerService so full lobby flow, player readiness, and race setup can be tested offline.\n\nNo live network server is claimed.",
                assets.fontBodyRegular,
                14f,
                AccertTheme.TextSecondary,
                TextAlignmentOptions.TopLeft,
                wordWrap: true);

            var createBtn = AccertUIFactory.CreateButton("CreateLobbyBtn", preview, "CREATE LOBBY", assets, primary: true, fontSize: 19f, icon: assets.GetSprite("Icon_PlusRing"));
            var crt = createBtn.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0, 0);
            crt.anchorMax = new Vector2(1, 0);
            crt.offsetMin = new Vector2(22, 24);
            crt.offsetMax = new Vector2(-22, 82);
            createBtn.onClick.AddListener(HandleCreate);
        }

        private void AddFieldLabel(Transform parent, string txt, AccertUIAssets assets)
        {
            var rt = AccertUIFactory.CreateRect("Lbl_" + txt, parent, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 20));
            AccertUIFactory.AddText("T", rt, txt, assets.fontMono, 11f, AccertTheme.TextSecondary);
        }

        private TMP_Text AddCycleRow(Transform parent, string label, string initial, AccertUIAssets assets, UnityEngine.Events.UnityAction onClick)
        {
            var rt = AccertUIFactory.CreateRect("Row_" + label, parent, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 52));
            var bg = AccertUIFactory.AddImage(rt, assets.panelChamfer, AccertTheme.ObsidianBg, Image.Type.Sliced, raycast: true);
            var k = AccertUIFactory.CreateRect("K", rt, new Vector2(0, 0), new Vector2(0.45f, 1), new Vector2(16, 0), Vector2.zero);
            AccertUIFactory.AddText("KT", k, label, assets.fontMono, 12f, AccertTheme.TextSecondary);
            var v = AccertUIFactory.CreateRect("V", rt, new Vector2(0.45f, 0), new Vector2(1, 1), Vector2.zero, new Vector2(-16, 0));
            var vTxt = AccertUIFactory.AddText("VT", v, initial, assets.fontHeadingBold, 15f, AccertTheme.TextPrimary, TextAlignmentOptions.MidlineRight);

            var btn = rt.gameObject.AddComponent<MotorsportButton>();
            btn.Configure(bg, null, AccertTheme.ObsidianBg, AccertTheme.Gunmetal, AccertTheme.RacingRed, AccertTheme.WarmSteel, AccertTheme.TextPrimary);
            btn.onClick.AddListener(onClick);
            return vTxt;
        }

        protected override void OnBeforeShow()
        {
            if (lobbyNameInput != null && string.IsNullOrEmpty(lobbyNameInput.text))
            {
                lobbyNameInput.text = _config.roomName;
            }
        }

        private void CycleTrack()
        {
            var tracks = LocalSimulatedMultiplayerService.GetAvailableTracks();
            _trackIdx = (_trackIdx + 1) % tracks.Count;
            var t = tracks[_trackIdx];
            _config.trackId = t.id;
            if (trackText != null) trackText.text = $"{t.name} ({t.country})";
            if (trackPreviewImage != null && AccertUIAssets.Instance != null)
            {
                trackPreviewImage.sprite = AccertUIAssets.Instance.GetSprite(t.artworkKey);
            }
        }

        public void HandleCreate()
        {
            if (lobbyNameInput != null) _config.roomName = lobbyNameInput.text;
            if (passwordInput != null) _config.password = passwordInput.text;
            if (statusLabel != null) statusLabel.text = "CREATING SIMULATED ROOM...";
            MultiplayerManager.Instance?.CreateRoom(_config, () =>
            {
                NavigationManager.Instance?.NavigateTo(LobbyScreenId.MultiplayerRoom);
            });
        }
    }
}
