namespace CoreOne.Winforms.Models;

/// <summary>
/// Windows 11 DWM system backdrop material (<c>DWMWA_SYSTEMBACKDROP_TYPE</c>).
/// Requires Windows 11 22H2 (OS build 22621) or later.
/// </summary>
public enum SystemBackdropType
{
    /// <summary>
    /// Disables system backdrop material (<c>DWMSBT_NONE</c>).
    /// </summary>
    None = 1,

    /// <summary>
    /// Mica backdrop material (<c>DWMSBT_MAINWINDOW</c>).
    /// </summary>
    Mica = 2,

    /// <summary>
    /// Acrylic translucent backdrop material (<c>DWMSBT_TRANSIENTWINDOW</c>).
    /// </summary>
    Acrylic = 3,

    /// <summary>
    /// Tabbed Mica Alt backdrop material (<c>DWMSBT_TABBEDWINDOW</c>).
    /// </summary>
    Tabbed = 4
}
