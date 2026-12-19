namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class ButtonStyler : ControlStyler<Button>
{
    public override int Priority => 50;

    protected override void OnApply(Button control, ITheme theme)
    {
        control.Font = theme.Typography.Body;
        control.Cursor = Cursors.Hand;

        if (theme.UseSystemRendering)
        {
            control.FlatStyle = FlatStyle.Standard;
            control.UseVisualStyleBackColor = true;
            control.ForeColor = theme.Palette.TextPrimary;
            return;
        }

        control.FlatStyle = FlatStyle.Flat;
        control.BackColor = theme.Palette.SurfaceBg;
        control.ForeColor = theme.Palette.TextPrimary;
        control.FlatAppearance.BorderSize = theme.Metrics.InputBorderSize;
        control.FlatAppearance.BorderColor = theme.Palette.BorderHairline;
        control.FlatAppearance.MouseOverBackColor = theme.Palette.SubtleBg;
        control.FlatAppearance.MouseDownBackColor = theme.Palette.ActiveFill;
    }
}
