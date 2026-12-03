using System.Collections.Generic;
using AccertOne.Core;
using AccertOne.Multiplayer;
using AccertOne.Navigation;
using AccertOne.PlayModes;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class PlayModeScreenView : BaseScreenView
    {
        [SerializeField] private TMP_Text configModeTitle;
        [SerializeField] private TMP_Text configNoticeText;
        [SerializeField] private TMP_Text trackValueText;
        [SerializeField] private TMP_Text lapsValueText;
        [SerializeField] private TMP_Text aiValueText;
        [SerializeField] private TMP_Text weatherValueText;
        [SerializeField] private TMP_Text tyreValueText;
        [SerializeField] private RectTransform configDrawer;

        private readonly List<MotorsportButton> _modeCards = new List<MotorsportButton>();
        private RacingModeId _selectedMode = RacingModeId.QuickMatch;
        private static readonly string[] Weathers = { "DRY", "OVERCAST", "LIGHT RAIN" };
        private static readonly string[] Tyres = { "SOFT (RED)", "MEDIUM (YELLOW)", "HARD (WHITE)" };

        public override LobbyScreenId ScreenId => LobbyScreenId.PlayModes;

        public void BuildUI(AccertUIAssets assets)
        {
            var root = AccertUIFactory.StretchFull("Screen_PlayModes", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();

            var dim = AccertUIFactory.StretchFull("BackdropDim", root);
            AccertUIFactory.AddImage(dim, null, AccertTheme.WithAlpha(AccertTheme.ObsidianBg, 0.56f));

            AccertUIFactory.CreateHeaderBar(root, "SELECT RACING MODE", "CHOOSE DISCIPLINE OR SESSION CONFIGURATION", assets, out var backBtn, out _);
            backBtn.onClick.AddListener(() => NavigationManager.Instance?.GoBack());

            // 5 Image-Driven Mode Cards across upper-center band
            var gridRt = AccertUIFactory.CreateRect("ModeCardsRow", root, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(48, -30), new Vector2(-48, 355));
            var hlg = gridRt.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 18f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            _modeCards.Clear();
            var defs = GameModeManager.Instance != null ? GameModeManager.Instance.Modes : GameModeManager.CreateDefaultModes();
            foreach (var mode in defs)
            {
                var card = AccertUIFactory.CreateRect("Card_" + mode.id, gridRt, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                var bg = AccertUIFactory.AddImage(card, assets.cardGlass, AccertTheme.CharcoalSurface, Image.Type.Sliced, raycast: true);

                var maskRt = AccertUIFactory.CreateRect("ArtMask", card, new Vector2(0, 0.36f), new Vector2(1, 1), new Vector2(4, 0), new Vector2(-4, -4));
                maskRt.gameObject.AddComponent<RectMask2D>();
                var imgRt = AccertUIFactory.StretchFull("Art", maskRt);
                var art = AccertUIFactory.AddImage(imgRt, assets.GetSprite(mode.artworkKey), Color.white);
                art.preserveAspect = false;
                var ov = AccertUIFactory.StretchFull("Fade", maskRt);
                AccertUIFactory.AddImage(ov, assets.gradientBottom, AccertTheme.WithAlpha(Color.white, 0.90f));

                var accent = AccertUIFactory.CreateRect("Accent", card, new Vector2(0, 0), new Vector2(1, 0), Vector2.zero, new Vector2(0, 5));
                var accImg = AccertUIFactory.AddImage(accent, null, AccertTheme.WarmSteel);

                var textArea = AccertUIFactory.CreateRect("TextArea", card, new Vector2(0, 0), new Vector2(1, 0.36f), Vector2.zero, Vector2.zero);

                var subRt = AccertUIFactory.CreateRect("Sub", textArea, new Vector2(0, 1), new Vector2(1, 1), new Vector2(16, -30), new Vector2(-16, -10));
                AccertUIFactory.AddText("S", subRt, mode.subtitle, assets.fontMono, 11f, AccertTheme.RacingRed, TextAlignmentOptions.TopLeft);

                var ttlRt = AccertUIFactory.CreateRect("Title", textArea, new Vector2(0, 1), new Vector2(1, 1), new Vector2(16, -62), new Vector2(-16, -32));
                AccertUIFactory.AddText("T", ttlRt, mode.title, assets.fontDisplayItalic, 20f, AccertTheme.TextPrimary, TextAlignmentOptions.TopLeft);

                var descRt = AccertUIFactory.CreateRect("Desc", textArea, new Vector2(0, 0), new Vector2(1, 1), new Vector2(16, 12), new Vector2(-16, -66));
                AccertUIFactory.AddText("D", descRt, mode.description, assets.fontBodyRegular, 12f, AccertTheme.TextSecondary, TextAlignmentOptions.TopLeft, wordWrap: true);

                var btn = card.gameObject.AddComponent<MotorsportButton>();
                btn.Configure(bg, accImg, AccertTheme.CharcoalSurface, AccertTheme.CharcoalElevated, AccertTheme.CharcoalElevated, AccertTheme.WarmSteel, AccertTheme.RacingRed, 1.025f, imgRt);
                RacingModeId captured = mode.id;
                btn.onClick.AddListener(() => SelectMode(captured));
                _modeCards.Add(btn);
            }

            // Bottom Session Configuration Drawer (for Quick Match / Hot Lap / Free Practice)
            configDrawer = AccertUIFactory.CreateRect("SessionConfigDrawer", root, new Vector2(0, 0), new Vector2(1, 0), new Vector2(48, 42), new Vector2(-48, 252));
            AccertUIFactory.AddImage(configDrawer, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.94f), Image.Type.Sliced);

            var hdrRt = AccertUIFactory.CreateRect("Hdr", configDrawer, new Vector2(0, 1), new Vector2(0.65f, 1), new Vector2(24, -44), new Vector2(0, -14));
            configModeTitle = AccertUIFactory.AddText("CfgTitle", hdrRt, "QUICK MATCH // SESSION PARAMETERS", assets.fontHeadingBold, 18f, AccertTheme.TextPrimary);

            var noteRt = AccertUIFactory.CreateRect("Notice", configDrawer, new Vector2(0, 0), new Vector2(0.72f, 0), new Vector2(24, 14), new Vector2(0, 56));
            configNoticeText = AccertUIFactory.AddText("NoticeTxt", noteRt, "", assets.fontMono, 12f, AccertTheme.StatusWarning, TextAlignmentOptions.MidlineLeft, wordWrap: true);

            // 5 interactive cyclers inside drawer
            var rowRt = AccertUIFactory.CreateRect("ControlsRow", configDrawer, new Vector2(0, 0.5f), new Vector2(0.74f, 0.5f), new Vector2(24, -22), new Vector2(0, 44));
            var rh = rowRt.gameObject.AddComponent<HorizontalLayoutGroup>();
            rh.spacing = 12f;
            rh.childControlWidth = true;
            rh.childControlHeight = true;
            rh.childForceExpandWidth = true;

            trackValueText = MakeCycler(rowRt, "CIRCUIT", assets, () => CycleTrack(1));
            lapsValueText = MakeCycler(rowRt, "LAPS", assets, () => CycleLaps(1));
            aiValueText = MakeCycler(rowRt, "AI PACE", assets, () => CycleAi(5));
            weatherValueText = MakeCycler(rowRt, "WEATHER", assets, () => CycleWeather(1));
            tyreValueText = MakeCycler(rowRt, "COMPOUND", assets, () => CycleTyre(1));

            // Launch / Enter Flow button on right side of drawer
            var enterBtn = AccertUIFactory.CreateButton("EnterModeBtn", configDrawer, "OPEN / VALIDATE", assets, primary: true, fontSize: 17f, icon: assets.GetSprite("Icon_Play"));
            var ert = enterBtn.GetComponent<RectTransform>();
            ert.anchorMin = new Vector2(1, 0.5f);
            ert.anchorMax = new Vector2(1, 0.5f);
            ert.offsetMin = new Vector2(-276, -30);
            ert.offsetMax = new Vector2(-24, 30);
            enterBtn.onClick.AddListener(HandleModeAction);
        }

        private TMP_Text MakeCycler(Transform parent, string label, AccertUIAssets assets, UnityEngine.Events.UnityAction onClick)
        {
            var rt = AccertUIFactory.CreateRect("Cyc_" + label, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var bg = AccertUIFactory.AddImage(rt, assets.panelChamfer, AccertTheme.ObsidianBg, Image.Type.Sliced, raycast: true);
            var k = AccertUIFactory.CreateRect("K", rt, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(12, 0), new Vector2(-12, -4));
            AccertUIFactory.AddText("KT", k, label, assets.fontMono, 10f, AccertTheme.TextSecondary);
            var v = AccertUIFactory.CreateRect("V", rt, new Vector2(0, 0), new Vector2(1, 0.5f), new Vector2(12, 6), new Vector2(-12, 0));
            var vTxt = AccertUIFactory.AddText("VT", v, "--", assets.fontBodySemiBold, 14f, AccertTheme.TextPrimary);

            var btn = rt.gameObject.AddComponent<MotorsportButton>();
            btn.Configure(bg, null, AccertTheme.ObsidianBg, AccertTheme.Gunmetal, AccertTheme.RacingRed, AccertTheme.WarmSteel, AccertTheme.TextPrimary);
            btn.onClick.AddListener(onClick);
            return vTxt;
        }

        protected override void OnBeforeShow()
        {
            SelectMode(_selectedMode);
        }

        private void SelectMode(RacingModeId mode)
        {
            _selectedMode = mode;
            for (int i = 0; i < _modeCards.Count; i++)
            {
                _modeCards[i].SetSelected(i == (int)mode);
            }

            var def = GameModeManager.Instance?.Modes[(int)mode];
            if (mode == RacingModeId.OnlineMultiplayer)
            {
                configModeTitle.text = "ONLINE MULTIPLAYER // OPEN PADDOCK HUB";
            }
            else if (mode == RacingModeId.Career)
            {
                configModeTitle.text = "CAREER // OPEN WORKS CHAMPIONSHIP HUB";
            }
            else
            {
                configModeTitle.text = $"{(def != null ? def.title : mode.ToString().ToUpperInvariant())} // SESSION PARAMETERS (SAVED LOCALLY)";
            }

            if (def != null)
            {
                configNoticeText.text = def.integrationNote;
            }
            RefreshConfigValues();
        }

        private void HandleModeAction()
        {
            if (_selectedMode == RacingModeId.OnlineMultiplayer)
            {
                NavigationManager.Instance?.NavigateTo(LobbyScreenId.MultiplayerEntry);
            }
            else if (_selectedMode == RacingModeId.Career)
            {
                NavigationManager.Instance?.NavigateTo(LobbyScreenId.Career);
            }
            else
            {
                GameModeManager.Instance?.SaveSessionConfig();
                configNoticeText.text = "CONFIGURATION SAVED LOCALLY. Track scene & vehicle physics prefab are not yet connected — ready for future race scene integration.";
            }
        }

        private void CycleTrack(int d)
        {
            var cfg = GameModeManager.Instance?.SessionConfig;
            if (cfg == null) return;
            var tracks = LocalSimulatedMultiplayerService.GetAvailableTracks();
            cfg.selectedTrackIndex = (cfg.selectedTrackIndex + d + tracks.Count) % tracks.Count;
            GameModeManager.Instance.SaveSessionConfig();
            RefreshConfigValues();
        }

        private void CycleLaps(int d)
        {
            var cfg = GameModeManager.Instance?.SessionConfig;
            if (cfg == null) return;
            int[] opts = { 3, 5, 10, 15, 25 };
            int cur = System.Array.IndexOf(opts, cfg.lapCount);
            cfg.lapCount = opts[(cur + d + opts.Length) % opts.Length];
            GameModeManager.Instance.SaveSessionConfig();
            RefreshConfigValues();
        }

        private void CycleAi(int step)
        {
            var cfg = GameModeManager.Instance?.SessionConfig;
            if (cfg == null) return;
            cfg.aiDifficultyPercent += step;
            if (cfg.aiDifficultyPercent > 110) cfg.aiDifficultyPercent = 60;
            GameModeManager.Instance.SaveSessionConfig();
            RefreshConfigValues();
        }

        private void CycleWeather(int d)
        {
            var cfg = GameModeManager.Instance?.SessionConfig;
            if (cfg == null) return;
            cfg.weatherIndex = (cfg.weatherIndex + d + Weathers.Length) % Weathers.Length;
            GameModeManager.Instance.SaveSessionConfig();
            RefreshConfigValues();
        }

        private void CycleTyre(int d)
        {
            var cfg = GameModeManager.Instance?.SessionConfig;
            if (cfg == null) return;
            cfg.tyreIndex = (cfg.tyreIndex + d + Tyres.Length) % Tyres.Length;
            GameModeManager.Instance.SaveSessionConfig();
            RefreshConfigValues();
        }

        private void RefreshConfigValues()
        {
            var cfg = GameModeManager.Instance?.SessionConfig;
            if (cfg == null) return;
            var tracks = LocalSimulatedMultiplayerService.GetAvailableTracks();
            trackValueText.text = tracks[Mathf.Clamp(cfg.selectedTrackIndex, 0, tracks.Count - 1)].country;
            lapsValueText.text = $"{cfg.lapCount} LAPS";
            aiValueText.text = $"{cfg.aiDifficultyPercent}%";
            weatherValueText.text = Weathers[Mathf.Clamp(cfg.weatherIndex, 0, Weathers.Length - 1)];
            tyreValueText.text = Tyres[Mathf.Clamp(cfg.tyreIndex, 0, Tyres.Length - 1)];
        }
    }
}
