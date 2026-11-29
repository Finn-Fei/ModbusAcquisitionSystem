using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ModbusAcquisitionSystem.UI
{
    public enum NavGlyph
    {
        None,
        Device,
        Register,
        Monitor,
        Report,
    }

    /// <summary>左侧导航项：圆角胶囊底 + 线性小图标，选中态由 IsActive 控制。</summary>
    public class NavButton : Button
    {
        private bool _hover;

        private bool _isActive;

        [DefaultValue(false)]
        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (_isActive == value) return;
                _isActive = value;
                Invalidate();
            }
        }

        [DefaultValue(NavGlyph.None)]
        public NavGlyph Glyph { get; set; } = NavGlyph.None;

        [DefaultValue(9)]
        public int Radius { get; set; } = 9;

        public NavButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Font = Theme.BodyFont;
            Cursor = Cursors.Hand;
            TextAlign = ContentAlignment.MiddleLeft;
            Size = new Size(200, 48);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e) { base.OnClick(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Theme.Surface);

            var rect = new RectangleF(12f, 4f, Width - 24f, Height - 8f);
            Color fill = IsActive ? Theme.PrimarySoft : (_hover ? Theme.Hover : Color.Transparent);

            if (fill != Color.Transparent)
            {
                Theme.FillRounded(g, rect, Radius, fill,
                    IsActive ? Theme.NavActiveBorder : (Color?)null, 0.8f);
            }

            Color fore = IsActive ? Theme.Primary : (_hover ? Theme.Text : Theme.TextMuted);
            var font = IsActive
                ? new Font(Font.FontFamily, Font.Size, FontStyle.Bold)
                : Font;

            float iconLeft = rect.X + 14f;
            float iconTop = rect.Y + (rect.Height - 16f) / 2f;

            if (IsActive)
            {
                // 选中态左侧细条
                var bar = new RectangleF(rect.X + 4f, rect.Y + rect.Height / 2f - 8f, 3f, 16f);
                using (var path = Theme.RoundRect(bar, 1.5f))
                using (var brush = new SolidBrush(Theme.Primary))
                    g.FillPath(brush, path);
                iconLeft += 4f;
            }

            DrawGlyph(g, new RectangleF(iconLeft, iconTop, 16f, 16f), fore);

            var textRect = new RectangleF(iconLeft + 26f, rect.Y, rect.Right - iconLeft - 30f, rect.Height);
            TextRenderer.DrawText(g, Text, font, Rectangle.Round(textRect), fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

            if (!ReferenceEquals(font, Font)) font.Dispose();
        }

        private void DrawGlyph(Graphics g, RectangleF r, Color color)
        {
            if (Glyph == NavGlyph.None) return;

            var old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(color, 1.4f))
            {
                switch (Glyph)
                {
                    case NavGlyph.Device:
                        {
                            var body = new RectangleF(r.X + 1f, r.Y + 3f, 14f, 10f);
                            using (var path = Theme.RoundRect(body, 3f)) g.DrawPath(pen, path);
                            g.DrawLine(pen, r.X + 4.5f, r.Y + 1f, r.X + 4.5f, r.Y + 3f);
                            g.DrawLine(pen, r.X + 11.5f, r.Y + 1f, r.X + 11.5f, r.Y + 3f);
                            g.DrawLine(pen, r.X + 4.5f, r.Y + 13f, r.X + 4.5f, r.Y + 15f);
                            g.DrawLine(pen, r.X + 11.5f, r.Y + 13f, r.X + 11.5f, r.Y + 15f);
                            using (var brush = new SolidBrush(color)) g.FillEllipse(brush, r.X + 6.5f, r.Y + 6.5f, 3f, 3f);
                            break;
                        }
                    case NavGlyph.Register:
                        {
                            for (int i = 0; i < 3; i++)
                            {
                                float y = r.Y + 3f + i * 5f;
                                using (var brush = new SolidBrush(color)) g.FillEllipse(brush, r.X + 1.5f, y - 1f, 2.6f, 2.6f);
                                g.DrawLine(pen, r.X + 6.5f, y, r.Right - 1f, y);
                            }
                            break;
                        }
                    case NavGlyph.Monitor:
                        {
                            g.DrawLine(pen, r.X + 1f, r.Y + 2f, r.X + 1f, r.Bottom - 2f);
                            g.DrawLine(pen, r.X + 1f, r.Bottom - 2f, r.Right - 1f, r.Bottom - 2f);
                            g.DrawLines(pen, new[]
                            {
                                new PointF(r.X + 3.5f, r.Y + 10f),
                                new PointF(r.X + 6.5f, r.Y + 6.5f),
                                new PointF(r.X + 9.5f, r.Y + 8.5f),
                                new PointF(r.X + 13f, r.Y + 4f),
                            });
                            break;
                        }
                    case NavGlyph.Report:
                        {
                            var body = new RectangleF(r.X + 2f, r.Y + 1f, 12f, 14f);
                            using (var path = Theme.RoundRect(body, 2.5f)) g.DrawPath(pen, path);
                            g.DrawLine(pen, r.X + 5f, r.Y + 5.5f, r.X + 11f, r.Y + 5.5f);
                            g.DrawLine(pen, r.X + 5f, r.Y + 8.5f, r.X + 11f, r.Y + 8.5f);
                            g.DrawLine(pen, r.X + 5f, r.Y + 11.5f, r.X + 8.5f, r.Y + 11.5f);
                            break;
                        }
                }
            }
            g.SmoothingMode = old;
        }
    }
}
