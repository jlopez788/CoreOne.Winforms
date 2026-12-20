namespace CoreOne.Winforms.Attributes;

/// <summary>
/// Masks a string property's <see cref="TextBox"/> input as a password field.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class PasswordAttribute : Attribute
{
    public char PasswordChar { get; }
    public bool UseSystemPasswordChar { get; }

    public PasswordAttribute()
    {
        UseSystemPasswordChar = true;
    }

    public PasswordAttribute(char passwordChar)
    {
        PasswordChar = passwordChar;
        UseSystemPasswordChar = passwordChar == '\0';
    }
}
