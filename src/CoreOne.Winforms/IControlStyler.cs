namespace CoreOne.Winforms;

/// <summary>
/// Priority-ordered styler interface for applying an ITheme to WinForms controls.
/// Higher priority stylers run first (e.g., 100+ for custom controls, 50 for standard inputs, 0 for containers).
/// </summary>
public interface IControlStyler
{
    int Priority => 0;

    bool CanHandle(Control control);

    void Apply(ThemeApplyRequest request);
}
