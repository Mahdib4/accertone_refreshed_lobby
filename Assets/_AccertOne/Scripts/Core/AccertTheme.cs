using UnityEngine;

namespace AccertOne.Core
{
    public static class AccertTheme
    {
        // Primary Motorsport Color Palette
        public static readonly Color ObsidianBg = Hex(0x101214);
        public static readonly Color CharcoalSurface = Hex(0x1B1D20);
        public static readonly Color CharcoalElevated = Hex(0x23262B);
        public static readonly Color Gunmetal = Hex(0x303338);
        public static readonly Color WarmSteel = Hex(0x4D5158);
        public static readonly Color Divider = Hex(0x2B2E33);

        public static readonly Color TextPrimary = Hex(0xF2F2F0);
        public static readonly Color TextSecondary = Hex(0xA5A7AA);
        public static readonly Color TextMuted = Hex(0x6E7176);

        public static readonly Color RacingRed = Hex(0xC62832);
        public static readonly Color RacingRedHover = Hex(0xDB343F);
        public static readonly Color DeepBurgundy = Hex(0x801D27);

        public static readonly Color StatusReady = Hex(0x3DA66B);
        public static readonly Color StatusWarning = Hex(0xD69A32);
        public static readonly Color StatusOffline = Hex(0x8A8D93);

        public static Color WithAlpha(Color c, float alpha)
        {
            return new Color(c.r, c.g, c.b, alpha);
        }

        private static Color Hex(uint rgb)
        {
            float r = ((rgb >> 16) & 0xFF) / 255f;
            float g = ((rgb >> 8) & 0xFF) / 255f;
            float b = (rgb & 0xFF) / 255f;
            return new Color(r, g, b, 1f);
        }
    }
}
