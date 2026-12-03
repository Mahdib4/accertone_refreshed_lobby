using AccertOne.Career;
using AccertOne.Core;
using AccertOne.Garage;
using AccertOne.Navigation;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class HomeScreenView : BaseScreenView
    {
        [SerializeField] private TMP_Text bayStatusTitle;
        [SerializeField] private TMP_Text bayStatusDetail;
        [SerializeField] private TMP_Text nextRoundTitle;
        [SerializeField] private TMP_Text nextRoundMeta;
        [SerializeField] private Image nextRoundImage;

        public override LobbyScreenId ScreenId => LobbyScreenId.Home;

        public void BuildUI(AccertUIAssets assets)
        {
            var root = AccertUIFactory.StretchFull("Screen_Home", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();
            slideOffset = new Vector2(0f, -12f);

            // Subtle bottom edge gradient (keeps center 3D bay wide open)
            var bGrad = AccertUIFactory.CreateRect("BottomVignette", root, new Vector2(0, 0), new Vector2(1, 0), Vector2.zero, new Vector2(0, 210));
            AccertUIFactory.AddImage(bGrad, assets.gradientBottom, AccertTheme.WithAlpha(Color.white, 0.85f));

            // Bottom-Left: Hydraulic Pit Bay Status Card (reflects real empty bay or mounted car)
            var bayCard = AccertUIFactory.CreateRect("BayStatusCard", root, new Vector2(0, 0), new Vector2(0, 0), new Vector2(48, 42), new Vector2(430, 152));
            AccertUIFactory.AddImage(bayCard, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.90f), Image.Type.Sliced);
            var bayEdge = AccertUIFactory.CreateRect("RedEdge", bayCard, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 10), new Vector2(4, -10));
            AccertUIFactory.AddImage(bayEdge, null, AccertTheme.RacingRed);

            var tagRt = AccertUIFactory.CreateRect("Tag", bayCard, new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -34), new Vector2(-16, -12));
            var tagTxt = AccertUIFactory.AddText("TagText", tagRt, "PRESENTATION BAY 01 // HYDRAULIC STAND", assets.fontMono, 11f, AccertTheme.TextSecondary);

            var stRt = AccertUIFactory.CreateRect("Title", bayCard, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(20, -8), new Vector2(-16, -34));
            bayStatusTitle = AccertUIFactory.AddText("BayTitle", stRt, "CHASSIS SLOT: EMPTY BAY", assets.fontHeadingBold, 21f, AccertTheme.TextPrimary);
            bayStatusTitle.characterSpacing = 2f;

            var dtRt = AccertUIFactory.CreateRect("Detail", bayCard, new Vector2(0, 0), new Vector2(1, 0.5f), new Vector2(20, 12), new Vector2(-16, -4));
            bayStatusDetail = AccertUIFactory.AddText("BayDetail", dtRt, "READY FOR FUTURE CHASSIS PREFAB  |  PAINT: WORKS CRIMSON", assets.fontMono, 11f, AccertTheme.TextSecondary, wordWrap: true);

            // Bottom-Right: Upcoming Championship / Track Card + Quick Actions (GARAGE & PLAY)
            var eventCard = AccertUIFactory.CreateRect("NextSessionCard", root, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-396, 128), new Vector2(-48, 306));
            AccertUIFactory.AddImage(eventCard, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.92f), Image.Type.Sliced);

            var evImgRt = AccertUIFactory.CreateRect("TrackPreview", eventCard, new Vector2(0, 1), new Vector2(1, 1), new Vector2(10, -96), new Vector2(-10, -10));
            nextRoundImage = AccertUIFactory.AddImage(evImgRt, assets.GetSprite("Track_Monza"), Color.white);
            nextRoundImage.preserveAspect = false;
            var evGrad = AccertUIFactory.StretchFull("PreviewOverlay", evImgRt);
            AccertUIFactory.AddImage(evGrad, assets.gradientBottom, AccertTheme.WithAlpha(Color.white, 0.85f));

            var evTagRt = AccertUIFactory.CreateRect("EvTag", eventCard, new Vector2(0, 0), new Vector2(1, 0), new Vector2(16, 48), new Vector2(-16, 72));
            var evTag = AccertUIFactory.AddText("EvTagTxt", evTagRt, "NEXT CAREER ROUND  //  LOCAL CALENDAR", assets.fontMono, 11f, AccertTheme.RacingRed);

            var evTitleRt = AccertUIFactory.CreateRect("EvTitle", eventCard, new Vector2(0, 0), new Vector2(1, 0), new Vector2(16, 26), new Vector2(-16, 52));
            nextRoundTitle = AccertUIFactory.AddText("EvTitleTxt", evTitleRt, "ITALIAN GRAND PRIX — MONZA", assets.fontHeadingBold, 17f, AccertTheme.TextPrimary);

            var evMetaRt = AccertUIFactory.CreateRect("EvMeta", eventCard, new Vector2(0, 0), new Vector2(1, 0), new Vector2(16, 8), new Vector2(-16, 28));
            nextRoundMeta = AccertUIFactory.AddText("EvMetaTxt", evMetaRt, "ROUND 01 / 05  |  15 LAPS  |  5.793 KM", assets.fontMono, 11f, AccertTheme.TextSecondary);

            // Action row bottom-right: GARAGE (Secondary) + PLAY (Primary Racing Red)
            var garageBtn = AccertUIFactory.CreateButton("QuickGarageBtn", root, "GARAGE", assets, primary: false, fontSize: 17f, icon: assets.GetSprite("Icon_Garage"));
            var grt = garageBtn.GetComponent<RectTransform>();
            grt.anchorMin = new Vector2(1, 0);
            grt.anchorMax = new Vector2(1, 0);
            grt.offsetMin = new Vector2(-396, 42);
            grt.offsetMax = new Vector2(-232, 108);
            garageBtn.onClick.AddListener(() => NavigationManager.Instance?.NavigateTopTab(LobbyScreenId.Garage));

            var playBtn = AccertUIFactory.CreateButton("PlayCtaBtn", root, "PLAY", assets, primary: true, fontSize: 22f, icon: assets.GetSprite("Icon_Play"));
            var prt = playBtn.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(1, 0);
            prt.anchorMax = new Vector2(1, 0);
            prt.offsetMin = new Vector2(-218, 42);
            prt.offsetMax = new Vector2(-48, 108);
            playBtn.onClick.AddListener(() => NavigationManager.Instance?.NavigateTo(LobbyScreenId.PlayModes));

            // Center-bottom subtle key legend
            var hintsRt = AccertUIFactory.CreateRect("KeyHints", root, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-230, 16), new Vector2(230, 36));
            var hintsTxt = AccertUIFactory.AddText("Hints", hintsRt, "ENTER  PLAY    |    G  GARAGE    |    Q / E  TABS    |    ESC  BACK", assets.fontMono, 11f, AccertTheme.TextSecondary, TextAlignmentOptions.Center);
        }

        protected override void OnBeforeShow()
        {
            RefreshDynamicData();
        }

        private void RefreshDynamicData()
        {
            if (GarageManager.Instance != null)
            {
                bool hasCar = GarageManager.Instance.HasMountedVehicle;
                var paint = GarageManager.Instance.GetSelectedPaint();
                var preset = GarageManager.Instance.GetSelectedPreset();
                if (bayStatusTitle != null)
                {
                    bayStatusTitle.text = hasCar ? GarageManager.Instance.MountedVehicleName.ToUpperInvariant() : "CHASSIS SLOT: EMPTY BAY";
                }
                if (bayStatusDetail != null)
                {
                    bayStatusDetail.text = hasCar
                        ? $"PAINT: {paint.displayName}  |  SETUP: {preset.displayName}"
                        : $"READY FOR FUTURE VEHICLE DROP-IN  |  PRESET PAINT: {paint.displayName}";
                }
            }

            if (CareerManager.Instance != null)
            {
                var round = CareerManager.Instance.GetNextRound();
                if (nextRoundTitle != null) nextRoundTitle.text = $"{round.grandPrixName}";
                if (nextRoundMeta != null) nextRoundMeta.text = $"ROUND {round.roundNumber:00} / {CareerManager.Instance.Data.totalRounds:00}  |  {round.laps} LAPS  |  {round.trackName}";
                if (nextRoundImage != null && AccertUIAssets.Instance != null)
                {
                    string key = "Track_" + char.ToUpperInvariant(round.trackId[0]) + round.trackId.Substring(1);
                    var sp = AccertUIAssets.Instance.GetSprite(key);
                    if (sp != null) nextRoundImage.sprite = sp;
                }
            }
        }
    }
}
