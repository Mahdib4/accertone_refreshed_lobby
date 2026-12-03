using System.Collections.Generic;
using AccertOne.Core;
using AccertOne.Events;
using AccertOne.Multiplayer;
using AccertOne.Navigation;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class EventsScreenView : BaseScreenView
    {
        [SerializeField] private RectTransform eventListContent;
        [SerializeField] private Image detailImage;
        [SerializeField] private TMP_Text detailTitle;
        [SerializeField] private TMP_Text detailMeta;
        [SerializeField] private TMP_Text detailRules;
        [SerializeField] private MotorsportButton entryButton;
        [SerializeField] private TMP_Text entryButtonLabel;

        private readonly List<MotorsportButton> _rows = new List<MotorsportButton>();
        private MotorsportEventEntry _selected;
        private AccertUIAssets _assets;

        public override LobbyScreenId ScreenId => LobbyScreenId.Events;

        public void BuildUI(AccertUIAssets assets)
        {
            _assets = assets;
            var root = AccertUIFactory.StretchFull("Screen_Events", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();

            var dim = AccertUIFactory.StretchFull("BackdropDim", root);
            AccertUIFactory.AddImage(dim, null, AccertTheme.WithAlpha(AccertTheme.ObsidianBg, 0.58f));

            AccertUIFactory.CreateHeaderBar(root, "EVENTS", "FEATURED & UPCOMING LOCAL SCHEDULE", assets, out var backBtn, out _);
            backBtn.onClick.AddListener(() => NavigationManager.Instance?.GoBack());

            var listArea = AccertUIFactory.CreateRect("EventsListArea", root, new Vector2(0, 0), new Vector2(1, 1), new Vector2(48, 42), new Vector2(-500, -142));
            AccertUIFactory.AddImage(listArea, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.90f), Image.Type.Sliced);
            var scrollWrap = AccertUIFactory.CreateRect("Wrap", listArea, Vector2.zero, Vector2.one, new Vector2(16, 16), new Vector2(-16, -16));
            AccertUIFactory.CreateVerticalScroll("EventsScroll", scrollWrap, assets, out eventListContent);

            var detail = AccertUIFactory.CreateRect("EventDetail", root, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-478, 42), new Vector2(-48, -142));
            AccertUIFactory.AddImage(detail, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.94f), Image.Type.Sliced);

            var imgRt = AccertUIFactory.CreateRect("Img", detail, new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -230), new Vector2(-14, -14));
            detailImage = AccertUIFactory.AddImage(imgRt, assets.GetSprite("Track_Monza"), Color.white);
            detailImage.preserveAspect = false;

            var tRt = AccertUIFactory.CreateRect("Title", detail, new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -284), new Vector2(-20, -242));
            detailTitle = AccertUIFactory.AddText("T", tRt, "", assets.fontDisplayItalic, 22f, AccertTheme.TextPrimary);

            var mRt = AccertUIFactory.CreateRect("Meta", detail, new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -356), new Vector2(-20, -286));
            detailMeta = AccertUIFactory.AddText("M", mRt, "", assets.fontMono, 12f, AccertTheme.RacingRed, TextAlignmentOptions.TopLeft, wordWrap: true);

            var rRt = AccertUIFactory.CreateRect("Rules", detail, new Vector2(0, 0), new Vector2(1, 1), new Vector2(20, 100), new Vector2(-20, -366));
            detailRules = AccertUIFactory.AddText("R", rRt, "", assets.fontBodyRegular, 14f, AccertTheme.TextSecondary, TextAlignmentOptions.TopLeft, wordWrap: true);

            entryButton = AccertUIFactory.CreateButton("EntryBtn", detail, "REGISTER LOCAL ENTRY", assets, primary: true, fontSize: 17f, icon: assets.GetSprite("Icon_Flag"));
            var ert = entryButton.GetComponent<RectTransform>();
            ert.anchorMin = new Vector2(0, 0);
            ert.anchorMax = new Vector2(1, 0);
            ert.offsetMin = new Vector2(20, 22);
            ert.offsetMax = new Vector2(-20, 78);
            entryButtonLabel = entryButton.GetComponentInChildren<TMP_Text>();
            entryButton.onClick.AddListener(ToggleEntry);
        }

        protected override void OnBeforeShow()
        {
            if (_assets == null) _assets = AccertUIAssets.Instance;
            RefreshEvents();
        }

        private void RefreshEvents()
        {
            if (EventsManager.Instance == null || _assets == null) return;
            var list = EventsManager.Instance.Events;

            for (int i = eventListContent.childCount - 1; i >= 0; i--)
            {
                Destroy(eventListContent.GetChild(i).gameObject);
            }
            _rows.Clear();

            for (int i = 0; i < list.Count; i++)
            {
                var evt = list[i];
                var row = AccertUIFactory.CreateRect("Evt_" + evt.id, eventListContent, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 90));
                var bg = AccertUIFactory.AddImage(row, _assets.panelChamfer, AccertTheme.ObsidianBg, Image.Type.Sliced, raycast: true);
                var acc = AccertUIFactory.CreateRect("Edge", row, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 8), new Vector2(5, -8));
                var accImg = AccertUIFactory.AddImage(acc, null, evt.isRegistered ? AccertTheme.StatusReady : AccertTheme.WarmSteel);

                var catRt = AccertUIFactory.CreateRect("Cat", row, new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -30), new Vector2(-20, -10));
                AccertUIFactory.AddText("C", catRt, $"{evt.category}  //  {evt.scheduleLabel}", _assets.fontMono, 11f, AccertTheme.RacingRed);

                var tRt = AccertUIFactory.CreateRect("Title", row, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(20, -10), new Vector2(-170, -30));
                AccertUIFactory.AddText("T", tRt, evt.title, _assets.fontHeadingBold, 18f, AccertTheme.TextPrimary);

                var subRt = AccertUIFactory.CreateRect("Sub", row, new Vector2(0, 0), new Vector2(1, 0.5f), new Vector2(20, 10), new Vector2(-170, 0));
                AccertUIFactory.AddText("S", subRt, evt.formatSummary, _assets.fontBodyRegular, 13f, AccertTheme.TextSecondary);

                var stRt = AccertUIFactory.CreateRect("State", row, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-165, 0), new Vector2(-18, 0));
                AccertUIFactory.AddText("ST", stRt, evt.isRegistered ? "ENTERED" : "OPEN", _assets.fontMono, 13f, evt.isRegistered ? AccertTheme.StatusReady : AccertTheme.TextSecondary, TextAlignmentOptions.MidlineRight);

                var btn = row.gameObject.AddComponent<MotorsportButton>();
                btn.Configure(bg, accImg, AccertTheme.ObsidianBg, AccertTheme.Gunmetal, AccertTheme.CharcoalElevated, evt.isRegistered ? AccertTheme.StatusReady : AccertTheme.WarmSteel, AccertTheme.RacingRed, 1.012f);
                int idx = i;
                btn.onClick.AddListener(() => SelectEvent(idx));
                _rows.Add(btn);
            }

            if (list.Count > 0)
            {
                int selIdx = _selected != null ? Mathf.Max(0, System.Linq.Enumerable.ToList(list).FindIndex(x => x.id == _selected.id)) : 0;
                SelectEvent(selIdx);
            }
        }

        private void SelectEvent(int idx)
        {
            var list = EventsManager.Instance.Events;
            if (idx < 0 || idx >= list.Count) return;
            _selected = list[idx];

            for (int i = 0; i < _rows.Count; i++)
            {
                _rows[i].SetSelected(i == idx);
            }

            var trk = LocalSimulatedMultiplayerService.FindTrack(_selected.trackId);
            if (_assets != null && detailImage != null) detailImage.sprite = _assets.GetSprite(trk.artworkKey);
            detailTitle.text = _selected.title;
            detailMeta.text = $"{_selected.trackName}\n{_selected.formatSummary}\nSTATUS: {(_selected.isRegistered ? "REGISTERED LOCALLY" : "NOT ENTERED")}";
            detailRules.text = _selected.rulesSummary;
            entryButtonLabel.text = _selected.isRegistered ? "CANCEL LOCAL ENTRY" : "REGISTER LOCAL ENTRY";
        }

        private void ToggleEntry()
        {
            if (_selected == null) return;
            EventsManager.Instance?.ToggleRegistration(_selected.id);
            RefreshEvents();
        }
    }
}
