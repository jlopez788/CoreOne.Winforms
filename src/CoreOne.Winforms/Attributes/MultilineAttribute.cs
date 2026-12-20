namespace CoreOne.Winforms.Attributes;

/// <summary>
/// Renders a string property as a multi-line <see cref="TextBox"/> with the specified visible line count.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class MultilineAttribute(int lines = 4, ScrollBars scrollBars = ScrollBars.Vertical) : Attribute
{
    public int Lines { get; } = Math.Max(2, lines);
    public ScrollBars ScrollBars { get; } = scrollBars;
}
