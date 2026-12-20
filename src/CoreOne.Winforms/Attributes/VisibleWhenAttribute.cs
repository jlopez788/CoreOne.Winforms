using CoreOne.Operations;

namespace CoreOne.Winforms.Attributes;

/// <summary>
/// Controls property visibility either statically or conditionally based on another property's value.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class VisibleWhenAttribute : WhenAttribute
{
    public bool IsStatic => string.IsNullOrEmpty(PropertyName);
    public bool IsVisible { get; }

    public VisibleWhenAttribute(bool isVisible) : base(string.Empty, null)
    {
        IsVisible = isVisible;
    }

    public VisibleWhenAttribute(string propertyName, object? expectedValue, ComparisonType comparisonType = ComparisonType.EqualTo)
        : base(propertyName, expectedValue, comparisonType)
    {
        IsVisible = true;
    }
}