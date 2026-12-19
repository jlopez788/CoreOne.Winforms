namespace CoreOne.Winforms.Theming;

/// <summary>
/// Spacing, sizing, and border geometry tokens for a theme.
/// </summary>
public sealed record ThemeMetrics
{
    public int BorderRadius { get; init; } = 6;
    public int ControlHeight { get; init; } = 28;
    public int LabelHeight { get; init; } = 20;
    public Padding GridPadding { get; init; } = new(10);
    public Padding CardPadding { get; init; } = new(8, 6, 8, 6);
    public int InputBorderSize { get; init; } = 1;
}
