using CoreOne.Lookups;
using CoreOne.Winforms.Theming;

namespace SimpleFormExample;

/// <summary>
/// Polymorphic registry of built-in and custom sample themes for toggling in the demo form.
/// </summary>
public sealed class SampleTheme : LookupType<SampleTheme>
{
    private readonly Func<ITheme> Factory;

    public static readonly SampleTheme ModernLight = new("light", "Modern Light", ThemePreset.Light.CreateTheme);
    public static readonly SampleTheme ModernDark = new("dark", "Modern Dark", ThemePreset.Dark.CreateTheme);
    public static readonly SampleTheme Dracula = new("dracula", "Dracula", CreateDracula);
    public static readonly SampleTheme SystemDefault = new("system", "System Default", ThemePreset.System.CreateTheme);
    public static readonly SampleTheme OceanIndigo = new("ocean-indigo", "Ocean Indigo", CreateOceanIndigo);
    public static readonly SampleTheme ForestEmerald = new("forest-emerald", "Forest Emerald", CreateForestEmerald);
    public static readonly SampleTheme MidnightRose = new("midnight-rose", "Midnight Rose", CreateMidnightRose);

    public static IReadOnlyList<SampleTheme> All { get; } = [
        ModernLight,
        ModernDark,
        Dracula,
        OceanIndigo,
        ForestEmerald,
        MidnightRose,
        SystemDefault
    ];

    private SampleTheme(string code, string description, Func<ITheme> factory) : base(code, description) =>
        Factory = factory;

    public ITheme CreateTheme() => Factory.Invoke();

    public override string ToString() => Description ?? Code;

    private static ITheme CreateOceanIndigo() => new AppTheme("Ocean Indigo", new ThemePalette {
        CanvasBg = Color.FromArgb(241, 245, 253),
        SurfaceBg = Color.White,
        SubtleBg = Color.FromArgb(232, 237, 252),
        HeaderBg = Color.FromArgb(224, 231, 255),
        ActiveFill = Color.FromArgb(215, 224, 255),
        BorderHairline = Color.FromArgb(199, 210, 244),
        BorderFocus = Color.FromArgb(79, 70, 229),
        TextPrimary = Color.FromArgb(23, 30, 56),
        TextMuted = Color.FromArgb(88, 99, 134),
        TextOnAccent = Color.White,
        AccentPrimary = Color.FromArgb(79, 70, 229),
        AccentHover = Color.FromArgb(67, 56, 202),
        Success = Color.FromArgb(5, 150, 105),
        Warning = Color.FromArgb(217, 119, 6),
        Danger = Color.FromArgb(220, 38, 38),
        DisabledBg = Color.FromArgb(226, 232, 240),
        DisabledText = Color.FromArgb(148, 163, 184)
    });

    private static ITheme CreateForestEmerald() => new AppTheme("Forest Emerald", new ThemePalette {
        CanvasBg = Color.FromArgb(240, 247, 244),
        SurfaceBg = Color.White,
        SubtleBg = Color.FromArgb(225, 243, 235),
        HeaderBg = Color.FromArgb(214, 239, 228),
        ActiveFill = Color.FromArgb(202, 235, 220),
        BorderHairline = Color.FromArgb(189, 221, 206),
        BorderFocus = Color.FromArgb(5, 150, 105),
        TextPrimary = Color.FromArgb(17, 42, 34),
        TextMuted = Color.FromArgb(74, 107, 96),
        TextOnAccent = Color.White,
        AccentPrimary = Color.FromArgb(5, 150, 105),
        AccentHover = Color.FromArgb(4, 120, 87),
        Success = Color.FromArgb(16, 185, 129),
        Warning = Color.FromArgb(180, 83, 9),
        Danger = Color.FromArgb(220, 38, 38),
        DisabledBg = Color.FromArgb(223, 235, 230),
        DisabledText = Color.FromArgb(138, 166, 156)
    });

    private static ITheme CreateDracula() => new AppTheme("Dracula", new ThemePalette {
        CanvasBg = Color.FromArgb(40, 42, 54),        // #282A36 Background
        SurfaceBg = Color.FromArgb(64, 68, 88),       // #404458 Elevated surface
        SubtleBg = Color.FromArgb(74, 78, 100),       // #4A4E64 Current Line
        HeaderBg = Color.FromArgb(33, 34, 44),        // #21222C Darker chrome
        ActiveFill = Color.FromArgb(68, 71, 90),      // #44475A Selection
        BorderHairline = Color.FromArgb(84, 88, 112), // #545870 Border
        BorderFocus = Color.FromArgb(255, 121, 198),  // #FF79C6 Pink focus
        TextPrimary = Color.FromArgb(248, 248, 242),  // #F8F8F2 Foreground
        TextMuted = Color.FromArgb(98, 114, 164),     // #6272A4 Comment
        TextOnAccent = Color.FromArgb(40, 42, 54),    // Dark text on bright purple
        AccentPrimary = Color.FromArgb(189, 147, 249),// #BD93F9 Purple
        AccentHover = Color.FromArgb(255, 121, 198),  // #FF79C6 Pink hover
        Success = Color.FromArgb(80, 250, 123),       // #50FA7B Green
        Warning = Color.FromArgb(255, 184, 108),      // #FFB86C Orange
        Danger = Color.FromArgb(255, 85, 85),         // #FF5555 Red
        DisabledBg = Color.FromArgb(24, 25, 34),      // #181922 Recessed disabled surface
        DisabledText = Color.FromArgb(98, 114, 164)
    }) {
        IsDark = true
    };

    private static ITheme CreateMidnightRose() => new AppTheme("Midnight Rose", new ThemePalette {
        CanvasBg = Color.FromArgb(24, 18, 33),
        SurfaceBg = Color.FromArgb(54, 42, 74),
        SubtleBg = Color.FromArgb(64, 50, 86),
        HeaderBg = Color.FromArgb(31, 24, 42),
        ActiveFill = Color.FromArgb(74, 37, 68),
        BorderHairline = Color.FromArgb(90, 72, 116),
        BorderFocus = Color.FromArgb(236, 72, 153),
        TextPrimary = Color.FromArgb(248, 244, 252),
        TextMuted = Color.FromArgb(176, 161, 196),
        TextOnAccent = Color.White,
        AccentPrimary = Color.FromArgb(236, 72, 153),
        AccentHover = Color.FromArgb(219, 39, 119),
        Success = Color.FromArgb(52, 211, 153),
        Warning = Color.FromArgb(251, 191, 36),
        Danger = Color.FromArgb(248, 113, 113),
        DisabledBg = Color.FromArgb(15, 11, 22),
        DisabledText = Color.FromArgb(124, 110, 145)
    }) {
        IsDark = true
    };
}
