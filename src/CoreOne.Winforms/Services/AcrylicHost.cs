using CoreOne.Reactive;
using CoreOne.Winforms.Native;

namespace CoreOne.Winforms.Services;

/// <summary>
/// Coordinates the Windows 11 DWM backdrop lifecycle for a host <see cref="Form"/> and an optional
/// target <see cref="Control"/> (such as a docked sidebar, header, or full-window surface).
/// </summary>
/// <remarks>
/// Automatically applies the backdrop on <see cref="Control.HandleCreated"/>, keeps DWM margins synced
/// on <see cref="Form.DpiChanged"/> and target layout changes (<see cref="Control.SizeChanged"/>,
/// <see cref="Control.DockChanged"/>, <see cref="Control.VisibleChanged"/>), notifies <see cref="IAcrylicSurface"/>
/// implementations, and cleans up all handlers on disposal.
/// </remarks>
public sealed class AcrylicHost : Disposable
{
    private readonly Form HostForm;
    private readonly Control? TargetControl;
    private readonly BackdropEdge Edge;
    private readonly Func<MARGINS>? MarginsProvider;
    private readonly Action<bool>? OnStateChanged;
    private IDisposable? ThemeSubscription;

    /// <summary>
    /// Gets whether the DWM backdrop was successfully applied to the host form.
    /// </summary>
    public bool IsApplied { get; private set; }

    /// <summary>
    /// Gets the active <see cref="SystemBackdropType"/>.
    /// </summary>
    public SystemBackdropType BackdropType { get; private set; }

    /// <summary>
    /// Gets the active <see cref="BackdropDesignMode"/>.
    /// </summary>
    public BackdropDesignMode DesignMode { get; private set; }

    /// <summary>
    /// Creates an <see cref="AcrylicHost"/> bound to a specific control on <paramref name="form"/>.
    /// </summary>
    public AcrylicHost(
        Form form,
        Control target,
        SystemBackdropType backdropType = SystemBackdropType.Acrylic,
        BackdropDesignMode designMode = BackdropDesignMode.Dark,
        BackdropEdge edge = BackdropEdge.Auto,
        Action<bool>? onStateChanged = null)
        : this(form, target, backdropType, designMode, edge, null, onStateChanged)
    {
        ArgumentNullException.ThrowIfNull(target);
    }

    /// <summary>
    /// Creates an <see cref="AcrylicHost"/> bound to the entire client area of <paramref name="form"/>.
    /// </summary>
    public AcrylicHost(
        Form form,
        SystemBackdropType backdropType = SystemBackdropType.Acrylic,
        BackdropDesignMode designMode = BackdropDesignMode.Dark,
        Action<bool>? onStateChanged = null)
        : this(form, null, backdropType, designMode, BackdropEdge.Full, null, onStateChanged)
    {
    }

    /// <summary>
    /// Creates an <see cref="AcrylicHost"/> using a custom <see cref="MARGINS"/> provider callback.
    /// </summary>
    public AcrylicHost(
        Form form,
        Func<MARGINS> marginsProvider,
        SystemBackdropType backdropType = SystemBackdropType.Acrylic,
        BackdropDesignMode designMode = BackdropDesignMode.Dark,
        Action<bool>? onStateChanged = null)
        : this(form, null, backdropType, designMode, BackdropEdge.Full, marginsProvider, onStateChanged)
    {
        ArgumentNullException.ThrowIfNull(marginsProvider);
    }

    private AcrylicHost(
        Form form,
        Control? target,
        SystemBackdropType backdropType,
        BackdropDesignMode designMode,
        BackdropEdge edge,
        Func<MARGINS>? marginsProvider,
        Action<bool>? onStateChanged)
    {
        ArgumentNullException.ThrowIfNull(form);

        HostForm = form;
        TargetControl = target;
        BackdropType = backdropType;
        DesignMode = designMode;
        Edge = edge;
        MarginsProvider = marginsProvider;
        OnStateChanged = onStateChanged;

        HostForm.HandleCreated += OnFormHandleCreated;
        HostForm.DpiChanged += OnFormDpiChanged;
        HostForm.Disposed += OnOwnerDisposed;

        if (TargetControl is not null)
        {
            TargetControl.SizeChanged += OnTargetLayoutChanged;
            TargetControl.DockChanged += OnTargetLayoutChanged;
            TargetControl.VisibleChanged += OnTargetLayoutChanged;
            TargetControl.Disposed += OnOwnerDisposed;
        }

        if (HostForm.IsHandleCreated)
        {
            Apply();
        }
    }

    /// <summary>
    /// Applies (or re-applies) the configured DWM backdrop and frame margins to the host form.
    /// </summary>
    public bool Apply()
    {
        if (IsDisposed || HostForm.IsDisposed || !HostForm.IsHandleCreated)
            return false;

        var applied = DwmBackdrop.TryApply(HostForm, ResolveCurrentMargins(), BackdropType, DesignMode);
        UpdateAppliedState(applied);
        return applied;
    }

    /// <summary>
    /// Re-synchronizes the extended DWM frame margins with the current target control size or custom provider.
    /// </summary>
    public bool RefreshFrame()
    {
        if (IsDisposed || HostForm.IsDisposed || !HostForm.IsHandleCreated)
            return false;

        if (!IsApplied)
            return Apply();

        return DwmBackdrop.UpdateFrame(HostForm, ResolveCurrentMargins());
    }

    /// <summary>
    /// Changes the DWM backdrop material (<see cref="SystemBackdropType"/>) at runtime.
    /// </summary>
    public bool SetBackdropType(SystemBackdropType backdropType)
    {
        BackdropType = backdropType;
        return Apply();
    }

    /// <summary>
    /// Changes the DWM immersive light/dark mode (<see cref="BackdropDesignMode"/>) at runtime.
    /// </summary>
    public bool SetDesignMode(BackdropDesignMode designMode)
    {
        DesignMode = designMode;
        if (IsDisposed || HostForm.IsDisposed || !HostForm.IsHandleCreated)
            return false;

        return DwmBackdrop.SetDesignMode(HostForm, designMode);
    }

    /// <summary>
    /// Subscribes to <paramref name="themeManager"/> so switching between Light and Dark themes
    /// automatically updates <see cref="DesignMode"/> (<c>DWMWA_USE_IMMERSIVE_DARK_MODE</c>).
    /// </summary>
    public AcrylicHost BindTheme(IThemeManager themeManager)
    {
        ArgumentNullException.ThrowIfNull(themeManager);

        ThemeSubscription?.Dispose();
        var token = HostForm.CreateSToken();
        themeManager.ThemeChanged.Subscribe(theme => {
            if (!IsDisposed && !HostForm.IsDisposed)
            {
                HostForm.CrossThread(() => SetDesignMode(theme.IsDark ? BackdropDesignMode.Dark : BackdropDesignMode.Light));
            }
        }, token);
        ThemeSubscription = token;
        return this;
    }

    protected override void OnDispose()
    {
        ThemeSubscription?.Dispose();
        ThemeSubscription = null;

        HostForm.HandleCreated -= OnFormHandleCreated;
        HostForm.DpiChanged -= OnFormDpiChanged;
        HostForm.Disposed -= OnOwnerDisposed;

        if (TargetControl is not null)
        {
            TargetControl.SizeChanged -= OnTargetLayoutChanged;
            TargetControl.DockChanged -= OnTargetLayoutChanged;
            TargetControl.VisibleChanged -= OnTargetLayoutChanged;
            TargetControl.Disposed -= OnOwnerDisposed;
        }

        if (IsApplied)
        {
            UpdateAppliedState(false);
            if (!HostForm.IsDisposed && HostForm.IsHandleCreated)
            {
                _ = DwmBackdrop.Reset(HostForm);
            }
        }

        base.OnDispose();
    }

    private MARGINS ResolveCurrentMargins()
    {
        if (MarginsProvider is not null)
            return MarginsProvider();

        if (TargetControl is not null)
            return DwmBackdrop.ResolveMargins(TargetControl, Edge);

        return MARGINS.All();
    }

    private void UpdateAppliedState(bool applied)
    {
        var changed = IsApplied != applied;
        IsApplied = applied;

        if (TargetControl is IAcrylicSurface surface && !TargetControl.IsDisposed)
        {
            surface.SetAcrylicEnabled(applied);
        }

        if (changed)
        {
            OnStateChanged?.Invoke(applied);
        }
    }

    private void OnFormHandleCreated(object? sender, EventArgs e) => Apply();

    private void OnFormDpiChanged(object? sender, DpiChangedEventArgs e) => RefreshFrame();

    private void OnTargetLayoutChanged(object? sender, EventArgs e) => RefreshFrame();

    private void OnOwnerDisposed(object? sender, EventArgs e) => Dispose();
}
