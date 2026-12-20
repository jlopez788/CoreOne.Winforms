using CoreOne.Winforms.Attributes;

namespace CoreOne.Winforms.Services.ControlFactories;

public class StringControlFactory : IControlFactory
{
    public bool CanHandle(Metadata property)
    {
        var propertyType = property.FPType;
        return propertyType == Types.String;
    }

    public ControlContext? CreateControl(Metadata property, object model, Action<object?> onValueChanged)
    {
        var textBox = new TextBox {
            Name = property.Name,
            PlaceholderText = property.GetCustomAttribute<PlaceholderAttribute>()?.Text ?? string.Empty
        };

        var multiline = property.GetCustomAttribute<MultilineAttribute>();
        if (multiline is not null)
        {
            textBox.Multiline = true;
            textBox.AcceptsReturn = true;
            textBox.WordWrap = true;
            textBox.ScrollBars = multiline.ScrollBars;
            textBox.Height = Math.Max(25, multiline.Lines * 20);
        }
        else
        {
            var password = property.GetCustomAttribute<PasswordAttribute>();
            if (password is not null)
            {
                if (password.UseSystemPasswordChar)
                    textBox.UseSystemPasswordChar = true;
                else
                    textBox.PasswordChar = password.PasswordChar;
            }
        }

        return new EventControlContext(textBox,
            nameof(textBox.TextChanged),
            value => textBox.Text = value?.ToString(),
            () => onValueChanged(textBox.Text));
    }
}