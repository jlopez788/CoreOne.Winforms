using CoreOne.Winforms.Models;
using CoreOne.Winforms.Theming;

namespace Tests.Theming;

public class ThemePresetTests
{
    [Test]
    public void Light_CreateTheme_ReturnsModernLightPalette()
    {
        var theme = ThemePreset.Light.CreateTheme();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(theme.Name, Is.EqualTo("Modern Light"));
            Assert.That(theme.IsDark, Is.False);
            Assert.That(theme.UseSystemRendering, Is.False);
            Assert.That(theme.Palette.SurfaceBg, Is.EqualTo(Color.White));
            Assert.That(theme.Metrics.BorderRadius, Is.GreaterThan(0));
        }
    }

    [Test]
    public void Dark_CreateTheme_ReturnsDarkTheme()
    {
        var theme = ThemePreset.Dark.CreateTheme();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(theme.Name, Is.EqualTo("Modern Dark"));
            Assert.That(theme.IsDark, Is.True);
            Assert.That(theme.UseSystemRendering, Is.False);
            Assert.That(theme.Palette.CanvasBg.GetBrightness(), Is.LessThan(0.25f));
        }
    }

    [Test]
    public void System_CreateTheme_UsesSystemRendering()
    {
        var theme = ThemePreset.System.CreateTheme();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(theme.UseSystemRendering, Is.True);
            Assert.That(theme.Metrics.BorderRadius, Is.EqualTo(0));
            Assert.That(theme.Palette.CanvasBg, Is.EqualTo(SystemColors.Control));
        }
    }

    [TestCase("light", "light")]
    [TestCase("DARK", "dark")]
    [TestCase(" System ", "system")]
    public void Parse_ValidCode_ReturnsMatchingPreset(string input, string expectedCode)
    {
        var preset = ThemePreset.Parse(input);

        Assert.That(preset, Is.Not.Null);
        Assert.That(preset!.Code, Is.EqualTo(expectedCode));
    }

    [Test]
    public void Parse_UnknownOrNullCode_ReturnsNull()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(ThemePreset.Parse(null), Is.Null);
            Assert.That(ThemePreset.Parse(""), Is.Null);
            Assert.That(ThemePreset.Parse("nonexistent"), Is.Null);
        }
    }

    [Test]
    public void ThemeIntent_FromThemeType_ResolvesSemanticColorsWithoutSwitch()
    {
        var palette = ThemePreset.Light.CreateTheme().Palette;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ThemeIntent.FromThemeType(ThemeType.Primary).Resolve(palette).BackColor, Is.EqualTo(palette.AccentPrimary));
            Assert.That(ThemeIntent.FromThemeType(ThemeType.Success).Resolve(palette).BackColor, Is.EqualTo(palette.Success));
            Assert.That(ThemeIntent.FromThemeType(ThemeType.Warning).Resolve(palette).BackColor, Is.EqualTo(palette.Warning));
            Assert.That(ThemeIntent.FromThemeType(ThemeType.Danger).Resolve(palette).BackColor, Is.EqualTo(palette.Danger));
            Assert.That(ThemeIntent.FromThemeType(ThemeType.Default).Resolve(palette).BackColor, Is.EqualTo(palette.SurfaceBg));
            Assert.That(ThemeIntent.FromThemeType(ThemeType.DefaultPrimary).Resolve(palette).ForeColor, Is.EqualTo(palette.AccentPrimary));
        }
    }

    [Test]
    public void ThemeTypography_GetFont_CachesFontInstances()
    {
        using var typography = new ThemeTypography("NonExistentFontFamily_XYZ");

        var first = typography.Body;
        var second = typography.Body;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(first, Is.SameAs(second));
            Assert.That(typography.FontFamilyName, Is.Not.Empty);
        }
    }
}
