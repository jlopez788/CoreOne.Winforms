namespace CoreOne.Winforms.Theming;

/// <summary>
/// Request payload for applying a theme to a specific control.
/// </summary>
public sealed record ThemeApplyRequest(Control Control, ITheme Theme);
