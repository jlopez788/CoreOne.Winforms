# Attributes & Reactive Watch Handlers

`CoreOne.Winforms` uses property attributes and an extensible `IWatchFactory` / `IWatchHandler` pipeline to drive reactive UI behaviors without manual event wiring.

---

## 1. Layout & Visibility Attributes

- **`[Group(int groupId)]` / `[Group(string title, int priority = 0, GridColumnSpan columnSpan = GridColumnSpan.Full)]`**: Assigns the property to a `GroupBox` section (the string overload auto-registers the `GroupDetail` in `ModelContext`).
- **`[GridColumn(GridColumnSpan span)]`**: Sets the 1–6 column width (`GridColumnSpan.Half`, `GridColumnSpan.Full`, etc.).
- **`[Ignore]`**: Excludes a property or field from `ModelContext.Properties` and form generation.
- **`[VisibleWhen(bool isVisible)]`**: Statically hides/shows the field (`false` omits it from layout with `GridColumnSpan.None`).
- **`[VisibleWhen(nameof(Prop), expectedValue, ComparisonType.EqualTo)]`**: Reactively shows/hides the field container via `VisibleWhenHandler` (`AllowMultiple = true`, combined with AND logic).

---

## 2. Specialized Input Attributes

- **`[Rating(int maxRating = 5)]`**: Renders a numeric property as a `RatingControl`.
- **`[File(string filter = "All Files (*.*)|*.*", bool multiselect = false)]`**: Renders a string property with an `OpenFileDialog` picker button.
- **`[Folder(string description = "", bool showNewFolderButton = true)]`**: Renders a string property with a `FolderBrowserDialog` picker button.
- **`[Multiline(int lines = 4, ScrollBars scrollBars = ScrollBars.Vertical)]`**: Renders a string property as a multiline `TextBox` with preserved height.
- **`[Password]` / `[Password('*')]`**: Masks a string property's `TextBox` with the system password character (default) or a custom mask character.
- **`[Placeholder(string text)]`**: Sets `TextBox.PlaceholderText` on string, `[File]`, and `[Folder]` properties when empty.
- **`[DropdownSource(typeof(TProvider))]` / `[DropdownSource<TProvider>]`**: Renders a `ComboBox` populated by a DI-registered `IDropdownSourceProviderSync` or `IDropdownSourceProviderAsync` (scan all providers in an assembly with `services.AddDropdownProvidersFromTypeAssembly<T>()`).

### Dropdown Providers & Cascading Dropdowns
```csharp
public class StateProvider(ILocationService locations) : IDropdownSourceProviderAsync
{
    public void Initialize(IWatchHandler handler) { }

    public async Task<IEnumerable<DropdownItem>> GetItemsAsync(object model)
    {
        if (model is not Customer c || string.IsNullOrEmpty(c.Country))
            return [];
        var states = await locations.GetStatesAsync(c.Country);
        return states.Select(s => new DropdownItem(s.Name, s.Code));
    }

    public void Dispose() { }
}
```
Decorate the dependent property with `[WatchProperty(nameof(Customer.Country))]` (or `[WatchProperties(...)]`) so `DropdownHandler` automatically re-queries `StateProvider` whenever `Country` changes.

---

## 3. Reactive Behavior Attributes

| Attribute | Purpose | Notes |
|---|---|---|
| `[WatchProperty(nameof(Prop))]` / `[WatchProperties(...)]` | Declares property dependencies for a handler | Case-insensitive (`MStringComparer.OrdinalIgnoreCase`). |
| `[Compute("MethodName")]` | Calls a public instance method on the model to recompute the property | Parameters on the method match the watched properties in order. |
| `[EnabledWhen(nameof(Prop), expected, ComparisonType.EqualTo)]` | Enables/disables the control based on another property's value | Supports `AllowMultiple = true`; uses `CoreOne.Operations.ComparisonType`. |
| `[ClearWhen(nameof(Prop), expected, ComparisonType.EqualTo)]` | Clears the property value when the condition is met | Useful with `[EnabledWhen]` so disabled fields don't retain stale values. |

Built-in `IWatchFactory` handlers also include `ReadonlyHandler` (respects `Metadata.CanWrite` / `[ReadOnly]`) and `ValidationHandler` (integrates `ErrorProvider` with `CoreOne` validation).

---

## 4. Custom `IWatchFactory`, `WatchFactoryFromAttribute<T>` & `WhenHandler`

For attribute-driven handlers, inherit from `WatchFactoryFromAttribute<TAttribute>` (and `WhenHandler` for conditional `[WhenAttribute]` subclasses) to avoid boilerplate:

```csharp
public class CustomWatchFactory : WatchFactoryFromAttribute<MyCustomAttribute>
{
    private class CustomWatchHandler(PropertyGridItem item) : WatchHandler(item.Property)
    {
        protected override void OnInitialize(object model) { /* one-time setup */ }

        protected override void OnRefresh(object model, bool isFirst)
        {
            // Invoked initially and whenever any property in Dependencies changes
        }
    }

    protected override IWatchHandler? OnCreateInstance(PropertyGridItem gridItem, MyCustomAttribute[] attributes)
        => new CustomWatchHandler(gridItem);
}

// For conditional WhenAttribute subclasses, inherit from WhenHandler and override OnCondition:
private class HighlightWhenInstance(PropertyGridItem item, WhenAttribute[] attrs) : WhenHandler(item, attrs)
{
    protected override void OnCondition(object model, IReadOnlyList<bool> flags)
        => PropertyGridItem.InputControl.BackColor = flags.All(f => f) ? Color.LightYellow : SystemColors.Window;
}
```
Register custom factories with `services.AddWatchHandlersFromTypeAssembly<CustomWatchFactory>()`.
