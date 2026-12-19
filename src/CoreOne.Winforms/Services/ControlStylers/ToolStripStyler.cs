namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class ToolStripStyler : ControlStyler<ToolStrip>
{
    private sealed class ThemeColorTable(ThemePalette palette) : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin => palette.HeaderBg;
        public override Color MenuStripGradientEnd => palette.HeaderBg;
        public override Color ToolStripGradientBegin => palette.HeaderBg;
        public override Color ToolStripGradientMiddle => palette.HeaderBg;
        public override Color ToolStripGradientEnd => palette.HeaderBg;
        public override Color StatusStripGradientBegin => palette.HeaderBg;
        public override Color StatusStripGradientEnd => palette.HeaderBg;
        public override Color ToolStripBorder => palette.BorderHairline;
        public override Color ToolStripDropDownBackground => palette.SurfaceBg;
        public override Color ImageMarginGradientBegin => palette.SurfaceBg;
        public override Color ImageMarginGradientMiddle => palette.SurfaceBg;
        public override Color ImageMarginGradientEnd => palette.SurfaceBg;
        public override Color MenuBorder => palette.BorderHairline;
        public override Color MenuItemBorder => palette.BorderFocus;
        public override Color MenuItemSelected => palette.ActiveFill;
        public override Color MenuItemSelectedGradientBegin => palette.ActiveFill;
        public override Color MenuItemSelectedGradientEnd => palette.ActiveFill;
        public override Color MenuItemPressedGradientBegin => palette.SubtleBg;
        public override Color MenuItemPressedGradientMiddle => palette.SubtleBg;
        public override Color MenuItemPressedGradientEnd => palette.SubtleBg;
        public override Color ButtonSelectedHighlight => palette.ActiveFill;
        public override Color ButtonSelectedGradientBegin => palette.ActiveFill;
        public override Color ButtonSelectedGradientEnd => palette.ActiveFill;
        public override Color ButtonPressedGradientBegin => palette.SubtleBg;
        public override Color ButtonPressedGradientEnd => palette.SubtleBg;
        public override Color CheckBackground => palette.ActiveFill;
        public override Color CheckSelectedBackground => palette.ActiveFill;
        public override Color CheckPressedBackground => palette.SubtleBg;
        public override Color SeparatorDark => palette.BorderHairline;
        public override Color SeparatorLight => palette.SurfaceBg;
    }

    private sealed class ThemeToolStripRenderer(ITheme theme) : ToolStripProfessionalRenderer(new ThemeColorTable(theme.Palette))
    {
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? theme.Palette.TextPrimary : theme.Palette.DisabledText;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item?.Enabled == false ? theme.Palette.DisabledText : theme.Palette.TextPrimary;
            base.OnRenderArrow(e);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            var rect = e.ImageRectangle;
            using var bgBrush = new SolidBrush(theme.Palette.ActiveFill);
            e.Graphics.FillRectangle(bgBrush, rect);
            using var pen = new Pen(theme.Palette.AccentPrimary, 1.8f);
            e.Graphics.DrawLines(pen, [
                new Point(rect.Left + 3, rect.Top + (rect.Height / 2)),
                new Point(rect.Left + (rect.Width / 2) - 1, rect.Bottom - 4),
                new Point(rect.Right - 3, rect.Top + 4)
            ]);
        }
    }

    public override int Priority => 50;

    protected override void OnApply(ToolStrip control, ITheme theme)
    {
        control.Font = theme.Typography.Body;
        control.BackColor = control is ContextMenuStrip ? theme.Palette.SurfaceBg : theme.Palette.HeaderBg;
        control.ForeColor = theme.Palette.TextPrimary;

        if (theme.UseSystemRendering)
        {
            control.RenderMode = ToolStripRenderMode.ManagerRenderMode;
        }
        else
        {
            control.Renderer = new ThemeToolStripRenderer(theme);
        }

        ApplyItems(control.Items, theme, isDropDown: control is ContextMenuStrip);
        control.Invalidate(true);
    }

    private static void ApplyItems(ToolStripItemCollection items, ITheme theme, bool isDropDown)
    {
        var itemBackColor = isDropDown ? theme.Palette.SurfaceBg : Color.Transparent;
        foreach (ToolStripItem item in items)
        {
            item.Font = theme.Typography.Body;
            item.ForeColor = item.Enabled ? theme.Palette.TextPrimary : theme.Palette.DisabledText;
            item.BackColor = itemBackColor;

            if (item is ToolStripDropDownItem dropDownItem)
            {
                dropDownItem.DropDown.BackColor = theme.Palette.SurfaceBg;
                dropDownItem.DropDown.ForeColor = theme.Palette.TextPrimary;
                ApplyItems(dropDownItem.DropDownItems, theme, isDropDown: true);
            }
        }
    }
}
