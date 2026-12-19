namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class ContainerStyler : IControlStyler
{
    public int Priority => 0;

    public bool CanHandle(Control control) => control is Form or UserControl or Panel;

    public void Apply(ThemeApplyRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var control = request.Control;
        var theme = request.Theme;

        control.BackColor = theme.Palette.CanvasBg;
        control.ForeColor = theme.Palette.TextPrimary;
        control.Font = theme.Typography.Body;
    }
}
