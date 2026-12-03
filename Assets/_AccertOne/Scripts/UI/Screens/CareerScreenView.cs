using System.Collections.Generic;
using AccertOne.Career;
using AccertOne.Core;
using AccertOne.Navigation;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class CareerScreenView : BaseScreenView
    {
        [SerializeField] private RectTransform contentArea;
        [SerializeField] private TMP_Text seasonSummaryText;
        [SerializeField] private List<MotorsportButton> subTabButtons = new List<MotorsportButton>();

        private int _subTab; // 0 Overview, 1 Calendar, 2 Standings, 3 Results/Stats
        private AccertUIAssets _assets;

        public override LobbyScreenId ScreenId => LobbyScreenId.Career;

        public void BuildUI(AccertUIAssets assets)
        {
            _assets = assets;
            var root = AccertUIFactory.StretchFull("Screen_Career", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();

            var dim = AccertUIFactory.StretchFull("BackdropDim", root);
            AccertUIFactory.AddImage(dim, null, AccertTheme.WithAlpha(AccertTheme.ObsidianBg, 0.58f));

            AccertUIFactory.CreateHeaderBar(root, "CAREER", "LOCAL CHAMPIONSHIP DATA  //  PERSISTENT SAVE", assets, out var backBtn, out seasonSummaryText);
            backBtn.onClick.AddListener(() => NavigationManager.Instance?.GoBack());

            // Sub-navigation bar
            var tabBar = AccertUIFactory.CreateRect("CareerTabs", root, new Vector2(0, 1), new Vector2(1, 1), new Vector2(48, -184), new Vector2(-48, -136));
            var hlg = tabBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;

            string[] labels = { "OVERVIEW", "RACE CALENDAR", "STANDINGS", "RESULTS & STATS" };
            subTabButtons.Clear();
            for (int i = 0; i < labels.Length; i++)
            {
                var btn = AccertUIFactory.CreateButton("Tab_" + i, tabBar, labels[i], assets, primary: false, fontSize: 15f);
                int idx = i;
                btn.onClick.AddListener(() => { _subTab = idx; RefreshTab(); });
                subTabButtons.Add(btn);
            }

            var bodyPanel = AccertUIFactory.CreateRect("CareerBody", root, new Vector2(0, 0), new Vector2(1, 1), new Vector2(48, 42), new Vector2(-48, -200));
            AccertUIFactory.AddImage(bodyPanel, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.94f), Image.Type.Sliced);

            var scrollArea = AccertUIFactory.CreateRect("ScrollArea", bodyPanel, Vector2.zero, Vector2.one, new Vector2(20, 20), new Vector2(-20, -20));
            AccertUIFactory.CreateVerticalScroll("CareerScroll", scrollArea, assets, out contentArea);
        }

        protected override void OnBeforeShow()
        {
            if (_assets == null) _assets = AccertUIAssets.Instance;
            RefreshTab();
        }

        private void RefreshTab()
        {
            if (CareerManager.Instance == null || _assets == null) return;
            var d = CareerManager.Instance.Data;

            if (seasonSummaryText != null)
            {
                seasonSummaryText.text = $"{d.seasonTitle}  |  ROUND {d.currentRound}/{d.totalRounds}  |  {d.championshipPoints} PTS";
            }

            for (int i = 0; i < subTabButtons.Count; i++)
            {
                subTabButtons[i].SetSelected(i == _subTab);
            }

            for (int i = contentArea.childCount - 1; i >= 0; i--)
            {
                Destroy(contentArea.GetChild(i).gameObject);
            }

            if (_subTab == 0)
            {
                AddBlock("WORKS DRIVER CONTRACT", $"{d.teamName} — {d.contractTier} (Local Career Save)", AccertTheme.RacingRed);
                var next = CareerManager.Instance.GetNextRound();
                AddBlock("NEXT ROUND", $"Round {next.roundNumber}: {next.grandPrixName} at {next.trackName} ({next.laps} Laps)", AccertTheme.TextPrimary);
                AddBlock("SEASON SUMMARY", $"Points: {d.championshipPoints}  |  Wins: {d.seasonWins}  |  Podiums: {d.seasonPodiums}", AccertTheme.TextSecondary);
                AddBlock("TRACK INTEGRATION STATUS", "Career progression is persisted locally in career.json. Circuit race scenes will connect to the Next Round entry point.", AccertTheme.StatusWarning);
            }
            else if (_subTab == 1)
            {
                foreach (var r in d.calendar)
                {
                    AddBlock($"ROUND {r.roundNumber:00}  —  {r.grandPrixName}", $"{r.trackName}  |  {r.laps} Laps  |  Status: {r.status}", r.status == "NEXT ROUND" ? AccertTheme.RacingRed : AccertTheme.TextPrimary);
                }
            }
            else if (_subTab == 2)
            {
                foreach (var s in d.standings)
                {
                    AddBlock($"P{s.position:00}  {s.driverName}  {(s.isPlayer ? "[YOU]" : "")}", $"Team: {s.teamName}  |  Points: {s.points}", s.isPlayer ? AccertTheme.RacingRed : AccertTheme.TextPrimary);
                }
            }
            else
            {
                foreach (var r in d.calendar)
                {
                    AddBlock($"ROUND {r.roundNumber:00} — {r.grandPrixName}", $"Result: {r.resultSummary}", AccertTheme.TextSecondary);
                }
            }
        }

        private void AddBlock(string title, string body, Color accent)
        {
            var row = AccertUIFactory.CreateRect("Row_" + title, contentArea, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 74));
            AccertUIFactory.AddImage(row, _assets.panelChamfer, AccertTheme.ObsidianBg, Image.Type.Sliced);
            var bar = AccertUIFactory.CreateRect("Bar", row, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 8), new Vector2(5, -8));
            AccertUIFactory.AddImage(bar, null, accent);

            var tRt = AccertUIFactory.CreateRect("T", row, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(20, 0), new Vector2(-20, -6));
            AccertUIFactory.AddText("TT", tRt, title, _assets.fontHeadingBold, 16f, AccertTheme.TextPrimary);
            var bRt = AccertUIFactory.CreateRect("B", row, new Vector2(0, 0), new Vector2(1, 0.5f), new Vector2(20, 8), new Vector2(-20, 0));
            AccertUIFactory.AddText("BT", bRt, body, _assets.fontBodyRegular, 13f, AccertTheme.TextSecondary);
        }
    }
}
