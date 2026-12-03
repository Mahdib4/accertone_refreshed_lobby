using AccertOne.Core;
using AccertOne.Multiplayer;
using AccertOne.Navigation;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class MultiplayerRoomView : BaseScreenView
    {
        [SerializeField] private TMP_Text roomHeaderTitle;
        [SerializeField] private TMP_Text roomSubtitle;
        [SerializeField] private RectTransform playerListContent;
        [SerializeField] private Image trackPreview;
        [SerializeField] private TMP_Text trackSummary;
        [SerializeField] private TMP_Text noticeText;
        [SerializeField] private MotorsportButton readyButton;
        [SerializeField] private TMP_Text readyButtonText;
        [SerializeField] private MotorsportButton startRaceButton;

        private AccertUIAssets _assets;

        public override LobbyScreenId ScreenId => LobbyScreenId.MultiplayerRoom;

        public void BuildUI(AccertUIAssets assets)
        {
            _assets = assets;
            var root = AccertUIFactory.StretchFull("Screen_MultiplayerRoom", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();

            var dim = AccertUIFactory.StretchFull("BackdropDim", root);
            AccertUIFactory.AddImage(dim, null, AccertTheme.WithAlpha(AccertTheme.ObsidianBg, 0.58f));

            AccertUIFactory.CreateHeaderBar(root, "LOBBY ROOM", "CONNECTED DRIVER GRID", assets, out var backBtn, out roomSubtitle);
            roomHeaderTitle = transform.GetComponentInChildren<TMP_Text>();
            backBtn.onClick.AddListener(LeaveCurrentRoom);

            // Left Driver Roster
            var rosterPanel = AccertUIFactory.CreateRect("DriverRosterPanel", root, new Vector2(0, 0), new Vector2(1, 1), new Vector2(48, 42), new Vector2(-500, -142));
            AccertUIFactory.AddImage(rosterPanel, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.94f), Image.Type.Sliced);

            var rHdr = AccertUIFactory.CreateRect("RosterHdr", rosterPanel, new Vector2(0, 1), new Vector2(1, 1), new Vector2(22, -48), new Vector2(-22, -16));
            roomHeaderTitle = AccertUIFactory.AddText("RH", rHdr, "LOBBY GRID", assets.fontHeadingBold, 18f, AccertTheme.TextPrimary);

            var scrollArea = AccertUIFactory.CreateRect("RosterScrollArea", rosterPanel, new Vector2(0, 0), new Vector2(1, 1), new Vector2(16, 16), new Vector2(-16, -56));
            AccertUIFactory.CreateVerticalScroll("RosterScroll", scrollArea, assets, out playerListContent);

            // Right Session & Actions Panel
            var side = AccertUIFactory.CreateRect("RoomSidePanel", root, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-478, 42), new Vector2(-48, -142));
            AccertUIFactory.AddImage(side, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.94f), Image.Type.Sliced);

            var imgRt = AccertUIFactory.CreateRect("TrackImg", side, new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -226), new Vector2(-14, -14));
            trackPreview = AccertUIFactory.AddImage(imgRt, assets.GetSprite("Track_Monza"), Color.white);
            trackPreview.preserveAspect = false;

            var tsRt = AccertUIFactory.CreateRect("TrackSummary", side, new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -356), new Vector2(-20, -238));
            trackSummary = AccertUIFactory.AddText("TS", tsRt, "", assets.fontBodyRegular, 14f, AccertTheme.TextSecondary, TextAlignmentOptions.TopLeft, wordWrap: true);

            var ntRt = AccertUIFactory.CreateRect("Notice", side, new Vector2(0, 0), new Vector2(1, 0), new Vector2(20, 210), new Vector2(-20, 290));
            noticeText = AccertUIFactory.AddText("NT", ntRt, "SIMULATED ROOM: Backend transport not attached.", assets.fontMono, 11f, AccertTheme.StatusWarning, TextAlignmentOptions.TopLeft, wordWrap: true);

            readyButton = AccertUIFactory.CreateButton("ReadyBtn", side, "TOGGLE READY", assets, primary: false, fontSize: 16f, icon: assets.GetSprite("Icon_Check"));
            var rdrt = readyButton.GetComponent<RectTransform>();
            rdrt.anchorMin = new Vector2(0, 0);
            rdrt.anchorMax = new Vector2(1, 0);
            rdrt.offsetMin = new Vector2(20, 144);
            rdrt.offsetMax = new Vector2(-20, 196);
            readyButtonText = readyButton.GetComponentInChildren<TMP_Text>();
            readyButton.onClick.AddListener(() => MultiplayerManager.Instance?.ToggleReady());

            startRaceButton = AccertUIFactory.CreateButton("StartRaceBtn", side, "START RACE", assets, primary: true, fontSize: 17f, icon: assets.GetSprite("Icon_Play"));
            var srt = startRaceButton.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0, 0);
            srt.anchorMax = new Vector2(1, 0);
            srt.offsetMin = new Vector2(20, 82);
            srt.offsetMax = new Vector2(-20, 134);
            startRaceButton.onClick.AddListener(() => MultiplayerManager.Instance?.RequestStartRace());

            var leaveBtn = AccertUIFactory.CreateButton("LeaveRoomBtn", side, "LEAVE ROOM", assets, primary: false, fontSize: 15f);
            var lrt = leaveBtn.GetComponent<RectTransform>();
            lrt.anchorMin = new Vector2(0, 0);
            lrt.anchorMax = new Vector2(1, 0);
            lrt.offsetMin = new Vector2(20, 22);
            lrt.offsetMax = new Vector2(-20, 70);
            leaveBtn.onClick.AddListener(LeaveCurrentRoom);
        }

        private void OnEnable()
        {
            if (MultiplayerManager.Instance != null)
            {
                MultiplayerManager.Instance.OnCurrentRoomUpdated += RefreshRoom;
                MultiplayerManager.Instance.OnMultiplayerNotice += ShowNotice;
            }
        }

        private void OnDisable()
        {
            if (MultiplayerManager.Instance != null)
            {
                MultiplayerManager.Instance.OnCurrentRoomUpdated -= RefreshRoom;
                MultiplayerManager.Instance.OnMultiplayerNotice -= ShowNotice;
            }
        }

        protected override void OnBeforeShow()
        {
            if (_assets == null) _assets = AccertUIAssets.Instance;
            RefreshRoom(MultiplayerManager.Instance?.CurrentRoom);
        }

        public override bool HandleBackRequest()
        {
            LeaveCurrentRoom();
            return true;
        }

        private void LeaveCurrentRoom()
        {
            MultiplayerManager.Instance?.LeaveRoom(() =>
            {
                NavigationManager.Instance?.NavigateTo(LobbyScreenId.MultiplayerEntry, pushCurrentToHistory: false);
            });
        }

        private void ShowNotice(string msg)
        {
            if (noticeText != null) noticeText.text = msg;
        }

        private void RefreshRoom(LobbyRoomInfo room)
        {
            if (room == null || _assets == null) return;

            roomHeaderTitle.text = $"{room.roomName}  ({room.players.Count} / {room.maxPlayers})";
            if (roomSubtitle != null) roomSubtitle.text = room.isSimulated ? "SIMULATED LOBBY ROOM" : "CONNECTED";

            var t = LocalSimulatedMultiplayerService.FindTrack(room.trackId);
            if (trackPreview != null) trackPreview.sprite = _assets.GetSprite(t.artworkKey);

            trackSummary.text =
                $"CIRCUIT: {room.trackName}\n" +
                $"FORMAT: {room.sessionType}\n" +
                $"WEATHER: {room.weather}  |  LAPS: {room.laps}\n" +
                $"VISIBILITY: {(room.isPublic ? "PUBLIC" : "PRIVATE")}";

            for (int i = playerListContent.childCount - 1; i >= 0; i--)
            {
                Destroy(playerListContent.GetChild(i).gameObject);
            }

            bool localIsHost = false;
            bool localReady = false;
            foreach (var p in room.players)
            {
                if (!p.isSimulated)
                {
                    localIsHost = p.isHost;
                    localReady = p.isReady;
                }

                var row = AccertUIFactory.CreateRect("Player_" + p.playerId, playerListContent, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 56));
                AccertUIFactory.AddImage(row, _assets.panelChamfer, p.isSimulated ? AccertTheme.ObsidianBg : AccertTheme.CharcoalElevated, Image.Type.Sliced);

                if (p.isHost)
                {
                    var crRt = AccertUIFactory.CreateRect("HostIcon", row, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(16, -10), new Vector2(36, 10));
                    AccertUIFactory.AddImage(crRt, _assets.GetSprite("Icon_Crown"), AccertTheme.StatusWarning).preserveAspect = true;
                }

                var nameRt = AccertUIFactory.CreateRect("Name", row, new Vector2(0, 0), new Vector2(0.62f, 1), new Vector2(48, 0), Vector2.zero);
                AccertUIFactory.AddText("N", nameRt, $"#{p.driverNumber:00}  {p.displayName}  {(p.isSimulated ? "[SIM]" : "[YOU]")}", _assets.fontHeadingBold, 15f, AccertTheme.TextPrimary);

                var stRt = AccertUIFactory.CreateRect("Ready", row, new Vector2(0.65f, 0), new Vector2(1, 1), Vector2.zero, new Vector2(-18, 0));
                AccertUIFactory.AddText(
                    "R",
                    stRt,
                    p.isReady ? "READY" : "NOT READY",
                    _assets.fontMono,
                    13f,
                    p.isReady ? AccertTheme.StatusReady : AccertTheme.TextSecondary,
                    TextAlignmentOptions.MidlineRight);
            }

            if (readyButtonText != null) readyButtonText.text = localReady ? "STATUS: READY (CLICK TO UNREADY)" : "STATUS: NOT READY (CLICK TO READY)";
            readyButton.SetSelected(localReady);
            startRaceButton.Interactable = localIsHost;
        }
    }
}
