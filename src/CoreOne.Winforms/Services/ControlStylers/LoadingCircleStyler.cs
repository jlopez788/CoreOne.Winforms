using CoreOne.Winforms.Controls;

namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class LoadingCircleStyler : ControlStyler<LoadingCircle>
{
    public override int Priority => 100;

    protected override void OnApply(LoadingCircle control, ITheme theme)
    {
        control.Color = theme.Palette.AccentPrimary;
    }
}
