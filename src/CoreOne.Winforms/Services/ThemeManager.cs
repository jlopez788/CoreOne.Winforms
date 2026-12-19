using CoreOne.Reactive;
using CoreOne.Winforms.Services.ControlStylers;

namespace CoreOne.Winforms.Services;

/// <summary>
/// Default reactive theme manager coordinating IControlStyler chains and live theme subscriptions.
/// </summary>
public sealed class ThemeManager : Disposable, IThemeManager
{
    private readonly List<IControlStyler> Stylers;

    public ITheme Current => ThemeChanged.Value!;

    public BehaviorSubject<ITheme> ThemeChanged { get; }

    public ThemeManager(IEnumerable<IControlStyler> stylers, ITheme? initialTheme = null)
    {
        ArgumentNullException.ThrowIfNull(stylers);
        Stylers = [.. stylers.OrderByDescending(p => p.Priority)];
        ThemeChanged = new BehaviorSubject<ITheme>(initialTheme ?? ThemePreset.Light.CreateTheme());
    }

    public IResult SetTheme(ITheme theme)
    {
        if (theme is null)
            return Result.Fail("Theme cannot be null.");

        if (ReferenceEquals(Current, theme))
            return Result.Ok;

        ThemeChanged.OnNext(theme);
        return Result.Ok;
    }

    public IResult SetTheme(ThemePreset preset) =>
        preset is null
            ? Result.Fail("Theme preset cannot be null.")
            : SetTheme(preset.CreateTheme());

    public IResult ApplyTheme(Control root)
    {
        if (root is null)
            return Result.Fail("Control cannot be null.");

        if (root.IsDisposed)
            return Result.Fail("Control is already disposed.");

        return ApplyToTree(root, Current);
    }

    public IDisposable BindTheme(Control root)
    {
        ArgumentNullException.ThrowIfNull(root);

        var token = root.CreateSToken();
        ThemeChanged.Subscribe(theme => {
            if (!root.IsDisposed)
            {
                ApplyToTree(root, theme);
            }
        }, token);

        return token;
    }

    protected override void OnDispose()
    {
        ThemeChanged.Dispose();
        base.OnDispose();
    }

    private IResult ApplyToTree(Control root, ITheme theme)
    {
        return root.CrossThread(() => {
            if (root.IsDisposed)
                return;

            root.SuspendLayout();
            try
            {
                ApplyRecursive(root, theme);
            }
            finally
            {
                root.ResumeLayout(true);
                root.Invalidate(true);
            }
        });
    }

    private void ApplyRecursive(Control control, ITheme theme)
    {
        if (control.IsDisposed)
            return;

        var styler = Stylers.FirstOrDefault(p => p.CanHandle(control));
        styler?.Apply(new ThemeApplyRequest(control, theme));

        if (control is ScrollableControl or TextBoxBase or ListBox or ListView or TreeView)
        {
            ControlThemeHook.ApplyScrollbarTheme(control, theme);
        }

        if (control.ContextMenuStrip is not null)
        {
            ApplyRecursive(control.ContextMenuStrip, theme);
        }

        foreach (Control child in control.Controls)
        {
            ApplyRecursive(child, theme);
        }
    }
}
