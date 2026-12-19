using System.Runtime.CompilerServices;

namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class NumericUpDownStyler : ControlStyler<NumericUpDown>
{
    private sealed class NumericHooks(ControlThemeHook outer, ControlThemeHook? spinButtons)
    {
        public ControlThemeHook Outer { get; } = outer;
        public ControlThemeHook? SpinButtons { get; } = spinButtons;

        public void UpdateTheme(ITheme theme)
        {
            Outer.Theme = theme;
            if (SpinButtons is not null)
            {
                SpinButtons.Theme = theme;
            }
        }
    }

    private static readonly ConditionalWeakTable<NumericUpDown, NumericHooks> Hooks = [];

    public override int Priority => 50;

    protected override void OnApply(NumericUpDown control, ITheme theme)
    {
        control.BackColor = control.Enabled ? theme.Palette.SurfaceBg : theme.Palette.DisabledBg;
        control.ForeColor = control.Enabled ? theme.Palette.TextPrimary : theme.Palette.DisabledText;
        control.Font = theme.Typography.Body;
        control.BorderStyle = theme.UseSystemRendering ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;

        if (Hooks.TryGetValue(control, out var hooks))
        {
            hooks.UpdateTheme(theme);
        }
        else
        {
            var outerHook = new ControlThemeHook(control, theme, PaintOuterBorder);
            ControlThemeHook? spinHook = control.Controls.Count > 0
                ? new ControlThemeHook(control.Controls[0], theme, PaintSpinButtons)
                : null;
            Hooks.Add(control, new NumericHooks(outerHook, spinHook));
            control.EnabledChanged += OnEnabledChanged;
            control.Disposed += OnDisposed;
        }

        control.Invalidate(true);
    }

    private static void OnEnabledChanged(object? sender, EventArgs e)
    {
        if (sender is NumericUpDown numeric && !numeric.IsDisposed && Hooks.TryGetValue(numeric, out var hooks))
        {
            var theme = hooks.Outer.Theme;
            numeric.BackColor = numeric.Enabled ? theme.Palette.SurfaceBg : theme.Palette.DisabledBg;
            numeric.ForeColor = numeric.Enabled ? theme.Palette.TextPrimary : theme.Palette.DisabledText;
            numeric.Invalidate(true);
        }
    }

    private static void OnDisposed(object? sender, EventArgs e)
    {
        if (sender is NumericUpDown numeric)
        {
            numeric.EnabledChanged -= OnEnabledChanged;
            numeric.Disposed -= OnDisposed;
        }
    }

    private static void PaintOuterBorder(Control target, ITheme theme)
    {
        using var g = Graphics.FromHwnd(target.Handle);
        var borderColor = target.Focused ? theme.Palette.BorderFocus : theme.Palette.BorderHairline;
        using var borderPen = new Pen(borderColor, 1f);
        g.DrawRectangle(borderPen, 0, 0, target.Width - 1, target.Height - 1);
    }

    private static void PaintSpinButtons(Control target, ITheme theme)
    {
        using var g = Graphics.FromHwnd(target.Handle);
        var fullRect = new Rectangle(0, 0, target.Width, target.Height);
        var midY = target.Height / 2;

        using var bgBrush = new SolidBrush(theme.Palette.SubtleBg);
        g.FillRectangle(bgBrush, fullRect);

        using var linePen = new Pen(theme.Palette.BorderHairline, 1f);
        g.DrawLine(linePen, 0, 0, 0, target.Height);
        g.DrawLine(linePen, 0, midY, target.Width, midY);

        var arrowColor = target.Enabled ? theme.Palette.TextPrimary : theme.Palette.DisabledText;
        var upRect = new Rectangle(1, 0, Math.Max(1, target.Width - 1), Math.Max(1, midY));
        var downRect = new Rectangle(1, midY, Math.Max(1, target.Width - 1), Math.Max(1, target.Height - midY));

        ControlThemeHook.DrawArrowUp(g, upRect, arrowColor);
        ControlThemeHook.DrawSmallArrowDown(g, downRect, arrowColor);
    }
}
