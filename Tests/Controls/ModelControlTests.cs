using System.Reflection;
using CoreOne.Winforms;
using CoreOne.Winforms.Attributes;
using CoreOne.Winforms.Controls;
using CoreOne.Winforms.Extensions;
using CoreOne.Winforms.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Tests.Controls;

public class ModelControlTests
{
    private ServiceProvider _services = null!;

    [SetUp]
    public void Setup()
    {
        var collection = new ServiceCollection();
        collection.AddFormServices();
        _services = collection.BuildServiceProvider();
    }

    [TearDown]
    public void TearDown()
    {
        _services.Dispose();
    }

    [Test]
    public void SetModel_WithMultipleGroups_DoesNotOverlapControlsPanelOrClipBottomRow()
    {
        var binder = _services.GetRequiredService<IModelBinder>();
        using var form = new Form { Size = new Size(800, 600) };
        using var modelControl = new ModelControl(_services, binder) {
            Size = new Size(760, 300)
        };
        form.Controls.Add(modelControl);

        var context = new ModelContext(new SampleGroupedModel())
            .AddGroup(new GroupDetail(1, "First", 1, GridColumnSpan.Full))
            .AddGroup(new GroupDetail(2, "Second", 2, GridColumnSpan.Full))
            .AddGroup(new GroupDetail(3, "Third", 3, GridColumnSpan.Full))
            .AddGroup(new GroupDetail(4, "Bottom", 4, GridColumnSpan.Full));

        modelControl.SetModel(context);
        form.CreateControl();
        form.PerformLayout();
        modelControl.CreateControl();
        modelControl.PerformLayout();

        var pnlView = (Panel)typeof(ModelControl).GetField("PnlView", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(modelControl)!;
        var pnlControls = (Panel)typeof(ModelControl).GetField("PnlControls", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(modelControl)!;
        var container = (TableLayoutPanel)pnlView.Controls[0];

        using (Assert.EnterMultipleScope())
        {
            Assert.That(pnlView.Bottom, Is.LessThanOrEqualTo(pnlControls.Top));
            Assert.That(container.Dock, Is.EqualTo(DockStyle.Top));
            Assert.That(container.AutoSize, Is.True);
            Assert.That(container.AutoScroll, Is.False);
            Assert.That(pnlView.DisplayRectangle.Height, Is.GreaterThanOrEqualTo(container.Height));

            foreach (Control child in container.Controls)
            {
                Assert.That(child.Bottom, Is.LessThanOrEqualTo(container.Height));
            }
        }
    }

    private class SampleGroupedModel
    {
        [Group(1)]
        [GridColumn(GridColumnSpan.Half)]
        public string Field1 { get; set; } = "A";

        [Group(1)]
        [GridColumn(GridColumnSpan.Half)]
        public string Field2 { get; set; } = "B";

        [Group(2)]
        [GridColumn(GridColumnSpan.Full)]
        public string Field3 { get; set; } = "C";

        [Group(3)]
        [GridColumn(GridColumnSpan.Full)]
        public string Field4 { get; set; } = "D";

        [Group(4)]
        [GridColumn(GridColumnSpan.Half)]
        public string Bottom1 { get; set; } = "E";

        [Group(4)]
        [GridColumn(GridColumnSpan.Half)]
        public string Bottom2 { get; set; } = "F";
    }
}
