namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class CheckBoxStyler : ControlStyler<CheckBox>
{
    public override int Priority => 50;

    protected override void OnApply(CheckBox control, ITheme theme)
    {
        control.BackColor = Color.Transparent;
        control.ForeColor = theme.Palette.TextPrimary;
        control.Font = theme.Typography.Body;

        if (theme.UseSystemRendering)
        {
            control.FlatStyle = FlatStyle.Standard;
            return;
        }

        control.FlatStyle = FlatStyle.Flat;
        control.FlatAppearance.BorderColor = theme.Palette.BorderHairline;
        control.FlatAppearance.CheckedBackColor = theme.Palette.AccentPrimary;
        control.FlatAppearance.MouseOverBackColor = theme.Palette.SubtleBg;
        control.FlatAppearance.MouseDownBackColor = theme.Palette.ActiveFill;
    }
}
