using CoreOne.Winforms;
using CoreOne.Winforms.Services;
using CoreOne.Winforms.Services.ControlStylers;
using CoreOne.Winforms.Theming;

namespace Tests.Theming;

public class ThemeManagerTests
{
    private sealed class HighPriorityTextBoxStyler : ControlStyler<TextBox>
    {
        public override int Priority => 200;

        protected override void OnApply(TextBox control, ITheme theme)
        {
            control.BackColor = Color.PapayaWhip;
        }
    }

    private static IControlStyler[] CreateDefaultStylers() => [
        new OButtonStyler(),
        new RatingControlStyler(),
        new LoadingCircleStyler(),
        new TextBoxStyler(),
        new ComboBoxStyler(),
        new NumericUpDownStyler(),
        new CheckBoxStyler(),
        new DateTimePickerStyler(),
        new ButtonStyler(),
        new GroupBoxStyler(),
        new LabelStyler(),
        new ContainerStyler()
    ];

    [Test]
    public void Constructor_DefaultInitialTheme_UsesModernLight()
    {
        using var manager = new ThemeManager(CreateDefaultStylers());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(manager.Current.Name, Is.EqualTo("Modern Light"));
            Assert.That(manager.Current.IsDark, Is.False);
        }
    }

    [Test]
    public void SetTheme_NullInputs_ReturnsFailureResult()
    {
        using var manager = new ThemeManager(CreateDefaultStylers());

        var themeResult = manager.SetTheme((ITheme)null!);
        var presetResult = manager.SetTheme((ThemePreset)null!);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(themeResult.Success, Is.False);
            Assert.That(presetResult.Success, Is.False);
        }
    }

    [Test]
    public void ApplyTheme_NullOrDisposedControl_ReturnsFailureResult()
    {
        using var manager = new ThemeManager(CreateDefaultStylers());
        var disposed = new Panel();
        disposed.Dispose();

        var nullResult = manager.ApplyTheme(null!);
        var disposedResult = manager.ApplyTheme(disposed);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(nullResult.Success, Is.False);
            Assert.That(disposedResult.Success, Is.False);
        }
    }

    [Test]
    public void BindTheme_RuntimeSwitch_ReStylesBoundControlTree()
    {
        using var manager = new ThemeManager(CreateDefaultStylers());
        using var panel = new Panel();
        using var textBox = new TextBox();
        panel.Controls.Add(textBox);

        using var binding = manager.BindTheme(panel);
        var lightBg = panel.BackColor;

        var switchResult = manager.SetTheme(ThemePreset.Dark);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(switchResult.Success, Is.True);
            Assert.That(panel.BackColor, Is.EqualTo(manager.Current.Palette.CanvasBg));
            Assert.That(panel.BackColor, Is.Not.EqualTo(lightBg));
            Assert.That(textBox.BackColor, Is.EqualTo(manager.Current.Palette.SurfaceBg));
            Assert.That(textBox.ForeColor, Is.EqualTo(manager.Current.Palette.TextPrimary));
        }
    }

    [Test]
    public void BindTheme_AfterDisposal_DoesNotThrowOnThemeSwitch()
    {
        using var manager = new ThemeManager(CreateDefaultStylers());
        var panel = new Panel();
        manager.BindTheme(panel);

        panel.Dispose();

        Assert.DoesNotThrow(() => manager.SetTheme(ThemePreset.Dark));
    }

    [Test]
    public void ApplyTheme_HigherPriorityStyler_OverridesBuiltInStyler()
    {
        IControlStyler[] stylers = [.. CreateDefaultStylers(), new HighPriorityTextBoxStyler()];
        using var manager = new ThemeManager(stylers);
        using var textBox = new TextBox();

        var result = manager.ApplyTheme(textBox);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Success, Is.True);
            Assert.That(textBox.BackColor, Is.EqualTo(Color.PapayaWhip));
        }
    }
}
