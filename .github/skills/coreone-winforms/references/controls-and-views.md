# Controls, Views, Navigation & DI Startup

---

## 1. DI Registration & `Startup`

Use the fluent `Startup.Run<TForm>(Action<IServiceCollection>, bool)` overload in `Program.cs` (automatically calls `AddFormServices()`, assigns `Startup.Services`, and disposes the `ServiceProvider`):

```csharp
var result = Startup.Run<MainForm>(services => {
    services.AddCoreServices(); // optional, from CoreOne
    services.AddTheme(ThemePreset.Dark);
    services.AddDropdownProvidersFromTypeAssembly<Program>();
    services.AddSingleton<MainForm>();
}, singleInstance: true);
```

Or pass an existing `IServiceProvider` to `Startup.Run<MainForm>(serviceProvider, singleInstance: true)`.
- Ensures `WindowsFormsSynchronizationContext` is installed and sets `Startup.Services` (so `Startup.Get<TService>()` works anywhere).
- Starts any `IHostedService` registrations via `FormContainerHostService.Initialize()` and stops/disposes them on exit.
- When `singleInstance: true`, uses a named `Mutex` + `ShowFormMessageFilter` (`WM_SHOWFIRSTINSTANCE`) to focus the existing window instead of opening a second instance.
- Returns `IResult` (`Result.Ok` or `ResultType.Exception` on startup failure).

---

## 2. `OneForm` (Async Loading Overlay & Task Queue)

Inherit your main form from `OneForm` to get a built-in `AsyncTaskQueue` (concurrency 4), `SToken` lifecycle cancellation, and a flicker-free loading overlay (`LoadingCircle` + `FlickerFreePanel`):

```csharp
public partial class MainForm : OneForm
{
    public void LoadData()
    {
        RunAsyncTask(async ct => {
            var data = await service.GetDataAsync(ct);
            this.CrossThread(() => BindData(data));
        });
    }
}
```
- `StartAsyncIndication()` returns an `IDisposable` (`Subscription`) that reference-counts the loading overlay and restores it when disposed.
- `ChangeView(ViewEventArgs e)` forwards navigation to the first `AnimatedPanel` child control.

---

## 3. View Navigation (`AnimatedPanel`, `BaseView`, `TypeViewManager`)

1. **Create views inheriting from `BaseView`** (implements `IView`):
   ```csharp
   public sealed class DashboardView : BaseView
   {
       public DashboardView()
       {
           var btnEdit = new OButton { Text = "Edit Customer", Width = 140, Height = 32 };
           btnEdit.Click += (_, _) => OnChangeView("CustomerEdit", 42);
           Controls.Add(btnEdit);
       }
   }

   public sealed class CustomerEditView(ICustomerService customers) : BaseView
   {
       protected override void OnDisplay(ref ViewEventArgs e)
       {
           // Optional guard: set e.Cancel = true to block navigation
       }

       protected override void OnReload(IReadOnlyList<object>? args = null)
       {
           GetIndex<int>(args, 0, id => LoadCustomer(id));
       }

       protected override void OnViewLoaded()
       {
           // Runs after the swipe transition finishes
       }
   }
   ```
2. **Wire `TypeViewManager` and `AnimatedPanel` on your `OneForm`**:
   ```csharp
   var viewManager = new TypeViewManager(services);
   viewManager.RegisterViews(typeof(MainForm).Assembly); // registers "DashboardView" as "Dashboard", "CustomerEditView" as "CustomerEdit"

   var animatedPanel = new AnimatedPanel {
       Dock = DockStyle.Fill,
       ViewManager = viewManager
   };
   animatedPanel.SetHomePage("Dashboard"); // auto-navigates to "Dashboard" when the panel handle is created
   Controls.Add(animatedPanel);
   ```
3. **Navigate & observe history**:
   - From any `BaseView`: call `OnChangeView("CustomerEdit", customerId)` (forwards to the host `OneForm.ChangeView(...)` and `AnimatedPanel`).
   - Programmatically: `animatedPanel.ChangeView(new ViewEventArgs("CustomerEdit", 42))`, `animatedPanel.GoBack()` (`BackViewEventArgs`), `animatedPanel.GoHome(animate: true)` (`HomeViewEventArgs`).
   - Track back-button availability: `animatedPanel.SubscribeToHistory(state => btnBack.Enabled = !state.isEmpty, Token)`.

---

## 4. Themed Controls, Async Loading & Extensions

### `OButton` with Async Loading Click (`Clicked`)
Assign the `Clicked` property (`InvokeTask`, signature `Task InvokeTask(CancellationToken)`) instead of subscribing to the `Click` event. `OButton` automatically displays its built-in `LoadingCircle` spinner while the task runs and hides it when finished:

```csharp
var btnSave = new OButton {
    Text = "Save",
    ThemeType = ThemeType.Primary,
    BorderRadius = 6,
    Width = 120,
    Height = 34,
    Clicked = async ct => {
        await apiClient.SaveAsync(model, ct);
    }
};
```
- `ThemeType` options: `Default`, `Primary`, `Success`, `Warning`, `Danger`, `DefaultPrimary`.
- Supports `Image`, `ImageAlign`, `ImageSize`, `TextImageRelation`, and split dropdown menus via `ContextMenuStrip` + `SplitWidth`.

### Standalone `LoadingCircle`
```csharp
var spinner = new LoadingCircle {
    StylePreset = StylePresets.MacOSX, // MacOSX, Firefox, IE7, Custom
    Color = Color.FromArgb(59, 130, 246),
    Size = new Size(32, 32)
};

// Manual toggle:
spinner.Active = true;

// Or wrap an async task (automatically activates/deactivates spinner):
await spinner.InvokeAsync(async ct => await service.SyncAsync(ct), cancellationToken);
var data = await spinner.GetResultAsync(async ct => await service.FetchAsync(ct), cancellationToken);
```

### Other Controls & `ControlExtension`
- **`RatingControl`**: Interactive star rating (`Value`, `MaxRating`, `StarSize`, `FillColor`, `EmptyColor`, `HoverColor`, `ReadOnly`).
- **`CSplitter`**: `SplitContainer` subclass that paints a gradient splitter bar via `HandleColor`.
- **`ControlStateManager`**: Reusable hover/press/focus/disabled state & animated color-transition manager with `ITheme` support (powers `OButton`; useful when authoring custom themed owner-drawn controls).
- **`ControlExtension`**:
  - `CrossThread(Action)` / `CrossThread<TControl, R>(Func<R>)` — Safe UI-thread marshaling returning `IResult` / `IResult<R>`.
  - `CrossThreadAsync(Action)` / `CrossThreadAsync(Func<Task>)` / `CrossThreadAsync<TControl, R>(Func<Task<R>>)` — Non-blocking async UI-thread marshaling.
  - `ApplyTheme(IThemeManager)` / `BindTheme(IThemeManager)` — Apply the active theme once or subscribe for live runtime theme updates.
  - `ShowModelDialog<T>(model, ...)` — Opens a themed `ModelDialog` for `model` and returns `IResult<T>`.
  - `AddControls(...)`, `ClearControls()`, `SetControls(...)` — Safe layout-suspended control updates with disposal.
  - `OnEnterClick(button)` / `OnEnterDo(action)` — Enter key handling.
  - `ShowDialogExt(parent, DialogResult.OK)` — Returns `bool`.

---

## 5. Theming & Custom Color Palettes (`ITheme`, `AppTheme`, `ThemePalette`, `IThemeManager`)

`AddFormServices()` registers `IThemeManager` (`ThemeManager`, defaulting to `ThemePreset.Light`) and all built-in `IControlStyler` implementations.

### Customizing Specific Colors (Clone a Preset with `with`)
Instead of specifying all 17 `ThemePalette` properties from scratch, clone `ThemePreset.Dark` or `ThemePreset.Light` and override only the colors you need. Set `IsDark = true` for dark themes so Windows dark title bars, dark scrollbars, and `AcrylicHost` dark mode activate automatically:

```csharp
var customPalette = ThemePreset.Dark.CreateTheme().Palette with {
    CanvasBg      = Color.FromArgb(18, 20, 26),
    SurfaceBg     = Color.FromArgb(26, 30, 40),
    AccentPrimary = Color.FromArgb(139, 92, 246), // Violet accent
    AccentHover   = Color.FromArgb(124, 58, 237),
    BorderFocus   = Color.FromArgb(139, 92, 246)
};

var customTheme = new AppTheme("Midnight Violet", customPalette) {
    IsDark = true,
    Metrics = new ThemeMetrics { BorderRadius = 8, ControlHeight = 28 },
    Typography = new ThemeTypography("Segoe UI")
};

// Register at startup:
services.AddFormServices()
        .AddTheme(customTheme)
        .AddControlStylersFromTypeAssembly<MyCustomStyler>();

// Or switch live at runtime:
themeManager.SetTheme(customTheme);
```

- **Built-in Presets (`ThemePreset` via `LookupType<ThemePreset>`)**: `ThemePreset.Light` (Modern Light default), `ThemePreset.Dark`, `ThemePreset.System` (Windows native styling).
- **Live Runtime Switching**: Call `themeManager.SetTheme(ThemePreset.Dark)` (or custom `ITheme`). Controls bound via `themeManager.BindTheme(control)` (automatically done by `ModelControl`, `ModelDialog`, and `OneForm.BindTheme(...)`) re-style immediately and auto-unsubscribe on disposal.
- **Native Chrome & Live State Coverage**: Built-in stylers (`OButtonStyler`, `RatingControlStyler`, `LoadingCircleStyler`, `TextBoxStyler`, `ComboBoxStyler`, `NumericUpDownStyler`, `CheckBoxStyler`, `DateTimePickerStyler`, `ButtonStyler`, `ToolStripStyler`, `GroupBoxStyler`, `LabelStyler`, `ContainerStyler`, `AcrylicSurfaceStyler`) automatically theme Windows title bars (`DWMWA_USE_IMMERSIVE_DARK_MODE`), scrollbars (`DarkMode_Explorer`), `MenuStrip`/`ToolStrip`/`ContextMenuStrip`, `GroupBox` rounded borders, `ComboBox` & `NumericUpDown` arrows, `DateTimePicker` surface & calendar popup, and live `Enabled`/`ReadOnly` contrast.
- **Extensible Pipeline**: Implement `IControlStyler` / `ControlStyler<TControl>` with `Priority > 100` to override styling for specific controls, or register higher-priority `IControlFactory` implementations that inject `IThemeManager` to emit custom owner-drawn controls.

