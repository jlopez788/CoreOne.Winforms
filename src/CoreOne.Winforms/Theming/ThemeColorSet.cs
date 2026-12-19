namespace CoreOne.Winforms.Theming;

/// <summary>
/// Resolved semantic color set for a control state (background, foreground, hover background, and border).
/// </summary>
public sealed record ThemeColorSet(Color BackColor, Color ForeColor, Color HoverBackColor, Color BorderColor);
