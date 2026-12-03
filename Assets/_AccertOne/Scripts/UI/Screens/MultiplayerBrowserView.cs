using System.Collections.Generic;
using AccertOne.Core;
using AccertOne.Multiplayer;
using AccertOne.Navigation;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class MultiplayerBrowserView : BaseScreenView
    {
        [SerializeField] private TMP_InputField searchInput;
        [SerializeField] private TMP_Text filterLabel;
        [SerializeField] private TMP_Text statusBanner;
        [SerializeField] private RectTransform roomListContent;

        [SerializeField] private Image detailTrackImage;
        [SerializeField] private TMP_Text detailRoomName;
        [SerializeField] private TMP_Text detailTrackName;
        [SerializeField] private TMP_Text detailMeta;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private RectTransform passwordContainer;
        [SerializeField] private MotorsportButton joinButton;

        private readonly LobbyFilterOptions _filter = new LobbyFilterOptions();
        private LobbyRoomInfo _selectedRoom;
        private readonly List<MotorsportButton> _rowButtons = new List<MotorsportButton>();
        private AccertUIAssets _assets;
        private int _trackFilterIdx = 0;

        public override LobbyScreenId ScreenId => LobbyScreenId.MultiplayerBrowser;

        public void BuildUI(AccertUIAssets assets)
        {
            _assets = assets;
            var root = AccertUIFactory.StretchFull("Screen_MultiplayerBrowser", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();

            var dim = AccertUIFactory.StretchFull("BackdropDim", root);
            AccertUIFactory.AddImage(dim, null, AccertTheme.WithAlpha(AccertTheme.ObsidianBg, 0.56f));

            AccertUIFactory.CreateHeaderBar(root, "MULTIPLAYER // JOIN LOBBY", "SIMULATED ROOM BROWSER", assets, out var backBtn, out statusBanner);
            backBtn.onClick.AddListener(() => NavigationManager.Instance?.GoBack());

            // Top Toolbar: Filter, Search, Refresh
            var toolbar = AccertUIFactory.CreateRect("Toolbar", root, new Vector2(0, 1), new Vector2(1, 1), new Vector2(48, -182), new Vector2(-48, -134));
            var filterBtn = AccertUIFactory.CreateButton("FilterBtn", toolbar, "TRACK: ALL", assets, primary: false, fontSize: 13f, icon: assets.GetSprite("Icon_Filter"));
            var frt = filterBtn.GetComponent<RectTransform>();
            frt.anchorMin = new Vector2(0, 0);
            frt.anchorMax = new Vector2(0, 1);
            frt.offsetMin = Vector2.zero;
            frt.offsetMax = new Vector2(220, 0);
            filterLabel = filterBtn.GetComponentInChildren<TMP_Text>();
            filterBtn.onClick.AddListener(CycleTrackFilter);

            var searchWrap = AccertUIFactory.CreateRect("SearchWrap", toolbar, new Vector2(0, 0), new Vector2(1, 1), new Vector2(236, 0), new Vector2(-540, 0));
            searchInput = AccertUIFactory.CreateInputField("SearchInput", searchWrap, "Search room name, host, or circuit...", assets);
            searchInput.onValueChanged.AddListener(val =>
            {
                _filter.searchQuery = val;
                TriggerRefresh();
            });

            var refreshBtn = AccertUIFactory.CreateButton("RefreshBtn", toolbar, "REFRESH", assets, primary: false, fontSize: 13f, icon: assets.GetSprite("Icon_Refresh"));
            var rrt = refreshBtn.GetComponent<RectTransform>();
            rrt.anchorMin = new Vector2(1, 0);
            rrt.anchorMax = new Vector2(1, 1);
            rrt.offsetMin = new Vector2(-524, 0);
            rrt.offsetMax = new Vector2(-368, 0);
            refreshBtn.onClick.AddListener(TriggerRefresh);

            // Left Room List Scroll
            var listPanel = AccertUIFactory.CreateRect("RoomListArea", root, new Vector2(0, 0), new Vector2(1, 1), new Vector2(48, 42), new Vector2(-436, -198));
            AccertUIFactory.CreateVerticalScroll("RoomScroll", listPanel, assets, out roomListContent);

            // Right Selected Room Details Panel (Ref 3 inspired, refined charcoal + racing red)
            var detail = AccertUIFactory.CreateRect("RoomDetailPanel", root, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-416, 42), new Vector2(-48, -134));
            AccertUIFactory.AddImage(detail, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.94f), Image.Type.Sliced);

            var imgRt = AccertUIFactory.CreateRect("TrackImage", detail, new Vector2(0, 1), new Vector2(1, 1), new Vector2(12, -210), new Vector2(-12, -12));
            detailTrackImage = AccertUIFactory.AddImage(imgRt, assets.GetSprite("Track_Monza"), Color.white);
            detailTrackImage.preserveAspect = false;
            var imgFade = AccertUIFactory.StretchFull("Fade", imgRt);
            AccertUIFactory.AddImage(imgFade, assets.gradientBottom, AccertTheme.WithAlpha(Color.white, 0.85f));

            var rnRt = AccertUIFactory.CreateRect("RoomName", detail, new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -264), new Vector2(-20, -222));
            detailRoomName = AccertUIFactory.AddText("RN", rnRt, "SELECT A ROOM", assets.fontHeadingBold, 20f, AccertTheme.TextPrimary, wordWrap: true);

            var tnRt = AccertUIFactory.CreateRect("TrackName", detail, new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -294), new Vector2(-20, -266));
            detailTrackName = AccertUIFactory.AddText("TN", tnRt, "--", assets.fontMono, 12f, AccertTheme.RacingRed);

            var metaRt = AccertUIFactory.CreateRect("Meta", detail, new Vector2(0, 0), new Vector2(1, 1), new Vector2(20, 148), new Vector2(-20, -304));
            detailMeta = AccertUIFactory.AddText("M", metaRt, "", assets.fontBodyRegular, 14f, AccertTheme.TextSecondary, TextAlignmentOptions.TopLeft, wordWrap: true);

            passwordContainer = AccertUIFactory.CreateRect("PasswordWrap", detail, new Vector2(0, 0), new Vector2(1, 0), new Vector2(20, 94), new Vector2(-20, 138));
            passwordInput = AccertUIFactory.CreateInputField("PasswordInput", passwordContainer, "Enter room password...", assets);
            passwordInput.contentType = TMP_InputField.ContentType.Password;
            passwordContainer.gameObject.SetActive(false);

            joinButton = AccertUIFactory.CreateButton("JoinRoomBtn", detail, "JOIN ROOM", assets, primary: true, fontSize: 18f, icon: assets.GetSprite("Icon_Flag"));
            var jrt = joinButton.GetComponent<RectTransform>();
            jrt.anchorMin = new Vector2(0, 0);
            jrt.anchorMax = new Vector2(1, 0);
            jrt.offsetMin = new Vector2(20, 22);
            jrt.offsetMax = new Vector2(-20, 78);
            joinButton.onClick.AddListener(AttemptJoinSelected);
        }

        private void OnEnable()
        {
            if (MultiplayerManager.Instance != null)
            {
                MultiplayerManager.Instance.OnRoomsUpdated += HandleRoomsUpdated;
                MultiplayerManager.Instance.OnMultiplayerError += HandleError;
            }
        }

        private void OnDisable()
        {
            if (MultiplayerManager.Instance != null)
            {
                MultiplayerManager.Instance.OnRoomsUpdated -= HandleRoomsUpdated;
                MultiplayerManager.Instance.OnMultiplayerError -= HandleError;
            }
        }

        protected override void OnBeforeShow()
        {
            if (_assets == null) _assets = AccertUIAssets.Instance;
            TriggerRefresh();
        }

        public void SetSearchQuery(string q)
        {
            if (searchInput != null) searchInput.text = q;
            _filter.searchQuery = q ?? "";
            TriggerRefresh();
        }

        private void CycleTrackFilter()
        {
            var tracks = LocalSimulatedMultiplayerService.GetAvailableTracks();
            _trackFilterIdx = (_trackFilterIdx + 1) % (tracks.Count + 1);
            if (_trackFilterIdx == 0)
            {
                _filter.trackFilterId = "ALL";
                if (filterLabel != null) filterLabel.text = "TRACK: ALL";
            }
            else
            {
                var t = tracks[_trackFilterIdx - 1];
                _filter.trackFilterId = t.id;
                if (filterLabel != null) filterLabel.text = "TRACK: " + t.country;
            }
            TriggerRefresh();
        }

        public void TriggerRefresh()
        {
            if (statusBanner != null) statusBanner.text = "REFRESHING SIMULATED ROOMS...";
            MultiplayerManager.Instance?.RefreshRooms(_filter);
        }

        private void HandleRoomsUpdated(List<LobbyRoomInfo> rooms)
        {
            if (_assets == null) _assets = AccertUIAssets.Instance;
            if (_assets == null) return;
            if (statusBanner != null) statusBanner.text = $"SIMULATED ROOMS FOUND: {rooms.Count}  |  NO LIVE BACKEND";

            for (int i = roomListContent.childCount - 1; i >= 0; i--)
            {
                Destroy(roomListContent.GetChild(i).gameObject);
            }
            _rowButtons.Clear();

            for (int i = 0; i < rooms.Count; i++)
            {
                var r = rooms[i];
                var row = AccertUIFactory.CreateRect("RoomRow_" + r.roomId, roomListContent, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 86));
                var bg = AccertUIFactory.AddImage(row, _assets.panelChamfer, AccertTheme.CharcoalSurface, Image.Type.Sliced, raycast: true);
                var acc = AccertUIFactory.CreateRect("Edge", row, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 6), new Vector2(4, -6));
                var accImg = AccertUIFactory.AddImage(acc, null, AccertTheme.WarmSteel);

                // Left Track Thumbnail strip
                var thRt = AccertUIFactory.CreateRect("Thumb", row, new Vector2(0, 0), new Vector2(0, 1), new Vector2(8, 8), new Vector2(180, -8));
                var tInfo = LocalSimulatedMultiplayerService.FindTrack(r.trackId);
                var thImg = AccertUIFactory.AddImage(thRt, _assets.GetSprite(tInfo.artworkKey), Color.white);
                thImg.preserveAspect = false;

                var ttlRt = AccertUIFactory.CreateRect("Name", row, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(196, 0), new Vector2(-170, -8));
                AccertUIFactory.AddText("N", ttlRt, r.roomName, _assets.fontHeadingBold, 17f, AccertTheme.TextPrimary);

                var subRt = AccertUIFactory.CreateRect("Sub", row, new Vector2(0, 0), new Vector2(1, 0.5f), new Vector2(196, 8), new Vector2(-170, 0));
                AccertUIFactory.AddText("S", subRt, $"{r.trackName}  |  {r.sessionType}  |  HOST: {r.hostName}", _assets.fontMono, 11f, AccertTheme.TextSecondary);

                if (r.hasPassword)
                {
                    var lkRt = AccertUIFactory.CreateRect("Lock", row, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-156, -10), new Vector2(-136, 10));
                    AccertUIFactory.AddImage(lkRt, _assets.GetSprite("Icon_Lock"), AccertTheme.StatusWarning).preserveAspect = true;
                }

                var cntRt = AccertUIFactory.CreateRect("Count", row, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-128, 0), new Vector2(-20, 0));
                AccertUIFactory.AddText("C", cntRt, $"{r.currentPlayers:00} / {r.maxPlayers:00}", _assets.fontMono, 17f, AccertTheme.TextPrimary, TextAlignmentOptions.MidlineRight);

                var btn = row.gameObject.AddComponent<MotorsportButton>();
                btn.Configure(bg, accImg, AccertTheme.CharcoalSurface, AccertTheme.CharcoalElevated, AccertTheme.CharcoalElevated, AccertTheme.WarmSteel, AccertTheme.RacingRed, 1.012f);
                LobbyRoomInfo captured = r;
                int rowIdx = i;
                btn.onClick.AddListener(() => SelectRoom(captured, rowIdx));
                _rowButtons.Add(btn);
            }

            if (rooms.Count > 0)
            {
                SelectRoom(rooms[0], 0);
            }
            else
            {
                _selectedRoom = null;
                detailRoomName.text = "NO MATCHING ROOMS";
                detailTrackName.text = "--";
                detailMeta.text = "Adjust search query or track filter.";
                joinButton.Interactable = false;
                passwordContainer.gameObject.SetActive(false);
            }
        }

        private void SelectRoom(LobbyRoomInfo room, int index)
        {
            _selectedRoom = room;
            for (int i = 0; i < _rowButtons.Count; i++)
            {
                _rowButtons[i].SetSelected(i == index);
            }

            var t = LocalSimulatedMultiplayerService.FindTrack(room.trackId);
            if (_assets != null && detailTrackImage != null)
            {
                detailTrackImage.sprite = _assets.GetSprite(t.artworkKey);
            }

            detailRoomName.text = room.roomName;
            detailTrackName.text = $"{room.trackName}  ({t.lengthLabel})";
            detailMeta.text =
                $"HOST: {room.hostName}\n" +
                $"SESSION: {room.sessionType}\n" +
                $"PLAYERS: {room.currentPlayers} / {room.maxPlayers}\n" +
                $"WEATHER: {room.weather}  |  LAPS: {room.laps}\n" +
                $"ACCESS: {(room.hasPassword ? "PASSWORD PROTECTED (hint: accert)" : "OPEN PUBLIC")}\n" +
                $"MODE: SIMULATED OFFLINE ROOM";

            passwordContainer.gameObject.SetActive(room.hasPassword);
            if (passwordInput != null) passwordInput.text = "";
            joinButton.Interactable = room.currentPlayers < room.maxPlayers;
        }

        private void AttemptJoinSelected()
        {
            if (_selectedRoom == null || MultiplayerManager.Instance == null) return;
            string pwd = passwordInput != null ? passwordInput.text : "";
            MultiplayerManager.Instance.JoinRoom(_selectedRoom.roomId, pwd, () =>
            {
                NavigationManager.Instance?.NavigateTo(LobbyScreenId.MultiplayerRoom);
            });
        }

        private void HandleError(string msg)
        {
            if (statusBanner != null) statusBanner.text = "ERROR: " + msg;
        }
    }
}
