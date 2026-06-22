using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// Pop Dash — Neon Crystal visual theme
    /// Midnight ocean gradient + glass UI + luminous gem blocks
    /// </summary>
    public static class GameTheme
    {
        public enum BlockPalette
        {
            Neon,
            Macaron
        }

        public static BlockPalette ActiveBlockPalette = BlockPalette.Neon;
        public static bool UseLightBackground = false;

        // ── Neon Crystal background ───────────────────────
        public const string GradientCenterHex = "#0F172A";
        public const string GradientEdgeHex   = "#1E1B4B";
        public const string BackgroundDarkHex = GradientCenterHex;
        public const string BackgroundLightHex = "#F5F5F7";

        public static readonly Color GradientCenter = Hex(GradientCenterHex);
        public static readonly Color GradientEdge   = Hex(GradientEdgeHex);
        public static readonly Color BackgroundDark  = GradientCenter;
        public static readonly Color BackgroundLight = Hex(BackgroundLightHex);

        // ── Brand / glass UI ──────────────────────────────
        public const string PrimaryHex   = "#7B61FF";
        public const string SecondaryHex = "#2C2C2E";
        public const string SecondaryLightHex = "#E5E5EA";

        public static readonly Color Primary        = Hex(PrimaryHex);
        public static readonly Color Secondary      = Hex(SecondaryHex);
        public static readonly Color SecondaryLight = Hex(SecondaryLightHex);

        public static readonly Color GlassFill   = new Color(1f, 1f, 1f, 0.15f);
        public static readonly Color GlassBorder = new Color(1f, 1f, 1f, 0.35f);
        public static readonly Color ButtonGradientStart = Hex("#7B61FF");
        public static readonly Color ButtonGradientEnd   = Hex("#5A4BFF");
        public static readonly Color ButtonEdgeGlow      = new Color(1f, 1f, 1f, 0.42f);

        public static readonly Color ModalPanelFill      = Hex("#252532");
        public static readonly Color ModalPanelBorder    = new Color(1f, 1f, 1f, 0.1f);
        public static readonly Color ModalDimActionFill  = new Color(0f, 0f, 0f, 0.55f);
        public static readonly Color ModalDimActionBorder = new Color(1f, 1f, 1f, 0.12f);
        public static readonly Color ModalSecondaryFill  = Hex("#252532");
        public static readonly Color ModalSecondaryBorder = new Color(1f, 1f, 1f, 0.22f);

        // ── Gem block colors ──────────────────────────────
        public const string NeonPinkHex   = "#FF2D95";
        public const string NeonBlueHex   = "#00C2FF";
        public const string NeonYellowHex = "#FFE135";
        public const string NeonGreenHex  = "#00F5A0";

        public static readonly Color NeonPink   = Hex(NeonPinkHex);
        public static readonly Color NeonBlue   = Hex(NeonBlueHex);
        public static readonly Color NeonYellow = Hex(NeonYellowHex);
        public static readonly Color NeonGreen  = Hex(NeonGreenHex);

        public const string MacaronPinkHex   = "#FFB7C5";
        public const string MacaronBlueHex   = "#A2D2FF";
        public const string MacaronYellowHex = "#FFF1A8";
        public const string MacaronGreenHex  = "#B5EAD7";

        public static readonly Color MacaronPink   = Hex(MacaronPinkHex);
        public static readonly Color MacaronBlue   = Hex(MacaronBlueHex);
        public static readonly Color MacaronYellow = Hex(MacaronYellowHex);
        public static readonly Color MacaronGreen  = Hex(MacaronGreenHex);

        // ── Typography ────────────────────────────────────
        public static readonly Color TextPrimary   = Hex("#FFFFFF");
        public static readonly Color TextSecondary = Hex("#C4B5FD");
        public static readonly Color MenuHintText   = Hex("#C0C0C0");
        public static readonly Color SettingsTitleText = Primary;
        public static readonly Color GameOverSecondaryFill   = new Color(1f, 1f, 1f, 0.2f);
        public static readonly Color GameOverSecondaryBorder = new Color(1f, 1f, 1f, 0.45f);
        public static readonly Color PrivacyPolicyText = new Color(0.533f, 0.533f, 0.533f, 0.85f);
        public static readonly Color TextOnLight   = Hex("#1C1C1E");
        public static readonly Color AccentWarm    = Hex("#FF6B6B");
        public static readonly Color AccentSuccess = Hex("#34C759");
        public static readonly Color ToastGold     = Hex("#FFD60A");
        public static readonly Color Overlay       = new Color(0.04f, 0.06f, 0.14f, 0.82f);
        public static readonly Color SettingsDimmer  = new Color(0f, 0f, 0f, 0.85f);
        public static readonly Color SettingsCardTint = new Color(1f, 1f, 1f, 1f);

        public const float ModalCornerRadius = 16f;

        public static Color Background => UseLightBackground ? BackgroundLight : BackgroundDark;
        public static Color Panel => UseLightBackground ? SecondaryLight : Secondary;
        public static Color BodyText => UseLightBackground ? TextOnLight : TextPrimary;
        public static Color MutedText => UseLightBackground ? Hex("#636366") : TextSecondary;

        public static Color[] ActiveBlockColors => ActiveBlockPalette == BlockPalette.Macaron
            ? new[] { MacaronPink, MacaronBlue, MacaronYellow, MacaronGreen }
            : new[] { NeonPink, NeonBlue, NeonYellow, NeonGreen };

        public static string[] ActiveBlockHexCodes => ActiveBlockPalette == BlockPalette.Macaron
            ? new[] { MacaronPinkHex, MacaronBlueHex, MacaronYellowHex, MacaronGreenHex }
            : new[] { NeonPinkHex, NeonBlueHex, NeonYellowHex, NeonGreenHex };

        public static void ApplyCameraBackground(Camera camera)
        {
            if (camera == null)
                return;

            camera.backgroundColor = GradientCenter;
        }

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return color;
        }
    }
}
