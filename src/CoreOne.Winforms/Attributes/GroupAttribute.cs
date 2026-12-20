namespace CoreOne.Winforms.Attributes;

/// <summary>
/// Groups properties together under a labeled GroupBox in the form layout
/// </summary>
/// <remarks>
/// Properties with the same group title will be visually grouped together in a GroupBox.
/// The layout system maintains the 6-column grid within each group.
/// </remarks>
/// <example>
/// <code>
/// public class Customer
/// {
///     [Group("Personal Information")]
///     public string FirstName { get; set; }
///
///     [Group("Personal Information")]
///     public string LastName { get; set; }
///
///     [Group("Contact Details")]
///     public string Email { get; set; }
/// }
/// </code>
/// </example>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class GroupAttribute : Attribute
{
    public GridColumnSpan ColumnSpan { get; }
    public int GroupId { get; }
    public int Priority { get; }
    public string? Title { get; }

    public GroupAttribute(int groupId)
    {
        GroupId = groupId;
        ColumnSpan = GridColumnSpan.Full;
    }

    public GroupAttribute(string title, int priority = 0, GridColumnSpan columnSpan = GridColumnSpan.Full)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Title = title;
        Priority = priority;
        ColumnSpan = columnSpan;
        GroupId = ComputeGroupId(title);
    }

    private static int ComputeGroupId(string title)
    {
        unchecked
        {
            const uint offsetBasis = 2166136261u;
            const uint prime = 16777619u;
            var hash = offsetBasis;
            foreach (var ch in title.Trim())
            {
                hash ^= char.ToUpperInvariant(ch);
                hash *= prime;
            }
            var id = (int)(hash & 0x7FFFFFFFu);
            return id == 0 ? 1 : id;
        }
    }
}