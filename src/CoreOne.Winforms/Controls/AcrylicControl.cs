using CoreOne.Winforms.Native;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace CoreOne.Winforms.Controls;

/// <summary>
/// Reusable owner-drawn WinForms control with built-in Windows 11 DWM Acrylic/Mica compositing
/// and automatic solid-color fallback on unsupported OS versions.
/// </summary>
/// <remarks>
/// Automatically enforces all four DWM anti-artifact rules:
/// <list type="number">
/// <item><description>Disables <see cref="ControlStyles.OptimizedDoubleBuffer"/> while Acrylic is active so WinForms' GDI backbuffer does not zero alpha.</description></item>
/// <item><description>Skips <see cref="OnPaintBackground"/> while Acrylic is active.</description></item>
/// <item><description>Routes <see cref="OnPaint"/> through <see cref="DwmBackdrop.PaintComposited"/> (32-bit premultiplied ARGB DIB section).</description></item>
/// <item><description>Configures <see cref="TextRenderingHint.AntiAliasGridFit"/> so GDI+ <see cref="Graphics.DrawString(string?, Font, Brush, RectangleF, StringFormat?)"/> renders crisply over glass. Avoid <see cref="TextRenderer.DrawText(IDeviceContext, string?, Font?, Rectangle, Color)"/> and <see cref="TextRenderingHint.ClearTypeGridFit"/>.</description></item>
/// </list>
/// Do not host standard child WinForms controls inside an Acrylic surface; paint all elements inside <see cref="OnPaintSurface"/> or <see cref="PaintSurface"/>.
/// </remarks>
public class AcrylicControl : Control, IAcrylicSurface
{
    private bool PIsAcrylicEnabled;
    private Color PFallbackBackColor = Color.FromArgb(30, 30, 30);
    private Color PBackdropTint = Color.FromArgb(145, 10, 12, 16);
    private bool PPaintDefaultBackground = true;

    /// <summary>
    /// Occurs when <see cref="IsAcrylicEnabled"/> changes.
    /// Subscribers that cache rendered icons or bitmaps should invalidate caches when this fires.
    /// </summary>
    public event EventHandler? AcrylicStateChanged;

    /// <summary>
    /// Occurs when the control surface is painted, receiving an anti-aliased 32-bit ARGB <see cref="Graphics"/>
    /// when Acrylic is active or a standard double-buffered <see cref="Graphics"/> in fallback mode.
    /// </summary>
    public event EventHandler<PaintEventArgs>? PaintSurface;

    /// <inheritdoc />
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsAcrylicEnabled => PIsAcrylicEnabled;

    /// <summary>
    /// Gets or sets the solid background color used when DWM Acrylic is unavailable or disabled
    /// (e.g. Windows 10 or Windows 11 21H2).
    /// </summary>
    [Category("Appearance")]
    [Description("Solid background color used when DWM Acrylic is disabled or unsupported.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FallbackBackColor {
        get => PFallbackBackColor;
        set {
            if (PFallbackBackColor == value)
                return;

            PFallbackBackColor = value;
            if (!PIsAcrylicEnabled)
            {
                BackColor = value;
            }
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the translucent ARGB tint wash painted over the DWM Acrylic glass
    /// (for example <c>Color.FromArgb(145, 10, 12, 16)</c> for dark frosted glass or <see cref="Color.Transparent"/> for untinted glass).
    /// </summary>
    [Category("Appearance")]
    [Description("Semi-transparent ARGB tint wash painted over DWM Acrylic glass.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BackdropTint {
        get => PBackdropTint;
        set {
            if (PBackdropTint == value)
                return;

            PBackdropTint = value;
            if (PIsAcrylicEnabled)
            {
                Invalidate();
            }
        }
    }

    /// <summary>
    /// Gets or sets whether <see cref="OnPaintSurfaceBackground"/> automatically fills the surface
    /// with <see cref="BackdropTint"/> (when Acrylic is active) or <see cref="FallbackBackColor"/> (in fallback mode).
    /// </summary>
    [Category("Appearance")]
    [DefaultValue(true)]
    public bool PaintDefaultBackground {
        get => PPaintDefaultBackground;
        set {
            if (PPaintDefaultBackground == value)
                return;

            PPaintDefaultBackground = value;
            Invalidate();
        }
    }

    public AcrylicControl()
    {
        BackColor = PFallbackBackColor;
        DoubleBuffered = true;
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
    }

    /// <inheritdoc />
    public void SetAcrylicEnabled(bool enabled)
    {
        if (PIsAcrylicEnabled == enabled)
            return;

        PIsAcrylicEnabled = enabled;
        SetStyle(ControlStyles.OptimizedDoubleBuffer, !enabled);
        UpdateStyles();
        BackColor = enabled ? Color.Black : PFallbackBackColor;
        OnAcrylicStateChanged(EventArgs.Empty);
        Invalidate();
    }

    /// <summary>
    /// Creates a standard <see cref="StringFormat"/> configured for crisp single-line GDI+ text over Acrylic
    /// (ellipsis trimming, no wrap, no hotkey prefix). Caller owns disposal.
    /// </summary>
    public static StringFormat CreateLabelStringFormat(
        StringAlignment alignment = StringAlignment.Near,
        StringAlignment lineAlignment = StringAlignment.Center) => new() {
            Alignment = alignment,
            LineAlignment = lineAlignment,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap,
            HotkeyPrefix = HotkeyPrefix.None
        };

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (PIsAcrylicEnabled)
            return;

        base.OnPaintBackground(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (PIsAcrylicEnabled)
        {
            DwmBackdrop.PaintComposited(e.Graphics, Width, Height, PaintSurfaceInternal);
        }
        else
        {
            PaintSurfaceInternal(e.Graphics);
        }
    }

    /// <summary>
    /// Paints the surface background (<see cref="BackdropTint"/> over Acrylic or <see cref="FallbackBackColor"/> in fallback mode).
    /// Override to customize background rendering or edge borders.
    /// </summary>
    protected virtual void OnPaintSurfaceBackground(Graphics g)
    {
        var fillColor = PIsAcrylicEnabled ? PBackdropTint : PFallbackBackColor;
        if (fillColor.A > 0)
        {
            using var brush = new SolidBrush(fillColor);
            g.FillRectangle(brush, ClientRectangle);
        }
    }

    /// <summary>
    /// Override to paint custom owner-drawn content (items, pills, icons, text) onto the composited surface.
    /// Always use GDI+ <see cref="Graphics.DrawString(string?, Font, Brush, RectangleF, StringFormat?)"/> rather than <see cref="TextRenderer"/>.
    /// </summary>
    protected virtual void OnPaintSurface(Graphics g)
    {
    }

    /// <summary>
    /// Raises the <see cref="AcrylicStateChanged"/> event.
    /// </summary>
    protected virtual void OnAcrylicStateChanged(EventArgs e) => AcrylicStateChanged?.Invoke(this, e);

    private void PaintSurfaceInternal(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        if (PPaintDefaultBackground)
        {
            OnPaintSurfaceBackground(g);
        }

        OnPaintSurface(g);
        PaintSurface?.Invoke(this, new PaintEventArgs(g, ClientRectangle));
    }
}
