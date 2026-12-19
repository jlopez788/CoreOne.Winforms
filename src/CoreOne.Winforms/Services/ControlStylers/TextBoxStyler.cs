using System.Runtime.CompilerServices;

namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class TextBoxStyler : ControlStyler<TextBox>
{
    private sealed class ThemeHolder(ITheme theme)
    {
        public ITheme Theme { get; set; } = theme;
    }

    private static readonly ConditionalWeakTable<TextBox, ThemeHolder> StyledTextBoxes = [];

    public override int Priority => 50;

    protected override void OnApply(TextBox control, ITheme theme)
    {
        control.Font = theme.Typography.Body;
        control.BorderStyle = theme.UseSystemRendering ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;

        if (StyledTextBoxes.TryGetValue(control, out var holder))
        {
            holder.Theme = theme;
        }
        else
        {
            holder = new ThemeHolder(theme);
            StyledTextBoxes.Add(control, holder);
            control.EnabledChanged += OnStateChanged;
            control.ReadOnlyChanged += OnStateChanged;
            control.Disposed += OnDisposed;
        }

        ApplyColors(control, theme);
    }

    private static void ApplyColors(TextBox control, ITheme theme)
    {
        var isEditable = control.Enabled && !control.ReadOnly;
        control.BackColor = isEditable ? theme.Palette.SurfaceBg : theme.Palette.DisabledBg;
        control.ForeColor = isEditable ? theme.Palette.TextPrimary : theme.Palette.DisabledText;
    }

    private static void OnStateChanged(object? sender, EventArgs e)
    {
        if (sender is TextBox textBox && !textBox.IsDisposed && StyledTextBoxes.TryGetValue(textBox, out var holder))
        {
            ApplyColors(textBox, holder.Theme);
        }
    }

    private static void OnDisposed(object? sender, EventArgs e)
    {
        if (sender is TextBox textBox)
        {
            textBox.EnabledChanged -= OnStateChanged;
            textBox.ReadOnlyChanged -= OnStateChanged;
            textBox.Disposed -= OnDisposed;
        }
    }
}
