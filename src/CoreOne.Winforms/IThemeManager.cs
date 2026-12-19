using CoreOne.Reactive;

namespace CoreOne.Winforms;

/// <summary>
/// Manages the active UI theme, applies theme styles through IControlStyler chains,
/// and broadcasts live theme updates to bound controls.
/// </summary>
public interface IThemeManager
{
    ITheme Current { get; }

    BehaviorSubject<ITheme> ThemeChanged { get; }

    IResult SetTheme(ITheme theme);

    IResult SetTheme(ThemePreset preset);

    IResult ApplyTheme(Control root);

    IDisposable BindTheme(Control root);
}
