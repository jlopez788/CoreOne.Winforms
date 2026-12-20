using CoreOne.Winforms.Controls;

namespace CoreOne.Winforms.Services.ControlStylers;

/// <summary>
/// Styles <see cref="AcrylicControl"/> instances from the active <see cref="ITheme"/> while preserving
/// <see cref="Color.Black"/> as <see cref="Control.BackColor"/> whenever DWM Acrylic is active.
/// </summary>
public sealed class AcrylicSurfaceStyler : ControlStyler<AcrylicControl>
{
    public override int Priority => 100;

    protected override void OnApply(AcrylicControl control, ITheme theme)
    {
        control.FallbackBackColor = theme.Palette.SurfaceBg;
        control.ForeColor = theme.Palette.TextPrimary;
        control.Font = theme.Typography.Body;

        if (control.IsAcrylicEnabled && control.BackColor != Color.Black)
        {
            control.BackColor = Color.Black;
        }
    }
}
