using CoreOne.Reactive;
using CoreOne.Winforms.Events;

namespace CoreOne.Winforms.Controls;

/// <summary>
/// Control that dynamically generates form fields for model properties
/// </summary>
public partial class ModelControl : UserControl
{
    /// <summary>
    /// Event raised when the Save button is clicked
    /// </summary>
    public event EventHandler<ModelSavedEventArgs>? SaveClicked;
    private readonly IModelBinder? ModelBinder;
    private readonly IServiceProvider Services = default!;
    private readonly IThemeManager? ThemeManager;
    private ModelContext? Current;
    private SToken? PropertyChangedToken;
    private IDisposable? ThemeSubscription;
    private Size IdealSize = new(1, 1);
    public OButton BtnSave { get; private set; } = default!;
    public bool IsDirty => Current?.IsModified ?? false;
    public Subject<ModelPropertyChanged> PropertyChanged { get; } = new();

    public ModelControl()
    {
        Disposed += (_, _) => {
            PropertyChangedToken?.Dispose();
            ThemeSubscription?.Dispose();
            Current?.Clear();
            PropertyChanged.Dispose();
        };
    }

    public ModelControl(IServiceProvider services, IModelBinder modelBinder) : this()
    {
        Services = services;
        ModelBinder = modelBinder;
        ThemeManager = services?.GetService(typeof(IThemeManager)) as IThemeManager;

        InitializeComponent();

        AddSaveButton(PnlControls.Size);
        if (ThemeManager is not null)
        {
            ThemeSubscription = ThemeManager.BindTheme(this);
        }
    }

    public void AcceptChanges()
    {
        Current?.Commit();
    }

    /// <summary>
    /// Gets the currently bound model
    /// </summary>
    public T? GetModel<T>() where T : class => Current?.Model as T;

    public void RejectChanges()
    {
        Current?.Rollback();
    }

    /// <summary>
    /// Sets the model and generates controls for its properties
    /// </summary>
    public void SetModel(ModelContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        PropertyChangedToken?.Dispose();
        Current?.Clear();
        PropertyChangedToken = SToken.Create();
        Current = context;
        context.PropertyChanged.Subscribe(PropertyChanged.OnNext, PropertyChangedToken);

        // Clear only the data container, not PnlControls
        PnlView.ClearControls();
        context.Clear();

        // Bind the model and get the container
        var container = ModelBinder?.BindModel(context);
        if (container is null)
            return;

        container.AutoScroll = false;
        container.AutoSize = true;
        container.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        container.Dock = DockStyle.Top;

        PnlView.AutoScrollPosition = Point.Empty;
        PnlView.Controls.Add(container);
        container.BringToFront();
        ThemeManager?.ApplyTheme(container);

        // Keep PnlControls docked first at the bottom so PnlView fills only the area above it
        PnlControls.SendToBack();
        PnlView.BringToFront();
    }

    protected virtual void OnSaveClicked()
    {
        var model = Current?.Model;
        if (model is not null)
        {
            var validation = model.ValidateModel(Services, true);
            SaveClicked?.Invoke(this, new ModelSavedEventArgs(model) {
                IsModified = IsDirty,
                Validation = validation
            });
        }
    }

    private void AddSaveButton(Size contentSize)
    {
        BtnSave = new OButton {
            Text = "Save",
            Width = 120,
            Height = 30,
            Anchor = AnchorStyles.Bottom,
            ThemeType = ThemeType.Primary,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            Font = new Font(Font.FontFamily, 10, FontStyle.Regular)
        };

        // Center the button horizontally
        BtnSave.Location = new Point((contentSize.Width / 2) - (BtnSave.Width / 2), contentSize.Height / 2 - BtnSave.Height / 2);
        BtnSave.Click += (s, e) => OnSaveClicked();

        PnlControls.Controls.Add(BtnSave);
        BtnSave.BringToFront();

        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add("Hello");
        BtnSave.ContextMenuStrip = contextMenu;
    }
}