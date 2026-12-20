using CoreOne.Winforms.Controls;
using CoreOne.Winforms.Extensions;
using CoreOne.Winforms.Models;
using CoreOne.Winforms.Native;
using CoreOne.Winforms.Services;
using CoreOne.Winforms.Services.ControlStylers;
using CoreOne.Winforms.Theming;

namespace Tests.Services;

public class AcrylicHostTests
{
    [Test]
    public void EnableAcrylic_SetsConfiguredOptionsAndDisposesCleanly()
    {
        using var form = new Form { Size = new Size(800, 600) };
        using var sidebar = new AcrylicControl { Dock = DockStyle.Left, Width = 220 };
        form.Controls.Add(sidebar);

        using var host = form.EnableAcrylic(
            sidebar,
            SystemBackdropType.Mica,
            BackdropDesignMode.Light,
            BackdropEdge.Left);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(host.BackdropType, Is.EqualTo(SystemBackdropType.Mica));
            Assert.That(host.DesignMode, Is.EqualTo(BackdropDesignMode.Light));
            Assert.That(host.IsApplied, Is.False); // Handle not created yet
        }

        host.Dispose();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(host.IsDisposed, Is.True);
            Assert.That(sidebar.IsAcrylicEnabled, Is.False);
        }
    }

    [Test]
    public void BindTheme_LiveThemeSwitch_UpdatesHostDesignMode()
    {
        using var manager = new ThemeManager([new AcrylicSurfaceStyler()], ThemePreset.Light.CreateTheme());
        using var form = new Form { Size = new Size(800, 600) };
        using var sidebar = new AcrylicControl { Dock = DockStyle.Left, Width = 220 };
        form.Controls.Add(sidebar);

        using var host = form.EnableAcrylic(sidebar).BindTheme(manager);

        Assert.That(host.DesignMode, Is.EqualTo(BackdropDesignMode.Light));

        manager.SetTheme(ThemePreset.Dark);
        Assert.That(host.DesignMode, Is.EqualTo(BackdropDesignMode.Dark));

        manager.SetTheme(ThemePreset.Light);
        Assert.That(host.DesignMode, Is.EqualTo(BackdropDesignMode.Light));
    }

    [Test]
    public void EnableAcrylic_CustomMarginsProvider_InvokedWhenHandleCreated()
    {
        using var form = new Form { Size = new Size(600, 400) };
        var invoked = false;

        using var host = form.EnableAcrylic(() => {
            invoked = true;
            return MARGINS.Left(180);
        });

        // Force handle creation
        _ = form.Handle;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(invoked, Is.True);
            Assert.That(host.IsApplied, Is.EqualTo(DwmBackdrop.IsSupported));
        }

        host.Dispose();
        Assert.That(host.IsApplied, Is.False);
    }
}
