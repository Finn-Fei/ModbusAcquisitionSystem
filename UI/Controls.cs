using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ModbusAcquisitionSystem.UI
{
    /// <summary>圆角卡片容器：白底、柔和阴影、浅描边。子控件通过 Padding 与卡片边缘留白。</summary>
    public class PanelCard : Panel
    {
        private Color? _cardColor;
        private Color? _cardBorderColor;

        [DefaultValue(12)]
        public int Radius { get; set; } = 12;

        /// <summary>未显式赋值时跟随当前皮肤，切换到深色会自动变深。</summary>
        [DefaultValue(typeof(Color), "White")]
        public Color CardColor
        {
            get => _cardColor ?? Theme.Surface;
            set => _cardColor = value;
        }

        [DefaultValue(typeof(Color), "231, 235, 242")]
        public Color CardBorderColor
        {
            get => _cardBorderColor ?? Theme.Border;
            set => _cardBorderColor = value;
        }

        [DefaultValue(true)]
        public bool ShowShadow { get; set; } = true;

        public PanelCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            // 卡片内子控件（标题、表格等）继承白色
            BackColor = Theme.Surface;
            Font = Theme.BodyFont;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            // 先铺一层父容器底色，圆角外沿才不会露白
            using (var back = new SolidBrush(Parent?.BackColor ?? Theme.AppBg))
                g.FillRectangle(back, ClientRectangle);

            var rect = new RectangleF(1f, 1f, Width - 2f, Height - 2f);
            if (rect.Width <= 2 || rect.Height <= 2) return;

            // 深色皮肤下阴影几乎不可见，直接跳过省一点绘制
            if (ShowShadow && !Theme.IsDark) Theme.DrawSoftShadow(g, rect, Radius);
            Theme.FillRounded(g, rect, Radius, CardColor, CardBorderColor, 1f);
        }
    }

    /// <summary>状态胶囊：根据文字自动取色（采集中=绿、异常=红、其余=灰）。</summary>
    public class PillLabel : Label
    {
        public PillLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoSize = false;
            TextAlign = ContentAlignment.MiddleCenter;
            Font = Theme.SmallFont;
            BackColor = Color.Transparent;
        }

        private void ResolveColors(out Color fill, out Color dot, out Color fore)
        {
            string t = Text ?? string.Empty;
            bool running = t.Contains("采集") && !t.Contains("停止");
            bool error = t.Contains("失败") || t.Contains("错误") || t.Contains("异常");
            bool partial = (t.Contains("在线") && !t.Contains("全部在线")) || t.Contains("无启用设备");

            if (error)
            {
                fill = Theme.DangerSoft; dot = Theme.Danger; fore = Theme.DangerFore;
            }
            else if (partial)
            {
                fill = Color.FromArgb(254, 243, 199); dot = Theme.Warning; fore = Theme.WarningFore;
            }
            else if (running)
            {
                fill = Theme.SuccessSoft; dot = Theme.Success; fore = Theme.SuccessFore;
            }
            else
            {
                fill = Theme.PillNeutralFill; dot = Theme.PillNeutralDot; fore = Theme.PillNeutralFore;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Theme.Surface);

            ResolveColors(out var fill, out var dot, out var fore);
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            Theme.FillRounded(g, rect, Height / 2f, fill);

            float dotSize = 8f;
            float dotX = rect.X + 13f;
            float dotY = rect.Y + (rect.Height - dotSize) / 2f;
            using (var brush = new SolidBrush(dot)) g.FillEllipse(brush, dotX, dotY, dotSize, dotSize);

            var textRect = new RectangleF(dotX + dotSize + 7f, rect.Y, rect.Right - dotX - dotSize - 20f, rect.Height);
            TextRenderer.DrawText(g, Text, Font, Rectangle.Round(textRect), fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            AdjustWidthToText();
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            AdjustWidthToText();
            base.OnFontChanged(e);
        }

        /// <summary>胶囊宽度贴合文字，避免大块空白底色。</summary>
        private void AdjustWidthToText()
        {
            if (string.IsNullOrEmpty(Text)) return;
            int textWidth = TextRenderer.MeasureText(Text, Font).Width;
            int target = Math.Max(96, textWidth + 46);
            if (Width != target) Width = target;
        }
    }

    /// <summary>曲线开关：色点 + 名称，未勾选时整体变淡。</summary>
    public class CurveToggle : CheckBox
    {
        private bool _hover;

        [DefaultValue(typeof(Color), "47, 107, 255")]
        public Color DotColor { get; set; } = Theme.Primary;

        public CurveToggle()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoSize = false;
            Height = 28;
            Font = Theme.SmallFont;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnCheckedChanged(EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Theme.Surface);

            var rect = new RectangleF(0.5f, 2.5f, Width - 1.5f, Height - 5f);
            if (_hover) Theme.FillRounded(g, rect, 6f, Theme.Hover);

            float size = Checked ? 10f : 9f;
            float x = rect.X + 8f;
            float y = rect.Y + (rect.Height - size) / 2f;

            if (Checked)
            {
                using (var brush = new SolidBrush(DotColor)) g.FillEllipse(brush, x, y, size, size);
            }
            else
            {
                using (var pen = new Pen(Color.FromArgb(150, DotColor), 1.3f)) g.DrawEllipse(pen, x, y, size, size);
            }

            var fore = Checked ? Theme.Text : Theme.TextFaint;
            var textRect = new RectangleF(x + 16f, rect.Y, rect.Right - x - 12f, rect.Height);
            TextRenderer.DrawText(g, Text, Font, Rectangle.Round(textRect), fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>品牌标识：渐变圆角方块 + 白色波形。</summary>
    public class LogoMark : Control
    {
        public LogoMark()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(38, 38);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Theme.Surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = Theme.RoundRect(rect, 10f))
            using (var brush = new LinearGradientBrush(rect, Theme.LogoFrom, Theme.LogoTo, 55f))
            {
                g.FillPath(brush, path);
            }

            using (var pen = new Pen(Color.FromArgb(240, 255, 255, 255), 2f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                float cx = rect.Width / 2f, cy = rect.Height / 2f, h = rect.Height * 0.28f;
                g.DrawLines(pen, new[]
                {
                    new PointF(rect.X + rect.Width * 0.18f, cy),
                    new PointF(rect.X + rect.Width * 0.32f, cy),
                    new PointF(rect.X + rect.Width * 0.42f, cy - h),
                    new PointF(rect.X + rect.Width * 0.56f, cy + h),
                    new PointF(rect.X + rect.Width * 0.66f, cy),
                    new PointF(rect.X + rect.Width * 0.82f, cy),
                });
            }
        }
    }

    /// <summary>自绘复选框：系统勾选框在深色皮肤下是一块白，这里统一成皮肤色。</summary>
    public class ThemedCheckBox : CheckBox
    {
        private bool _hover;

        public ThemedCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoSize = false;
            Font = Theme.SmallFont;
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;
            Size = new Size(200, 22);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnCheckedChanged(EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Theme.Surface);

            const int size = 15;
            int top = (Height - size) / 2;
            var box = new Rectangle(1, top, size, size);

            Color fill = Checked ? Theme.Primary : (_hover ? Theme.Hover : Theme.Surface);
            Color border = Checked ? Theme.Primary : Theme.TextFaint;
            if (!Enabled)
            {
                fill = Theme.DisabledFill;
                border = Theme.DisabledBorder;
            }

            Theme.FillRounded(g, box, 3.5f, fill, border, 1f);

            if (Checked)
            {
                var old = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Enabled ? Color.White : Theme.TextFaint, 1.8f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLines(pen, new[]
                    {
                        new Point(box.X + 4, box.Y + 8),
                        new Point(box.X + 6, box.Y + 11),
                        new Point(box.X + 11, box.Y + 4),
                    });
                }
                g.SmoothingMode = old;
            }

            Color fore = Enabled ? Theme.TextMuted : Theme.TextFaint;
            var textRect = new Rectangle(box.Right + 8, 0, Width - box.Right - 8, Height);
            TextRenderer.DrawText(g, Text, Font, textRect, fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>圆角输入框容器（内部放无边框 TextBox）。</summary>
    public class InputHost : Panel
    {
        [DefaultValue(8)]
        public int Radius { get; set; } = 8;

        public InputHost()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Surface;
            Padding = new Padding(12, 0, 12, 0);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor);
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            Theme.FillRounded(g, rect, Radius, Theme.SurfaceAlt, Theme.BorderStrong, 1f);
        }
    }
}
