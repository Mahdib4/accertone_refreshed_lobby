using AccertOne.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Core
{
    public static class AccertUIFactory
    {
        public static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return rt;
        }

        public static RectTransform StretchFull(string name, Transform parent)
        {
            return CreateRect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        public static Image AddImage(RectTransform rt, Sprite sprite, Color color, Image.Type type = Image.Type.Simple, bool raycast = false)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : type;
            img.raycastTarget = raycast;
            return img;
        }

        public static TMP_Text AddText(
            string name,
            Transform parent,
            string content,
            TMP_FontAsset font,
            float size,
            Color color,
            TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft,
            bool wordWrap = false)
        {
            var rt = StretchFull(name, parent);
            var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            if (font != null) tmp.font = font;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.textWrappingMode = wordWrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.raycastTarget = false;
            return tmp;
        }

        public static MotorsportButton CreateButton(
            string name,
            Transform parent,
            string label,
            AccertUIAssets assets,
            bool primary = false,
            float fontSize = 18f,
            Sprite icon = null)
        {
            var rt = CreateRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(220, 48));
            Sprite bgSp = primary ? assets.buttonPrimary : assets.buttonSecondary;
            Color norm = primary ? AccertTheme.RacingRed : AccertTheme.CharcoalElevated;
            Color hov = primary ? AccertTheme.RacingRedHover : AccertTheme.Gunmetal;
            Color sel = AccertTheme.RacingRed;

            var bg = AddImage(rt, bgSp, norm, Image.Type.Sliced, raycast: true);
            var accentRt = CreateRect("AccentBar", rt, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 4), new Vector2(4, -4));
            var accent = AddImage(accentRt, null, primary ? AccertTheme.TextPrimary : AccertTheme.WarmSteel);

            if (icon != null)
            {
                var icRt = CreateRect("Icon", rt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(14, -11), new Vector2(36, 11));
                var icImg = AddImage(icRt, icon, AccertTheme.TextPrimary);
                icImg.preserveAspect = true;
            }

            float leftPad = icon != null ? 44f : 16f;
            var txtRt = CreateRect("Label", rt, Vector2.zero, Vector2.one, new Vector2(leftPad, 2), new Vector2(-14, -2));
            var tmp = txtRt.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            if (assets.fontHeadingBold != null) tmp.font = assets.fontHeadingBold;
            tmp.fontSize = fontSize;
            tmp.color = AccertTheme.TextPrimary;
            tmp.alignment = icon != null ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center;
            tmp.characterSpacing = 3f;
            tmp.raycastTarget = false;

            var btn = rt.gameObject.AddComponent<MotorsportButton>();
            btn.Configure(
                bg,
                accent,
                norm,
                hov,
                sel,
                primary ? AccertTheme.TextPrimary : AccertTheme.WarmSteel,
                AccertTheme.TextPrimary);
            return btn;
        }

        public static RectTransform CreateHeaderBar(
            Transform parent,
            string title,
            string subtitle,
            AccertUIAssets assets,
            out MotorsportButton backButton,
            out TMP_Text subtitleText)
        {
            var bar = CreateRect("ScreenHeader", parent, new Vector2(0, 1), new Vector2(1, 1), new Vector2(48, -118), new Vector2(-48, -28));

            // Back button <<
            var backRt = CreateRect("BackButton", bar, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, -24), new Vector2(54, 24));
            var backBg = AddImage(backRt, assets.buttonPrimary, AccertTheme.RacingRed, Image.Type.Sliced, raycast: true);
            var backIcRt = CreateRect("Icon", backRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-12, -12), new Vector2(12, 12));
            var backIc = AddImage(backIcRt, assets.GetSprite("Icon_BackChevron"), AccertTheme.TextPrimary);
            backIc.preserveAspect = true;
            backButton = backRt.gameObject.AddComponent<MotorsportButton>();
            backButton.Configure(backBg, null, AccertTheme.RacingRed, AccertTheme.RacingRedHover, AccertTheme.RacingRed, AccertTheme.RacingRed, AccertTheme.TextPrimary);

            // Title pill/tag
            var tagRt = CreateRect("TitlePlate", bar, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(68, -24), new Vector2(510, 24));
            AddImage(tagRt, assets.navTabAngled, AccertTheme.CharcoalElevated, Image.Type.Sliced);
            var barRed = CreateRect("RedEdge", tagRt, new Vector2(0, 0), new Vector2(0, 1), Vector2.zero, new Vector2(6, 0));
            AddImage(barRed, null, AccertTheme.RacingRed);
            var titleTxt = AddText("TitleText", tagRt, title, assets.fontDisplayItalic, 24f, AccertTheme.TextPrimary, TextAlignmentOptions.MidlineLeft);
            titleTxt.rectTransform.offsetMin = new Vector2(20, 0);
            titleTxt.characterSpacing = 4f;

            // Right subtitle / status
            var subRt = CreateRect("SubtitleContainer", bar, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(530, -20), new Vector2(0, 20));
            subtitleText = AddText("SubtitleText", subRt, subtitle, assets.fontMono, 14f, AccertTheme.TextSecondary, TextAlignmentOptions.MidlineRight);

            // Hairline divider
            var divRt = CreateRect("Divider", bar, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 0), new Vector2(0, 2));
            AddImage(divRt, null, AccertTheme.Divider);

            return bar;
        }

        public static ScrollRect CreateVerticalScroll(string name, Transform parent, AccertUIAssets assets, out RectTransform content)
        {
            var srRt = StretchFull(name, parent);
            var sr = srRt.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 28f;
            sr.movementType = ScrollRect.MovementType.Clamped;

            var vp = StretchFull("Viewport", srRt);
            vp.gameObject.AddComponent<RectMask2D>();
            sr.viewport = vp;

            content = CreateRect("Content", vp, new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, Vector2.zero);
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.padding = new RectOffset(4, 12, 4, 12);
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.content = content;
            return sr;
        }

        public static TMP_InputField CreateInputField(string name, Transform parent, string placeholder, AccertUIAssets assets)
        {
            var rt = CreateRect(name, parent, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -21), new Vector2(0, 21));
            AddImage(rt, assets.panelChamfer, AccertTheme.ObsidianBg, Image.Type.Sliced, raycast: true);

            var textArea = CreateRect("TextArea", rt, Vector2.zero, Vector2.one, new Vector2(14, 4), new Vector2(-14, -4));
            textArea.gameObject.AddComponent<RectMask2D>();

            var ph = AddText("Placeholder", textArea, placeholder, assets.fontBodyRegular, 15f, AccertTheme.TextMuted, TextAlignmentOptions.MidlineLeft);
            var txt = AddText("Text", textArea, "", assets.fontBodySemiBold, 15f, AccertTheme.TextPrimary, TextAlignmentOptions.MidlineLeft);

            var input = rt.gameObject.AddComponent<TMP_InputField>();
            input.textViewport = textArea;
            input.textComponent = txt;
            input.placeholder = ph;
            input.caretColor = AccertTheme.RacingRed;
            input.selectionColor = AccertTheme.WithAlpha(AccertTheme.RacingRed, 0.35f);
            return input;
        }
    }
}
