using CoreOne.Winforms.Controls;

namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class RatingControlStyler : ControlStyler<RatingControl>
{
    public override int Priority => 100;

    protected override void OnApply(RatingControl control, ITheme theme)
    {
        control.BackColor = theme.Palette.CanvasBg;
        control.FillColor = theme.Palette.Warning;
        control.HoverColor = theme.Palette.AccentPrimary;
        control.EmptyColor = theme.Palette.BorderHairline;
    }
}
