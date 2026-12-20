namespace CoreOne.Winforms;

/// <summary>
/// Contract for an owner-drawn WinForms control that renders over an extended Windows 11 DWM backdrop
/// (such as Acrylic or Mica) and supports automatic fallback to solid-color rendering on older OS versions.
/// </summary>
public interface IAcrylicSurface
{
    /// <summary>
    /// Gets whether DWM backdrop compositing is currently active on this control.
    /// </summary>
    bool IsAcrylicEnabled { get; }

    /// <summary>
    /// Enables or disables DWM backdrop compositing mode on this control.
    /// Implementations must disable <see cref="ControlStyles.OptimizedDoubleBuffer"/> and set
    /// <see cref="Control.BackColor"/> to <see cref="Color.Black"/> when enabled, and restore normal
    /// solid-color rendering when disabled.
    /// </summary>
    /// <param name="enabled"><see langword="true"/> when DWM backdrop is active; otherwise <see langword="false"/>.</param>
    void SetAcrylicEnabled(bool enabled);
}
