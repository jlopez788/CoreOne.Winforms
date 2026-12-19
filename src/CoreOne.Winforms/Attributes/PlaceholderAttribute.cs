namespace CoreOne.Winforms.Attributes;

/// <summary>
/// Specifies placeholder text displayed inside a generated TextBox when its value is empty.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class PlaceholderAttribute(string text) : Attribute
{
    public string Text { get; } = text ?? string.Empty;
}
