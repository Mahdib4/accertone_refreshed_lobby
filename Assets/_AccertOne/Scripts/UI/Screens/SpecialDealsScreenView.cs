using AccertOne.Core;
using AccertOne.Navigation;
using AccertOne.SpecialDeals;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class SpecialDealsScreenView : BaseScreenView
    {
        [SerializeField] private RectTransform cardsContainer;
        private AccertUIAssets _assets;

        public override LobbyScreenId ScreenId => LobbyScreenId.SpecialDeals;

        public void BuildUI(AccertUIAssets assets)
        {
            _assets = assets;
            var root = AccertUIFactory.StretchFull("Screen_SpecialDeals", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();

            var dim = AccertUIFactory.StretchFull("BackdropDim", root);
            AccertUIFactory.AddImage(dim, null, AccertTheme.WithAlpha(AccertTheme.ObsidianBg, 0.58f));

            AccertUIFactory.CreateHeaderBar(root, "SPECIAL DEALS", "WORKS SHOWCASE & REWARD COLLECTIONS  //  NO LIVE STORE", assets, out var backBtn, out _);
            backBtn.onClick.AddListener(() => NavigationManager.Instance?.GoBack());

            cardsContainer = AccertUIFactory.CreateRect("DealsGrid", root, new Vector2(0, 0), new Vector2(1, 1), new Vector2(48, 108), new Vector2(-48, -146));
            var hlg = cardsContainer.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 20f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            var footer = AccertUIFactory.CreateRect("StoreNotice", root, new Vector2(0, 0), new Vector2(1, 0), new Vector2(48, 40), new Vector2(-48, 88));
            AccertUIFactory.AddImage(footer, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.90f), Image.Type.Sliced);
            var ftRt = AccertUIFactory.CreateRect("Txt", footer, Vector2.zero, Vector2.one, new Vector2(20, 4), new Vector2(-20, -4));
            AccertUIFactory.AddText("NT", ftRt, "CATALOG NOTICE: Payment and entitlement purchasing are intentionally omitted. Bookmarking persists locally pending backend store integration.", assets.fontMono, 12f, AccertTheme.TextSecondary, TextAlignmentOptions.Center);
        }

        protected override void OnBeforeShow()
        {
            if (_assets == null) _assets = AccertUIAssets.Instance;
            RefreshDeals();
        }

        private void RefreshDeals()
        {
            if (SpecialDealsManager.Instance == null || _assets == null) return;

            for (int i = cardsContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(cardsContainer.GetChild(i).gameObject);
            }

            foreach (var item in SpecialDealsManager.Instance.Items)
            {
                var card = AccertUIFactory.CreateRect("Deal_" + item.id, cardsContainer, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                AccertUIFactory.AddImage(card, _assets.cardGlass, AccertTheme.CharcoalSurface, Image.Type.Sliced);

                var mask = AccertUIFactory.CreateRect("ArtMask", card, new Vector2(0, 0.44f), new Vector2(1, 1), new Vector2(8, 0), new Vector2(-8, -8));
                mask.gameObject.AddComponent<RectMask2D>();
                var artRt = AccertUIFactory.StretchFull("Art", mask);
                var artImg = AccertUIFactory.AddImage(artRt, _assets.GetSprite(item.previewArtworkKey), Color.white);
                artImg.preserveAspect = false;

                var tagRt = AccertUIFactory.CreateRect("Tag", card, new Vector2(0, 0.44f), new Vector2(1, 0.44f), new Vector2(18, -32), new Vector2(-18, -8));
                AccertUIFactory.AddText("TG", tagRt, $"{item.categoryTag}  //  {item.subtitle}", _assets.fontMono, 11f, AccertTheme.RacingRed);

                var titleRt = AccertUIFactory.CreateRect("Title", card, new Vector2(0, 0.44f), new Vector2(1, 0.44f), new Vector2(18, -74), new Vector2(-18, -32));
                AccertUIFactory.AddText("T", titleRt, item.title, _assets.fontDisplayItalic, 20f, AccertTheme.TextPrimary, wordWrap: true);

                var descRt = AccertUIFactory.CreateRect("Desc", card, new Vector2(0, 0), new Vector2(1, 0.44f), new Vector2(18, 96), new Vector2(-18, -82));
                AccertUIFactory.AddText("D", descRt, item.description, _assets.fontBodyRegular, 13f, AccertTheme.TextSecondary, TextAlignmentOptions.TopLeft, wordWrap: true);

                var btn = AccertUIFactory.CreateButton("Bookmark_" + item.id, card, item.isBookmarked ? "BOOKMARKED" : "BOOKMARK OFFER", _assets, primary: item.isBookmarked, fontSize: 14f);
                var brt = btn.GetComponent<RectTransform>();
                brt.anchorMin = new Vector2(0, 0);
                brt.anchorMax = new Vector2(1, 0);
                brt.offsetMin = new Vector2(18, 22);
                brt.offsetMax = new Vector2(-18, 72);
                string dealId = item.id;
                btn.onClick.AddListener(() => { SpecialDealsManager.Instance.ToggleBookmark(dealId); RefreshDeals(); });
            }
        }
    }
}
