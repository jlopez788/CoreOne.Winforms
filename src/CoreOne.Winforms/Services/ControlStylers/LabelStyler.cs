namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class LabelStyler : ControlStyler<Label>
{
    public override int Priority => 40;

    protected override void OnApply(Label control, ITheme theme)
    {
        var isFieldLabel = Equals(control.Tag, ThemeTags.FieldLabel);
        control.BackColor = Color.Transparent;
        control.ForeColor = isFieldLabel ? theme.Palette.TextMuted : theme.Palette.TextPrimary;
        control.Font = isFieldLabel ? theme.Typography.Label : theme.Typography.Body;
    }
}
