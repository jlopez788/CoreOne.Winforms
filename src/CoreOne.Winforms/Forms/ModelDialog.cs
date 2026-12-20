using CoreOne.Winforms.Controls;
using CoreOne.Winforms.Events;
using CoreOne.Winforms.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace CoreOne.Winforms.Forms;

/// <summary>
/// A themed modal dialog that renders a dynamic <see cref="ModelControl"/> for any model,
/// handling validation, commit on Save, and rollback on Cancel.
/// </summary>
public class ModelDialog : OneForm
{
    private readonly OButton BtnCancel;
    private IDisposable? ThemeSubscription;

    public ModelControl ModelControl { get; }

    public ModelDialog(IServiceProvider services, ModelContext context, string? title = null, Size? size = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(context);

        var modelBinder = services.GetRequiredService<IModelBinder>();
        var themeManager = services.GetService<IThemeManager>();

        Text = string.IsNullOrWhiteSpace(title) ? $"Edit {context.Model.GetType().Name}" : title;
        Size = size ?? new Size(560, 520);
        MinimumSize = new Size(360, 280);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;

        ModelControl = new ModelControl(services, modelBinder) {
            Dock = DockStyle.Fill
        };
        ModelControl.SaveClicked += OnSaveClicked;

        BtnCancel = new OButton {
            Text = "Cancel",
            Width = 100,
            Height = ModelControl.BtnSave.Height,
            ThemeType = ThemeType.Default,
            DialogResult = DialogResult.Cancel,
            Anchor = AnchorStyles.Bottom,
            Cursor = Cursors.Hand
        };
        BtnCancel.Click += (_, _) => {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        var actionPanel = ModelControl.BtnSave.Parent;
        if (actionPanel is not null)
        {
            actionPanel.Controls.Add(BtnCancel);
            PositionButtons(actionPanel);
            actionPanel.Resize += (_, _) => PositionButtons(actionPanel);
        }

        Controls.Add(ModelControl);
        CancelButton = BtnCancel;
        ModelControl.SetModel(context);

        if (themeManager is not null)
        {
            ThemeSubscription = BindTheme(themeManager);
        }
    }

    /// <summary>
    /// Displays a themed modal editor for <paramref name="model"/> and returns the updated model on Save
    /// or a failed result on Cancel (with changes rolled back).
    /// </summary>
    public static IResult<T> Show<T>(
        T model,
        IWin32Window? owner = null,
        IServiceProvider? services = null,
        string? title = null,
        Action<ModelContext>? configure = null,
        Size? size = null) where T : class
    {
        ArgumentNullException.ThrowIfNull(model);

        ServiceProvider? ownedProvider = null;
        try
        {
            var provider = services ?? Startup.Services;
            if (provider is null)
            {
                var collection = new ServiceCollection();
                collection.AddFormServices();
                ownedProvider = collection.BuildServiceProvider();
                provider = ownedProvider;
            }

            using var context = new ModelContext(model);
            configure?.Invoke(context);

            using var dialog = new ModelDialog(provider, context, title, size);
            var dialogResult = owner is not null ? dialog.ShowDialog(owner) : dialog.ShowDialog();
            return dialogResult == DialogResult.OK
                ? new Result<T>(model)
                : new Result<T>(ResultType.Fail, "Dialog cancelled.");
        }
        finally
        {
            ownedProvider?.Dispose();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (DialogResult != DialogResult.OK && ModelControl.IsDirty)
        {
            ModelControl.RejectChanges();
        }

        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ThemeSubscription?.Dispose();
            ModelControl.SaveClicked -= OnSaveClicked;
        }

        base.Dispose(disposing);
    }

    private void OnSaveClicked(object? sender, ModelSavedEventArgs e)
    {
        if (!e.IsValid)
            return;

        ModelControl.AcceptChanges();
        DialogResult = DialogResult.OK;
        Close();
    }

    private void PositionButtons(Control actionPanel)
    {
        const int gap = 10;
        var totalWidth = ModelControl.BtnSave.Width + gap + BtnCancel.Width;
        var startX = Math.Max(8, (actionPanel.ClientSize.Width - totalWidth) / 2);
        var y = Math.Max(4, (actionPanel.ClientSize.Height - ModelControl.BtnSave.Height) / 2);

        ModelControl.BtnSave.Location = new Point(startX, y);
        BtnCancel.Location = new Point(startX + ModelControl.BtnSave.Width + gap, y);
    }
}
