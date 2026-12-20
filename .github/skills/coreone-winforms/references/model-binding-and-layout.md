# Model Binding, 6-Column Grid Layout & Control Factories

`CoreOne.Winforms` generates responsive, two-way bound WinForms UIs directly from POCO models using `ModelControl`, `ModelContext`, `IModelBinder`, `IGridLayoutManager`, and a priority-ordered chain of `IControlFactory` implementations.

---

## 1. `ModelControl` & `ModelContext`

`ModelControl` is a `UserControl` that hosts a generated form and a Save button (`BtnSave`), with built-in dirty tracking and transaction commit/rollback:

```csharp
var context = ModelContext.Create(customer)
    .AddGroup(new GroupDetail(1, "Personal Info", priority: 10, GridColumnSpan.Half))
    .AddGroup(new GroupDetail(2, "Contact", priority: 5, GridColumnSpan.Half));

modelControl.SetModel(context);
modelControl.SaveClicked += (s, e) => {
    if (!e.IsValid)
    {
        // Validation uses CoreOne's model.ValidateModel(Services, true)
        return;
    }
    modelControl.AcceptChanges(); // Commits ModelTransaction & resets IsDirty
};
```

- **`IsDirty`**: Reflects `ModelContext.IsModified`.
- **`PropertyChanged`**: `Subject<ModelPropertyChanged>` emitting live property changes as the user edits fields (subscribe with an `SToken` before `SaveClicked`).
- **`AcceptChanges()` / `RejectChanges()`**: Delegates to `ModelContext.Commit()` / `ModelContext.Rollback()` (restoring original property values via `ModelTransaction`).
- **`GetModel<T>()`**: Returns the currently bound model cast to `T`.

---

## 1b. Modal Editing with `ModelDialog`

Use `ModelDialog.Show<T>(...)` (or the `form.ShowModelDialog<T>(...)` extension) to open a themed modal dialog hosting `ModelControl` with Save + Cancel buttons, validation gating, and automatic rollback on Cancel:

```csharp
// One-liner from any Form (uses Startup.Services or creates a temporary provider if none passed):
var result = this.ShowModelDialog(
    customer,
    services: Services,
    title: "Edit Customer",
    configure: ctx => ctx.AddGroup(new GroupDetail(1, "Personal Info", priority: 10)));

if (result.Success)
{
    // customer has been validated and committed
    SaveToDatabase(result.Model!);
}
// On Cancel, ModelControl.RejectChanges() automatically rolls back any edits.
```

You can also instantiate `new ModelDialog(services, context, title, size)` directly if you need to customize the dialog form before calling `ShowDialog(owner)`.

---

## 2. 6-Column Grid Layout & Grouping

`IGridLayoutManager` (`GridLayoutManager`) arranges controls in a 6-column Bootstrap-style `TableLayoutPanel`:

| `GridColumnSpan` | Columns | Notes |
|---|---|---|
| `One` .. `Six` | 1 .. 6 | Explicit column count |
| `Half` | 3 | Half row width |
| `Full` / `Default` | 6 | Full row width |

- **String-Title Grouping (Zero Boilerplate)**: Decorate properties with `[Group("Personal Info", priority: 10, columnSpan: GridColumnSpan.Half)]`. `ModelContext` automatically generates a deterministic `GroupId` and registers the `GroupDetail`.
- **ID-Based Grouping**: Decorate properties with `[Group(int groupId)]` and register titles/order via `ModelContext.AddGroup(new GroupDetail(groupId, title, priority, columnSpan))`.
- **Group `0` (`GroupDetail.GROUP_ID`)**: Default ungrouped container (`Priority = int.MaxValue`).

---

## 3. Control Factory Priority Chain (`IControlFactory`)

`ModelBinder` orders all registered `IControlFactory` instances by `Priority` descending and picks the first factory where `CanHandle(Metadata property)` returns `true`:

- **Priority `50–100+` (Attribute-driven)**:
  - `DropdownControlFactory` (`[DropdownSource]`)
  - `FileControlFactory` (`[File]`)
  - `FolderControlFactory` (`[Folder]`)
  - `RatingControlFactory` (`[Rating]`)
- **Priority `0` (Type-driven)**:
  - `BooleanControlFactory` (`bool`)
  - `DateTimeControlFactory` (`DateTime`)
  - `EnumControlFactory` (`enum`)
  - `NumericControlFactory` (`int`, `decimal`, `double`, `float`, `long`, etc.)
  - `StringControlFactory` (`string` — supports `[Placeholder]`, `[Multiline]`, `[Password]`)

### Creating a Custom `IControlFactory`
1. Implement `IControlFactory` and return a `ControlContext` (typically `EventControlContext`) that wires the control's change event to `onValueChanged`:
   ```csharp
   public class ColorControlFactory : IControlFactory
   {
       public int Priority => 10;
       public bool CanHandle(Metadata property) => property.PropertyType == typeof(Color);

       public ControlContext? CreateControl(Metadata property, object model, Action<object?> onValueChanged)
       {
           var btn = new Button { BackColor = (Color)(property.GetValue(model) ?? Color.White) };
           return new EventControlContext(btn, nameof(Button.Click),
               val => btn.BackColor = val is Color c ? c : Color.White,
               () => {
                   using var dlg = new ColorDialog { Color = btn.BackColor };
                   if (dlg.ShowDialog() == DialogResult.OK)
                   {
                       btn.BackColor = dlg.Color;
                       onValueChanged(dlg.Color);
                   }
               });
       }
   }
   ```
2. Register it in DI via `services.AddControlFactoriesFromTypeAssembly<ColorControlFactory>()` (or `services.AddSingleton<IControlFactory, ColorControlFactory>()`).
