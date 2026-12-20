using CoreOne.Winforms.Controls;
using CoreOne.Winforms.Services.ControlStylers;
using CoreOne.Winforms.Theming;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace Tests.Controls;

public class AcrylicControlTests
{
    private sealed class TestAcrylicControl : AcrylicControl
    {
        public bool SurfacePainted { get; private set; }
        public TextRenderingHint LastTextHint { get; private set; }

        public void InvokePaint(PaintEventArgs e) => OnPaint(e);

        protected override void OnPaintSurface(Graphics g)
        {
            SurfacePainted = true;
            LastTextHint = g.TextRenderingHint;
        }
    }

    [Test]
    public void SetAcrylicEnabled_TogglesBackColorAndRaisesEvent()
    {
        using var control = new AcrylicControl {
            FallbackBackColor = Color.FromArgb(40, 42, 48)
        };
        var stateChanges = 0;
        control.AcrylicStateChanged += (_, _) => stateChanges++;

        control.SetAcrylicEnabled(true);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(control.IsAcrylicEnabled, Is.True);
            Assert.That(control.BackColor, Is.EqualTo(Color.Black));
            Assert.That(stateChanges, Is.EqualTo(1));
        }

        // Idempotent call should not re-fire event
        control.SetAcrylicEnabled(true);
        Assert.That(stateChanges, Is.EqualTo(1));

        control.SetAcrylicEnabled(false);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(control.IsAcrylicEnabled, Is.False);
            Assert.That(control.BackColor, Is.EqualTo(Color.FromArgb(40, 42, 48)));
            Assert.That(stateChanges, Is.EqualTo(2));
        }
    }

    [Test]
    public void FallbackBackColor_ChangedWhileAcrylicActive_PreservesBlackBackColor()
    {
        using var control = new AcrylicControl();
        control.SetAcrylicEnabled(true);

        control.FallbackBackColor = Color.SlateGray;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(control.FallbackBackColor, Is.EqualTo(Color.SlateGray));
            Assert.That(control.BackColor, Is.EqualTo(Color.Black));
        }

        control.SetAcrylicEnabled(false);
        Assert.That(control.BackColor, Is.EqualTo(Color.SlateGray));
    }

    [Test]
    public void OnPaint_InBothModes_UsesAntiAliasGridFitAndInvokesPaintSurface()
    {
        using var control = new TestAcrylicControl { Size = new Size(120, 48) };
        var eventCount = 0;
        control.PaintSurface += (_, _) => eventCount++;

        using var bitmap = new Bitmap(120, 48, PixelFormat.Format32bppPArgb);
        using var graphics = Graphics.FromImage(bitmap);
        using var args = new PaintEventArgs(graphics, control.ClientRectangle);

        // Fallback mode
        control.InvokePaint(args);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(control.SurfacePainted, Is.True);
            Assert.That(control.LastTextHint, Is.EqualTo(TextRenderingHint.AntiAliasGridFit));
            Assert.That(eventCount, Is.EqualTo(1));
        }

        // Acrylic composited mode
        control.SetAcrylicEnabled(true);
        control.InvokePaint(args);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(control.LastTextHint, Is.EqualTo(TextRenderingHint.AntiAliasGridFit));
            Assert.That(eventCount, Is.EqualTo(2));
        }
    }

    [Test]
    public void AcrylicSurfaceStyler_PreservesBlackBackColorWhenAcrylicIsActive()
    {
        var styler = new AcrylicSurfaceStyler();
        var darkTheme = ThemePreset.Dark.CreateTheme();
        using var control = new AcrylicControl();
        control.SetAcrylicEnabled(true);

        styler.Apply(new ThemeApplyRequest(control, darkTheme));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(control.FallbackBackColor, Is.EqualTo(darkTheme.Palette.SurfaceBg));
            Assert.That(control.ForeColor, Is.EqualTo(darkTheme.Palette.TextPrimary));
            Assert.That(control.BackColor, Is.EqualTo(Color.Black));
        }
    }
}
