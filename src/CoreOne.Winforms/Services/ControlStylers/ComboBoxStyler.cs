using CoreOne.Winforms.Native;
using System.Runtime.CompilerServices;

namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class ComboBoxStyler : ControlStyler<ComboBox>
{
    private static readonly ConditionalWeakTable<ComboBox, ControlThemeHook> Hooks = [];

    public override int Priority => 50;

    protected override void OnApply(ComboBox control, ITheme theme)
    {
        control.BackColor = control.Enabled ? theme.Palette.SurfaceBg : theme.Palette.DisabledBg;
        control.ForeColor = control.Enabled ? theme.Palette.TextPrimary : theme.Palette.DisabledText;
        control.Font = theme.Typography.Body;
        control.FlatStyle = theme.UseSystemRendering ? FlatStyle.Standard : FlatStyle.Flat;

        if (Hooks.TryGetValue(control, out var hook))
        {
            hook.Theme = theme;
        }
        else
        {
            hook = new ControlThemeHook(control, theme, PaintComboBox);
            Hooks.Add(control, hook);
            control.EnabledChanged += OnEnabledChanged;
            control.Disposed += OnDisposed;
        }

        ApplyNativeTheme(control, theme);
        control.Invalidate();
    }

    private static void OnEnabledChanged(object? sender, EventArgs e)
    {
        if (sender is ComboBox combo && !combo.IsDisposed && Hooks.TryGetValue(combo, out var hook))
        {
            combo.BackColor = combo.Enabled ? hook.Theme.Palette.SurfaceBg : hook.Theme.Palette.DisabledBg;
            combo.ForeColor = combo.Enabled ? hook.Theme.Palette.TextPrimary : hook.Theme.Palette.DisabledText;
            combo.Invalidate();
        }
    }

    private static void OnDisposed(object? sender, EventArgs e)
    {
        if (sender is ComboBox combo)
        {
            combo.EnabledChanged -= OnEnabledChanged;
            combo.Disposed -= OnDisposed;
        }
    }

    private static void ApplyNativeTheme(ComboBox control, ITheme theme)
    {
        if (!control.IsHandleCreated)
            return;

        var subApp = theme.UseSystemRendering ? "Explorer" : (theme.IsDark ? "DarkMode_CFD" : "Explorer");
        _ = WindowsApi.SetWindowTheme(control.Handle, subApp, null);
    }

    private static void PaintComboBox(Control target, ITheme theme)
    {
        using var g = Graphics.FromHwnd(target.Handle);
        var buttonWidth = SystemInformation.VerticalScrollBarWidth;
        var buttonRect = new Rectangle(target.Width - buttonWidth - 1, 1, buttonWidth, Math.Max(1, target.Height - 2));

        using var buttonBrush = new SolidBrush(theme.Palette.SubtleBg);
        g.FillRectangle(buttonBrush, buttonRect);

        using var dividerPen = new Pen(theme.Palette.BorderHairline, 1f);
        g.DrawLine(dividerPen, buttonRect.Left, 1, buttonRect.Left, target.Height - 2);

        var arrowColor = target.Enabled ? theme.Palette.TextPrimary : theme.Palette.DisabledText;
        ControlThemeHook.DrawArrowDown(g, buttonRect, arrowColor);

        var borderColor = target.Focused ? theme.Palette.BorderFocus : theme.Palette.BorderHairline;
        using var borderPen = new Pen(borderColor, 1f);
        g.DrawRectangle(borderPen, 0, 0, target.Width - 1, target.Height - 1);
    }
}
