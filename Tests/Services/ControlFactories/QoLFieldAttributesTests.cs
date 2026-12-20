using CoreOne.Reflection;
using CoreOne.Winforms.Attributes;
using CoreOne.Winforms.Models;
using CoreOne.Winforms.Services;
using CoreOne.Winforms.Services.ControlFactories;

namespace Tests.Services.ControlFactories;

public class QoLFieldAttributesTests
{
    private class FieldAttributesModel
    {
        [Multiline(5)]
        [Group("Details", priority: 10, columnSpan: GridColumnSpan.Full)]
        public string Bio { get; set; } = string.Empty;

        [Password]
        [Group("Security")]
        public string Secret { get; set; } = string.Empty;

        [Password('*')]
        [Group("security")]
        public string Pin { get; set; } = string.Empty;

        [Folder("Select output folder")]
        public string OutputFolder { get; set; } = string.Empty;
    }

    [Test]
    public void StringControlFactory_MultilineAttribute_CreatesMultilineTextBoxWithPreservedHeight()
    {
        var model = new FieldAttributesModel();
        var prop = MetaType.GetMetadata(typeof(FieldAttributesModel), nameof(FieldAttributesModel.Bio));
        var itemFactory = new PropertyGridItemFactory();

        using var item = itemFactory.CreatePropertyGridItem(new StringControlFactory(), prop, model, _ => { })!;
        var textBox = item.InputControl as TextBox;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(textBox, Is.Not.Null);
            Assert.That(textBox!.Multiline, Is.True);
            Assert.That(textBox.ScrollBars, Is.EqualTo(ScrollBars.Vertical));
            Assert.That(textBox.Height, Is.GreaterThanOrEqualTo(100));
        }
    }

    [Test]
    public void StringControlFactory_PasswordAttribute_ConfiguresSystemAndCustomMasking()
    {
        var model = new FieldAttributesModel();
        var factory = new StringControlFactory();

        var secretProp = MetaType.GetMetadata(typeof(FieldAttributesModel), nameof(FieldAttributesModel.Secret));
        using var secretCtx = factory.CreateControl(secretProp, model, _ => { })!;
        var secretBox = (TextBox)secretCtx.Control;

        var pinProp = MetaType.GetMetadata(typeof(FieldAttributesModel), nameof(FieldAttributesModel.Pin));
        using var pinCtx = factory.CreateControl(pinProp, model, _ => { })!;
        var pinBox = (TextBox)pinCtx.Control;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(secretBox.UseSystemPasswordChar, Is.True);
            Assert.That(pinBox.UseSystemPasswordChar, Is.False);
            Assert.That(pinBox.PasswordChar, Is.EqualTo('*'));
        }
    }

    [Test]
    public void FolderControlFactory_CanHandleAndCreatesPickerPanel()
    {
        var model = new FieldAttributesModel { OutputFolder = @"C:\Temp" };
        var factory = new FolderControlFactory();
        var folderProp = MetaType.GetMetadata(typeof(FieldAttributesModel), nameof(FieldAttributesModel.OutputFolder));
        var bioProp = MetaType.GetMetadata(typeof(FieldAttributesModel), nameof(FieldAttributesModel.Bio));

        using var ctx = factory.CreateControl(folderProp, model, _ => { })!;
        ctx.UpdateValue(model.OutputFolder);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(factory.CanHandle(folderProp), Is.True);
            Assert.That(factory.CanHandle(bioProp), Is.False);
            Assert.That(ctx.Control, Is.InstanceOf<Panel>());
            Assert.That(ctx.Control.Controls.OfType<TextBox>().First().Text, Is.EqualTo(@"C:\Temp"));
            Assert.That(ctx.Control.Controls.OfType<Button>().Count(), Is.EqualTo(1));
        }
    }

    [Test]
    public void ModelContext_GroupAttributeWithTitle_AutoRegistersDeterministicGroups()
    {
        using var context = new ModelContext(new FieldAttributesModel());
        var entries = context.GetGroupEntries().ToList();
        var details = context.GetGroupDetails().FirstOrDefault(g => g.Title == "Details");
        var security = context.GetGroupDetails().FirstOrDefault(g => g.Title == "Security");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(details, Is.Not.Null);
            Assert.That(details!.Priority, Is.EqualTo(10));
            Assert.That(security, Is.Not.Null);
            // "Security" and "security" should resolve to the same GroupId
            var securityEntry = entries.First(e => e.GroupId == security!.GroupId);
            Assert.That(securityEntry.Properties, Has.Count.EqualTo(2));
        }
    }
}
