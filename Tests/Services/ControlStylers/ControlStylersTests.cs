using CoreOne.Winforms;
using CoreOne.Winforms.Controls;
using CoreOne.Winforms.Extensions;
using CoreOne.Winforms.Models;
using CoreOne.Winforms.Theming;
using Microsoft.Extensions.DependencyInjection;

namespace Tests.Services.ControlStylers;

public class ControlStylersTests
{
    private class SampleModel
    {
        public string Name { get; set; } = "Alice";
        public int Age { get; set; } = 30;
        public bool IsActive { get; set; } = true;
    }

    [Test]
    public void AddFormServices_RegistersThemeManagerWithModernLightDefault()
    {
        var services = new ServiceCollection()
            .AddFormServices()
            .BuildServiceProvider();

        var manager = services.GetRequiredService<IThemeManager>();
        var stylers = services.GetRequiredService<IEnumerable<IControlStyler>>().ToList();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(manager.Current.Name, Is.EqualTo("Modern Light"));
            Assert.That(stylers, Has.Count.GreaterThanOrEqualTo(12));
        }
    }

    [Test]
    public void AddTheme_OverridesDefaultThemeInDI()
    {
        var services = new ServiceCollection()
            .AddFormServices()
            .AddTheme(ThemePreset.Dark)
            .BuildServiceProvider();

        var manager = services.GetRequiredService<IThemeManager>();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(manager.Current.Name, Is.EqualTo("Modern Dark"));
            Assert.That(manager.Current.IsDark, Is.True);
        }
    }

    [Test]
    public void OButtonStyler_ResolvesSemanticColorsFromActiveTheme()
    {
        var services = new ServiceCollection()
            .AddFormServices()
            .BuildServiceProvider();
        var manager = services.GetRequiredService<IThemeManager>();

        using var primary = new OButton { ThemeType = ThemeType.Primary };
        using var danger = new OButton { ThemeType = ThemeType.Danger };
        using var secondary = new OButton { ThemeType = ThemeType.Default };

        manager.ApplyTheme(primary);
        manager.ApplyTheme(danger);
        manager.ApplyTheme(secondary);

        var palette = manager.Current.Palette;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(primary.BackColor, Is.EqualTo(palette.AccentPrimary));
            Assert.That(primary.ForeColor, Is.EqualTo(palette.TextOnAccent));
            Assert.That(primary.Border, Is.EqualTo(0));
            Assert.That(danger.BackColor, Is.EqualTo(palette.Danger));
            Assert.That(secondary.BackColor, Is.EqualTo(palette.SurfaceBg));
            Assert.That(secondary.Border, Is.EqualTo(manager.Current.Metrics.InputBorderSize));
        }
    }

    [Test]
    public void LabelStyler_FieldLabelTag_AppliesMutedColorAndLabelFont()
    {
        var services = new ServiceCollection()
            .AddFormServices()
            .BuildServiceProvider();
        var manager = services.GetRequiredService<IThemeManager>();

        using var fieldLabel = new Label { Tag = ThemeTags.FieldLabel };
        using var regularLabel = new Label();

        manager.ApplyTheme(fieldLabel);
        manager.ApplyTheme(regularLabel);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(fieldLabel.ForeColor, Is.EqualTo(manager.Current.Palette.TextMuted));
            Assert.That(fieldLabel.Font, Is.SameAs(manager.Current.Typography.Label));
            Assert.That(regularLabel.ForeColor, Is.EqualTo(manager.Current.Palette.TextPrimary));
            Assert.That(regularLabel.Font, Is.SameAs(manager.Current.Typography.Body));
        }
    }

    [Test]
    public void ModelControl_AppliesActiveThemeAndUpdatesLiveOnSwitch()
    {
        var services = new ServiceCollection()
            .AddFormServices()
            .BuildServiceProvider();
        var manager = services.GetRequiredService<IThemeManager>();
        var binder = services.GetRequiredService<IModelBinder>();

        using var modelControl = new ModelControl(services, binder);
        modelControl.SetModel(ModelContext.Create(new SampleModel()));

        var initialSaveBack = modelControl.BtnSave.BackColor;
        var initialCanvas = modelControl.BackColor;

        manager.SetTheme(ThemePreset.Dark);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(initialSaveBack, Is.EqualTo(ThemePreset.Light.CreateTheme().Palette.AccentPrimary));
            Assert.That(modelControl.BackColor, Is.EqualTo(manager.Current.Palette.CanvasBg));
            Assert.That(modelControl.BackColor, Is.Not.EqualTo(initialCanvas));
            Assert.That(modelControl.BtnSave.BackColor, Is.EqualTo(manager.Current.Palette.AccentPrimary));
        }
    }

    [Test]
    public void ToolStripStyler_AppliesThemeToMenuStripDropdownItemsAndContextMenu()
    {
        var services = new ServiceCollection()
            .AddFormServices()
            .AddTheme(ThemePreset.Dark)
            .BuildServiceProvider();
        var manager = services.GetRequiredService<IThemeManager>();

        using var menuStrip = new MenuStrip();
        var fileMenu = new ToolStripMenuItem("File");
        var exitItem = new ToolStripMenuItem("Exit");
        fileMenu.DropDownItems.Add(exitItem);
        menuStrip.Items.Add(fileMenu);

        using var button = new OButton();
        using var contextMenu = new ContextMenuStrip();
        var actionItem = new ToolStripMenuItem("Action");
        contextMenu.Items.Add(actionItem);
        button.ContextMenuStrip = contextMenu;

        manager.ApplyTheme(menuStrip);
        manager.ApplyTheme(button);

        var palette = manager.Current.Palette;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(menuStrip.BackColor, Is.EqualTo(palette.HeaderBg));
            Assert.That(menuStrip.ForeColor, Is.EqualTo(palette.TextPrimary));
            Assert.That(exitItem.ForeColor, Is.EqualTo(palette.TextPrimary));
            Assert.That(contextMenu.BackColor, Is.EqualTo(palette.SurfaceBg));
            Assert.That(actionItem.ForeColor, Is.EqualTo(palette.TextPrimary));
        }
    }

    [Test]
    public void TextBoxStyler_DisabledAndReadOnlyStates_ReactLiveWithDistinctDarkContrast()
    {
        var services = new ServiceCollection()
            .AddFormServices()
            .AddTheme(ThemePreset.Dark)
            .BuildServiceProvider();
        var manager = services.GetRequiredService<IThemeManager>();
        var palette = manager.Current.Palette;

        using var textBox = new TextBox();
        manager.ApplyTheme(textBox);

        var enabledBg = textBox.BackColor;
        textBox.ReadOnly = true;
        var readOnlyBg = textBox.BackColor;
        textBox.ReadOnly = false;
        textBox.Enabled = false;
        var disabledBg = textBox.BackColor;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(enabledBg, Is.EqualTo(palette.SurfaceBg));
            Assert.That(readOnlyBg, Is.EqualTo(palette.DisabledBg));
            Assert.That(disabledBg, Is.EqualTo(palette.DisabledBg));
            Assert.That(palette.SurfaceBg.GetBrightness() - palette.DisabledBg.GetBrightness(), Is.GreaterThanOrEqualTo(0.10f));
        }
    }

    [Test]
    public void SystemPreset_RestoresStandardNativeControlStyles()
    {
        var services = new ServiceCollection()
            .AddFormServices()
            .AddTheme(ThemePreset.System)
            .BuildServiceProvider();
        var manager = services.GetRequiredService<IThemeManager>();

        using var textBox = new TextBox();
        using var comboBox = new ComboBox();
        using var button = new Button();

        manager.ApplyTheme(textBox);
        manager.ApplyTheme(comboBox);
        manager.ApplyTheme(button);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(textBox.BorderStyle, Is.EqualTo(BorderStyle.Fixed3D));
            Assert.That(comboBox.FlatStyle, Is.EqualTo(FlatStyle.Standard));
            Assert.That(button.FlatStyle, Is.EqualTo(FlatStyle.Standard));
        }
    }
}
