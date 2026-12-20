namespace CoreOne.Winforms.Attributes;

/// <summary>
/// Renders a string property with a folder picker (<see cref="FolderBrowserDialog"/>).
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class FolderAttribute(string description = "", bool showNewFolderButton = true) : Attribute
{
    public string Description { get; } = description;
    public bool ShowNewFolderButton { get; } = showNewFolderButton;
}
