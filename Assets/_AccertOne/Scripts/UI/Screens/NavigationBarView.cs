using System;
using System.Collections.Generic;
using AccertOne.Core;
using AccertOne.Navigation;
using AccertOne.Profile;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class NavigationBarView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup rootGroup;
        [SerializeField] private CanvasGroup leftRailGroup;
        [SerializeField] private TMP_Text driverNameText;
        [SerializeField] private TMP_Text driverMetaText;
        [SerializeField] private Image avatarImage;

        [SerializeField] private List<NavItemBinding> navItems = new List<NavItemBinding>();

        [Serializable]
        public class NavItemBinding
        {
            public LobbyScreenId screenId;
            public MotorsportButton button;
            public TMP_Text label;
            public Image icon;
        }

        private bool _subscribed;

        private void Awake()
        {
            if (rootGroup == null) rootGroup = GetComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            TrySubscribe();
        }

        private void Start()
        {
            TrySubscribe();
            if (NavigationManager.Instance != null)
            {
                HandleScreenChanged(NavigationManager.Instance.CurrentScreen, NavigationManager.Instance.CurrentScreen);
            }
            if (PlayerProfileManager.Instance != null)
            {
                RefreshProfile(PlayerProfileManager.Instance.Profile);
            }
        }

        private void TrySubscribe()
        {
            if (_subscribed) return;
            if (NavigationManager.Instance != null)
            {
                NavigationManager.Instance.OnScreenChanged += HandleScreenChanged;
                _subscribed = true;
            }
            if (PlayerProfileManager.Instance != null)
            {
                PlayerProfileManager.Instance.OnProfileChanged += RefreshProfile;
                RefreshProfile(PlayerProfileManager.Instance.Profile);
            }
        }

        private void OnDisable()
        {
            if (_subscribed && NavigationManager.Instance != null)
            {
                NavigationManager.Instance.OnScreenChanged -= HandleScreenChanged;
            }
            if (PlayerProfileManager.Instance != null)
            {
                PlayerProfileManager.Instance.OnProfileChanged -= RefreshProfile;
            }
            _subscribed = false;
        }

        public void BuildUI(AccertUIAssets assets)
        {
            var rootRt = AccertUIFactory.StretchFull("GlobalHudChrome", transform);
            rootGroup = rootRt.gameObject.AddComponent<CanvasGroup>();

            // Top-Left Brand Lockup
            var brandRt = AccertUIFactory.CreateRect("BrandLockup", rootRt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(48, -104), new Vector2(420, -28));
            var logoRt = AccertUIFactory.CreateRect("LogoMark", brandRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, -20), new Vector2(40, 20));
            var logoImg = AccertUIFactory.AddImage(logoRt, assets.logoMark, Color.white);
            logoImg.preserveAspect = true;

            var titleRt = AccertUIFactory.CreateRect("Title", brandRt, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(52, -2), new Vector2(0, 0));
            var tTxt = AccertUIFactory.AddText("BrandTitle", titleRt, "ACCERT ONE", assets.fontDisplayItalic, 30f, AccertTheme.TextPrimary, TextAlignmentOptions.BottomLeft);
            tTxt.characterSpacing = 5f;

            var subRt = AccertUIFactory.CreateRect("Sub", brandRt, new Vector2(0, 0), new Vector2(1, 0.5f), new Vector2(54, 4), new Vector2(0, -2));
            var sTxt = AccertUIFactory.AddText("BrandSub", subRt, "FORMULA RACING HEADQUARTERS", assets.fontMono, 11f, AccertTheme.TextSecondary, TextAlignmentOptions.TopLeft);
            sTxt.characterSpacing = 3f;

            // Top-Right Driver Profile Badge + Quick Settings
            var profileRt = AccertUIFactory.CreateRect("DriverProfileBadge", rootRt, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-396, -92), new Vector2(-106, -32));
            var profBg = AccertUIFactory.AddImage(profileRt, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.92f), Image.Type.Sliced, raycast: true);
            var profAccent = AccertUIFactory.CreateRect("Accent", profileRt, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-4, 6), new Vector2(0, -6));
            var profAccImg = AccertUIFactory.AddImage(profAccent, null, AccertTheme.RacingRed);

            var avRt = AccertUIFactory.CreateRect("Avatar", profileRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(12, -20), new Vector2(52, 20));
            avatarImage = AccertUIFactory.AddImage(avRt, assets.GetSprite("Avatar_01"), Color.white);
            avatarImage.preserveAspect = true;

            var dnRt = AccertUIFactory.CreateRect("DriverName", profileRt, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(64, -2), new Vector2(-14, -4));
            driverNameText = AccertUIFactory.AddText("NameText", dnRt, "DRIVER 01", assets.fontHeadingBold, 16f, AccertTheme.TextPrimary, TextAlignmentOptions.BottomLeft);
            driverNameText.characterSpacing = 2f;

            var dmRt = AccertUIFactory.CreateRect("DriverMeta", profileRt, new Vector2(0, 0), new Vector2(1, 0.5f), new Vector2(64, 4), new Vector2(-14, -2));
            driverMetaText = AccertUIFactory.AddText("MetaText", dmRt, "#14  |  LVL 01  |  OFFLINE", assets.fontMono, 11f, AccertTheme.TextSecondary, TextAlignmentOptions.TopLeft);

            var profBtn = profileRt.gameObject.AddComponent<MotorsportButton>();
            profBtn.Configure(profBg, profAccImg, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.92f), AccertTheme.Gunmetal, AccertTheme.RacingRed, AccertTheme.RacingRed, AccertTheme.TextPrimary);
            profBtn.onClick.AddListener(() => NavigationManager.Instance?.NavigateTo(LobbyScreenId.Profile));

            // Top-Right Quick Settings Icon Button
            var setRt = AccertUIFactory.CreateRect("QuickSettingsBtn", rootRt, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-94, -92), new Vector2(-48, -32));
            var setBg = AccertUIFactory.AddImage(setRt, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.92f), Image.Type.Sliced, raycast: true);
            var setIcRt = AccertUIFactory.CreateRect("Icon", setRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-12, -12), new Vector2(12, 12));
            var setIc = AccertUIFactory.AddImage(setIcRt, assets.GetSprite("Icon_Settings"), AccertTheme.TextPrimary);
            setIc.preserveAspect = true;
            var setBtn = setRt.gameObject.AddComponent<MotorsportButton>();
            setBtn.Configure(setBg, null, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.92f), AccertTheme.Gunmetal, AccertTheme.RacingRed, AccertTheme.WarmSteel, AccertTheme.TextPrimary);
            setBtn.onClick.AddListener(() => NavigationManager.Instance?.NavigateTopTab(LobbyScreenId.Settings));

            // Left Vertical Motorsport Navigation Rail (Shown cleanly on Home)
            var railRt = AccertUIFactory.CreateRect("LeftNavigationRail", rootRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(48, -220), new Vector2(296, 220));
            leftRailGroup = railRt.gameObject.AddComponent<CanvasGroup>();
            var vlg = railRt.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var items = new (LobbyScreenId id, string label, string iconKey)[]
            {
                (LobbyScreenId.Home, "HOME", "Icon_Home"),
                (LobbyScreenId.Garage, "GARAGE", "Icon_Garage"),
                (LobbyScreenId.Career, "CAREER", "Icon_Career"),
                (LobbyScreenId.MultiplayerEntry, "MULTIPLAYER", "Icon_Multiplayer"),
                (LobbyScreenId.Events, "EVENTS", "Icon_Events"),
                (LobbyScreenId.SpecialDeals, "SPECIAL DEALS", "Icon_Deals"),
                (LobbyScreenId.Settings, "SETTINGS", "Icon_Settings"),
            };

            navItems.Clear();
            foreach (var item in items)
            {
                var itemRt = AccertUIFactory.CreateRect("Nav_" + item.id, railRt, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(248, 52));
                var bg = AccertUIFactory.AddImage(itemRt, assets.navTabAngled, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.86f), Image.Type.Sliced, raycast: true);
                var accRt = AccertUIFactory.CreateRect("Indicator", itemRt, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 4), new Vector2(5, -4));
                var accImg = AccertUIFactory.AddImage(accRt, null, AccertTheme.WarmSteel);

                var icRt = AccertUIFactory.CreateRect("Icon", itemRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(18, -10), new Vector2(38, 10));
                var icImg = AccertUIFactory.AddImage(icRt, assets.GetSprite(item.iconKey), AccertTheme.TextSecondary);
                icImg.preserveAspect = true;

                var lblRt = AccertUIFactory.CreateRect("Label", itemRt, Vector2.zero, Vector2.one, new Vector2(50, 0), new Vector2(-14, 0));
                var lbl = AccertUIFactory.AddText("Text", lblRt, item.label, assets.fontHeadingBold, 17f, AccertTheme.TextPrimary, TextAlignmentOptions.MidlineLeft);
                lbl.characterSpacing = 3.5f;

                var btn = itemRt.gameObject.AddComponent<MotorsportButton>();
                btn.Configure(
                    bg,
                    accImg,
                    AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.86f),
                    AccertTheme.Gunmetal,
                    AccertTheme.RacingRed,
                    AccertTheme.WarmSteel,
                    AccertTheme.TextPrimary,
                    scaleOnHover: 1.03f,
                    clickAudio: false);

                LobbyScreenId captured = item.id;
                btn.onClick.AddListener(() => NavigationManager.Instance?.NavigateTopTab(captured));

                navItems.Add(new NavItemBinding
                {
                    screenId = item.id,
                    button = btn,
                    label = lbl,
                    icon = icImg
                });
            }
        }

        private void HandleScreenChanged(LobbyScreenId prev, LobbyScreenId next)
        {
            bool showChrome = next == LobbyScreenId.Home;
            if (rootGroup != null)
            {
                rootGroup.alpha = showChrome ? 1f : 0f;
                rootGroup.interactable = showChrome;
                rootGroup.blocksRaycasts = showChrome;
            }
            if (leftRailGroup != null)
            {
                leftRailGroup.alpha = showChrome ? 1f : 0f;
                leftRailGroup.interactable = showChrome;
                leftRailGroup.blocksRaycasts = showChrome;
            }

            LobbyScreenId activeTab = NavigationManager.GetTopTabForScreen(next);
            foreach (var item in navItems)
            {
                bool active = item.screenId == activeTab;
                item.button?.SetSelected(active);
                if (item.icon != null)
                {
                    item.icon.color = active ? AccertTheme.TextPrimary : AccertTheme.TextSecondary;
                }
            }
        }

        private void RefreshProfile(PlayerProfileData p)
        {
            if (p == null) return;
            if (driverNameText != null) driverNameText.text = p.driverName;
            if (driverMetaText != null) driverMetaText.text = $"#{p.driverNumber:00}  |  LVL {p.level:00}  |  LOCAL PROFILE";
            if (avatarImage != null && AccertUIAssets.Instance != null)
            {
                var sp = AccertUIAssets.Instance.GetSprite($"Avatar_0{Mathf.Clamp(p.avatarIndex + 1, 1, 6)}");
                if (sp != null) avatarImage.sprite = sp;
            }
        }
    }
}
