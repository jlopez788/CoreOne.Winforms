# Windows 11 Acrylic & DWM Backdrop (`AcrylicControl`, `AcrylicHost`, `DwmBackdrop`)

Generic, flicker-free Windows 11 DWM backdrop support (`DWMWA_SYSTEMBACKDROP_TYPE = 38`, requires Windows 11 22H2 / OS build `22621+`) with automatic solid-color fallback on Windows 10 and Windows 11 21H2.

---

## 1. Core Types

| Type | Namespace | Role |
|------|-----------|------|
| `IAcrylicSurface` | `CoreOne.Winforms` | Contract (`IsAcrylicEnabled`, `SetAcrylicEnabled(bool)`) implemented by owner-drawn controls that render over DWM glass. |
| `AcrylicControl` | `CoreOne.Winforms.Controls` | Reusable `Control, IAcrylicSurface` base class that enforces all 4 DWM anti-artifact rules automatically. |
| `AcrylicHost` | `CoreOne.Winforms.Services` | `Disposable` coordinator returned by `Form.EnableAcrylic(...)`; wires `HandleCreated`, `DpiChanged`, `SizeChanged`, `DockChanged`, `VisibleChanged`, `BindTheme(IThemeManager)`, and disposal cleanup. |
| `DwmBackdrop` | `CoreOne.Winforms.Native` | Static P/Invoke helper: `IsSupported`, `PaintComposited(...)`, `TryApply(...)`, `UpdateFrame(...)`, `SetDesignMode(...)`, `Reset(...)`, `ResolveMargins(...)`. |
| `MARGINS` | `CoreOne.Winforms.Native` | DWM inset struct with factories `MARGINS.None`, `MARGINS.All()`, `MARGINS.Left(w)`, `MARGINS.Right(w)`, `MARGINS.Top(h)`, `MARGINS.Bottom(h)`. |
| `SystemBackdropType` | `CoreOne.Winforms.Models` | `None = 1`, `Mica = 2`, `Acrylic = 3`, `Tabbed = 4`. |
| `BackdropDesignMode` | `CoreOne.Winforms.Models` | `Light = 0`, `Dark = 1` (`DWMWA_USE_IMMERSIVE_DARK_MODE = 20`). |
| `BackdropEdge` | `CoreOne.Winforms.Models` | `Auto`, `Left`, `Right`, `Top`, `Bottom`, `Full`. |
| `AcrylicSurfaceStyler` | `CoreOne.Winforms.Services.ControlStylers` | `ControlStyler<AcrylicControl>` (`Priority = 100`) that applies `ITheme` fallback colors/fonts while preserving `BackColor = Color.Black` when Acrylic is active. |

---

## 2. Standard Pattern (Recommended)

### Subclass `AcrylicControl` (or handle `PaintSurface`)
```csharp
public sealed class SidebarControl : AcrylicControl
{
    private readonly Font ItemFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    private readonly StringFormat LabelFormat = CreateLabelStringFormat();

    public SidebarControl()
    {
        Dock = DockStyle.Left;
        Width = 220;
        FallbackBackColor = Color.FromArgb(30, 30, 30);
        BackdropTint = Color.FromArgb(145, 10, 12, 16); // Adjust alpha (0-255) for darkness
    }

    protected override void OnPaintSurface(Graphics g)
    {
        // g is already backed by a 32-bit premultiplied ARGB DIB with AntiAlias + AntiAliasGridFit
        using var textBrush = new SolidBrush(Color.FromArgb(203, 213, 225));
        g.DrawString("Dashboard", ItemFont, textBrush, new RectangleF(16, 16, Width - 32, 36), LabelFormat);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { ItemFont.Dispose(); LabelFormat.Dispose(); }
        base.Dispose(disposing);
    }
}
```

### Wire on Any `Form` (Standard `Form` or `OneForm`)
```csharp
// Scoped to a docked control (Auto infers Left/Right/Top/Bottom/Full from Control.Dock):
var host = form.EnableAcrylic(
    sidebar,
    SystemBackdropType.Acrylic,
    BackdropDesignMode.Dark,
    BackdropEdge.Auto);

// Optional: sync DWM light/dark mode automatically with IThemeManager
host.BindTheme(themeManager);

// Whole-form backdrop:
var fullHost = form.EnableAcrylic(SystemBackdropType.Mica, BackdropDesignMode.Dark);

// Custom combined margins (e.g., left sidebar + top header):
var customHost = form.EnableAcrylic(() => new MARGINS(sidebar.Width, 0, header.Height, 0));
```

---

## 3. Mandatory Anti-Artifact Rules & Gotchas

1. **Disable `OptimizedDoubleBuffer` when Acrylic is active**: WinForms' GDI double buffer zeros alpha (`A=0`), causing fuzzy/washed-out text and icons. `AcrylicControl.SetAcrylicEnabled(bool)` toggles `ControlStyles.OptimizedDoubleBuffer` + `UpdateStyles()` and skips `OnPaintBackground` automatically; `DwmBackdrop.PaintComposited` provides the flicker-free 32-bit `Format32bppPArgb` DIB backbuffer.
2. **Never use `TextRenderer.DrawText` or `TextRenderingHint.ClearTypeGridFit` over glass**: Always use GDI+ `Graphics.DrawString` with `TextRenderingHint.AntiAliasGridFit`.
3. **Never place standard child WinForms controls inside an Acrylic surface**: Child controls (`Panel`, `Button`, `Label`) paint with GDI and break the glass effect. Paint all interactive elements inside `OnPaintSurface` and handle mouse hit-testing directly on the `AcrylicControl`.
4. **Scope `MARGINS` to the docked strip**: Whole-window glass (`MARGINS.All()`) makes pure-black `RGB(0,0,0)` pixels in standard controls (`ListView`, `TextBox`, `WebView2`) transparent. Keep `BackdropEdge` scoped to `Left`/`Right`/`Top`/`Bottom` when hosting opaque sibling controls.
5. **Icon cache keys**: Subscribe to `AcrylicControl.AcrylicStateChanged` (or include `IsAcrylicEnabled` in cache keys) so fallback mode and Acrylic mode never share mismatched contrast bitmaps.

---

## 4. Tested Dark Acrylic Palette Values

| Element | Dark Acrylic Value |
|---------|--------------------|
| `BackdropTint` | `Color.FromArgb(145, 10, 12, 16)` (tune alpha `140..165`) |
| `FallbackBackColor` | `Color.FromArgb(30, 30, 30)` |
| Active pill fill | `Color.FromArgb(40, 255, 255, 255)` |
| Hover pill fill | `Color.FromArgb(22, 255, 255, 255)` |
| Inactive text & icons | `Color.FromArgb(203, 213, 225)` (`#CBD5E1`) |
| Active accent | `Color.FromArgb(59, 130, 246)` or `Color.FromArgb(30, 64, 175)` |
| Edge hairline divider | `Color.FromArgb(45, 255, 255, 255)` |
