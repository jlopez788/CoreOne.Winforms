using CoreOne.Winforms.Native;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;

namespace CoreOne.Winforms.Services.ControlStylers;

/// <summary>
/// Lightweight NativeWindow subclass for custom-painting Win32 chrome (borders, dropdown/spin arrows)
/// when non-system themes are active. Automatically handles recreate and disposal lifecycles.
/// </summary>
internal sealed class ControlThemeHook : NativeWindow
{
    private sealed class ScrollbarThemeState
    {
        public bool IsDark { get; set; }
    }

    private static readonly ConditionalWeakTable<Control, ScrollbarThemeState> ScrollbarStates = [];

    private readonly Control Target;
    private readonly Action<Control, ITheme> PaintOverlay;
    public ITheme Theme { get; set; }

    public ControlThemeHook(Control target, ITheme theme, Action<Control, ITheme> paintOverlay)
    {
        Target = target;
        Theme = theme;
        PaintOverlay = paintOverlay;

        target.HandleCreated += OnHandleCreated;
        target.HandleDestroyed += OnHandleDestroyed;
        target.Disposed += OnDisposed;

        if (target.IsHandleCreated)
        {
            AssignHandle(target.Handle);
        }
    }

    internal static void ApplyScrollbarTheme(Control control, ITheme theme)
    {
        if (control.IsDisposed)
            return;

        var isDark = !theme.UseSystemRendering && theme.IsDark;
        if (ScrollbarStates.TryGetValue(control, out var state))
        {
            state.IsDark = isDark;
        }
        else
        {
            state = new ScrollbarThemeState { IsDark = isDark };
            ScrollbarStates.Add(control, state);
            control.HandleCreated += OnScrollbarHandleCreated;
            control.Disposed += OnScrollbarDisposed;
        }

        if (control.IsHandleCreated)
        {
            WindowsApi.ApplyScrollbarTheme(control.Handle, isDark);
        }
    }

    private static void OnScrollbarHandleCreated(object? sender, EventArgs e)
    {
        if (sender is Control control && control.IsHandleCreated && ScrollbarStates.TryGetValue(control, out var state))
        {
            WindowsApi.ApplyScrollbarTheme(control.Handle, state.IsDark);
        }
    }

    private static void OnScrollbarDisposed(object? sender, EventArgs e)
    {
        if (sender is Control control)
        {
            control.HandleCreated -= OnScrollbarHandleCreated;
            control.Disposed -= OnScrollbarDisposed;
        }
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg == WindowsApi.WM_PAINT && !Theme.UseSystemRendering && !Target.IsDisposed && Target.IsHandleCreated)
        {
            PaintOverlay(Target, Theme);
        }
    }

    internal static void DrawArrowDown(Graphics g, Rectangle bounds, Color color)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var cx = bounds.X + (bounds.Width / 2);
        var cy = bounds.Y + (bounds.Height / 2);
        Point[] points = [
            new(cx - 4, cy - 2),
            new(cx + 4, cy - 2),
            new(cx, cy + 3)
        ];
        using var brush = new SolidBrush(color);
        g.FillPolygon(brush, points);
    }

    internal static void DrawArrowUp(Graphics g, Rectangle bounds, Color color)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var cx = bounds.X + (bounds.Width / 2);
        var cy = bounds.Y + (bounds.Height / 2);
        Point[] points = [
            new(cx - 3, cy + 2),
            new(cx + 3, cy + 2),
            new(cx, cy - 2)
        ];
        using var brush = new SolidBrush(color);
        g.FillPolygon(brush, points);
    }

    internal static void DrawSmallArrowDown(Graphics g, Rectangle bounds, Color color)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var cx = bounds.X + (bounds.Width / 2);
        var cy = bounds.Y + (bounds.Height / 2);
        Point[] points = [
            new(cx - 3, cy - 2),
            new(cx + 3, cy - 2),
            new(cx, cy + 2)
        ];
        using var brush = new SolidBrush(color);
        g.FillPolygon(brush, points);
    }

    private void OnHandleCreated(object? sender, EventArgs e)
    {
        if (Handle == IntPtr.Zero && Target.IsHandleCreated)
        {
            AssignHandle(Target.Handle);
        }
    }

    private void OnHandleDestroyed(object? sender, EventArgs e)
    {
        if (Handle != IntPtr.Zero)
        {
            ReleaseHandle();
        }
    }

    private void OnDisposed(object? sender, EventArgs e)
    {
        Target.HandleCreated -= OnHandleCreated;
        Target.HandleDestroyed -= OnHandleDestroyed;
        Target.Disposed -= OnDisposed;
        if (Handle != IntPtr.Zero)
        {
            ReleaseHandle();
        }
    }
}
