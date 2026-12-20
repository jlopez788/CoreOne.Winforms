using CoreOne.Winforms.Native;
using CoreOne.Winforms.Services;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace CoreOne.Winforms.Extensions;

public static class ControlExtension
{
    public static IResult ApplyTheme(this Control? control, IThemeManager? themeManager) =>
        control is null || themeManager is null
            ? Result.Fail("Control and theme manager are required.")
            : themeManager.ApplyTheme(control);

    public static IDisposable BindTheme(this Control control, IThemeManager themeManager)
    {
        ArgumentNullException.ThrowIfNull(control);
        ArgumentNullException.ThrowIfNull(themeManager);
        return themeManager.BindTheme(control);
    }

    /// <summary>
    /// Enables Windows 11 DWM Acrylic/Mica backdrop on <paramref name="form"/> scoped strictly to <paramref name="target"/>
    /// (preventing glass bleed-through into opaque sibling controls), with automatic DPI/resize syncing and disposal cleanup.
    /// </summary>
    public static AcrylicHost EnableAcrylic(
        this Form form,
        Control target,
        SystemBackdropType backdropType = SystemBackdropType.Acrylic,
        BackdropDesignMode designMode = BackdropDesignMode.Dark,
        BackdropEdge edge = BackdropEdge.Auto,
        Action<bool>? onStateChanged = null)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentNullException.ThrowIfNull(target);
        return new AcrylicHost(form, target, backdropType, designMode, edge, onStateChanged);
    }

    /// <summary>
    /// Enables Windows 11 DWM Acrylic/Mica backdrop across the entire client area of <paramref name="form"/>.
    /// </summary>
    public static AcrylicHost EnableAcrylic(
        this Form form,
        SystemBackdropType backdropType = SystemBackdropType.Acrylic,
        BackdropDesignMode designMode = BackdropDesignMode.Dark,
        Action<bool>? onStateChanged = null)
    {
        ArgumentNullException.ThrowIfNull(form);
        return new AcrylicHost(form, backdropType, designMode, onStateChanged);
    }

    /// <summary>
    /// Enables Windows 11 DWM Acrylic/Mica backdrop on <paramref name="form"/> using a custom <see cref="MARGINS"/> provider.
    /// </summary>
    public static AcrylicHost EnableAcrylic(
        this Form form,
        Func<MARGINS> marginsProvider,
        SystemBackdropType backdropType = SystemBackdropType.Acrylic,
        BackdropDesignMode designMode = BackdropDesignMode.Dark,
        Action<bool>? onStateChanged = null)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentNullException.ThrowIfNull(marginsProvider);
        return new AcrylicHost(form, marginsProvider, backdropType, designMode, onStateChanged);
    }

    [return: NotNullIfNotNull(nameof(parent))]
    public static TControl? AddControls<TControl>(this TControl? parent, IEnumerable<Control>? controls, bool resumeLayout = false) where TControl : Control
    {
        var children = controls?.ToArray();
        if (parent is not null && children?.Length > 0)
        {
            parent.SuspendLayout();
            parent.Controls.AddRange(children);
            parent.ResumeLayout(resumeLayout);
        }
        return parent;
    }

    [return: NotNullIfNotNull(nameof(parent))]
    public static TControl? ClearControls<TControl>(this TControl? parent) where TControl : Control
    {
        parent?.CrossThread(() => {
            parent.SuspendLayout();
            foreach (Control control in parent.Controls)
            {
                control.Dispose();
            }
            parent.Controls.Clear();
            parent.ResumeLayout(true);
        });

        return parent;
    }

    public static IResult CrossThread<TControl>(this TControl? control, Action callback) where TControl : ISynchronizeInvoke
    {
        return Utility.Try(() => {
            if (control?.InvokeRequired == true)
            {
                control.Invoke(() => callback(), null);
            }
            else
            {
                callback();
            }
        });
    }

    public static IResult CrossThread<TControl>(this TControl? control, Action<TControl> callback) where TControl : ISynchronizeInvoke
    {
        return Utility.Try(() => {
            if (control is not null)
            {
                if (control.InvokeRequired)
                {
                    control.Invoke(() => callback(control), null);
                }
                else
                {
                    callback(control);
                }
            }
        });
    }

    public static IResult<R> CrossThread<TControl, R>(this TControl? t, Func<R> callback) where TControl : ISynchronizeInvoke
    {
        return Utility.Try(() => t?.InvokeRequired == true ? (R)t.Invoke(callback, null)! : callback.Invoke());
    }

    public static Task<IResult> CrossThreadAsync<TControl>(this TControl? control, Action callback) where TControl : ISynchronizeInvoke
    {
        ArgumentNullException.ThrowIfNull(callback);

        if (control?.InvokeRequired != true)
            return Task.FromResult(Utility.Try(callback));

        var tcs = new TaskCompletionSource<IResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        control.BeginInvoke(new Action(() => tcs.TrySetResult(Utility.Try(callback))), null);
        return tcs.Task;
    }

    public static Task<IResult> CrossThreadAsync<TControl>(this TControl? control, Func<Task> callback) where TControl : ISynchronizeInvoke
    {
        ArgumentNullException.ThrowIfNull(callback);

        if (control?.InvokeRequired != true)
            return ExecuteAsync(callback);

        var tcs = new TaskCompletionSource<IResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        control.BeginInvoke(new Action(async () => tcs.TrySetResult(await ExecuteAsync(callback))), null);
        return tcs.Task;

        static async Task<IResult> ExecuteAsync(Func<Task> action)
        {
            try
            {
                await action().ConfigureAwait(false);
                return Result.Ok;
            }
            catch (Exception ex)
            {
                return new Result(ResultType.Exception, ex.Message);
            }
        }
    }

    public static Task<IResult<R>> CrossThreadAsync<TControl, R>(this TControl? control, Func<Task<R>> callback) where TControl : ISynchronizeInvoke
    {
        ArgumentNullException.ThrowIfNull(callback);

        if (control?.InvokeRequired != true)
            return ExecuteAsync(callback);

        var tcs = new TaskCompletionSource<IResult<R>>(TaskCreationOptions.RunContinuationsAsynchronously);
        control.BeginInvoke(new Action(async () => tcs.TrySetResult(await ExecuteAsync(callback).ConfigureAwait(false))), null);
        return tcs.Task;

        static async Task<IResult<R>> ExecuteAsync(Func<Task<R>> action)
        {
            try
            {
                var value = await action().ConfigureAwait(false);
                return new Result<R>(value);
            }
            catch (Exception ex)
            {
                return new Result<R>(ResultType.Exception, ex.Message);
            }
        }
    }

    public static void CustomRenderControl<TControl>(this TControl control, ControlStyles? styles = null) where TControl : Control
    {
        var method = MetaType.GetInvokeMethod(typeof(TControl), "SetStyle", [typeof(ControlStyles), Types.Bool]);
        styles = styles.GetValueOrDefault(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint);
        method.Invoke(control, [styles.Value, true]);
    }

    public static int GetOffsetX(this Control control, int gap = 0) => control.Location.X + control.Width + gap;

    public static int GetOffsetY(this Control control, int gap = 0) => control.Location.Y + control.Height + gap;

    public static void OnEnterClick<TControl, TButton>(this TControl control, TButton button) where TControl : Control where TButton : IButtonControl => control.OnEnterDo(button.PerformClick);

    public static void OnEnterDo<TControl>(this TControl control, Action onEnter) where TControl : Control
    {
        if (control != null && onEnter != null)
        {
            control.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    onEnter.Invoke();
                }
            };
        }
    }

    public static void SetControls<TControl>(this TControl? parent, IEnumerable<Control>? controls, bool resumeLayout = false) where TControl : Control
    {
        parent?.CrossThread(() => {
            parent.SuspendLayout();
            foreach (Control control in parent.Controls)
                control.Dispose();
            parent.Controls.Clear();
            var children = controls?.ToArray();
            if (children?.Length > 0)
                parent.Controls.AddRange(children);
            parent.ResumeLayout(resumeLayout);
        });
    }

    public static bool ShowDialogExt(this Form form, IWin32Window? parent = null, DialogResult result = DialogResult.OK) => form.ShowDialog(parent) == result;

    public static IResult<T> ShowModelDialog<T>(
        this Form owner,
        T model,
        IServiceProvider? services = null,
        string? title = null,
        Action<ModelContext>? configure = null,
        Size? size = null) where T : class =>
        Forms.ModelDialog.Show(model, owner, services, title, configure, size);
}