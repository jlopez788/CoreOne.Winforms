namespace CoreOne.Winforms.Services.ControlStylers;

/// <summary>
/// Generic base class for strongly-typed control stylers.
/// </summary>
public abstract class ControlStyler<TControl> : IControlStyler where TControl : Control
{
    public virtual int Priority => 0;

    public virtual bool CanHandle(Control control) => control is TControl;

    public void Apply(ThemeApplyRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Control is TControl typed)
        {
            OnApply(typed, request.Theme);
        }
    }

    protected abstract void OnApply(TControl control, ITheme theme);
}
