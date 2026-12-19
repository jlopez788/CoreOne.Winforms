namespace CoreOne.Winforms.Theming;

/// <summary>
/// Contract defining visual tokens (palette, metrics, typography) for theming WinForms controls.
/// </summary>
public interface ITheme
{
    string Name { get; }
    bool IsDark { get; }
    bool UseSystemRendering { get; }
    ThemePalette Palette { get; }
    ThemeMetrics Metrics { get; }
    ThemeTypography Typography { get; }
}
