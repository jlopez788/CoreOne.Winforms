using CoreOne.Operations;
using CoreOne.Winforms.Attributes;

namespace CoreOne.Winforms.Tests.Attributes;

[TestFixture]
public class VisibleAttributeTests
{
    [Test]
    public void Constructor_WithTrueValue_SetsIsVisible()
    {
        var attribute = new VisibleWhenAttribute(true);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(attribute.IsVisible, Is.True);
            Assert.That(attribute.IsStatic, Is.True);
        }
    }

    [Test]
    public void Constructor_WithFalseValue_SetsIsVisible()
    {
        var attribute = new VisibleWhenAttribute(false);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(attribute.IsVisible, Is.False);
            Assert.That(attribute.IsStatic, Is.True);
        }
    }

    [Test]
    public void Constructor_WithCondition_SetsConditionalProperties()
    {
        var attribute = new VisibleWhenAttribute("ShowAdvanced", true, ComparisonType.EqualTo);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(attribute.IsStatic, Is.False);
            Assert.That(attribute.IsVisible, Is.True);
            Assert.That(attribute.PropertyName, Is.EqualTo("ShowAdvanced"));
            Assert.That(attribute.ExpectedValue, Is.EqualTo(true));
            Assert.That(attribute.ComparisonType, Is.EqualTo(ComparisonType.EqualTo));
        }
    }
}
