namespace CoreOne.Winforms.Theming;

/// <summary>
/// Concrete composable theme implementation used by built-in presets and custom consumer themes.
/// </summary>
public sealed class AppTheme(string name, ThemePalette palette) : ITheme
{
    public string Name { get; } = name;
    public bool IsDark { get; init; }
    public bool UseSystemRendering { get; init; }
    public ThemePalette Palette { get; } = palette;
    public ThemeMetrics Metrics { get; init; } = new();
    public ThemeTypography Typography { get; init; } = new();
}
