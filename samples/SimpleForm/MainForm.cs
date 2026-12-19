using CoreOne;
using CoreOne.Extensions;
using CoreOne.Reactive;
using CoreOne.Winforms;
using CoreOne.Winforms.Controls;
using CoreOne.Winforms.Events;
using CoreOne.Winforms.Forms;
using CoreOne.Winforms.Models;
using CoreOne.Winforms.Theming;
using Microsoft.Extensions.DependencyInjection;
using SimpleFormExample.Models;

namespace SimpleFormExample;

/// <summary>
/// Main form demonstrating CoreOne.Winforms ModelControl and live theme toggling
/// </summary>
public partial class MainForm : OneForm
{
    private readonly IModelBinder ModelBinder;
    private readonly IServiceProvider Services;
    private readonly IThemeManager ThemeManager;
    private readonly List<(SampleTheme Theme, ToolStripMenuItem MenuItem)> ThemeMenuItems = [];
    private Customer Customer = null!;
    private ModelControl? ModelControl;
    private MenuStrip MenuBar = null!;
    private Label TitleLabel = null!;
    private Label InstructionLabel = null!;
    private ComboBox ThemeCombo = null!;
    private OButton BtnToggleTheme = null!;
    private int ActiveThemeIndex;
    private bool IsUpdatingThemePicker;

    public MainForm(IServiceProvider services)
    {
        Services = services;
        ModelBinder = services.GetRequiredService<IModelBinder>();
        ThemeManager = services.GetRequiredService<IThemeManager>();

        InitializeComponent();
        LoadCustomer();
        BindTheme(ThemeManager);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (ModelControl != null && ModelControl.IsDirty)
        {
            var result = MessageBox.Show(
                this,
                "You have unsaved changes. Do you want to exit anyway?",
                "Unsaved Changes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        base.OnFormClosing(e);
    }

    protected override void OnThemeApplied(ITheme theme)
    {
        base.OnThemeApplied(theme);

        MenuBar.BackColor = theme.Palette.HeaderBg;
        MenuBar.ForeColor = theme.Palette.TextPrimary;
        TitleLabel.ForeColor = theme.Palette.AccentPrimary;
        TitleLabel.Font = theme.Typography.GetFont(16f, FontStyle.Bold);
        InstructionLabel.ForeColor = theme.Palette.TextMuted;

        SyncThemeSelection(theme.Name);
    }

    private void InitializeComponent()
    {
        Text = "CoreOne.Winforms - Simple Form Example";
        Size = new Size(800, 700);
        StartPosition = FormStartPosition.CenterScreen;

        // Add menu strip
        MenuBar = new MenuStrip {
            Location = new Point(0, 0),
            Dock = DockStyle.Top
        };
        var fileMenu = new ToolStripMenuItem("File");
        fileMenu.DropDownItems.Add(new ToolStripMenuItem("New", null, (s, e) => LoadCustomer()));
        fileMenu.DropDownItems.Add(new ToolStripMenuItem("Reset", null, (s, e) => ResetForm()));
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add(new ToolStripMenuItem("Exit", null, (s, e) => Close()));
        MenuBar.Items.Add(fileMenu);

        var themeMenu = new ToolStripMenuItem("Theme");
        foreach (var sampleTheme in SampleTheme.All)
        {
            var menuItem = new ToolStripMenuItem(sampleTheme.Description, null, (s, e) => SelectTheme(sampleTheme));
            themeMenu.DropDownItems.Add(menuItem);
            ThemeMenuItems.Add((sampleTheme, menuItem));
        }
        themeMenu.DropDownItems.Add(new ToolStripSeparator());
        themeMenu.DropDownItems.Add(new ToolStripMenuItem("Next Theme", null, (s, e) => CycleTheme()));
        MenuBar.Items.Add(themeMenu);

        var helpMenu = new ToolStripMenuItem("Help");
        helpMenu.DropDownItems.Add(new ToolStripMenuItem("About", null, (s, e) => ShowAbout()));
        MenuBar.Items.Add(helpMenu);

        Controls.Add(MenuBar);

        // Add title label
        TitleLabel = new Label {
            Text = "Customer Information",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 40)
        };
        Controls.Add(TitleLabel);

        // Add theme selector + quick toggle button in top-right header
        var themeLabel = new Label {
            Text = "Theme:",
            Tag = ThemeTags.FieldLabel,
            AutoSize = true,
            Location = new Point(455, 48),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        Controls.Add(themeLabel);

        ThemeCombo = new ComboBox {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(510, 44),
            Width = 155,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        foreach (var sampleTheme in SampleTheme.All)
        {
            ThemeCombo.Items.Add(sampleTheme);
        }
        ThemeCombo.SelectedIndex = 0;
        ThemeCombo.SelectedIndexChanged += (s, e) => {
            if (!IsUpdatingThemePicker && ThemeCombo.SelectedItem is SampleTheme selected)
            {
                SelectTheme(selected);
            }
        };
        Controls.Add(ThemeCombo);

        BtnToggleTheme = new OButton {
            Text = "Next Theme",
            ThemeType = ThemeType.DefaultPrimary,
            Location = new Point(673, 42),
            Size = new Size(100, 28),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Cursor = Cursors.Hand
        };
        BtnToggleTheme.Click += (s, e) => CycleTheme();
        Controls.Add(BtnToggleTheme);

        // Add instruction label
        InstructionLabel = new Label {
            Text = "Fill out the customer information below. Watch how the State dropdown updates when you change Country, " +
                   "how the Total Score is computed automatically, and switch themes live from the header or Theme menu.",
            AutoSize = false,
            Size = new Size(760, 45),
            Location = new Point(20, 80),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        Controls.Add(InstructionLabel);
    }

    private void SelectTheme(SampleTheme sampleTheme)
    {
        var index = SampleTheme.All.ToList().IndexOf(sampleTheme);
        if (index >= 0)
        {
            ActiveThemeIndex = index;
        }
        ThemeManager.SetTheme(sampleTheme.CreateTheme());
    }

    private void CycleTheme()
    {
        ActiveThemeIndex = (ActiveThemeIndex + 1) % SampleTheme.All.Count;
        SelectTheme(SampleTheme.All[ActiveThemeIndex]);
    }

    private void SyncThemeSelection(string themeName)
    {
        IsUpdatingThemePicker = true;
        try
        {
            for (var i = 0; i < SampleTheme.All.Count; i++)
            {
                var isMatch = string.Equals(SampleTheme.All[i].Description, themeName, StringComparison.OrdinalIgnoreCase);
                ThemeMenuItems[i].MenuItem.Checked = isMatch;
                if (isMatch)
                {
                    ActiveThemeIndex = i;
                    ThemeCombo.SelectedIndex = i;
                }
            }
        }
        finally
        {
            IsUpdatingThemePicker = false;
        }
    }

    private void LoadCustomer()
    {
        // Create a new customer with sample data
        Customer = new Customer {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Phone = "555-1234",
            Country = "US",
            State = "CA",
            Industry = "TECH",
            IsActive = true,
            ActiveNotes = "Preferred customer since 2020",
            CustomerRating = 4,
            InternalId = 12345
        };

        // Remove existing ModelControl if present
        if (ModelControl != null)
        {
            Controls.Remove(ModelControl);
            ModelControl.Dispose();
        }

        // Create new ModelControl
        ModelControl = new ModelControl(Services, ModelBinder) {
            Location = new Point(10, 135),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            Width = ClientRectangle.Width - 20,
            Height = 460,
            AutoScroll = true
        };

        ModelControl.SaveClicked += OnSaveClicked;

        var context = new ModelContext(Customer)
            .AddGroup(new GroupDetail(1, "Encrypted", 10, GridColumnSpan.Full))
            .AddGroup(new GroupDetail(2, "Personal Information", 15, GridColumnSpan.Half))
            .AddGroup(new GroupDetail(3, "Contact", 60, GridColumnSpan.Half))
            .AddGroup(new GroupDetail(4, "Location", 70, GridColumnSpan.Half))
            .AddGroup(new GroupDetail(5, "Job?", 80, GridColumnSpan.Half))
            .AddGroup(new GroupDetail(6, "Active", 95, GridColumnSpan.Half))
            .AddGroup(new GroupDetail(7, "Score", 90, GridColumnSpan.Half));

        context.PropertyChanged.Subscribe(change => {
            Console.WriteLine($"Property changed: {change.Property.Name} = {change.NewValue}");
        }, Token);
        ModelControl.SetModel(context);

        Controls.Add(ModelControl);

        // Adjust form height to fit all controls
        Height = ModelControl.Bottom + 100;
    }

    private void OnSaveClicked(object? sender, ModelSavedEventArgs e)
    {
        if (!e.Validation.IsValid)
        {
            var errors = string.Join("\n", e.Validation.ErrorMessages ?? Enumerable.Empty<string>());
            MessageBox.Show(
                this,
                $"Please fix the following errors:\n\n{errors}",
                "Validation Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var customer = e.Target as Customer;
        if (customer == null)
            return;

        var message = $"Customer saved successfully!\n\n" +
                     $"Name: {customer.FullName}\n" +
                     $"Email: {customer.Email}\n" +
                     $"Country: {customer.Country}\n" +
                     $"State: {customer.State ?? "N/A"}\n" +
                     $"Industry: {customer.Industry ?? "N/A"}\n" +
                     $"Rating: {customer.CustomerRating} stars\n" +
                     $"Total Score: {customer.TotalScore}\n" +
                     $"Active: {customer.IsActive}\n" +
                     $"File: {customer.File}\n" +
                     $"\nModified: {(e.IsModified ? "Yes" : "No")}";

        MessageBox.Show(
            this,
            message,
            "Save Successful",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        // Mark as not dirty after successful save
        ModelControl?.AcceptChanges();
    }

    private void ResetForm()
    {
        if (ModelControl != null && ModelControl.IsDirty)
        {
            var result = MessageBox.Show(
                this,
                "Are you sure you want to reset all changes?",
                "Confirm Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ModelControl.RejectChanges();
            }
        }
    }

    private void ShowAbout()
    {
        MessageBox.Show(
            this,
            "CoreOne.Winforms Simple Form Example\n\n" +
            "This example demonstrates:\n" +
            "• Automatic form generation from model properties\n" +
            "• Live theme switching (Modern Light, Dark, System, and custom palettes)\n" +
            "• Attribute-driven configuration & two-way data binding\n" +
            "• Cascading dropdowns (Country → State)\n" +
            "• Computed properties (Total Score)\n" +
            "• Conditional enabling (Active Notes)\n" +
            "• Rating controls, validation, and dirty tracking",
            "About",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}