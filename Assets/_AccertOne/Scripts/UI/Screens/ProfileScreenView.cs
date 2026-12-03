using AccertOne.Core;
using AccertOne.Navigation;
using AccertOne.Profile;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class ProfileScreenView : BaseScreenView
    {
        [SerializeField] private TMP_InputField nameInput;
        [SerializeField] private TMP_InputField numberInput;
        [SerializeField] private TMP_InputField teamInput;
        [SerializeField] private Image avatarPreview;
        [SerializeField] private TMP_Text identitySummary;
        [SerializeField] private TMP_Text statsSummary;
        [SerializeField] private RectTransform recordsContent;

        private int _workingAvatarIdx;
        private AccertUIAssets _assets;

        public override LobbyScreenId ScreenId => LobbyScreenId.Profile;

        public void BuildUI(AccertUIAssets assets)
        {
            _assets = assets;
            var root = AccertUIFactory.StretchFull("Screen_Profile", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();

            var dim = AccertUIFactory.StretchFull("BackdropDim", root);
            AccertUIFactory.AddImage(dim, null, AccertTheme.WithAlpha(AccertTheme.ObsidianBg, 0.58f));

            AccertUIFactory.CreateHeaderBar(root, "DRIVER PROFILE", "LOCAL PERSISTENT DRIVER IDENTITY", assets, out var backBtn, out _);
            backBtn.onClick.AddListener(() => NavigationManager.Instance?.GoBack());

            // Left Identity Editor
            var left = AccertUIFactory.CreateRect("IdentityCard", root, new Vector2(0, 0), new Vector2(0, 1), new Vector2(48, 42), new Vector2(540, -142));
            AccertUIFactory.AddImage(left, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.94f), Image.Type.Sliced);

            var avRt = AccertUIFactory.CreateRect("Avatar", left, new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -120), new Vector2(120, -24));
            avatarPreview = AccertUIFactory.AddImage(avRt, assets.GetSprite("Avatar_01"), Color.white);
            avatarPreview.preserveAspect = true;

            var idRt = AccertUIFactory.CreateRect("IdentityTxt", left, new Vector2(0, 1), new Vector2(1, 1), new Vector2(138, -120), new Vector2(-24, -24));
            identitySummary = AccertUIFactory.AddText("ID", idRt, "", assets.fontHeadingBold, 17f, AccertTheme.TextPrimary, TextAlignmentOptions.MidlineLeft, wordWrap: true);

            var avBtn = AccertUIFactory.CreateButton("CycleAvatarBtn", left, "CYCLE HELMET EMBLEM", assets, primary: false, fontSize: 13f);
            var avBrt = avBtn.GetComponent<RectTransform>();
            avBrt.anchorMin = new Vector2(0, 1);
            avBrt.anchorMax = new Vector2(1, 1);
            avBrt.offsetMin = new Vector2(24, -176);
            avBrt.offsetMax = new Vector2(-24, -134);
            avBtn.onClick.AddListener(CycleAvatar);

            var nameLbl = AccertUIFactory.CreateRect("NL", left, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -214), new Vector2(-24, -192));
            AccertUIFactory.AddText("T", nameLbl, "DRIVER NAME", assets.fontMono, 11f, AccertTheme.TextSecondary);
            var nameWrap = AccertUIFactory.CreateRect("NW", left, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -260), new Vector2(-24, -216));
            nameInput = AccertUIFactory.CreateInputField("NameInput", nameWrap, "DRIVER NAME", assets);

            var numLbl = AccertUIFactory.CreateRect("NuL", left, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -296), new Vector2(-24, -274));
            AccertUIFactory.AddText("T", numLbl, "RACING NUMBER (1-99)", assets.fontMono, 11f, AccertTheme.TextSecondary);
            var numWrap = AccertUIFactory.CreateRect("NuW", left, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -342), new Vector2(-24, -298));
            numberInput = AccertUIFactory.CreateInputField("NumberInput", numWrap, "14", assets);
            numberInput.contentType = TMP_InputField.ContentType.IntegerNumber;

            var tmLbl = AccertUIFactory.CreateRect("TL", left, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -378), new Vector2(-24, -356));
            AccertUIFactory.AddText("T", tmLbl, "ACADEMY / TEAM DIVISION", assets.fontMono, 11f, AccertTheme.TextSecondary);
            var tmWrap = AccertUIFactory.CreateRect("TW", left, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -424), new Vector2(-24, -380));
            teamInput = AccertUIFactory.CreateInputField("TeamInput", tmWrap, "WORKS ACADEMY", assets);

            var saveBtn = AccertUIFactory.CreateButton("SaveProfileBtn", left, "SAVE DRIVER PROFILE", assets, primary: true, fontSize: 17f, icon: assets.GetSprite("Icon_Check"));
            var srt = saveBtn.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0, 0);
            srt.anchorMax = new Vector2(1, 0);
            srt.offsetMin = new Vector2(24, 24);
            srt.offsetMax = new Vector2(-24, 80);
            saveBtn.onClick.AddListener(SaveChanges);

            // Right Career Summary & Personal Records
            var right = AccertUIFactory.CreateRect("RecordsCard", root, new Vector2(0, 0), new Vector2(1, 1), new Vector2(564, 42), new Vector2(-48, -142));
            AccertUIFactory.AddImage(right, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.94f), Image.Type.Sliced);

            var stRt = AccertUIFactory.CreateRect("StatsSummary", right, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -126), new Vector2(-24, -22));
            statsSummary = AccertUIFactory.AddText("SS", stRt, "", assets.fontMono, 13f, AccertTheme.TextPrimary, TextAlignmentOptions.TopLeft, wordWrap: true);

            var recHdr = AccertUIFactory.CreateRect("RecHdr", right, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -162), new Vector2(-24, -134));
            AccertUIFactory.AddText("RH", recHdr, "PERSONAL CIRCUIT RECORDS (LOCAL)", assets.fontHeadingBold, 16f, AccertTheme.RacingRed);

            var scrollArea = AccertUIFactory.CreateRect("RecordsScroll", right, new Vector2(0, 0), new Vector2(1, 1), new Vector2(20, 20), new Vector2(-20, -172));
            AccertUIFactory.CreateVerticalScroll("RecScroll", scrollArea, assets, out recordsContent);
        }

        protected override void OnBeforeShow()
        {
            if (_assets == null) _assets = AccertUIAssets.Instance;
            RefreshView();
        }

        private void CycleAvatar()
        {
            _workingAvatarIdx = (_workingAvatarIdx + 1) % 6;
            if (_assets != null && avatarPreview != null)
            {
                avatarPreview.sprite = _assets.GetSprite($"Avatar_0{_workingAvatarIdx + 1}");
            }
        }

        public void SaveChanges()
        {
            if (PlayerProfileManager.Instance == null) return;
            int num = 14;
            if (numberInput != null) int.TryParse(numberInput.text, out num);
            PlayerProfileManager.Instance.UpdateDriverIdentity(
                nameInput != null ? nameInput.text : "DRIVER 01",
                num,
                teamInput != null ? teamInput.text : "WORKS ACADEMY",
                _workingAvatarIdx);
            RefreshView();
        }

        private void RefreshView()
        {
            if (PlayerProfileManager.Instance == null || _assets == null) return;
            var p = PlayerProfileManager.Instance.Profile;
            _workingAvatarIdx = p.avatarIndex;

            if (nameInput != null) nameInput.text = p.driverName;
            if (numberInput != null) numberInput.text = p.driverNumber.ToString();
            if (teamInput != null) teamInput.text = p.nationality;
            if (avatarPreview != null) avatarPreview.sprite = _assets.GetSprite($"Avatar_0{Mathf.Clamp(p.avatarIndex + 1, 1, 6)}");

            identitySummary.text = $"{p.driverName}\nTAG: {p.driverTag}  |  LVL {p.level:00}\nLICENSE: {p.licenseClass}";
            statsSummary.text =
                $"RACES COMPLETED: {p.racesCompleted}    |    PODIUMS: {p.podiums}    |    POLES: {p.polePositions}\n" +
                $"TOTAL LAPS DRIVEN: {p.totalLapsDriven}    |    CLEAN RATING: {p.cleanDrivingRating:0.0}%\n" +
                $"PROGRESSION XP: {p.currentXp} / {p.xpToNextLevel}    |    PERSISTED: profile.json";

            for (int i = recordsContent.childCount - 1; i >= 0; i--)
            {
                Destroy(recordsContent.GetChild(i).gameObject);
            }

            foreach (var rec in p.personalRecords)
            {
                var row = AccertUIFactory.CreateRect("Rec_" + rec.trackName, recordsContent, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 58));
                AccertUIFactory.AddImage(row, _assets.panelChamfer, AccertTheme.ObsidianBg, Image.Type.Sliced);
                var tRt = AccertUIFactory.CreateRect("Track", row, new Vector2(0, 0), new Vector2(0.60f, 1), new Vector2(16, 0), Vector2.zero);
                AccertUIFactory.AddText("T", tRt, rec.trackName, _assets.fontBodySemiBold, 15f, AccertTheme.TextPrimary);
                var vRt = AccertUIFactory.CreateRect("Time", row, new Vector2(0.60f, 0), new Vector2(1, 1), Vector2.zero, new Vector2(-16, 0));
                AccertUIFactory.AddText("V", vRt, $"{rec.bestLapFormatted}  [{rec.sourceLabel}]", _assets.fontMono, 12f, AccertTheme.TextSecondary, TextAlignmentOptions.MidlineRight);
            }
        }
    }
}
