using CoreOne.Winforms.Attributes;

namespace CoreOne.Winforms.Services.ControlFactories;

/// <summary>
/// Control factory for string properties decorated with <see cref="FolderAttribute"/>.
/// </summary>
public class FolderControlFactory : IControlFactory
{
    private class FolderControlContext(Control control, Action<object?> onValueChanged, Action<object?> setValue) : ControlContext(control, setValue)
    {
        public Metadata Property { get; init; } = default!;
        public Button Button { get; init; } = default!;
        public TextBox TextBox { get; init; } = default!;
        private FolderBrowserDialog? FolderDialog;

        protected override void OnBindEvent()
        {
            var attribute = Property.GetCustomAttribute<FolderAttribute>();
            if (attribute != null)
            {
                FolderDialog = new FolderBrowserDialog {
                    Description = attribute.Description,
                    ShowNewFolderButton = attribute.ShowNewFolderButton,
                    UseDescriptionForTitle = !string.IsNullOrWhiteSpace(attribute.Description)
                };
            }

            Button.Click += OnButtonClick;
        }

        protected override void OnUnbindEvent()
        {
            Button.Click -= OnButtonClick;
            FolderDialog?.Dispose();
            FolderDialog = null;
        }

        private void OnButtonClick(object? sender, EventArgs e)
        {
            if (FolderDialog is null)
                return;

            if (!string.IsNullOrWhiteSpace(TextBox.Text))
                FolderDialog.SelectedPath = TextBox.Text;

            if (FolderDialog.ShowDialog() == DialogResult.OK)
            {
                var result = FolderDialog.SelectedPath;
                UpdateValue(result);
                onValueChanged?.Invoke(result);
            }
        }
    }

    public int Priority => 50;

    public bool CanHandle(Metadata property) => property.GetCustomAttribute<FolderAttribute>() != null;

    public ControlContext? CreateControl(Metadata property, object model, Action<object?> onValueChanged)
    {
        var panelWidth = 80;
        var panel = new Panel {
            Location = new Point(0, 0),
            Size = new Size(panelWidth, 24)
        };
        var textBox = new TextBox {
            Location = new Point(0, 0),
            Size = new Size(panelWidth - 32, 24),
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Enabled = false,
            ReadOnly = true,
            AutoCompleteSource = AutoCompleteSource.FileSystem,
            AutoCompleteMode = AutoCompleteMode.Suggest,
            PlaceholderText = property.GetCustomAttribute<PlaceholderAttribute>()?.Text ?? string.Empty
        };
        var button = new Button {
            Text = "...",
            Location = new Point(textBox.Width, 0),
            Size = new Size(panelWidth - textBox.Width, 24),
            Anchor = AnchorStyles.Right
        };
        button.BringToFront();

        panel.Controls.Add(textBox);
        panel.Controls.Add(button);

        return new FolderControlContext(panel, onValueChanged,
            value => textBox.Text = value?.ToString()) {
            Property = property,
            Button = button,
            TextBox = textBox,
        };
    }
}
