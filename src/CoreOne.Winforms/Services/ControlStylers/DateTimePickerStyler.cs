using CoreOne.Winforms.Native;
using System.Runtime.CompilerServices;

namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class DateTimePickerStyler : ControlStyler<DateTimePicker>
{
    private static readonly ConditionalWeakTable<DateTimePicker, ControlThemeHook> Hooks = [];

    public override int Priority => 50;

    protected override void OnApply(DateTimePicker control, ITheme theme)
    {
        control.Font = theme.Typography.Body;
        control.CalendarFont = theme.Typography.Label;
        control.CalendarMonthBackground = theme.Palette.SurfaceBg;
        control.CalendarForeColor = theme.Palette.TextPrimary;
        control.CalendarTitleBackColor = theme.Palette.AccentPrimary;
        control.CalendarTitleForeColor = theme.Palette.TextOnAccent;
        control.CalendarTrailingForeColor = theme.Palette.TextMuted;

        if (Hooks.TryGetValue(control, out var hook))
        {
            hook.Theme = theme;
        }
        else
        {
            hook = new ControlThemeHook(control, theme, PaintDateTimePicker);
            Hooks.Add(control, hook);
            control.DropDown += OnDropDown;
        }

        control.Invalidate();
    }

    private static void OnDropDown(object? sender, EventArgs e)
    {
        if (sender is not DateTimePicker dtp || !Hooks.TryGetValue(dtp, out var hook) || !dtp.IsHandleCreated)
            return;

        var monthCalHandle = WindowsApi.SendMessagePtr(dtp.Handle, WindowsApi.DTM_GETMONTHCAL, IntPtr.Zero, IntPtr.Zero);
        if (monthCalHandle == IntPtr.Zero)
            return;

        // Disabling XP visual styles on the month-calendar popup allows Win32 to honor Calendar* palette colors.
        if (hook.Theme.UseSystemRendering)
        {
            _ = WindowsApi.SetWindowTheme(monthCalHandle, "Explorer", null);
            return;
        }

        _ = WindowsApi.SetWindowTheme(monthCalHandle, string.Empty, string.Empty);

        // Resize the month calendar and its popup host to MCM_GETMINREQRECT so header and footer are never clipped.
        var minRect = new WindowsApi.RECT();
        if (WindowsApi.SendMessageRect(monthCalHandle, WindowsApi.MCM_GETMINREQRECT, IntPtr.Zero, ref minRect) == IntPtr.Zero)
            return;

        var calWidth = Math.Max(minRect.Width + 6, 180);
        var calHeight = Math.Max(minRect.Height + 6, 160);

        _ = WindowsApi.SetWindowPos(
            monthCalHandle,
            IntPtr.Zero,
            0,
            0,
            calWidth,
            calHeight,
            WindowsApi.SWP_NOZORDER | WindowsApi.SWP_NOACTIVATE | WindowsApi.SWP_FRAMECHANGED);

        var popupHandle = WindowsApi.GetParent(monthCalHandle);
        if (popupHandle != IntPtr.Zero &&
            WindowsApi.GetWindowRect(popupHandle, out var winRect) &&
            WindowsApi.GetClientRect(popupHandle, out var clientRect))
        {
            var borderW = winRect.Width - clientRect.Width;
            var borderH = winRect.Height - clientRect.Height;
            _ = WindowsApi.SetWindowPos(
                popupHandle,
                IntPtr.Zero,
                0,
                0,
                calWidth + borderW,
                calHeight + borderH,
                WindowsApi.SWP_NOMOVE | WindowsApi.SWP_NOZORDER | WindowsApi.SWP_NOACTIVATE | WindowsApi.SWP_FRAMECHANGED);
        }
    }

    private static void PaintDateTimePicker(Control target, ITheme theme)
    {
        if (target is not DateTimePicker dtp)
            return;

        using var g = Graphics.FromHwnd(dtp.Handle);
        var bgColor = dtp.Enabled ? theme.Palette.SurfaceBg : theme.Palette.DisabledBg;
        var fgColor = dtp.Enabled ? theme.Palette.TextPrimary : theme.Palette.DisabledText;
        var buttonWidth = 24;

        using var bgBrush = new SolidBrush(bgColor);
        g.FillRectangle(bgBrush, 0, 0, dtp.Width, dtp.Height);

        var textRect = new Rectangle(6, 0, Math.Max(1, dtp.Width - buttonWidth - 8), dtp.Height);
        TextRenderer.DrawText(
            g,
            dtp.Text,
            dtp.Font,
            textRect,
            fgColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        var buttonRect = new Rectangle(dtp.Width - buttonWidth - 1, 1, buttonWidth, Math.Max(1, dtp.Height - 2));
        using var buttonBrush = new SolidBrush(theme.Palette.SubtleBg);
        g.FillRectangle(buttonBrush, buttonRect);

        using var dividerPen = new Pen(theme.Palette.BorderHairline, 1f);
        g.DrawLine(dividerPen, buttonRect.Left, 1, buttonRect.Left, dtp.Height - 2);

        ControlThemeHook.DrawArrowDown(g, buttonRect, fgColor);

        var borderColor = dtp.Focused ? theme.Palette.BorderFocus : theme.Palette.BorderHairline;
        using var borderPen = new Pen(borderColor, 1f);
        g.DrawRectangle(borderPen, 0, 0, dtp.Width - 1, dtp.Height - 1);
    }
}
