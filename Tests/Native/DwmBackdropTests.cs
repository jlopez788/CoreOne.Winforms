using CoreOne.Winforms.Models;
using CoreOne.Winforms.Native;
using System.Drawing.Imaging;

namespace Tests.Native;

public class DwmBackdropTests
{
    [Test]
    public void MarginsFactories_CreateExpectedEdgeValues()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(MARGINS.None, Is.EqualTo(new MARGINS(0, 0, 0, 0)));
            Assert.That(MARGINS.All(), Is.EqualTo(new MARGINS(-1, -1, -1, -1)));
            Assert.That(MARGINS.Left(220), Is.EqualTo(new MARGINS(220, 0, 0, 0)));
            Assert.That(MARGINS.Right(180), Is.EqualTo(new MARGINS(0, 180, 0, 0)));
            Assert.That(MARGINS.Top(48), Is.EqualTo(new MARGINS(0, 0, 48, 0)));
            Assert.That(MARGINS.Bottom(32), Is.EqualTo(new MARGINS(0, 0, 0, 32)));
            Assert.That(MARGINS.Left(-10), Is.EqualTo(MARGINS.None));
        }
    }

    [TestCase(DockStyle.Left, 240, 600, 240, 0, 0, 0)]
    [TestCase(DockStyle.Right, 200, 600, 0, 200, 0, 0)]
    [TestCase(DockStyle.Top, 800, 56, 0, 0, 56, 0)]
    [TestCase(DockStyle.Bottom, 800, 40, 0, 0, 0, 40)]
    [TestCase(DockStyle.Fill, 800, 600, -1, -1, -1, -1)]
    [TestCase(DockStyle.None, 210, 500, 210, 0, 0, 0)]
    public void ResolveMargins_AutoEdge_MatchesControlDockStyle(
        DockStyle dock, int width, int height,
        int left, int right, int top, int bottom)
    {
        using var control = new Control {
            Dock = dock,
            Size = new Size(width, height)
        };

        var margins = DwmBackdrop.ResolveMargins(control, BackdropEdge.Auto);

        Assert.That(margins, Is.EqualTo(new MARGINS(left, right, top, bottom)));
    }

    [Test]
    public void ResolveMargins_ExplicitEdgeOverridesDockStyle()
    {
        using var control = new Control {
            Dock = DockStyle.Left,
            Size = new Size(240, 64)
        };

        var margins = DwmBackdrop.ResolveMargins(control, BackdropEdge.Top);

        Assert.That(margins, Is.EqualTo(MARGINS.Top(64)));
    }

    [Test]
    public void ResolveMargins_HiddenOrDisposedControl_ReturnsNone()
    {
        using var hidden = new Control {
            Dock = DockStyle.Left,
            Width = 220,
            Visible = false
        };
        var disposed = new Control { Dock = DockStyle.Left, Width = 220 };
        disposed.Dispose();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(DwmBackdrop.ResolveMargins(hidden), Is.EqualTo(MARGINS.None));
            Assert.That(DwmBackdrop.ResolveMargins(disposed), Is.EqualTo(MARGINS.None));
        }
    }

    [Test]
    public void ResolveMargins_ControlInsideUnshownForm_PreservesDimensions()
    {
        using var form = new Form { Size = new Size(800, 600) };
        using var sidebar = new Control { Dock = DockStyle.Left, Width = 220 };
        form.Controls.Add(sidebar);

        // Before Form.Show(), sidebar.Visible is false because form.Visible is false.
        // ResolveMargins must still compute the strip width for OnHandleCreated wiring.
        var margins = DwmBackdrop.ResolveMargins(sidebar, BackdropEdge.Auto);

        Assert.That(margins, Is.EqualTo(MARGINS.Left(220)));
    }

    [Test]
    public void PaintComposited_ZeroOrNegativeDimensions_DoesNotInvokeCallback()
    {
        using var bitmap = new Bitmap(32, 32, PixelFormat.Format32bppPArgb);
        using var graphics = Graphics.FromImage(bitmap);
        var called = false;

        DwmBackdrop.PaintComposited(graphics, 0, 32, _ => called = true);
        DwmBackdrop.PaintComposited(graphics, 32, -4, _ => called = true);

        Assert.That(called, Is.False);
    }

    [Test]
    public void PaintComposited_ValidSurface_InvokesCallbackAndBlitsPixels()
    {
        using var bitmap = new Bitmap(32, 32, PixelFormat.Format32bppPArgb);
        using var graphics = Graphics.FromImage(bitmap);
        var called = false;

        DwmBackdrop.PaintComposited(graphics, 32, 32, g => {
            called = true;
            using var brush = new SolidBrush(Color.FromArgb(255, 64, 128, 255));
            g.FillRectangle(brush, 0, 0, 32, 32);
        });

        var pixel = bitmap.GetPixel(16, 16);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(called, Is.True);
            Assert.That(pixel.R, Is.EqualTo(64));
            Assert.That(pixel.G, Is.EqualTo(128));
            Assert.That(pixel.B, Is.EqualTo(255));
        }
    }

    [Test]
    public void TryApply_WithoutCreatedHandle_ReturnsFalse()
    {
        using var form = new Form();
        var applied = DwmBackdrop.TryApply(form, MARGINS.Left(200));

        Assert.That(applied, Is.False);
    }
}
