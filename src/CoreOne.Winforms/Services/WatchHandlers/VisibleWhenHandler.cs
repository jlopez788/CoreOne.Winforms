using CoreOne.Winforms.Attributes;

namespace CoreOne.Winforms.Services.WatchHandlers;

/// <summary>
/// Watch handler that conditionally shows or hides a field container based on property values.
/// Multiple conditional [VisibleWhen] attributes are combined with AND logic.
/// </summary>
public class VisibleWhenHandler : WatchFactoryFromAttribute<VisibleWhenAttribute>, IWatchFactory
{
    private class VisibleWhenHandlerInstance(PropertyGridItem gridItem, VisibleWhenAttribute[] attributes)
        : WhenHandler(gridItem, attributes)
    {
        protected override void OnCondition(object model, IReadOnlyList<bool> flags)
        {
            var shouldShow = flags.All(f => f);
            PropertyGridItem.Container.Visible = shouldShow;
        }
    }

    protected override bool CanHandle(PropertyGridItem gridItem, VisibleWhenAttribute[] attributes) =>
        attributes.Any(a => !a.IsStatic);

    protected override IWatchHandler? OnCreateInstance(PropertyGridItem gridItem, VisibleWhenAttribute[] attributes)
    {
        var conditional = attributes.Where(a => !a.IsStatic).ToArray();
        return conditional.Length > 0 ? new VisibleWhenHandlerInstance(gridItem, conditional) : null;
    }
}
