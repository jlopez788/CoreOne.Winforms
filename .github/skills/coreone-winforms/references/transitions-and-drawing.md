# Transitions & `CoreOne.Drawing`

---

## 1. Property Animations (`CoreOne.Winforms.Transitions`)

Animate any supported property (`int`, `float`, `double`, `Color`, `string`, `Point`, `GColor`) on a control or object using `Animation` presets and `Transition`:

```csharp
// Fire-and-forget with completion callback:
Animation.EaseInEaseOut(300)
    .ToTransition()
    .Add(panel, nameof(Control.Left), 0)
    .Add(panel, nameof(Control.BackColor), Color.CornflowerBlue)
    .OnComplete(() => OnDone(), Token)
    .Run(Token);

// Or await sequentially with RunAsync:
await Animation.EaseInEaseOut(250)
    .ToTransition()
    .Add(panel, nameof(Control.Left), 0)
    .RunAsync(Token);
```

- **Available `Animation` presets**:
  - `Linear(duration)`
  - `Acceleration(duration)` / `Deceleration(duration)` / `EaseInEaseOut(duration)`
  - `Bounce(duration)` / `Damping(duration)` / `ThrowCatch(duration)`
  - `Flash(flashes, flashtime)`
  - `UserDefined(IEnumerable<TransitionElement> elements, int duration)`
- **Async & Frame Hooks**: `RunAsync(CancellationToken)`, `OnComplete(Action, CancellationToken)`, and `RegisterOnFrameCompleted(Action, SToken)`.
- **`StringAlign`** (`CoreOne.Winforms`): 9 preset `StringFormat` alignments (`TopLeft`, `TopCenter`, `TopRight`, `Left`, `Center`, `Right`, `BottomLeft`, `BottomCenter`, `BottomRight`) for GDI+ `Graphics.DrawString`.

---

## 2. `CoreOne.Drawing` GDI+ Utilities

`CoreOne.Drawing` is a standalone companion package (automatically referenced by `CoreOne.Winforms`) for double-buffered GDI+ rendering and color math:

### `GraphicsBuffer` (Flicker-Free Rendering)
```csharp
protected override void OnPaint(PaintEventArgs e)
{
    using var buffer = new GraphicsBuffer(Width, Height).Pretty();
    using var brush = new GColor(Color.SteelBlue, Color.MidnightBlue).GetBrush(buffer.GetViewport());
    buffer.Fill(brush).Complete(e.Graphics);
}
```
- `Pretty()` configures `SmoothingMode.AntiAlias`, `CompositingQuality.HighQuality`, `InterpolationMode.High`, and `TextRenderingHint.ClearTypeGridFit`.
- `Complete(Graphics gfx)` blits the off-screen `Bitmap` to the target `Graphics`.

### `Drawings` Static Helpers
- `RoundRect(...)` — Builds `GraphicsPath` for rounded rectangles (uniform radius, per-corner radii, or diameter).
- `GetBrush(viewport, light, dark, angle)` — Returns `SolidBrush` when `dark` is `null`, or `LinearGradientBrush` when provided.
- `RenderText(...)` / `DrawText(...)` — Path-rendered text with optional gradient and drop shadow.
- `GetContentAlignment(ContentAlignment, autoElipsis)` — Converts `ContentAlignment` to `StringFormat`.
- `DrawIcon(Image, size)` / `ResizeScaled(Bitmap, maxsize, usewidth)` / `GrayScale(Bitmap)` / `BlendColor(bg, fg)` / `GetGradients(start, end, steps)`.

### `GColor`, `ColorExtensions` & `GraphicExtensions`
- **`GColor`**: Gradient/solid color pair (`Start`, `End?`) with implicit conversion from `Color`, `Darken(...)`, `Lighten(...)`, and `GetBrush(...)`.
- **`ColorExtensions`**: `Lighten(p)`, `Darken(p)`, `Blend(backColor, amount)`, `Lerp(end, percentage)`, `ContrastColor()`, `IsDark()`, `DarkenOnDarkLerp(p)`, `DarkenOnLightLerp(p)`, `SetAlpha(alpha)`, `ToGray()`.
- **`GraphicExtensions`**: `gfx.Pretty()` and `gfx.FillRectangle(viewport, light, dark, angle)`.
