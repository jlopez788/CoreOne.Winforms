---
name: coreone-winforms
description: 'Guide for CoreOne.Winforms and CoreOne.Drawing: dynamic model-based WinForms (ModelControl, ModelDialog, 6-column grid & grouping), reactive attributes & WatchHandlers ([Group], [Multiline], [Password], [Folder], [VisibleWhen], [EnabledWhen], [Compute], [DropdownSource]), reactive theming & custom color palettes (ITheme, AppTheme, ThemePreset, IThemeManager, IControlStyler), Windows 11 Acrylic/Mica surfaces (AcrylicControl, AcrylicHost, EnableAcrylic), view navigation (AnimatedPanel, BaseView, TypeViewManager), async controls (OButton, LoadingCircle), Startup/DI, Transitions, and CoreOne.Drawing. Load instead of reading source files.'
---

# CoreOne.Winforms & CoreOne.Drawing Skill Guide

`CoreOne.Winforms` is a dynamic, attribute-driven WinForms UI library built on top of `CoreOne` and `CoreOne.Drawing` (GDI+ helpers, `GraphicsBuffer`, `GColor`, color/graphics extensions).

> **IMPORTANT TOKEN-SAVING RULE FOR AI AGENTS**:
> When building WinForms apps, views, models, dropdown providers, custom control factories, or tests that consume `CoreOne.Winforms` or `CoreOne.Drawing`, **do NOT read or grep `src/CoreOne.Winforms/**` or `src/CoreOne.Drawing/**` just to look up method signatures, attributes, or overloads**.
> Instead, consult [./references/api-signatures.md](./references/api-signatures.md) and the domain guides below.
> For foundational `CoreOne` types (`IResult`, `Result`, `Subject<T>`, `Metadata`, `ServiceInitializer`, `BaseService`, `ValidateModel`, `AToken`/`SToken`, `[Service]`), load the companion **`coreone` skill** at [../coreone/SKILL.md](../coreone/SKILL.md).

## Domain Reference Guides

| Area | Reference File | Key Types & Features | When to Load |
|------|----------------|----------------------|--------------|
| **0. Complete C# API Signature Index** | [./references/api-signatures.md](./references/api-signatures.md) | Pure C# declarations across `CoreOne.Winforms` and `CoreOne.Drawing` | **Load first** whenever you need exact signatures, constructors, properties, or constraints without reading source code. |
| **1. Model Binding, Layout & Factories** | [./references/model-binding-and-layout.md](./references/model-binding-and-layout.md) | `ModelControl`, `ModelDialog`, `ShowModelDialog<T>`, `ModelContext`, `IModelBinder`, `GroupDetail`, `GridColumnSpan`, `IControlFactory`, `IGridLayoutManager`, `ControlContext` | Generating embedded forms or modal dialogs from models, configuring groups/columns, committing/rolling back changes, or writing custom `IControlFactory` implementations. |
| **2. Attributes & Reactive Watch Handlers** | [./references/attributes-and-watch-handlers.md](./references/attributes-and-watch-handlers.md) | `[Group]`, `[GridColumn]`, `[Ignore]`, `[Placeholder]`, `[Multiline]`, `[Password]`, `[File]`, `[Folder]`, `[Rating]`, `[DropdownSource]`, `[WatchProperty]`, `[Compute]`, `[EnabledWhen]`, `[VisibleWhen]`, `[ClearWhen]`, `IDropdownSourceProviderSync`/`Async`, `IWatchFactory`, `WatchHandler` | Configuring reactive model attributes, multiline/password/folder inputs, cascading dropdowns, computed fields, conditional visibility/enablement, or custom `IWatchFactory` handlers. |
| **3. Controls, Theming, Views & Startup** | [./references/controls-and-views.md](./references/controls-and-views.md) | `Startup`, `AddFormServices()`, `AddTheme()`, `ITheme`, `AppTheme`, `ThemePalette`, `ThemePreset`, `IThemeManager`, `IControlStyler`, `OneForm`, `AnimatedPanel`, `BaseView`, `TypeViewManager`, `OButton`, `LoadingCircle`, `RatingControl`, `ControlExtension` | Bootstrapping WinForms apps with DI, custom color palettes & live theme switching, view navigation (`AnimatedPanel` + `BaseView`), async loading (`OButton.Clicked`, `LoadingCircle`), and `CrossThread`/`CrossThreadAsync`. |
| **4. Transitions & `CoreOne.Drawing`** | [./references/transitions-and-drawing.md](./references/transitions-and-drawing.md) | `Transition`, `Animation`, `TransitionChain`, `ITransitionType`, `TransitionExtensions`, `Drawings`, `GraphicsBuffer`, `GColor`, `ColorExtensions`, `GraphicExtensions` | Animating control/object properties or using GDI+ double-buffered rendering, gradients, rounded rectangles, and color manipulation. |
| **5. Windows 11 Acrylic & DWM Backdrop** | [./references/acrylic-and-backdrop.md](./references/acrylic-and-backdrop.md) | `AcrylicControl`, `IAcrylicSurface`, `AcrylicHost`, `DwmBackdrop`, `MARGINS`, `SystemBackdropType`, `BackdropDesignMode`, `BackdropEdge`, `AcrylicSurfaceStyler`, `Form.EnableAcrylic(...)` | Adding flicker-free Windows 11 Acrylic/Mica sidebars, headers, panels, or whole-form glass with 32-bit DIB compositing and Windows 10 fallback. |

---

## Quick Decision Rules

1. **DI Registration & Startup**: Use `Startup.Run<MainForm>(services => { ... })` (automatically calls `AddFormServices()`, sets `Startup.Services`, and disposes the provider) or call `services.AddFormServices()` manually. Scan dropdown providers via `services.AddDropdownProvidersFromTypeAssembly<T>()`.
2. **Dynamic Forms & Modal Editing**: For embedded forms, pass `new ModelContext(model)` to `modelControl.SetModel(context)` (use `[Group("Title")]` or `AddGroup(...)` for sections, `AcceptChanges()`/`RejectChanges()` for transactions). For one-liner modal editing, call `ModelDialog.Show(model, owner)` or `form.ShowModelDialog(model)` (returns `IResult<T>`).
3. **Theming & Custom Colors**: `AddFormServices()` registers `IThemeManager` (default `ThemePreset.Light`) and built-in `IControlStyler`s. Override colors by cloning a preset (`ThemePreset.Dark.CreateTheme().Palette with { AccentPrimary = ... }`) inside `new AppTheme("Custom", palette) { IsDark = true }`, register via `services.AddTheme(...)`, and switch live via `themeManager.SetTheme(...)` with `OneForm.BindTheme(themeManager)` / `control.BindTheme(themeManager)`.
4. **Windows 11 Acrylic/Mica Surfaces**: Subclass `AcrylicControl` (or handle `PaintSurface`), never place child WinForms controls inside it, draw text via GDI+ `Graphics.DrawString` (`AntiAliasGridFit`), and wire on the host form via `form.EnableAcrylic(surface).BindTheme(themeManager)`.
5. **Async UI & Loading**: Use `OButton.Clicked = async ct => { ... };` (not the `Click` event) for automatic built-in `LoadingCircle` spinner feedback, or `loadingCircle.InvokeAsync(async ct => ...)` / `OneForm.RunAsyncTask(...)`. Marshal to UI thread with `control.CrossThread(...)` or `control.CrossThreadAsync(...)`.
6. **View Navigation**: Inherit views from `BaseView`, register via `TypeViewManager.RegisterViews(assembly)` (strips `"View"` suffix), assign to `animatedPanel.ViewManager`, call `animatedPanel.SetHomePage("Home")`, and navigate with `OnChangeView("Target", args)`.
7. **Companion `CoreOne` Skill**: `CoreOne.Winforms` depends on `CoreOne`. Installing `CoreOne.Winforms` via NuGet automatically provisions both `coreone` and `coreone-winforms` skills to `.github/skills/`.
