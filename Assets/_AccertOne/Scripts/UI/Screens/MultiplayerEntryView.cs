using AccertOne.Core;
using AccertOne.Multiplayer;
using AccertOne.Navigation;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class MultiplayerEntryView : BaseScreenView
    {
        [SerializeField] private TMP_Text backendStatusLabel;

        public override LobbyScreenId ScreenId => LobbyScreenId.MultiplayerEntry;

        public void BuildUI(AccertUIAssets assets)
        {
            var root = AccertUIFactory.StretchFull("Screen_MultiplayerEntry", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();

            var dim = AccertUIFactory.StretchFull("BackdropDim", root);
            AccertUIFactory.AddImage(dim, null, AccertTheme.WithAlpha(AccertTheme.ObsidianBg, 0.54f));

            AccertUIFactory.CreateHeaderBar(root, "MULTIPLAYER", "PADDOCK LOBBY HUB", assets, out var backBtn, out backendStatusLabel);
            backBtn.onClick.AddListener(() => NavigationManager.Instance?.GoBack());

            // Dual Card Container inspired by Reference Image 2 (sleek refined motorsport surfaces)
            var container = AccertUIFactory.CreateRect("CardsContainer", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-500, -295), new Vector2(500, 260));
            var hlg = container.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 42f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            BuildEntryCard(
                container,
                assets,
                "JOIN LOBBY",
                "Browse available racing lobbies, filter circuits, and join an active grid.",
                "Icon_GroupDrivers",
                "BROWSE ROOMS",
                () => NavigationManager.Instance?.NavigateTo(LobbyScreenId.MultiplayerBrowser));

            BuildEntryCard(
                container,
                assets,
                "CREATE LOBBY",
                "Host a custom Grand Prix or sprint session with configurable track, rules, and capacity.",
                "Icon_PlusRing",
                "HOST SESSION",
                () => NavigationManager.Instance?.NavigateTo(LobbyScreenId.MultiplayerCreate));

            // Transparent Integration Status Footer
            var footer = AccertUIFactory.CreateRect("BackendNotice", root, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-500, 38), new Vector2(500, 96));
            AccertUIFactory.AddImage(footer, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.88f), Image.Type.Sliced);
            var fTxtRt = AccertUIFactory.CreateRect("Notice", footer, Vector2.zero, Vector2.one, new Vector2(20, 8), new Vector2(-20, -8));
            AccertUIFactory.AddText(
                "Txt",
                fTxtRt,
                "NETWORKING ARCHITECTURE: LocalSimulatedMultiplayerService active (offline UI simulation). Wire UGS Lobby/Relay or Netcode via IMultiplayerService for live online racing.",
                assets.fontMono,
                12f,
                AccertTheme.TextSecondary,
                TextAlignmentOptions.Center,
                wordWrap: true);
        }

        private void BuildEntryCard(
            Transform parent,
            AccertUIAssets assets,
            string title,
            string description,
            string iconKey,
            string ctaLabel,
            UnityEngine.Events.UnityAction onClick)
        {
            var card = AccertUIFactory.CreateRect("Card_" + title, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var bg = AccertUIFactory.AddImage(card, assets.cardGlass, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.90f), Image.Type.Sliced, raycast: true);

            var topBar = AccertUIFactory.CreateRect("TopBar", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -5), new Vector2(0, 0));
            var acc = AccertUIFactory.AddImage(topBar, null, AccertTheme.WarmSteel);

            var ttlRt = AccertUIFactory.CreateRect("Title", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(36, -78), new Vector2(-36, -32));
            var ttl = AccertUIFactory.AddText("T", ttlRt, title, assets.fontDisplayItalic, 30f, AccertTheme.TextPrimary);
            ttl.characterSpacing = 3f;

            var rule = AccertUIFactory.CreateRect("Rule", card, new Vector2(0, 1), new Vector2(0, 1), new Vector2(36, -86), new Vector2(160, -83));
            AccertUIFactory.AddImage(rule, null, AccertTheme.RacingRed);

            var descRt = AccertUIFactory.CreateRect("Desc", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(36, -158), new Vector2(-36, -98));
            AccertUIFactory.AddText("D", descRt, description, assets.fontBodyRegular, 15f, AccertTheme.TextSecondary, TextAlignmentOptions.TopLeft, wordWrap: true);

            var icRt = AccertUIFactory.CreateRect("CenterIcon", card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-88, -110), new Vector2(88, 66));
            var ic = AccertUIFactory.AddImage(icRt, assets.GetSprite(iconKey), AccertTheme.WithAlpha(AccertTheme.TextPrimary, 0.92f));
            ic.preserveAspect = true;

            var hintRt = AccertUIFactory.CreateRect("Hint", card, new Vector2(0, 0), new Vector2(1, 0), new Vector2(36, 28), new Vector2(-36, 54));
            AccertUIFactory.AddText("H", hintRt, $"[ {ctaLabel} ]", assets.fontMono, 13f, AccertTheme.RacingRed, TextAlignmentOptions.Center);

            var btn = card.gameObject.AddComponent<MotorsportButton>();
            btn.Configure(bg, acc, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.90f), AccertTheme.CharcoalElevated, AccertTheme.CharcoalElevated, AccertTheme.WarmSteel, AccertTheme.RacingRed, 1.025f);
            btn.onClick.AddListener(onClick);
        }

        protected override void OnBeforeShow()
        {
            if (backendStatusLabel != null && MultiplayerManager.Instance != null)
            {
                backendStatusLabel.text = MultiplayerManager.Instance.BackendSummary;
            }
        }
    }
}
