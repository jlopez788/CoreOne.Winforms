using CoreOne.Reactive;
using CoreOne.Winforms.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CoreOne.Winforms.Services;

/// <summary>
/// Creates property grid items with vertical layout (label above control)
/// </summary>
public class PropertyGridItemFactory(IThemeManager? themeManager = null) : IPropertyGridItemFactory
{
    private readonly Func<Metadata, string?>[] DisplayAttributes = [
        m => GetName<DisplayAttribute>(m, p => p.Name),
        m => GetName<DisplayNameAttribute>(m, p => p.DisplayName),
        m => GetName<DescriptionAttribute>(m, p => p.Description),
        m => string.Concat(m.Name.Select((c, i) => i > 0 && char.IsUpper(c) ? " " + c : c.ToString()))
    ];

    private static string? GetName<T>(Metadata property, Func<T, string?> callback) where T : Attribute
    {
        var attribute = property.GetCustomAttribute<T>();
        return attribute is not null ? callback(attribute) : null;
    }

    public PropertyGridItem? CreatePropertyGridItem(IControlFactory factory, Metadata property, object model, Action<object?> onValueChanged, ErrorProvider? errorProvider = null)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(onValueChanged);

        if (!factory.CanHandle(property))
            return null;

        var metrics = themeManager?.Current.Metrics;

        // Create label
        var label = new Label {
            Text = Format(property),
            Tag = ThemeTags.FieldLabel,
            AutoSize = true,
            Dock = DockStyle.Top,
            Height = metrics?.LabelHeight ?? 20
        };

        // Create control - use special method for dropdowns that support refresh
        var controlContext = factory.CreateControl(property, model, onValueChanged);
        var inputControl = controlContext?.Control;
        if (controlContext is null || inputControl == null)
            return null;

        inputControl.Dock = DockStyle.Top;
        if (inputControl is not TextBox { Multiline: true })
            inputControl.Height = metrics?.ControlHeight ?? 25;

        // Create container panel with vertical layout
        var container = new Panel {
            Dock = DockStyle.Fill,
            AutoSize = true,
            MinimumSize = new Size(30, 45),
            Padding = new Padding(0, 0, 20, 0) // Extra padding on right for ErrorProvider icon
        };

        var staticHidden = property.GetCustomAttributes<VisibleWhenAttribute>().Any(a => a.IsStatic && !a.IsVisible);
        container.Controls.Add(inputControl);
        container.Controls.Add(label); // Add label last so it appears on top with Dock.Top

        var columnSpan = GetColumnSpan(property);
        var currentValue = property.GetValue(model);
        controlContext.UpdateValue(currentValue);
        controlContext.BindEvent();

        return new PropertyGridItem(controlContext, property, controlContext.UpdateValue) {
            Property = property,
            Label = label,
            Container = container,
            ColumnSpan = columnSpan,
            ErrorProvider = errorProvider
        };

        GridColumnSpan GetColumnSpan(Metadata property)
        {
            var attribute = property.GetCustomAttribute<GridColumnAttribute>();
            return !staticHidden ?
                    attribute?.Span ?? GridColumnSpan.Default :
                    GridColumnSpan.None;
        }

        string Format(Metadata property)
        {
            return DisplayAttributes.Select(p => p(property))
                 .FirstOrDefault(p => !string.IsNullOrEmpty(p)) ?? string.Empty;
        }
    }
}