# CoreOne.Winforms

A modern, feature-rich WinForms library that provides **dynamic model-based form generation** with automatic two-way data binding, a **reactive DI-driven theming system**, an extensible handler pipeline, themed controls, and smooth animations. Multi-targeted for **.NET 9.0, .NET 10.0, and .NET 11.0** with first-class dependency injection support.

[![NuGet](https://img.shields.io/nuget/v/CoreOne.Winforms.svg)](https://www.nuget.org/packages/CoreOne.Winforms)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## 🚀 Features

### Reactive Theming System
- **Built-in Presets (`ThemePreset`)** - Ships with **Modern Light** (default), **Modern Dark**, and **System Default** presets via `LookupType<ThemePreset>`
- **Custom Themes (`AppTheme`)** - Compose your own 60/30/10 palettes (`ThemePalette`), geometry (`ThemeMetrics`), and cached fonts (`ThemeTypography`)
- **Live Runtime Switching** - `IThemeManager` broadcasts theme updates over `BehaviorSubject<ITheme>`; bound `ModelControl` and `OneForm` instances re-style instantaneously and auto-unsubscribe on disposal
- **Extensible `IControlStyler` Pipeline** - Priority-ordered chain of responsibility (mirroring `IControlFactory` & `IWatchFactory`) covering `OButton`, `RatingControl`, `LoadingCircle`, `TextBox`, `ComboBox`, `NumericUpDown`, `CheckBox`, `DateTimePicker`, `Button`, `GroupBox`, `Label`, `MenuStrip`/`ToolStrip`/`ContextMenuStrip`, and containers
- **Full Dark-Mode Native Chrome** - Automatically themes Windows title bars (`DWMWA_USE_IMMERSIVE_DARK_MODE`), horizontal & vertical scrollbars (`DarkMode_Explorer`), `GroupBox` rounded borders, `ComboBox` & `NumericUpDown` arrows, `DateTimePicker` surface & calendar popup, `MenuStrip`/`ContextMenuStrip` dropdowns, and live `Enabled`/`ReadOnly` contrast

### Dynamic Form Generation
- **ModelControl** - Automatically generates form fields from your model properties via `ModelContext`
- **Two-way data binding** - Changes in controls update the model, and vice versa
- **Reactive updates** - Built on reactive patterns with `Subject<T>` for change notifications
- **Dirty tracking** - Know when data has been modified with `IsDirty` flag

### Smart Grid Layout
- **6-column Bootstrap-style grid** - Responsive layout system
- **`[GridColumn]` attribute** - Control field width (1-6 columns)
- **`[Group]` attribute & `GroupDetail`** - Group related properties into ordered, labeled `GroupBox` containers with per-group column spans
- **Auto-sizing** - Calculates ideal form dimensions
- **Labels above controls** - Clean, modern layout

### Dropdown Support
- **Attribute-based providers** - `[DropdownSource(typeof(Provider))]` attribute
- **Dependency tracking** - `[WatchProperties]` for cascading dropdowns
- **Sync & Async providers** - Support both `IDropdownSourceProviderSync` and `IDropdownSourceProviderAsync`
- **Auto-refresh** - Dependent dropdowns update automatically when watched properties change

### Extensible Handler Pipeline
- **Plug-and-play architecture** - Register custom handlers for reactive behaviors
- **Built-in handlers** - `EnabledWhen`, `VisibleWhen`, `ClearWhen`, `Compute`, `Readonly`, `Validation`, and `Dropdown` handlers included
- **IWatchFactory interface** - Create custom handlers that automatically integrate
- **Priority-based execution** - Control handler execution order
- **Attribute-driven** - Handlers activate based on property attributes

### Themed Controls
- **AcrylicControl & `Form.EnableAcrylic(...)`** - Flicker-free Windows 11 DWM Acrylic/Mica/Tabbed backdrop surfaces using 32-bit premultiplied ARGB DIB compositing (`DwmBackdrop.PaintComposited`), edge-scoped margins (Left/Right/Top/Bottom/Full/Custom), automatic DPI/resize syncing, and Windows 10/11 21H2 solid fallback
- **OButton** - Modern rounded button with semantic `ThemeType` (`Default`, `Primary`, `Success`, `Warning`, `Danger`, `DefaultPrimary`), hover/press states, split dropdown menu, and async `LoadingCircle` integration
- **AnimatedPanel** - Smooth view navigation and transitions
- **LoadingCircle** - Theme-aware animated spinner control
- **RatingControl** - Interactive star rating input
- **BaseView** - Base control for creating custom views
- **OneForm** - Enhanced form with async task queue, loading overlay, and `BindTheme(IThemeManager)` support

### Advanced Features
- **Placeholders** - `[Placeholder("...")]` populates `TextBox.PlaceholderText` on string and file fields
- **Computed Properties** - `[Compute("MethodName")]` executes methods to calculate values
- **Conditional Enabling** - `[EnabledWhen]` for dynamic control state
- **Conditional Visibility** - `[VisibleWhen]` for dynamic control visibility
- **Conditional Clearing** - `[ClearWhen]` to clear values based on conditions
- **Property Watching** - `[WatchProperty]` and `[WatchProperties]` for reactive monitoring
- **File Selection** - `[File(filter, multiselect)]` for file pickers
- **Validation Support** - Built-in validation with `ErrorProvider`
- **Change Management** - `RejectChanges()` and `AcceptChanges()` for commit/rollback transactions
- **Dependency Injection** - First-class DI support with `IServiceProvider`
- **SOLID Architecture** - Clean codebase following SOLID & DRY principles

## 📦 Installation

Install via NuGet Package Manager:

```bash
dotnet add package CoreOne.Winforms
```

Or via Package Manager Console:

```powershell
Install-Package CoreOne.Winforms
```

## 🎯 Quick Start

### 1. Define Your Model

```csharp
using CoreOne.Winforms.Attributes;
using CoreOne.Winforms.Models;

public class Customer
{
    [Group(1)]
    [GridColumn(GridColumnSpan.Half)]  // Takes 3 columns (half of 6)
    public string FirstName { get; set; } = string.Empty;

    [Group(1)]
    [GridColumn(GridColumnSpan.Half)]
    public string LastName { get; set; } = string.Empty;

    [Group(1)]
    public DateTime BirthDate { get; set; } = DateTime.Today.AddYears(-25);

    [Group(2)]
    [Placeholder("name@example.com")]
    [GridColumn(GridColumnSpan.Half)]
    public string Email { get; set; } = string.Empty;

    [Group(2)]
    [Placeholder("https://example.com")]
    [GridColumn(GridColumnSpan.Half)]
    public string? Website { get; set; }

    [Group(3)]
    [DropdownSource(typeof(CountryProvider))]
    [GridColumn(GridColumnSpan.Half)]
    public string Country { get; set; } = string.Empty;

    [Group(3)]
    [DropdownSource(typeof(StateProvider))]
    [WatchProperty(nameof(Country))]  // Refreshes when Country changes
    [GridColumn(GridColumnSpan.Half)]
    public string? State { get; set; }

    [Group(4)]
    public bool IsActive { get; set; } = true;

    [Group(4)]
    [EnabledWhen(nameof(IsActive), true)]  // Only enabled when IsActive is true
    [ClearWhen(nameof(IsActive), false)]   // Clears value when IsActive becomes false
    public string? ActiveNotes { get; set; }

    [Group(5)]
    [Rating(5)]  // Display as 5-star rating control
    [GridColumn(GridColumnSpan.Half)]
    public int CustomerRating { get; set; } = 4;

    [Group(5)]
    [Compute(nameof(CalculateTotalScore))]
    [WatchProperties(nameof(CustomerRating), nameof(IsActive))]
    [GridColumn(GridColumnSpan.Half)]
    public decimal TotalScore { get; set; }

    [Group(4)]
    [File("All Files (*.*)|*.*")]  // File picker control
    [Placeholder("Select a file...")]
    [VisibleWhen(nameof(IsActive), true)]
    public string? AttachmentPath { get; set; }

    [Ignore]  // Won't generate a control
    public int InternalId { get; set; }

    public decimal CalculateTotalScore(int customerRating, bool isActive) =>
        isActive ? customerRating * 10 : 0;
}
```

### 2. Setup Dependency Injection & Theme

```csharp
using CoreOne.Winforms;
using CoreOne.Winforms.Extensions;
using CoreOne.Winforms.Theming;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

// Registers ModelBinder, control factories, watch handlers, IControlStylers, and IThemeManager (defaults to ThemePreset.Light)
services.AddFormServices();

// Optional: override the startup theme with a built-in preset or custom AppTheme
services.AddTheme(ThemePreset.Dark);

// Register your dropdown providers
services.AddSingleton<CountryProvider>();
services.AddSingleton<StateProvider>();

using var serviceProvider = services.BuildServiceProvider();
Startup.Run<MyForm>(serviceProvider);
```

### 3. Create and Use ModelControl

```csharp
using CoreOne.Winforms;
using CoreOne.Winforms.Controls;
using CoreOne.Winforms.Events;
using CoreOne.Winforms.Forms;
using CoreOne.Winforms.Models;

public class MyForm : OneForm
{
    private readonly ModelControl ModelControl;

    public MyForm(IServiceProvider services)
    {
        var modelBinder = services.GetRequiredService<IModelBinder>();
        var themeManager = services.GetRequiredService<IThemeManager>();

        ModelControl = new ModelControl(services, modelBinder) {
            Dock = DockStyle.Fill
        };
        ModelControl.SaveClicked += OnSaveClicked;
        Controls.Add(ModelControl);

        // Bind model with ordered group definitions
        var context = ModelContext.Create(new Customer { FirstName = "John", LastName = "Doe" })
            .AddGroup(new GroupDetail(1, "Personal Information", priority: 100, GridColumnSpan.Half))
            .AddGroup(new GroupDetail(2, "Contact Details", priority: 90, GridColumnSpan.Half))
            .AddGroup(new GroupDetail(3, "Location", priority: 80, GridColumnSpan.Half))
            .AddGroup(new GroupDetail(4, "Status", priority: 70, GridColumnSpan.Half))
            .AddGroup(new GroupDetail(5, "Ratings", priority: 60, GridColumnSpan.Full));

        ModelControl.SetModel(context);

        // Bind form to IThemeManager for live Light/Dark/Custom switching (including dark title bar)
        BindTheme(themeManager);
    }

    private void OnSaveClicked(object? sender, ModelSavedEventArgs e)
    {
        if (!e.IsValid)
        {
            MessageBox.Show("Please fix validation errors");
            return;
        }

        var customer = ModelControl.GetModel<Customer>();
        MessageBox.Show($"Saved: {customer?.FirstName} {customer?.LastName}");
        ModelControl.AcceptChanges();  // Commit changes and clear dirty flag
    }

    private void OnCancelClicked(object? sender, EventArgs e)
    {
        ModelControl.RejectChanges();  // Rollback all changes
    }
}
```

## 🎨 Theming System

CoreOne.Winforms includes a first-class, reactive theming system built around `ITheme`, `IThemeManager`, and a priority-ordered `IControlStyler` pipeline.

### Built-in Presets & Live Switching

`AddFormServices()` registers `IThemeManager` defaulting to `ThemePreset.Light` (Modern Light). You can switch themes at startup or live at runtime:

```csharp
// Startup via DI
services.AddFormServices()
        .AddTheme(ThemePreset.Dark);   // ThemePreset.Light, ThemePreset.Dark, or ThemePreset.System

// Live runtime switching (automatically updates all bound OneForm & ModelControl instances)
var themeManager = services.GetRequiredService<IThemeManager>();
themeManager.SetTheme(ThemePreset.Dark);
themeManager.SetTheme(ThemePreset.Light);
themeManager.SetTheme(ThemePreset.System); // Restores native Windows control rendering
```

### Creating a Custom Theme (`AppTheme`)

Define custom themes by composing a `ThemePalette` (60/30/10 surfaces, borders, text, semantic accents, and recessed disabled colors), optional `ThemeMetrics`, and `ThemeTypography`:

```csharp
var dracula = new AppTheme("Dracula", new ThemePalette {
    CanvasBg = Color.FromArgb(40, 42, 54),
    SurfaceBg = Color.FromArgb(64, 68, 88),
    SubtleBg = Color.FromArgb(74, 78, 100),
    HeaderBg = Color.FromArgb(33, 34, 44),
    ActiveFill = Color.FromArgb(68, 71, 90),
    BorderHairline = Color.FromArgb(84, 88, 112),
    BorderFocus = Color.FromArgb(255, 121, 198),
    TextPrimary = Color.FromArgb(248, 248, 242),
    TextMuted = Color.FromArgb(98, 114, 164),
    TextOnAccent = Color.FromArgb(40, 42, 54),
    AccentPrimary = Color.FromArgb(189, 147, 249),
    AccentHover = Color.FromArgb(255, 121, 198),
    Success = Color.FromArgb(80, 250, 123),
    Warning = Color.FromArgb(255, 184, 108),
    Danger = Color.FromArgb(255, 85, 85),
    DisabledBg = Color.FromArgb(24, 25, 34),
    DisabledText = Color.FromArgb(98, 114, 164)
}) {
    IsDark = true,
    Metrics = new ThemeMetrics { BorderRadius = 6, ControlHeight = 28 }
};

themeManager.SetTheme(dracula);
```

### Applying or Binding Themes to Any Control

```csharp
// One-time application to a control tree
myPanel.ApplyTheme(themeManager);

// Live subscription (applies immediately and re-styles on every SetTheme call; auto-disposes with control)
myPanel.BindTheme(themeManager);
```

### Custom Control Stylers (`IControlStyler`)

Override styling for any control type (or add styling for your own custom controls) by implementing `ControlStyler<TControl>` with a higher `Priority` than the built-in stylers (`100` for CoreOne controls, `50` for standard inputs/menus, `40` for labels/groups, `0` for containers):

```csharp
using CoreOne.Winforms.Services.ControlStylers;
using CoreOne.Winforms.Theming;

public sealed class CustomTextBoxStyler : ControlStyler<TextBox>
{
    public override int Priority => 200; // Overrides built-in TextBoxStyler (50)

    protected override void OnApply(TextBox control, ITheme theme)
    {
        control.BackColor = control.Enabled && !control.ReadOnly
            ? theme.Palette.SurfaceBg
            : theme.Palette.DisabledBg;
        control.ForeColor = theme.Palette.TextPrimary;
        control.Font = theme.Typography.Body;
    }
}

// Register all custom stylers from an assembly
services.AddControlStylersFromTypeAssembly<CustomTextBoxStyler>();
```

See [samples/SimpleForm](samples/SimpleForm) for a complete runnable demo with 7 toggleable themes (`Modern Light`, `Modern Dark`, `Dracula`, `Ocean Indigo`, `Forest Emerald`, `Midnight Rose`, and `System Default`).

## 📚 Advanced Usage

### Creating Custom Dropdown Providers

**Synchronous Provider:**

```csharp
using CoreOne.Winforms;
using CoreOne.Winforms.Models;

public class CountryProvider : IDropdownSourceProviderSync
{
    public void Initialize(IWatchHandler context) { }
    
    public IEnumerable<DropdownItem> GetItems(object model)
    {
        return
        [
            new DropdownItem("US", "United States"),
            new DropdownItem("CA", "Canada"),
            new DropdownItem("MX", "Mexico")
        ];
    }
    
    public void Dispose() { }
}
```

**Dependent (Cascading) Provider:**

```csharp
public class StateProvider : IDropdownSourceProviderSync
{
    public void Initialize(IWatchHandler context) { }
    
    public IEnumerable<DropdownItem> GetItems(object model)
    {
        var customer = (Customer)model;
        
        return customer.Country switch
        {
            "US" => 
            [
                new DropdownItem("CA", "California"),
                new DropdownItem("TX", "Texas"),
                new DropdownItem("NY", "New York")
            ],
            "CA" => 
            [
                new DropdownItem("ON", "Ontario"),
                new DropdownItem("BC", "British Columbia")
            ],
            _ => []
        };
    }
    
    public void Dispose() { }
}
```

**Async Provider (for API calls):**

```csharp
public class ProductCategoriesProvider(HttpClient httpClient) : IDropdownSourceProviderAsync
{
    public void Initialize(IWatchHandler context) { }
    
    public async Task<IEnumerable<DropdownItem>> GetItemsAsync(object model)
    {
        var categories = await httpClient.GetFromJsonAsync<Category[]>("/api/categories");
        return categories?.Select(c => new DropdownItem(c.Id.ToString(), c.Name)) ?? [];
    }
    
    public void Dispose() => httpClient?.Dispose();
}
```

### Creating Custom Watch Handlers

Extend the library with custom reactive handlers using the `WatchFactoryFromAttribute<TAttribute>` base class:

```csharp
using CoreOne.Winforms;
using CoreOne.Winforms.Services.WatchHandlers;

// 1. Create your custom attribute
[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class CustomWhenAttribute(string propertyName, object? expectedValue) 
    : WhenAttribute(propertyName, expectedValue)
{
}

// 2. Create the handler factory
public class CustomWhenHandler : WatchFactoryFromAttribute<CustomWhenAttribute>
{
    // Private nested implementation class
    private class CustomWhenHandlerInstance(PropertyGridItem gridItem, CustomWhenAttribute[] attributes)
        : WhenHandler(gridItem, attributes)
    {
        protected override void OnCondition(object model, IReadOnlyList<bool> flags)
        {
            // Custom logic when condition changes
            var shouldApply = flags.All(f => f);
            PropertyGridItem.InputControl.CrossThread(() => 
            {
                PropertyGridItem.InputControl.BackColor = shouldApply 
                    ? Color.LightGreen 
                    : Color.White;
            });
        }
    }
    
    protected override IWatchHandler? OnCreateInstance(
        PropertyGridItem gridItem, 
        CustomWhenAttribute[] attributes)
    {
        return new CustomWhenHandlerInstance(gridItem, attributes);
    }
}

// 3. Register (auto-registered via AddFormServices if in same assembly)
// Manual: services.AddSingleton<IWatchFactory, CustomWhenHandler>();

// 4. Use it
public class MyModel
{
    public bool IsActive { get; set; }
    
    [CustomWhen(nameof(IsActive), true)]
    public string ActiveField { get; set; }
}
```

### Monitoring Property Changes

```csharp
// Subscribe to property changes
var subscription = _modelControl.PropertyChanged?.Subscribe(change =>
{
    Console.WriteLine($"Property '{change.PropertyName}' changed " +
                     $"from '{change.OldValue}' to '{change.NewValue}'");
});

// Later, dispose to unsubscribe
subscription?.Dispose();
```

### Available Attributes

| Attribute | Purpose | Example |
|-----------|---------|---------|
| `[GridColumn(GridColumnSpan)]` | Control column span (1-6) | `[GridColumn(GridColumnSpan.Full)]` |
| `[Group(groupId)]` | Group related properties into a `GroupBox` configured via `GroupDetail` | `[Group(1)]` |
| `[Placeholder(text)]` | Set `TextBox.PlaceholderText` when empty | `[Placeholder("https://example.com")]` |
| `[DropdownSource(typeof(Provider))]` | Specify dropdown provider | `[DropdownSource(typeof(CountryProvider))]` |
| `[WatchProperty("prop")]` | Watch single property | `[WatchProperty(nameof(Country))]` |
| `[WatchProperties("prop1", "prop2")]` | Watch multiple properties | `[WatchProperties(nameof(FirstName), nameof(LastName))]` |
| `[EnabledWhen("prop", value, comparison)]` | Conditionally enable control | `[EnabledWhen(nameof(IsActive), true)]` |
| `[VisibleWhen("prop", value, comparison)]` | Conditionally show/hide control | `[VisibleWhen(nameof(ShowAdvanced), true)]` |
| `[ClearWhen("prop", value, comparison)]` | Clear value when condition met | `[ClearWhen(nameof(IsActive), false)]` |
| `[Compute("MethodName")]` | Execute method to compute value | `[Compute("CalculateTotal")]` |
| `[File(filter, multiselect)]` | File/folder picker control | `[File("Text files (*.txt)|*.txt", false)]` |
| `[Rating(maxRating)]` | Star rating control | `[Rating(5)]` |
| `[Ignore]` | Skip property in form generation | `[Ignore]` |
| `[Visible(bool)]` | Control visibility | `[Visible(false)]` |

### Grid Column Spans

```csharp
public enum GridColumnSpan
{
    None = 0,
    One = 1,         // 1/6 width
    Two = 2,         // 1/3 width
    Three = 3,       // 1/2 width (Half width)
    Four = 4,        // 2/3 width
    Five = 5,        // 5/6 width
    Six = 6,         // Full width
    Default = Six    // Default is full width (6 columns)
}
```

### Grouping Controls

The `[Group]` attribute allows you to visually organize related properties into labeled sections using GroupBox containers:

```csharp
public class Employee
{
    [Group("Personal Information")]
    public string FirstName { get; set; }
    
    [Group("Personal Information")]
    public string LastName { get; set; }
    
    [Group("Personal Information")]
    public DateTime DateOfBirth { get; set; }
    
    [Group("Employment Details")]
    public string Department { get; set; }
    
    [Group("Employment Details")]
    [Rating(5)]
    public int PerformanceRating { get; set; }
    
    // No group - will be rendered at the top
    public string EmployeeId { get; set; }
}
```

**Key Features:**
- Properties with the same group title are grouped together
- Groups are rendered in alphabetical order
- Properties without `[Group]` appear first (ungrouped section)
- Each group maintains the 6-column grid layout internally
- Groups can be combined with all other attributes (`[GridColumn]`, `[EnabledWhen]`, etc.)

## 🎨 Themed Controls

### OButton - Modern Button Control

```csharp
var button = new OButton
{
    Text = "Save",
    ThemeType = ThemeType.Primary, // Semantic colors resolved from active ITheme
    Width = 120,
    Height = 35
};
```

### AnimatedPanel - Transitions & Animations

```csharp
var panel = new AnimatedPanel();
// Built-in transition support for smooth animations
```

### LoadingCircle

```csharp
var loading = new LoadingCircle
{
    Active = true,
    Color = Color.Blue
};
```

### RatingControl - Star Rating

```csharp
var rating = new RatingControl
{
    MaxRating = 5,
    Value = 3
};

rating.ValueChanged += (s, e) => 
{
    Console.WriteLine($"Rating changed to: {rating.Value}");
};
```

## 🪟 Windows 11 Acrylic & Mica Backdrop

`CoreOne.Winforms` provides generic, flicker-free Windows 11 Acrylic, Mica, and Tabbed backdrop support (`DWMWA_SYSTEMBACKDROP_TYPE`, Windows 11 22H2 / OS build `22621+`) with automatic solid-color fallback on older Windows versions.

### Quick Start: Acrylic Sidebar (or Top/Right/Bottom/Full Surface)

1. **Create an owner-drawn surface** by subclassing `AcrylicControl` (or subscribing to `AcrylicControl.PaintSurface`):

```csharp
using CoreOne.Winforms.Controls;

public sealed class AppSidebar : AcrylicControl
{
    private readonly Font ItemFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    private readonly StringFormat LabelFormat = CreateLabelStringFormat();

    public AppSidebar()
    {
        Dock = DockStyle.Left;
        Width = 220;
        FallbackBackColor = Color.FromArgb(30, 30, 30);          // Windows 10 / 11 21H2 solid fallback
        BackdropTint = Color.FromArgb(145, 10, 12, 16);          // Translucent dark wash over Acrylic
    }

    protected override void OnPaintSurface(Graphics g)
    {
        // AcrylicControl automatically runs inside DwmBackdrop.PaintComposited (32-bit ARGB DIB)
        // with AntiAlias + AntiAliasGridFit when Acrylic is active.
        var pill = new Rectangle(10, 16, Width - 21, 38);
        using var pillBrush = new SolidBrush(Color.FromArgb(40, 255, 255, 255));
        g.FillRectangle(pillBrush, pill);

        using var textBrush = new SolidBrush(Color.FromArgb(203, 213, 225));
        // Always use GDI+ Graphics.DrawString (never TextRenderer.DrawText or ClearTypeGridFit) over DWM glass
        g.DrawString("Dashboard", ItemFont, textBrush, new RectangleF(20, pill.Y, pill.Width - 20, pill.Height), LabelFormat);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ItemFont.Dispose();
            LabelFormat.Dispose();
        }
        base.Dispose(disposing);
    }
}
```

2. **Enable Acrylic on any `Form`** (`OneForm` or standard `System.Windows.Forms.Form`) with a single line:

```csharp
using CoreOne.Winforms.Extensions;
using CoreOne.Winforms.Models;

public partial class MainForm : OneForm
{
    private readonly AppSidebar Sidebar = new();

    public MainForm(IThemeManager themeManager)
    {
        Controls.Add(Sidebar);

        // Automatically wires HandleCreated, DpiChanged, SizeChanged, DockChanged, VisibleChanged,
        // notifies IAcrylicSurface.SetAcrylicEnabled(...), and cleans up on disposal.
        this.EnableAcrylic(
                Sidebar,
                SystemBackdropType.Acrylic,
                BackdropDesignMode.Dark,
                BackdropEdge.Auto) // Auto infers Left/Right/Top/Bottom/Full from Sidebar.Dock
            .BindTheme(themeManager); // Optional: syncs DWM dark/light mode when IThemeManager switches themes
    }
}
```

### Other Usage Modes

- **Whole-form Acrylic/Mica**: `this.EnableAcrylic(SystemBackdropType.Mica, BackdropDesignMode.Dark);`
- **Custom DWM margins** (e.g. left sidebar + top header combined):
  ```csharp
  this.EnableAcrylic(() => new MARGINS(left: sidebar.Width, right: 0, top: header.Height, bottom: 0));
  ```
- **Low-level 32-bit DIB compositing** on your own custom `Control` implementing `IAcrylicSurface`:
  ```csharp
  DwmBackdrop.PaintComposited(e.Graphics, Width, Height, g => {
      g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
      // GDI+ drawing here preserves exact premultiplied alpha for DWM
  });
  ```

### Important WinForms DWM Rules (Handled Automatically by `AcrylicControl` & `AcrylicHost`)
- **No standard child controls inside an Acrylic surface**: Child WinForms controls (`Button`, `Label`, `Panel`) paint with GDI and zero the alpha channel; paint all elements inside `OnPaintSurface`.
- **Use `Graphics.DrawString` with `AntiAliasGridFit`**: Never use `TextRenderer.DrawText` or `ClearTypeGridFit` over DWM glass.
- **Scoped margins prevent bleed-through**: Docking your surface to an edge (`Left`, `Right`, `Top`, `Bottom`) keeps the main content area 100% opaque so pure-black pixels in sibling controls never become transparent.
- **Theme-safe**: `AcrylicSurfaceStyler` automatically updates `FallbackBackColor`, `ForeColor`, and `Font` from `ITheme` while preserving `BackColor = Color.Black` whenever Acrylic is active.

## 🏗️ Architecture

CoreOne.Winforms follows **SOLID & DRY principles** with a clean, extensible architecture:

### Design Patterns
- **Factory Pattern** - Priority-based chain of responsibility for control/handler creation
- **Template Method Pattern** - `WatchHandler` base class with `OnInitialize`/`OnRefresh` hooks
- **Observer Pattern** - Reactive programming with `Subject<T>` for property changes
- **Strategy Pattern** - Interchangeable animation algorithms (`TransitionLinear`, `TransitionBounce`)

### Core Services
- **IModelBinder** - Two-way binding between models and controls
- **IPropertyGridItemFactory** - Property grid item creation with labels
- **IGridLayoutManager** - 6-column Bootstrap-style responsive layout
- **IThemeManager** - Reactive theme state (`BehaviorSubject<ITheme>`), control tree styling, and auto-disposing `BindTheme`
- **ControlStateManager** - Theme-aware control state management (`Normal`/`Hover`/`Pressed`)
- **FormContainerHostService** - Hosted form services lifecycle management

### Extensibility Points
- **IControlFactory** - Control creation based on types/attributes
  - **Priority 100+**: Attribute-based (`[Rating]`, `[DropdownSource]`, `[File]`)
  - **Priority 0**: Type-based (String, Numeric, Boolean, DateTime, Enum)
- **IControlStyler** - Priority-ordered theme application chain (`ControlStyler<TControl>`)
  - **Priority 100**: CoreOne custom controls (`OButton`, `RatingControl`, `LoadingCircle`)
  - **Priority 50**: Standard inputs & menus (`TextBox`, `ComboBox`, `NumericUpDown`, `CheckBox`, `DateTimePicker`, `Button`, `ToolStrip`/`MenuStrip`/`ContextMenuStrip`)
  - **Priority 40**: Chrome & labels (`GroupBox`, `Label`)
  - **Priority 0**: Containers (`Form`, `UserControl`, `Panel`, `TableLayoutPanel`)
- **IWatchFactory** - Reactive property watch handlers
  - `EnabledWhenHandler` - Conditional enabling
  - `VisibleWhenHandler` - Conditional visibility
  - `ClearWhenHandler` - Conditional value clearing
  - `ComputeHandler` - Computed properties
  - `ReadonlyHandler` - Read-only enforcement
  - `ValidationHandler` - Model validation with `ErrorProvider`
  - `DropdownHandler` - Cascading dropdown refresh
- **Dependency Injection** - Constructor injection with `IServiceProvider`
- **Reactive Programming** - Observable changes with `Subject<T>`

### Factory Priority System

Factories use a priority-based chain of responsibility to determine property handling:
- **Priority 100+**: Attribute-based factories (e.g., `[Rating]`, `[File]`, `[DropdownSource]`)
- **Priority 0**: Type-based factories (e.g., String, Numeric, Boolean, DateTime, Enum)

**Custom Factory Example:**
```csharp
public class MyCustomFactory : IControlFactory
{
    public int Priority => 50;  // Medium priority (checked before type-based)
    
    public bool CanHandle(Metadata property) 
    {
        // Check if this factory can handle the property
        return property.PropertyType == typeof(MyCustomType);
    }
    
    public ControlContext? CreateControl(
        Metadata property, 
        object model, 
        Action<object?> onValueChanged) 
    {
        // Create and return custom control context
        var control = new MyCustomControl();
        return new MyCustomControlContext(control, onValueChanged);
    }
}
```

### Handler Pipeline

The watch handler pipeline enables plug-and-play reactive behaviors:

1. **Auto-Discovery**: Handlers register via `AddFormServices()` (scans assembly for `IWatchFactory`)
2. **Property Matching**: Each factory checks `CanHandle()` during binding
3. **Handler Creation**: Matching factories create handler instances via `OnCreateInstance()`
4. **Initialization**: `OnInitialize()` sets up dependencies and metadata
5. **Reactive Execution**: `OnRefresh()` executes when watched properties change

**Template Method Pattern**:
```csharp
public abstract class WatchHandler : IWatchHandler
{
    protected virtual void OnInitialize(object model) { }  // Setup
    protected virtual void OnRefresh(object model, bool isFirst) { }  // React to changes
    protected override void OnDispose() { }  // Cleanup
}
```

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🔗 Links

- [GitHub Repository](https://github.com/jlopez788/CoreOne.Winforms)
- [NuGet Package](https://www.nuget.org/packages/CoreOne.Winforms)
- [Report Issues](https://github.com/jlopez788/CoreOne.Winforms/issues)

## 📝 Requirements

- .NET 9.0, .NET 10.0, or .NET 11.0
- Windows OS (WinForms)
- Visual Studio 2022 or later (recommended)

---

**Made with ❤️ by Juan Lopez**
