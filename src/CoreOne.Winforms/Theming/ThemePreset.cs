using CoreOne.Lookups;

namespace CoreOne.Winforms.Theming;

/// <summary>
/// Built-in polymorphic theme presets using LookupType instead of enum switches.
/// </summary>
public sealed class ThemePreset : LookupType<ThemePreset>
{
    private readonly Func<ITheme> Factory;

    public static readonly ThemePreset Light = new("light", "Modern Light", CreateLightTheme);
    public static readonly ThemePreset Dark = new("dark", "Modern Dark", CreateDarkTheme);
    public static readonly ThemePreset System = new("system", "System Default", CreateSystemTheme);

    public static IReadOnlyList<ThemePreset> All { get; } = [Light, Dark, System];

    private ThemePreset(string code, string description, Func<ITheme> factory) : base(code, description) =>
        Factory = factory;

    /// <summary>
    /// Creates an ITheme instance configured for this preset.
    /// </summary>
    public ITheme CreateTheme() => Factory.Invoke();

    /// <summary>
    /// Parses a preset by code (case-insensitive), returning null when not found.
    /// </summary>
    public static ThemePreset? Parse(string? code) =>
        string.IsNullOrWhiteSpace(code)
            ? null
            : All.FirstOrDefault(p => p.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));

    private static AppTheme CreateLightTheme() => new("Modern Light", new ThemePalette());

    private static AppTheme CreateDarkTheme() => new("Modern Dark", new ThemePalette {
        CanvasBg = Color.FromArgb(18, 24, 38),
        SurfaceBg = Color.FromArgb(42, 56, 82),
        SubtleBg = Color.FromArgb(52, 68, 98),
        HeaderBg = Color.FromArgb(22, 30, 49),
        ActiveFill = Color.FromArgb(30, 58, 95),
        BorderHairline = Color.FromArgb(64, 82, 112),
        BorderFocus = Color.FromArgb(56, 189, 248),
        TextPrimary = Color.FromArgb(241, 245, 249),
        TextMuted = Color.FromArgb(148, 163, 184),
        TextOnAccent = Color.White,
        AccentPrimary = Color.FromArgb(59, 130, 246),
        AccentHover = Color.FromArgb(37, 99, 235),
        Success = Color.FromArgb(16, 185, 129),
        Warning = Color.FromArgb(245, 158, 11),
        Danger = Color.FromArgb(239, 68, 68),
        DisabledBg = Color.FromArgb(12, 16, 26),
        DisabledText = Color.FromArgb(100, 116, 139)
    }) {
        IsDark = true
    };

    private static AppTheme CreateSystemTheme() => new("System Default", new ThemePalette {
        CanvasBg = SystemColors.Control,
        SurfaceBg = SystemColors.Window,
        SubtleBg = SystemColors.ControlLight,
        HeaderBg = SystemColors.Control,
        ActiveFill = SystemColors.Highlight,
        BorderHairline = SystemColors.ControlDark,
        BorderFocus = SystemColors.Highlight,
        TextPrimary = SystemColors.ControlText,
        TextMuted = SystemColors.GrayText,
        TextOnAccent = SystemColors.HighlightText,
        AccentPrimary = SystemColors.Highlight,
        AccentHover = SystemColors.HotTrack,
        Success = Color.FromArgb(25, 135, 84),
        Warning = Color.FromArgb(217, 119, 6),
        Danger = Color.FromArgb(220, 53, 69),
        DisabledBg = SystemColors.Control,
        DisabledText = SystemColors.GrayText
    }) {
        UseSystemRendering = true,
        Metrics = new ThemeMetrics { BorderRadius = 0, ControlHeight = 25 }
    };
}
