namespace CoreOne.Winforms.Models;

/// <summary>
/// Specifies which edge or region of a host <see cref="Form"/> receives the extended DWM backdrop frame.
/// Restricting the frame to a single docked edge keeps the remaining client area 100% opaque.
/// </summary>
public enum BackdropEdge
{
    /// <summary>
    /// Automatically infers the extended edge from the target control's <see cref="Control.Dock"/> value.
    /// Falls back to <see cref="Left"/> when <see cref="DockStyle.None"/> is used.
    /// </summary>
    Auto = 0,

    /// <summary>
    /// Extends the DWM frame across the left strip (<c>cxLeftWidth = target.Width</c>).
    /// </summary>
    Left = 1,

    /// <summary>
    /// Extends the DWM frame across the right strip (<c>cxRightWidth = target.Width</c>).
    /// </summary>
    Right = 2,

    /// <summary>
    /// Extends the DWM frame across the top strip (<c>cyTopHeight = target.Height</c>).
    /// </summary>
    Top = 3,

    /// <summary>
    /// Extends the DWM frame across the bottom strip (<c>cyBottomHeight = target.Height</c>).
    /// </summary>
    Bottom = 4,

    /// <summary>
    /// Extends the DWM frame across the entire form client area (<c>MARGINS(-1, -1, -1, -1)</c>).
    /// </summary>
    Full = 5
}
