using CoreOne.Collections;
using CoreOne.Reactive;
using CoreOne.Winforms.Attributes;
using CoreOne.Winforms.Events;
using System.Reflection;

namespace CoreOne.Winforms.Models;

public class ModelContext : Disposable
{
    private const BindingFlags FLAGS = BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy;
    private readonly DataList<string, Metadata> DependencyMap = new(StringComparer.OrdinalIgnoreCase);
    private readonly Data<int, GroupDetail> Groups;
    private readonly Dictionary<Metadata, PropertyGridItem> GridItems = [];
    private readonly DataList<Metadata, IWatchHandler> Registrations = [];
    private readonly Type Type;
    private ModelTransaction Transaction;
    public bool IsModified { get; private set; }
    public object Model => Transaction.Model;
    public IReadOnlyList<Metadata> Properties { get; }
    public Subject<ModelPropertyChanged> PropertyChanged { get; } = new();

    public ModelContext(object model) : this(model, model.GetType())
    {
    }

    private ModelContext(object model, Type type)
    {
        Type = type;
        Properties = [.. MetaType.GetMetadatas(type, FLAGS)
            .Where(p => p.CanRead && p.CanWrite && p.GetCustomAttribute<IgnoreAttribute>() is null)];
        Transaction = new ModelTransaction(model);
        Groups = new Data<int, GroupDetail> {
            DefaultKey = 0,
            [0] = GroupDetail.Default
        };

        foreach (var property in Properties)
        {
            var groupAttr = property.GetCustomAttribute<GroupAttribute>();
            if (groupAttr is not null && !string.IsNullOrWhiteSpace(groupAttr.Title) && !Groups.ContainsKey(groupAttr.GroupId))
            {
                Groups.Set(groupAttr.GroupId, new GroupDetail(groupAttr.GroupId, groupAttr.Title, groupAttr.Priority, groupAttr.ColumnSpan));
            }
        }
    }

    public static ModelContext Create<T>(T? model) where T : class
    {
        var type = typeof(T);
        var instanceModel = model ?? type.GetInstance();
        return new ModelContext(instanceModel, type);
    }

    public ModelContext AddGroup(GroupDetail group)
    {
        Groups.Set(group.GroupId, group);
        return this;
    }

    public ModelContext AddGroups(IEnumerable<GroupDetail> groups)
    {
        groups.Each(p => AddGroup(p));
        return this;
    }

    public void Clear()
    {
        Registrations.Clear();
        DependencyMap.Clear();
        GridItems.Clear();
    }

    public void Commit()
    {
        IsModified = false;
        Transaction?.Commit();
    }

    public GridColumnSpan GetGridColumnSpan(int groupId) => Groups.Get(groupId)?.ColumnSpan ?? GridColumnSpan.Default;

    public GroupDetail? GetGroup(int groupId) => Groups.Get(groupId);

    public IEnumerable<GroupDetail> GetGroupDetails() => Groups.Values.OrderByDescending(g => g.Priority);

    public IEnumerable<GroupEntry> GetGroupEntries() => Properties
            .Select(p => {
                var attribute = p.GetCustomAttribute<GroupAttribute>();
                return new {
                    property = p,
                    groupId = attribute?.GroupId ?? 0
                };
            }).GroupBy(p => p.groupId, p => p,
                (groupId, p) => new GroupEntry(p.SelectList(m => m.property), groupId, Groups.Get(groupId)?.Priority ?? 0))
            .OrderByDescending(p => p.Priority);

    public override int GetHashCode() => Transaction?.Model.GetHashCode() ?? Type.GetHashCode();

    public void NotifyPropertyChanged(object model, string propertyName, object? newValue)
    {
        foreach (var property in Properties)
        {
            if (property.Name.Matches(propertyName))
            {
                NotifyPropertyChanged(model, property, newValue, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
                return;
            }
        }
        throw new ArgumentException($"Unknown model property '{propertyName}'.", nameof(propertyName));
    }

    public void RegisterContext(IWatchHandler context, object model)
    {
        Registrations.Add(context.Property, context);

        context.Refresh(model);
        context.Dependencies.Each(p => DependencyMap.Add(p, context.Property));
    }

    internal void RegisterGridItem(PropertyGridItem item) => GridItems[item.Property] = item;

    public void Rollback()
    {
        IsModified = false;
        Transaction.Rollback();
        Transaction = new ModelTransaction(Model);
    }

    protected override void OnDispose()
    {
        PropertyChanged.Dispose();
        Transaction.Dispose();
        base.OnDispose();
    }

    private void NotifyPropertyChanged(object model, Metadata property, object? value, HashSet<string> path)
    {
        if (!path.Add(property.Name))
            throw new InvalidOperationException($"Cyclic watch dependency detected for '{property.Name}'.");

        try
        {
            IsModified = true;
            PropertyChanged.OnNext(new ModelPropertyChanged(property, model, value));

            var handlers = new HashSet<IWatchHandler>();
            if (Registrations.TryGetValue(property, out var ownHandlers))
                handlers.UnionWith(ownHandlers);
            foreach (var dependent in DependencyMap.Get(property.Name) ?? [])
            {
                if (Registrations.TryGetValue(dependent, out var dependentHandlers))
                    handlers.UnionWith(dependentHandlers);
            }

            foreach (var handler in handlers)
            {
                var before = Properties.Select(p => p.GetValue(model)).ToArray();
                handler.Refresh(model);
                var changes = Properties
                    .Select((p, index) => (Property: p, Value: p.GetValue(model), Previous: before[index]))
                    .Where(p => !Equals(p.Value, p.Previous))
                    .ToArray();
                foreach (var change in changes)
                {
                    if (!Equals(change.Value, change.Property.GetValue(model)))
                        continue;
                    if (GridItems.TryGetValue(change.Property, out var item))
                    {
                        item.InputControl.CrossThread(() => {
                            item.ControlContext.UnbindEvent();
                            try
                            {
                                item.SetValue(change.Value);
                            }
                            finally
                            {
                                item.ControlContext.BindEvent();
                            }
                        });
                    }
                    NotifyPropertyChanged(model, change.Property, change.Value, path);
                }
            }
        }
        finally
        {
            path.Remove(property.Name);
        }
    }

    public record GroupEntry(List<Metadata> Properties, int GroupId, int Priority);
}