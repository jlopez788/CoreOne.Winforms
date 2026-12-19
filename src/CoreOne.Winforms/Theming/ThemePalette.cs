namespace CoreOne.Winforms.Theming;

/// <summary>
/// Semantic color palette following a 60/30/10 surface, structural chrome, and accent hierarchy.
/// </summary>
public sealed record ThemePalette
{
    public Color CanvasBg { get; init; } = Color.FromArgb(244, 246, 251);
    public Color SurfaceBg { get; init; } = Color.White;
    public Color SubtleBg { get; init; } = Color.FromArgb(236, 242, 252);
    public Color HeaderBg { get; init; } = Color.FromArgb(234, 240, 250);
    public Color ActiveFill { get; init; } = Color.FromArgb(224, 235, 255);
    public Color BorderHairline { get; init; } = Color.FromArgb(212, 222, 238);
    public Color BorderFocus { get; init; } = Color.FromArgb(37, 99, 235);
    public Color TextPrimary { get; init; } = Color.FromArgb(15, 23, 42);
    public Color TextMuted { get; init; } = Color.FromArgb(71, 85, 105);
    public Color TextOnAccent { get; init; } = Color.White;
    public Color AccentPrimary { get; init; } = Color.FromArgb(37, 99, 235);
    public Color AccentHover { get; init; } = Color.FromArgb(29, 78, 216);
    public Color Success { get; init; } = Color.FromArgb(5, 150, 105);
    public Color Warning { get; init; } = Color.FromArgb(180, 83, 9);
    public Color Danger { get; init; } = Color.FromArgb(220, 38, 38);
    public Color DisabledBg { get; init; } = Color.FromArgb(226, 232, 240);
    public Color DisabledText { get; init; } = Color.FromArgb(148, 163, 184);
}
