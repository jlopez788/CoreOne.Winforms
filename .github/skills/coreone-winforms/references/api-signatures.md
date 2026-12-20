# CoreOne.Winforms & CoreOne.Drawing Complete C# API Signature Index

> **Token-Saving Reference**: Use this file to verify exact class names, generic constraints, constructor parameters, attributes, and extension method signatures **without** reading or grepping `src/CoreOne.Winforms/**` or `src/CoreOne.Drawing/**`.

---

## `CoreOne.Winforms` (Root, Startup & Delegates)

```csharp
namespace CoreOne.Winforms;

public delegate void AsyncRun(Action action);
public delegate T AsyncRun<T>(Func<T> action);

public static class Startup
{
    public static IServiceProvider Services { get; }
    public static TService Get<TService>() where TService : notnull;
    public static IResult Run<T>(bool singleInstance = false) where T : Form;
    public static IResult Run<T>(Action<IServiceCollection> configureServices, bool singleInstance = false) where T : Form;
    public static IResult Run<T>(IServiceProvider? services, bool singleInstance = false) where T : Form;
}

public static class StringAlign
{
    public static StringFormat TopLeft { get; }
    public static StringFormat TopCenter { get; }
    public static StringFormat TopRight { get; }
    public static StringFormat Left { get; }
    public static StringFormat Center { get; }
    public static StringFormat Right { get; }
    public static StringFormat BottomLeft { get; }
    public static StringFormat BottomCenter { get; }
    public static StringFormat BottomRight { get; }
}
```

## Core Interfaces (`CoreOne.Winforms`)

```csharp
namespace CoreOne.Winforms;

public interface IControlFactory
{
    int Priority => 0; // 100+ for attribute-based, 0 for type-based, negative for fallback
    bool CanHandle(Metadata property);
    ControlContext? CreateControl(Metadata property, object model, Action<object?> onValueChanged);
}

public interface IControlStyler
{
    int Priority => 0; // 100+ custom controls, 50 inputs, 40 labels/groups, 0 containers
    bool CanHandle(Control control);
    void Apply(ThemeApplyRequest request);
}

public interface IThemeManager
{
    ITheme Current { get; }
    BehaviorSubject<ITheme> ThemeChanged { get; }
    IResult SetTheme(ITheme theme);
    IResult SetTheme(ThemePreset preset);
    IResult ApplyTheme(Control root);
    IDisposable BindTheme(Control root);
}

public interface IPropertyGridItemFactory
{
    PropertyGridItem? CreatePropertyGridItem(IControlFactory factory, Metadata property, object model, Action<object?> onValueChanged, ErrorProvider? errorProvider = null);
}

public interface IGridLayoutManager
{
    List<GridCell> CalculateLayout(IEnumerable<(Control control, GridColumnSpan columnSpan)> items);
    (TableLayoutPanel view, int height) RenderLayout(IEnumerable<GridCell> cells);
    (TableLayoutPanel view, int height) RenderLayout(IEnumerable<PropertyGridItem> items);
}

public interface IModelBinder
{
    Panel BindModel(ModelContext context);
}

public interface IWatchFactory
{
    int Priority => 0;
    IWatchHandler? CreateInstance(PropertyGridItem gridItem);
}

public interface IWatchHandler
{
    HashSet<string> Dependencies { get; }
    Metadata Property { get; }
    void Refresh(object model);
}

public interface IDropdownSourceProvider : IDisposable
{
    void Initialize(IWatchHandler handler);
}

public interface IDropdownSourceProviderSync : IDropdownSourceProvider
{
    IEnumerable<DropdownItem> GetItems(object model);
}

public interface IDropdownSourceProviderAsync : IDropdownSourceProvider
{
    Task<IEnumerable<DropdownItem>> GetItemsAsync(object model);
}

public interface IView
{
    event AsyncRun? AsyncRun;
    event InvokeTaskAsync? AsyncTask;
    event EventHandler<ViewEventArgs>? ChangeView;

    AnchorStyles Anchor { get; set; }
    Point Location { get; set; }
    string Name { get; }
    Size Size { get; set; }
    string Text { get; }

    void Reload(IReadOnlyList<object>? args = null);
    void ShouldDisplay(ref ViewEventArgs e);
    void ViewLoaded();
}
```

## Attributes (`CoreOne.Winforms.Attributes`)

```csharp
namespace CoreOne.Winforms.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public abstract class WhenAttribute(string propertyName, object? expectedValue, ComparisonType comparisonType = ComparisonType.EqualTo) : Attribute
{
    public ComparisonType ComparisonType { get; }
    public object? ExpectedValue { get; }
    public string PropertyName { get; }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class EnabledWhenAttribute(string propertyName, object? expectedValue, ComparisonType comparisonType = ComparisonType.EqualTo) : WhenAttribute(propertyName, expectedValue, comparisonType);

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class ClearWhenAttribute(string propertyName, object? expectedValue, ComparisonType comparisonType = ComparisonType.EqualTo) : WhenAttribute(propertyName, expectedValue, comparisonType);

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class VisibleWhenAttribute : WhenAttribute
{
    public bool IsStatic { get; }
    public bool IsVisible { get; }
    public VisibleWhenAttribute(bool isVisible);
    public VisibleWhenAttribute(string propertyName, object? expectedValue, ComparisonType comparisonType = ComparisonType.EqualTo);
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class FolderAttribute(string description = "", bool showNewFolderButton = true) : Attribute
{
    public string Description { get; }
    public bool ShowNewFolderButton { get; }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class MultilineAttribute(int lines = 4, ScrollBars scrollBars = ScrollBars.Vertical) : Attribute
{
    public int Lines { get; }
    public ScrollBars ScrollBars { get; }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class PasswordAttribute : Attribute
{
    public char PasswordChar { get; }
    public bool UseSystemPasswordChar { get; }
    public PasswordAttribute();
    public PasswordAttribute(char passwordChar);
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class ComputeAttribute(string methodName) : Attribute
{
    public string MethodName { get; }
}

[AttributeUsage(AttributeTargets.Property)]
public class SourceTypeAttribute(Type type) : Attribute
{
    public Type SourceType { get; }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class DropdownSourceAttribute(Type type) : SourceTypeAttribute(type);

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class DropdownSourceAttribute<T>() : DropdownSourceAttribute(typeof(T)) where T : IDropdownSourceProvider;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class FileAttribute(string filter = "All Files (*.*)|*.*", bool multiselect = false) : Attribute
{
    public string Filter { get; }
    public bool Multiselect { get; }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class GridColumnAttribute(GridColumnSpan span = GridColumnSpan.Default) : Attribute
{
    public GridColumnSpan Span { get; }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class GroupAttribute : Attribute
{
    public GridColumnSpan ColumnSpan { get; }
    public int GroupId { get; }
    public int Priority { get; }
    public string? Title { get; }
    public GroupAttribute(int groupId);
    public GroupAttribute(string title, int priority = 0, GridColumnSpan columnSpan = GridColumnSpan.Full);
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class IgnoreAttribute : Attribute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class PlaceholderAttribute(string text) : Attribute
{
    public string Text { get; }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class RatingAttribute : Attribute
{
    public int MaxRating { get; }
    public RatingAttribute(); // default 5
    public RatingAttribute(int maxRating);
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class WatchPropertiesAttribute(params string[] propertyNames) : Attribute
{
    public HashSet<string> PropertyNames { get; }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class WatchPropertyAttribute(string propertyName) : WatchPropertiesAttribute(propertyName)
{
    public string PropertyName { get; }
}
```

## Models & Events (`CoreOne.Winforms.Models` & `CoreOne.Winforms.Events`)

```csharp
namespace CoreOne.Winforms.Models;

public enum GridColumnSpan { None = 0, One = 1, Two = 2, Three = 3, Four = 4, Five = 5, Six = 6, Default = Six, Half = Three, Full = Six }
public enum StylePresets { MacOSX, Firefox, IE7, Custom }
public enum ThemeType { Default = 0, Primary = 1, Success = 2, Warning = 3, Danger = 4, DefaultPrimary = 5 }

public class DropdownItem(string display, object? value)
{
    public string Display { get; init; }
    public object? Value { get; set; }
    public DropdownItem();
    public DropdownItem(string value);
}

public class GroupDetail(int groupId, string title, int priority = 0, GridColumnSpan columnSpan = GridColumnSpan.Full)
{
    public const int GROUP_ID = 0;
    public static readonly GroupDetail Default;
    public GridColumnSpan ColumnSpan { get; }
    public int GroupId { get; }
    public int Priority { get; }
    public string Title { get; }
}

public abstract class ControlContext(Control control, Action<object?> setValue) : Disposable
{
    public Control Control { get; }
    protected SToken Token { get; set; }
    public void BindEvent();
    public void UnbindEvent();
    public void UpdateValue(object? currentValue);
    protected virtual void OnBindEvent();
    protected virtual void OnUnbindEvent();
}

public class EventControlContext(Control control, string eventName, Action<object?> setValue, Action controlChanged) : ControlContext(control, setValue);

public class PropertyGridItem(ControlContext controlContext, Metadata property, Action<object?> setValue) : Disposable, IDisposable
{
    public GridColumnSpan ColumnSpan { get; set; }
    public Panel Container { get; set; }
    public ControlContext ControlContext { get; }
    public ErrorProvider? ErrorProvider { get; set; }
    public Control InputControl { get; }
    public Label Label { get; set; }
    public Metadata Property { get; set; }
    public void SetValue(object? value);
}

public class GridCell
{
    public Control Control { get; set; }
    public GridColumnSpan ColumnSpan { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
}

public class ModelContext : Disposable
{
    public bool IsModified { get; }
    public object Model { get; }
    public IReadOnlyList<Metadata> Properties { get; }
    public Subject<ModelPropertyChanged> PropertyChanged { get; }
    public ModelContext(object model);
    public static ModelContext Create<T>(T? model) where T : class;
    public ModelContext AddGroup(GroupDetail group);
    public ModelContext AddGroups(IEnumerable<GroupDetail> groups);
    public void Clear();
    public void Commit();
    public GridColumnSpan GetGridColumnSpan(int groupId);
    public GroupDetail? GetGroup(int groupId);
    public IEnumerable<GroupDetail> GetGroupDetails();
    public IEnumerable<GroupEntry> GetGroupEntries();
    public void NotifyPropertyChanged(object model, string propertyName, object? newValue);
    public void RegisterContext(IWatchHandler context, object model);
    public void Rollback();
    public record GroupEntry(List<Metadata> Properties, int GroupId, int Priority);
}
```

```csharp
namespace CoreOne.Winforms.Events;

public enum ViewActionType { GoToNamedView = 0, GoBackView = 1, GoHomeView = 2 }

public record ViewEventArgs(ViewActionType viewActionType, string name = "")
{
    public bool AddToHistory { get; init; }
    public bool Animate { get; init; }
    public IReadOnlyList<object> Args { get; init; }
    public bool Cancel { get; set; }
    public string Name { get; init; }
    public ViewActionType ViewActionType { get; init; }
    public ViewEventArgs();
    public ViewEventArgs(string name, params object[] args);
}

public record BackViewEventArgs : ViewEventArgs;
public record HomeViewEventArgs(bool animate = true) : ViewEventArgs;

public sealed class ModelSavedEventArgs(object target) : EventArgs
{
    public bool IsModified { get; init; }
    public bool IsValid => Validation.IsValid;
    public object Target { get; }
    public required MValidationResult Validation { get; init; }
}

public class ModelPropertyChanged(Metadata property, object target, object? newValue)
{
    public Metadata Property { get; }
    public object? NewValue { get; }
    public object Target { get; }
}
```

## Extensions (`CoreOne.Winforms.Extensions`)

```csharp
namespace CoreOne.Winforms.Extensions;

public static class ServiceProviderExtensions
{
    public static IServiceCollection AddControlFactoriesFromTypeAssembly<T>(this IServiceCollection services) where T : class;
    public static IServiceCollection AddControlStylersFromTypeAssembly<T>(this IServiceCollection services) where T : class;
    public static IServiceCollection AddDropdownProvidersFromTypeAssembly<T>(this IServiceCollection services) where T : class;
    public static IServiceCollection AddFormServices(this IServiceCollection services);
    public static IServiceCollection AddTheme(this IServiceCollection services, ITheme theme);
    public static IServiceCollection AddTheme(this IServiceCollection services, ThemePreset preset);
    public static IServiceCollection AddWatchHandlersFromTypeAssembly<T>(this IServiceCollection services) where T : class;
    public static TargetCreator GetTargetCreator(this IServiceProvider? services);
}

public static class ControlExtension
{
    public static IResult ApplyTheme(this Control? control, IThemeManager? themeManager);
    public static IDisposable BindTheme(this Control control, IThemeManager themeManager);
    public static TControl? AddControls<TControl>(this TControl? parent, IEnumerable<Control>? controls, bool resumeLayout = false) where TControl : Control;
    public static TControl? ClearControls<TControl>(this TControl? parent) where TControl : Control;
    public static IResult CrossThread<TControl>(this TControl? control, Action callback) where TControl : ISynchronizeInvoke;
    public static IResult CrossThread<TControl>(this TControl? control, Action<TControl> callback) where TControl : ISynchronizeInvoke;
    public static IResult<R> CrossThread<TControl, R>(this TControl? t, Func<R> callback) where TControl : ISynchronizeInvoke;
    public static Task<IResult> CrossThreadAsync<TControl>(this TControl? control, Action callback) where TControl : ISynchronizeInvoke;
    public static Task<IResult> CrossThreadAsync<TControl>(this TControl? control, Func<Task> callback) where TControl : ISynchronizeInvoke;
    public static Task<IResult<R>> CrossThreadAsync<TControl, R>(this TControl? control, Func<Task<R>> callback) where TControl : ISynchronizeInvoke;
    public static void CustomRenderControl<TControl>(this TControl control, ControlStyles? styles = null) where TControl : Control;
    public static int GetOffsetX(this Control control, int gap = 0);
    public static int GetOffsetY(this Control control, int gap = 0);
    public static void OnEnterClick<TControl, TButton>(this TControl control, TButton button) where TControl : Control where TButton : IButtonControl;
    public static void OnEnterDo<TControl>(this TControl control, Action onEnter) where TControl : Control;
    public static void SetControls<TControl>(this TControl? parent, IEnumerable<Control>? controls, bool resumeLayout = false) where TControl : Control;
    public static bool ShowDialogExt(this Form form, IWin32Window? parent = null, DialogResult result = DialogResult.OK);
    public static IResult<T> ShowModelDialog<T>(this Form owner, T model, IServiceProvider? services = null, string? title = null, Action<ModelContext>? configure = null, Size? size = null) where T : class;
}

public static class ViewExtensions
{
    public static bool GetIndex<T>(this ViewEventArgs eventArgs, int idx, Action<T> callback);
    public static bool TryGetIndex<T>(this ViewEventArgs eventArgs, int idx, [NotNullWhen(true)] out T? model);
}

public static class MetadataExtensions
{
    public static void OnAttribute<TAttribute>(this Metadata provider, Action<TAttribute> callback) where TAttribute : Attribute;
    public static void OnAttributes<TAttribute>(this Metadata provider, Action<IEnumerable<TAttribute>> callback) where TAttribute : Attribute;
}

public static class TransitionExtensions
{
    public static Transition ToTransition(this ITransitionType type);
}
```

## Controls, Forms, Services & Transitions (`CoreOne.Winforms`)

```csharp
namespace CoreOne.Winforms.Controls;

public partial class ModelControl : UserControl
{
    public event EventHandler<ModelSavedEventArgs>? SaveClicked;
    public OButton BtnSave { get; }
    public bool IsDirty { get; }
    public Subject<ModelPropertyChanged> PropertyChanged { get; }
    public ModelControl();
    public ModelControl(IServiceProvider services, IModelBinder modelBinder);
    public void AcceptChanges();
    public T? GetModel<T>() where T : class;
    public void RejectChanges();
    public void SetModel(ModelContext context);
}

public class BaseView : Control, IView
{
    public event AsyncRun? AsyncRun;
    public event InvokeTaskAsync? AsyncTask;
    public event EventHandler<ViewEventArgs>? ChangeView;
    public new IContainer Container { get; }
    public void Reload(IReadOnlyList<object>? args = null);
    public void ShouldDisplay(ref ViewEventArgs e);
    public void ViewLoaded();
    protected static bool GetIndex<T>(IReadOnlyList<object>? args, int idx, Action<T> callback);
    protected void OnChangeView(string name, params object[] args);
    protected virtual void OnChangeView(ViewEventArgs e);
    protected virtual void OnDisplay(ref ViewEventArgs e);
    protected virtual void OnReload(IReadOnlyList<object>? args = null);
    protected virtual void OnViewLoaded();
    protected virtual void RegisterComponent(params IComponent[] components);
}

public class AnimatedPanel : Control
{
    public event EventHandler? AnimationComplete;
    public IView? CurrentView { get; }
    public bool IsAnimating { get; }
    public TypeViewManager? ViewManager { get; set; }
    public void ChangeView(ViewEventArgs e, bool swipeleft = true);
    public void GoBack();
    public void GoHome(bool animate = true);
    public bool HasHistory();
    public void SetHomePage(string home);
    public void SubscribeToHistory(Action<(History history, bool isEmpty)> callback, CancellationToken cancellationToken);
}

public class OButton : Control, IButtonControl
{
    public int Border { get; set; }
    public int BorderRadius { get; set; }
    public InvokeTask? Clicked { get; set; }
    public DialogResult DialogResult { get; set; }
    public int SplitWidth { get; set; }
    public ThemeType ThemeType { get; set; }
    public Image? Image { get; set; }
    public ContentAlignment ImageAlign { get; set; }
    public Size ImageSize { get; set; }
    public TextImageRelation TextImageRelation { get; set; }
    public void ApplyTheme(ITheme theme);
    public void NotifyDefault(bool value);
    public void PerformClick();
}

public class RatingControl : Control
{
    public event EventHandler? ValueChanged;
    public int Value { get; set; }
    public int MaxRating { get; set; }
    public int StarSize { get; set; }
    public int StarSpacing { get; set; }
    public Color FillColor { get; set; }
    public Color EmptyColor { get; set; }
    public Color HoverColor { get; set; }
    public bool ReadOnly { get; set; }
}

public class LoadingCircle : Control
{
    public bool Active { get; set; }
    public Color Color { get; set; }
    public int InnerCircleRadius { get; set; }
    public bool IsBusy { get; }
    public int NumberSpoke { get; set; }
    public int OuterCircleRadius { get; set; }
    public int RotationSpeed { get; set; }
    public int SpokeThickness { get; set; }
    public StylePresets StylePreset { get; set; }
    public Action? Tick { get; set; }
    public LoadingCircle();
    public ValueTask InvokeAsync(InvokeTask? callback, CancellationToken cancellationToken = default);
    public ValueTask<TResult?> GetResultAsync<TResult>(InvokeTask<TResult> callback, CancellationToken cancellationToken = default);
    public void PaintSpinner(Graphics graphics);
    public void SetCircleAppearance(int numberSpoke, int spokeThickness, int innerCircleRadius, int outerCircleRadius);
    public void Subscribe(Action<bool> callback, SToken token);
}

public class CSplitter : SplitContainer
{
    public Color HandleColor { get; set; }
    public Color Transparent { get; }
    public float GetAngle();
    public Rectangle GetSplitterBounds();
}
```

```csharp
namespace CoreOne.Winforms.Forms;

public class OneForm : Form
{
    protected bool IsAsyncBusy { get; }
    protected SToken Token { get; }
    public IDisposable BindTheme(IThemeManager themeManager);
    public void ChangeView(ViewEventArgs e);
    public void RunActionAsync(Action callback);
    public void RunAsyncTask(InvokeTask task);
    public IDisposable StartAsyncIndication();
    protected virtual void OnThemeApplied(ITheme theme);
}

public class ModelDialog : OneForm
{
    public ModelControl ModelControl { get; }
    public ModelDialog(IServiceProvider services, ModelContext context, string? title = null, Size? size = null);
    public static IResult<T> Show<T>(T model, IWin32Window? owner = null, IServiceProvider? services = null, string? title = null, Action<ModelContext>? configure = null, Size? size = null) where T : class;
}
```

## Theming (`CoreOne.Winforms.Theming` & `CoreOne.Winforms.Services.ControlStylers`)

```csharp
namespace CoreOne.Winforms.Theming;

public interface ITheme
{
    string Name { get; }
    bool IsDark { get; }
    bool UseSystemRendering { get; }
    ThemePalette Palette { get; }
    ThemeMetrics Metrics { get; }
    ThemeTypography Typography { get; }
}

public sealed class AppTheme(string name, ThemePalette palette) : ITheme
{
    public string Name { get; }
    public bool IsDark { get; init; }
    public bool UseSystemRendering { get; init; }
    public ThemePalette Palette { get; }
    public ThemeMetrics Metrics { get; init; }
    public ThemeTypography Typography { get; init; }
}

public sealed record ThemePalette
{
    public Color CanvasBg { get; init; }
    public Color SurfaceBg { get; init; }
    public Color SubtleBg { get; init; }
    public Color HeaderBg { get; init; }
    public Color ActiveFill { get; init; }
    public Color BorderHairline { get; init; }
    public Color BorderFocus { get; init; }
    public Color TextPrimary { get; init; }
    public Color TextMuted { get; init; }
    public Color TextOnAccent { get; init; }
    public Color AccentPrimary { get; init; }
    public Color AccentHover { get; init; }
    public Color Success { get; init; }
    public Color Warning { get; init; }
    public Color Danger { get; init; }
    public Color DisabledBg { get; init; }
    public Color DisabledText { get; init; }
}

public sealed record ThemeMetrics
{
    public int BorderRadius { get; init; }
    public int ControlHeight { get; init; }
    public int LabelHeight { get; init; }
    public Padding GridPadding { get; init; }
    public Padding CardPadding { get; init; }
    public int InputBorderSize { get; init; }
}

public sealed record ThemeFontScale(float BodySize = 9.5f, float LabelSize = 8.75f, float HeadingSize = 10.5f);
public sealed record ThemeColorSet(Color BackColor, Color ForeColor, Color HoverBackColor, Color BorderColor);
public sealed record ThemeApplyRequest(Control Control, ITheme Theme);

public sealed class ThemeTypography(string? preferredFamily = null, ThemeFontScale? scale = null) : Disposable
{
    public string FontFamilyName { get; }
    public ThemeFontScale Scale { get; }
    public Font Body { get; }
    public Font Label { get; }
    public Font SemiBold { get; }
    public Font Heading { get; }
    public Font GetFont(float size, FontStyle style = FontStyle.Regular);
}

public sealed class ThemePreset : LookupType<ThemePreset>
{
    public static readonly ThemePreset Light, Dark, System;
    public static IReadOnlyList<ThemePreset> All { get; }
    public ITheme CreateTheme();
    public static ThemePreset? Parse(string? code);
}

public sealed class ThemeIntent : LookupType<ThemeIntent>
{
    public static readonly ThemeIntent Default, Primary, Success, Warning, Danger, DefaultPrimary;
    public ThemeColorSet Resolve(ThemePalette palette);
    public static ThemeIntent FromThemeType(ThemeType themeType);
}

public static class ThemeTags
{
    public const string FieldLabel = "CoreOne.Theme.FieldLabel";
}
```

```csharp
namespace CoreOne.Winforms.Services.ControlStylers;

public abstract class ControlStyler<TControl> : IControlStyler where TControl : Control
{
    public virtual int Priority => 0;
    public virtual bool CanHandle(Control control);
    public void Apply(ThemeApplyRequest request);
    protected abstract void OnApply(TControl control, ITheme theme);
}
```

```csharp
namespace CoreOne.Winforms.Services;

public sealed class ThemeManager(IEnumerable<IControlStyler> stylers, ITheme? initialTheme = null) : Disposable, IThemeManager;

public class TypeViewManager : Data<string, Type>
{
    public TypeViewManager(Func<Type, IView>? resolve = null);
    public TypeViewManager(IServiceProvider services);
    public void RegisterViews(Assembly assembly);
    public IView? Resolve(ViewEventArgs eventArgs);
}

public class FormContainerHostService(IEnumerable<IHostedService> hostedServices) : IAsyncDisposable
{
    public ValueTask Initialize();
    public ValueTask Stop();
}

public abstract class WatchHandler : IWatchHandler
{
    public HashSet<string> Dependencies { get; }
    public Metadata Property { get; }
    protected WatchHandler(Metadata property);
    public void Refresh(object model);
    protected virtual void OnInitialize(object model);
    protected virtual void OnRefresh(object model, bool isFirst);
}

public class ControlStateManager
{
    public Rectangle Bounds { get; }
    public bool IsChecked { get; }
    public bool IsFocused { get; }
    public bool IsHovered { get; }
    public ThemeType ThemeType { get; set; }
    public ControlStateManager(Control control, bool invalidateParent = false);
    public void ApplyTheme(ITheme theme);
}

namespace CoreOne.Winforms.Services.WatchHandlers;

public abstract class WatchFactoryFromAttribute<TAttribute> : IWatchFactory where TAttribute : Attribute
{
    public IWatchHandler? CreateInstance(PropertyGridItem gridItem);
    protected virtual bool CanHandle(PropertyGridItem gridItem, TAttribute[] attributes);
    protected abstract IWatchHandler? OnCreateInstance(PropertyGridItem gridItem, TAttribute[] attributes);
}

public abstract class WhenHandler(PropertyGridItem gridItem, WhenAttribute[] attributes) : WatchHandler(gridItem.Property)
{
    protected WhenAttribute[] Attributes { get; }
    protected PropertyGridItem PropertyGridItem { get; }
    protected abstract void OnCondition(object model, IReadOnlyList<bool> flags);
}
```

```csharp
namespace CoreOne.Winforms.Transitions;

public interface ITransitionType { void OnTimer(int ts, out double percentage, out bool bCompleted); }

public class Transition(ITransitionType transitionMethod)
{
    public event EventHandler? StepProperty;
    public CancellationToken CancellationToken { get; set; }
    public Transition Add<T>(T target, Expression<Func<T, object>> expression, object final) where T : notnull;
    public Transition Add(object target, string propertyname, object start, object final);
    public Transition Add(object target, string propertyname, object final);
    public Transition OnComplete(Action callback, CancellationToken cancellationToken = default);
    public Transition RegisterOnFrameCompleted(Action callback, SToken token);
    public void Run(CancellationToken cancellationToken = default);
    public Task RunAsync(CancellationToken cancellationToken = default);
}

namespace CoreOne.Winforms.Transitions.Animations;

public abstract class Animation(int duration) : ITransitionType
{
    public static ITransitionType Acceleration(int duration);
    public static ITransitionType Bounce(int duration);
    public static ITransitionType Damping(int duration);
    public static ITransitionType Deceleration(int duration);
    public static ITransitionType EaseInEaseOut(int duration);
    public static ITransitionType Flash(int flashes, int flashtime);
    public static ITransitionType Linear(int duration);
    public static ITransitionType ThrowCatch(int duration);
    public static ITransitionType UserDefined(IEnumerable<TransitionElement> elements, int duration);
}
```

## Windows 11 Acrylic & DWM Backdrop (`CoreOne.Winforms`, `Native`, `Models`, `Controls`, `Services`, `Extensions`)

```csharp
namespace CoreOne.Winforms;

public interface IAcrylicSurface
{
    bool IsAcrylicEnabled { get; }
    void SetAcrylicEnabled(bool enabled);
}

namespace CoreOne.Winforms.Models;

public enum SystemBackdropType { None = 1, Mica = 2, Acrylic = 3, Tabbed = 4 }
public enum BackdropDesignMode { Light = 0, Dark = 1 }
public enum BackdropEdge { Auto = 0, Left = 1, Right = 2, Top = 3, Bottom = 4, Full = 5 }

namespace CoreOne.Winforms.Native;

public struct MARGINS : IEquatable<MARGINS>
{
    public int cxLeftWidth, cxRightWidth, cyTopHeight, cyBottomHeight;
    public MARGINS(int left, int right, int top, int bottom);
    public static MARGINS None { get; }
    public static MARGINS All(int value = -1);
    public static MARGINS Left(int width);
    public static MARGINS Right(int width);
    public static MARGINS Top(int height);
    public static MARGINS Bottom(int height);
}

public static class DwmBackdrop
{
    public static bool IsSupported { get; }
    public static void PaintComposited(Graphics targetGraphics, int width, int height, Action<Graphics> paint);
    public static MARGINS ResolveMargins(Control target, BackdropEdge edge = BackdropEdge.Auto);
    public static bool TryApply(Form form, MARGINS margins, SystemBackdropType backdropType = SystemBackdropType.Acrylic, BackdropDesignMode designMode = BackdropDesignMode.Dark);
    public static bool TryApply(Form form, Control target, SystemBackdropType backdropType = SystemBackdropType.Acrylic, BackdropDesignMode designMode = BackdropDesignMode.Dark, BackdropEdge edge = BackdropEdge.Auto);
    public static bool UpdateFrame(Form form, MARGINS margins);
    public static bool UpdateFrame(Form form, Control target, BackdropEdge edge = BackdropEdge.Auto);
    public static bool SetDesignMode(Form form, BackdropDesignMode designMode);
    public static bool Reset(Form form);
}

namespace CoreOne.Winforms.Controls;

public class AcrylicControl : Control, IAcrylicSurface
{
    public event EventHandler? AcrylicStateChanged;
    public event EventHandler<PaintEventArgs>? PaintSurface;
    public bool IsAcrylicEnabled { get; }
    public Color FallbackBackColor { get; set; }
    public Color BackdropTint { get; set; }
    public bool PaintDefaultBackground { get; set; }
    public AcrylicControl();
    public void SetAcrylicEnabled(bool enabled);
    public static StringFormat CreateLabelStringFormat(StringAlignment alignment = StringAlignment.Near, StringAlignment lineAlignment = StringAlignment.Center);
    protected virtual void OnPaintSurfaceBackground(Graphics g);
    protected virtual void OnPaintSurface(Graphics g);
    protected virtual void OnAcrylicStateChanged(EventArgs e);
}

namespace CoreOne.Winforms.Services;

public sealed class AcrylicHost : Disposable
{
    public bool IsApplied { get; }
    public SystemBackdropType BackdropType { get; }
    public BackdropDesignMode DesignMode { get; }
    public bool Apply();
    public bool RefreshFrame();
    public bool SetBackdropType(SystemBackdropType backdropType);
    public bool SetDesignMode(BackdropDesignMode designMode);
    public AcrylicHost BindTheme(IThemeManager themeManager);
}

namespace CoreOne.Winforms.Services;

public sealed class AcrylicHost : Disposable
{
    public bool IsApplied { get; }
    public SystemBackdropType BackdropType { get; }
    public BackdropDesignMode DesignMode { get; }
    public AcrylicHost(Form form, Control target, SystemBackdropType backdropType = SystemBackdropType.Acrylic, BackdropDesignMode designMode = BackdropDesignMode.Dark, BackdropEdge edge = BackdropEdge.Auto, Action<bool>? onStateChanged = null);
    public AcrylicHost(Form form, SystemBackdropType backdropType = SystemBackdropType.Acrylic, BackdropDesignMode designMode = BackdropDesignMode.Dark, Action<bool>? onStateChanged = null);
    public AcrylicHost(Form form, Func<MARGINS> marginsProvider, SystemBackdropType backdropType = SystemBackdropType.Acrylic, BackdropDesignMode designMode = BackdropDesignMode.Dark, Action<bool>? onStateChanged = null);
    public bool Apply();
    public bool RefreshFrame();
    public bool SetBackdropType(SystemBackdropType backdropType);
    public bool SetDesignMode(BackdropDesignMode designMode);
    public AcrylicHost BindTheme(IThemeManager themeManager);
}

namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class AcrylicSurfaceStyler : ControlStyler<AcrylicControl>
{
    public override int Priority => 100;
}

namespace CoreOne.Winforms.Extensions;

public static partial class ControlExtension
{
    public static AcrylicHost EnableAcrylic(this Form form, Control target, SystemBackdropType backdropType = SystemBackdropType.Acrylic, BackdropDesignMode designMode = BackdropDesignMode.Dark, BackdropEdge edge = BackdropEdge.Auto, Action<bool>? onStateChanged = null);
    public static AcrylicHost EnableAcrylic(this Form form, SystemBackdropType backdropType = SystemBackdropType.Acrylic, BackdropDesignMode designMode = BackdropDesignMode.Dark, Action<bool>? onStateChanged = null);
    public static AcrylicHost EnableAcrylic(this Form form, Func<MARGINS> marginsProvider, SystemBackdropType backdropType = SystemBackdropType.Acrylic, BackdropDesignMode designMode = BackdropDesignMode.Dark, Action<bool>? onStateChanged = null);
}
```

## `CoreOne.Drawing`

```csharp
namespace CoreOne.Drawing;

public static class Drawings
{
    public static readonly Color BackColor;
    public static readonly Color DarkBackColor;
    public static readonly Color LightBackColor;
    public static Color BlendColor(Color backgroundColor, Color frontColor);
    public static Icon DrawIcon(Image img, int size = 16);
    public static Bitmap? DrawText(string text, Font font, StringFormat strformat, Color c1, Color? c2 = null, Color? shadow = null);
    public static Brush GetBrush(Rectangle viewport, Color light, Color? dark, float angle = 90F);
    public static StringFormat GetContentAlignment(ContentAlignment alignment, bool autoElipsis = false);
    public static IEnumerable<Color> GetGradients(Color start, Color end, int steps);
    public static void GrayScale(Bitmap b);
    public static void RenderText(Graphics graphics, string text, Font font, StringFormat strformat, Rectangle viewport, Color c1, Color? c2 = null, Color? shadow = null);
    public static Bitmap ResizeScaled(Bitmap img, int maxsize, bool usewidth);
    public static GraphicsPath RoundRect(float x, float y, float width, float height, float radius);
    public static GraphicsPath RoundRect(RectangleF r, float r1, float r2, float r3, float r4);
    public static GraphicsPath RoundRect(RectangleF rect, float diameter);
}

public class GraphicsBuffer(int width, int height) : IDisposable
{
    public Graphics Graphics { get; }
    public Bitmap Image { get; }
    public int Width { get; init; }
    public int Height { get; init; }
    public GraphicsBuffer Complete(Graphics gfx);
    public GraphicsBuffer Fill(Brush brush, Rectangle? viewport = null);
    public Rectangle GetViewport();
    public GraphicsBuffer Pretty();
}

namespace CoreOne.Drawing.Models;

public class GColor(Color start, Color? end = null)
{
    public static readonly GColor Empty;
    public Color? End { get; set; }
    public Color Start { get; set; }
    public static implicit operator GColor(Color color);
    public GColor Darken(float start, float? end = null);
    public Brush GetBrush(Rectangle view, float angle = 90f);
    public GColor Lighten(float start, float? end = null);
}

namespace CoreOne.Drawing.Extensions;

public static class ColorExtensions
{
    public static Color Blend(this Color color, Color backColor, float amount);
    public static Color ContrastColor(this Color color);
    public static Color Darken(this Color color, float p);
    public static Color DarkenOnDarkLerp(this Color color, float p);
    public static Color DarkenOnLightLerp(this Color color, float p);
    public static bool IsDark(this Color color);
    public static Color Lerp(this Color colorstart, Color colorend, float percentage);
    public static Color Lighten(this Color color, float p);
    public static Color SetAlpha(this Color color, int alpha);
    public static int[] ToArray(this Color color, bool includealpha = false);
    public static Color ToGray(this Color c, bool includealpha = false);
}

public static class GraphicExtensions
{
    public static Graphics? FillRectangle(this Graphics? gfx, Rectangle viewport, Color light, Color? dark = null, float angle = 90F);
    public static Graphics? Pretty(this Graphics? gfx);
}
```
