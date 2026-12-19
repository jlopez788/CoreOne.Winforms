using CoreOne.Winforms.Controls;

namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class OButtonStyler : ControlStyler<OButton>
{
    public override int Priority => 100;

    protected override void OnApply(OButton control, ITheme theme)
    {
        control.ApplyTheme(theme);
    }
}
