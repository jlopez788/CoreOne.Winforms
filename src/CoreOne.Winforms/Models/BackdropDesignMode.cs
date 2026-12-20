namespace CoreOne.Winforms.Models;

/// <summary>
/// Immersive light or dark mode applied to the DWM backdrop and native window title bar
/// (<c>DWMWA_USE_IMMERSIVE_DARK_MODE</c>).
/// </summary>
public enum BackdropDesignMode
{
    /// <summary>
    /// Light DWM backdrop and light native title bar.
    /// </summary>
    Light = 0,

    /// <summary>
    /// Dark DWM backdrop and dark native title bar.
    /// </summary>
    Dark = 1
}
