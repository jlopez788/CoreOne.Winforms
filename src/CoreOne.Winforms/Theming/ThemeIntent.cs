using CoreOne.Lookups;

namespace CoreOne.Winforms.Theming;

/// <summary>
/// Polymorphic semantic intent for resolving themed control colors without enum switches.
/// </summary>
public sealed class ThemeIntent : LookupType<ThemeIntent>
{
    private readonly Func<ThemePalette, ThemeColorSet> Resolver;

    public static readonly ThemeIntent Default = new("default", "Default", p =>
        new ThemeColorSet(p.SurfaceBg, p.TextPrimary, p.SubtleBg, p.BorderHairline));

    public static readonly ThemeIntent Primary = new("primary", "Primary", p =>
        new ThemeColorSet(p.AccentPrimary, p.TextOnAccent, p.AccentHover, p.AccentPrimary));

    public static readonly ThemeIntent Success = new("success", "Success", p =>
        new ThemeColorSet(p.Success, p.TextOnAccent, p.Success.Darken(0.1f), p.Success));

    public static readonly ThemeIntent Warning = new("warning", "Warning", p =>
        new ThemeColorSet(p.Warning, p.TextOnAccent, p.Warning.Darken(0.1f), p.Warning));

    public static readonly ThemeIntent Danger = new("danger", "Danger", p =>
        new ThemeColorSet(p.Danger, p.TextOnAccent, p.Danger.Darken(0.1f), p.Danger));

    public static readonly ThemeIntent DefaultPrimary = new("default-primary", "Default Primary", p =>
        new ThemeColorSet(p.SurfaceBg, p.AccentPrimary, p.ActiveFill, p.AccentPrimary));

    private static readonly Dictionary<ThemeType, ThemeIntent> TypeMap = new() {
        [ThemeType.Default] = Default,
        [ThemeType.Primary] = Primary,
        [ThemeType.Success] = Success,
        [ThemeType.Warning] = Warning,
        [ThemeType.Danger] = Danger,
        [ThemeType.DefaultPrimary] = DefaultPrimary
    };

    private ThemeIntent(string code, string description, Func<ThemePalette, ThemeColorSet> resolver) : base(code, description) =>
        Resolver = resolver;

    /// <summary>
    /// Resolves semantic colors for this intent from the given theme palette.
    /// </summary>
    public ThemeColorSet Resolve(ThemePalette palette)
    {
        ArgumentNullException.ThrowIfNull(palette);
        return Resolver.Invoke(palette);
    }

    /// <summary>
    /// Maps a legacy ThemeType enum value to its polymorphic ThemeIntent.
    /// </summary>
    public static ThemeIntent FromThemeType(ThemeType themeType) =>
        TypeMap.TryGetValue(themeType, out var intent) ? intent : Default;
}
