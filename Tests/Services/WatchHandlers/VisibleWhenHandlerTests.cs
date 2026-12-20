using CoreOne.Operations;
using CoreOne.Reflection;
using CoreOne.Winforms;
using CoreOne.Winforms.Attributes;
using CoreOne.Winforms.Models;
using CoreOne.Winforms.Services;
using CoreOne.Winforms.Services.ControlFactories;
using CoreOne.Winforms.Services.WatchHandlers;

namespace Tests.Services.WatchHandlers;

public class VisibleWhenHandlerTests
{
    private class ConditionalVisibilityModel
    {
        public bool ShowAdvanced { get; set; }
        public int Level { get; set; }

        [VisibleWhen(nameof(ShowAdvanced), true)]
        public string AdvancedNotes { get; set; } = string.Empty;

        [VisibleWhen(nameof(ShowAdvanced), true)]
        [VisibleWhen(nameof(Level), 5, ComparisonType.GreaterThanOrEqualTo)]
        public string ExpertNotes { get; set; } = string.Empty;

        [VisibleWhen(false)]
        public string AlwaysHidden { get; set; } = string.Empty;
    }

    [Test]
    public void CreateInstance_StaticVisibleWhen_ReturnsNull()
    {
        var model = new ConditionalVisibilityModel();
        var itemFactory = new PropertyGridItemFactory();
        var prop = MetaType.GetMetadata(typeof(ConditionalVisibilityModel), nameof(ConditionalVisibilityModel.AlwaysHidden));
        using var item = itemFactory.CreatePropertyGridItem(new StringControlFactory(), prop, model, _ => { })!;

        var factory = new VisibleWhenHandler();
        var handler = factory.CreateInstance(item);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(handler, Is.Null);
            Assert.That(item.ColumnSpan, Is.EqualTo(GridColumnSpan.None));
        }
    }

    [Test]
    public void Refresh_ConditionalVisibleWhen_TogglesContainerVisibility()
    {
        var model = new ConditionalVisibilityModel { ShowAdvanced = false };
        var itemFactory = new PropertyGridItemFactory();
        var prop = MetaType.GetMetadata(typeof(ConditionalVisibilityModel), nameof(ConditionalVisibilityModel.AdvancedNotes));
        using var item = itemFactory.CreatePropertyGridItem(new StringControlFactory(), prop, model, _ => { })!;
        using var host = new Panel();
        host.Controls.Add(item.Container);

        var handler = new VisibleWhenHandler().CreateInstance(item)!;
        handler.Refresh(model);
        Assert.That(item.Container.Visible, Is.False);

        model.ShowAdvanced = true;
        handler.Refresh(model);
        Assert.That(item.Container.Visible, Is.True);
    }

    [Test]
    public void Refresh_MultipleVisibleWhenAttributes_UsesAndLogic()
    {
        var model = new ConditionalVisibilityModel { ShowAdvanced = true, Level = 2 };
        var itemFactory = new PropertyGridItemFactory();
        var prop = MetaType.GetMetadata(typeof(ConditionalVisibilityModel), nameof(ConditionalVisibilityModel.ExpertNotes));
        using var item = itemFactory.CreatePropertyGridItem(new StringControlFactory(), prop, model, _ => { })!;
        using var host = new Panel();
        host.Controls.Add(item.Container);

        var handler = new VisibleWhenHandler().CreateInstance(item)!;
        handler.Refresh(model);
        Assert.That(item.Container.Visible, Is.False);

        model.Level = 5;
        handler.Refresh(model);
        Assert.That(item.Container.Visible, Is.True);
    }
}
