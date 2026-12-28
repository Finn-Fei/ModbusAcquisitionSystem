using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ModbusAcquisitionSystem.UI
{
    /// <summary>
    /// 换肤器：三个色点，点一下就整套换肤。
    /// 点的颜色直接取自各皮肤自己的底色 + 主色，所以预览即所见。
    /// </summary>
    public class SkinSwitcher : Control
    {
        private static readonly SkinKind[] Kinds =
        {
            SkinKind.Light, SkinKind.Dark, SkinKind.Industrial
        };

        private const int DotSize = 20;
        private const int DotGap = 10;

        private SkinKind _kind = SkinKind.Light;
        private int _hoverIndex = -1;
        private readonly ToolTip _tip = new ToolTip();

        public SkinSwitcher()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            Size = new Size(160, 30);
            Font = Theme.SmallFont;
            Cursor = Cursors.Hand;
            _tip.SetToolTip(this, "点击圆点切换主题：浅色 / 深色 / 工业绿");
        }

        /// <summary>点选某个皮肤时触发。</summary>
        public event Action<SkinKind>? SkinSelected;

        [DefaultValue(SkinKind.Light)]
        public SkinKind Kind
        {
            get => _kind;
            set
            {
                if (_kind == value) return;
                _kind = value;
                Invalidate();
            }
        }

        private static float DotLeft(int index) => index * (DotSize + DotGap);

        private int IndexAt(int x)
        {
            for (int i = 0; i < Kinds.Length; i++)
            {
                if (x >= DotLeft(i) - DotGap / 2f && x <= DotLeft(i) + DotSize + DotGap / 2f)
                {
                    return i;
                }
            }
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int index = IndexAt(e.X);
            if (index != _hoverIndex)
            {
                _hoverIndex = index;
                Cursor = index >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hoverIndex = -1;
            Cursor = Cursors.Hand;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            int index = IndexAt(e.X);
            if (index >= 0)
            {
                SkinSelected?.Invoke(Kinds[index]);
            }
            base.OnMouseClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Theme.Surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            for (int i = 0; i < Kinds.Length; i++)
            {
                var palette = Skin.PaletteOf(Kinds[i]);
                bool selected = Kinds[i] == _kind;

                var rect = new RectangleF(DotLeft(i), (Height - DotSize) / 2f, DotSize, DotSize);

                using (var brush = new SolidBrush(palette.AppBg)) g.FillEllipse(brush, rect);

                float ringWidth = selected ? 2.2f : 1f;
                Color ring = selected ? Theme.Primary
                            : (_hoverIndex == i ? Theme.TextMuted : Theme.BorderStrong);
                using (var pen = new Pen(ring, ringWidth))
                {
                    var ringRect = selected
                        ? RectangleF.Inflate(rect, 1.2f, 1.2f)
                        : rect;
                    g.DrawEllipse(pen, ringRect);
                }

                // 内心小圆用该皮肤的主色，一眼能区分
                float inner = DotSize * 0.42f;
                var core = new RectangleF(rect.X + (DotSize - inner) / 2f,
                                          rect.Y + (DotSize - inner) / 2f,
                                          inner, inner);
                using (var brush = new SolidBrush(palette.Primary)) g.FillEllipse(brush, core);
            }

            // 右侧显示当前皮肤名
            float textLeft = DotLeft(Kinds.Length - 1) + DotSize + 14f;
            var textRect = new RectangleF(textLeft, 0, Width - textLeft, Height);
            TextRenderer.DrawText(g, Skin.NameOf(_kind), Font, Rectangle.Round(textRect), Theme.TextFaint,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }
}
