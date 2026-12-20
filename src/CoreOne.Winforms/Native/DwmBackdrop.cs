using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace CoreOne.Winforms.Native;

/// <summary>
/// Provides Windows 11 DWM backdrop configuration (<c>DWMWA_SYSTEMBACKDROP_TYPE</c>,
/// <c>DWMWA_USE_IMMERSIVE_DARK_MODE</c>, <c>DwmExtendFrameIntoClientArea</c>) and
/// 32-bit premultiplied ARGB DIB compositing for crisp, flicker-free rendering over Acrylic/Mica glass.
/// </summary>
public static class DwmBackdrop
{
    /// <summary>
    /// Gets whether the current OS supports <c>DWMWA_SYSTEMBACKDROP_TYPE</c>
    /// (Windows 11 22H2, OS build 22621 or later).
    /// </summary>
    public static bool IsSupported => OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22621);

    /// <summary>
    /// Paints into a 32-bit top-down premultiplied ARGB DIB section (<see cref="PixelFormat.Format32bppPArgb"/>)
    /// and blits all 32 bits (including alpha) to <paramref name="targetGraphics"/> via <c>BitBlt(SRCCOPY)</c>.
    /// This prevents WinForms GDI alpha-zeroing artifacts when rendering anti-aliased text and icons over DWM glass.
    /// </summary>
    /// <param name="targetGraphics">Destination graphics from <see cref="PaintEventArgs.Graphics"/>.</param>
    /// <param name="width">Surface width in pixels.</param>
    /// <param name="height">Surface height in pixels.</param>
    /// <param name="paint">GDI+ paint callback receiving the ARGB off-screen <see cref="Graphics"/>.</param>
    public static void PaintComposited(Graphics targetGraphics, int width, int height, Action<Graphics> paint)
    {
        ArgumentNullException.ThrowIfNull(targetGraphics);
        ArgumentNullException.ThrowIfNull(paint);

        if (width <= 0 || height <= 0)
            return;

        var destHdc = targetGraphics.GetHdc();
        var memDc = IntPtr.Zero;
        var hBitmap = IntPtr.Zero;
        var oldBitmap = IntPtr.Zero;

        try
        {
            memDc = WindowsApi.CreateCompatibleDC(destHdc);
            if (memDc == IntPtr.Zero)
                return;

            var bmi = new WindowsApi.BITMAPINFO {
                bmiHeader = new WindowsApi.BITMAPINFOHEADER {
                    biSize = Marshal.SizeOf<WindowsApi.BITMAPINFOHEADER>(),
                    biWidth = width,
                    biHeight = -height, // negative = top-down DIB
                    biPlanes = 1,
                    biBitCount = 32,
                    biCompression = 0   // BI_RGB
                }
            };

            hBitmap = WindowsApi.CreateDIBSection(memDc, ref bmi, 0, out var bits, IntPtr.Zero, 0);
            if (hBitmap == IntPtr.Zero || bits == IntPtr.Zero)
                return;

            oldBitmap = WindowsApi.SelectObject(memDc, hBitmap);

            using (var surface = new Bitmap(width, height, width * 4, PixelFormat.Format32bppPArgb, bits))
            using (var g = Graphics.FromImage(surface))
            {
                g.Clear(Color.Transparent);
                paint(g);
                g.Flush(FlushIntention.Sync);
            }

            _ = WindowsApi.BitBlt(destHdc, 0, 0, width, height, memDc, 0, 0, WindowsApi.SRCCOPY);
        }
        finally
        {
            if (oldBitmap != IntPtr.Zero && memDc != IntPtr.Zero)
                _ = WindowsApi.SelectObject(memDc, oldBitmap);
            if (hBitmap != IntPtr.Zero)
                _ = WindowsApi.DeleteObject(hBitmap);
            if (memDc != IntPtr.Zero)
                _ = WindowsApi.DeleteDC(memDc);
            targetGraphics.ReleaseHdc(destHdc);
        }
    }

    /// <summary>
    /// Resolves non-bleeding DWM <see cref="MARGINS"/> for a docked control and optional <see cref="BackdropEdge"/>.
    /// Returns <see cref="MARGINS.None"/> when <paramref name="target"/> is hidden or disposed.
    /// </summary>
    public static MARGINS ResolveMargins(Control target, BackdropEdge edge = BackdropEdge.Auto)
    {
        ArgumentNullException.ThrowIfNull(target);

        if (target.IsDisposed || (!target.Visible && (target.Parent is null || target.Parent.Visible)))
            return MARGINS.None;

        var resolvedEdge = edge == BackdropEdge.Auto
            ? target.Dock switch {
                DockStyle.Left => BackdropEdge.Left,
                DockStyle.Right => BackdropEdge.Right,
                DockStyle.Top => BackdropEdge.Top,
                DockStyle.Bottom => BackdropEdge.Bottom,
                DockStyle.Fill => BackdropEdge.Full,
                _ => BackdropEdge.Left
            }
            : edge;

        return resolvedEdge switch {
            BackdropEdge.Left => MARGINS.Left(target.Width),
            BackdropEdge.Right => MARGINS.Right(target.Width),
            BackdropEdge.Top => MARGINS.Top(target.Height),
            BackdropEdge.Bottom => MARGINS.Bottom(target.Height),
            BackdropEdge.Full => MARGINS.All(),
            _ => MARGINS.None
        };
    }

    /// <summary>
    /// Applies a Windows 11 DWM backdrop and frame margins to a top-level <see cref="Form"/>.
    /// Returns <see langword="false"/> on unsupported OS versions or if DWM returns a non-zero <c>HRESULT</c>.
    /// </summary>
    public static bool TryApply(
        Form form,
        MARGINS margins,
        SystemBackdropType backdropType = SystemBackdropType.Acrylic,
        BackdropDesignMode designMode = BackdropDesignMode.Dark)
    {
        ArgumentNullException.ThrowIfNull(form);

        if (!IsSupported || !form.IsHandleCreated || form.IsDisposed)
            return false;

        var hwnd = form.Handle;
        var darkMode = (int)designMode;
        _ = WindowsApi.DwmSetWindowAttribute(hwnd, WindowsApi.DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));

        var backdrop = (int)backdropType;
        var hrBackdrop = WindowsApi.DwmSetWindowAttribute(hwnd, WindowsApi.DWMWA_SYSTEMBACKDROP_TYPE, ref backdrop, sizeof(int));
        if (hrBackdrop != 0)
            return false;

        return UpdateFrame(form, margins);
    }

    /// <summary>
    /// Applies a Windows 11 DWM backdrop to <paramref name="form"/> scoped to <paramref name="target"/>'s edge.
    /// </summary>
    public static bool TryApply(
        Form form,
        Control target,
        SystemBackdropType backdropType = SystemBackdropType.Acrylic,
        BackdropDesignMode designMode = BackdropDesignMode.Dark,
        BackdropEdge edge = BackdropEdge.Auto)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentNullException.ThrowIfNull(target);

        if (target.IsDisposed)
            return false;

        return TryApply(form, ResolveMargins(target, edge), backdropType, designMode);
    }

    /// <summary>
    /// Updates the extended DWM client-area margins on <paramref name="form"/> (e.g. on DPI change or control resize).
    /// </summary>
    public static bool UpdateFrame(Form form, MARGINS margins)
    {
        ArgumentNullException.ThrowIfNull(form);

        if (!IsSupported || !form.IsHandleCreated || form.IsDisposed)
            return false;

        return WindowsApi.DwmExtendFrameIntoClientArea(form.Handle, ref margins) == 0;
    }

    /// <summary>
    /// Updates the extended DWM client-area margins on <paramref name="form"/> to match <paramref name="target"/>.
    /// </summary>
    public static bool UpdateFrame(Form form, Control target, BackdropEdge edge = BackdropEdge.Auto)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentNullException.ThrowIfNull(target);

        return !target.IsDisposed && UpdateFrame(form, ResolveMargins(target, edge));
    }

    /// <summary>
    /// Updates the DWM immersive light/dark mode (<c>DWMWA_USE_IMMERSIVE_DARK_MODE</c>) on <paramref name="form"/>.
    /// </summary>
    public static bool SetDesignMode(Form form, BackdropDesignMode designMode)
    {
        ArgumentNullException.ThrowIfNull(form);

        if (!form.IsHandleCreated || form.IsDisposed)
            return false;

        var darkMode = (int)designMode;
        return WindowsApi.DwmSetWindowAttribute(form.Handle, WindowsApi.DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int)) == 0;
    }

    /// <summary>
    /// Resets the DWM system backdrop to <see cref="SystemBackdropType.None"/> and clears extended frame margins.
    /// </summary>
    public static bool Reset(Form form)
    {
        ArgumentNullException.ThrowIfNull(form);

        if (!IsSupported || !form.IsHandleCreated || form.IsDisposed)
            return false;

        var backdrop = (int)SystemBackdropType.None;
        var hrBackdrop = WindowsApi.DwmSetWindowAttribute(form.Handle, WindowsApi.DWMWA_SYSTEMBACKDROP_TYPE, ref backdrop, sizeof(int));
        var margins = MARGINS.None;
        var hrFrame = WindowsApi.DwmExtendFrameIntoClientArea(form.Handle, ref margins);
        return hrBackdrop == 0 && hrFrame == 0;
    }
}
