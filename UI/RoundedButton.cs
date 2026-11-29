using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ModbusAcquisitionSystem.UI
{
    public enum ButtonVariant
    {
        /// <summary>实心主色按钮，用于页面主操作。</summary>
        Primary,
        /// <summary>白底描边按钮，用于次要操作。</summary>
        Secondary,
        /// <summary>实心绿色，开始采集。</summary>
        Success,
        /// <summary>实心红色，停止采集。</summary>
        Danger,
        /// <summary>无底色无描边。</summary>
        Ghost,
    }

    /// <summary>圆角扁平按钮（派生自 Button，事件/启用状态与原控件完全一致）。</summary>
    public class RoundedButton : Button
    {
        private bool _hover;
        private bool _pressed;

        [DefaultValue(8)]
        public int Radius { get; set; } = 8;

        [DefaultValue(ButtonVariant.Secondary)]
        public ButtonVariant Variant { get; set; } = ButtonVariant.Secondary;

        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Font = Theme.BodyFont;
            Cursor = Cursors.Hand;
            Size = new Size(96, 36);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Theme.AppBg);

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            if (_pressed && Enabled) rect = new RectangleF(0.5f, 1.5f, Width - 1.5f, Height - 2.5f);

            Color fill, textColor, borderColor;
            float borderWidth = 0.6f;

            if (!Enabled)
            {
                fill = Theme.DisabledFill;
                textColor = Theme.TextFaint;
                borderColor = Theme.DisabledBorder;
            }
            else
            {
                switch (Variant)
                {
                    case ButtonVariant.Primary:
                        fill = _hover ? Theme.PrimaryHover : Theme.Primary;
                        textColor = Color.White;
                        borderColor = Color.Empty;
                        break;
                    case ButtonVariant.Success:
                        fill = _hover ? Theme.SuccessHover : Theme.Success;
                        textColor = Color.White;
                        borderColor = Color.Empty;
                        break;
                    case ButtonVariant.Danger:
                        fill = _hover ? Theme.DangerHover : Theme.Danger;
                        textColor = Color.White;
                        borderColor = Color.Empty;
                        break;
                    case ButtonVariant.Ghost:
                        fill = _hover ? Theme.Hover : Color.Transparent;
                        textColor = Theme.TextMuted;
                        borderColor = Color.Empty;
                        break;
                    default:
                        fill = _hover ? Theme.Hover : Theme.Surface;
                        textColor = Theme.Text;
                        borderColor = Theme.BorderStrong;
                        break;
                }
            }

            if (fill != Color.Transparent)
            {
                Theme.FillRounded(g, rect, Radius, fill,
                    borderColor == Color.Empty ? (Color?)null : borderColor,
                    borderColor == Color.Empty ? 0f : borderWidth);
            }

            TextRenderer.DrawText(g, Text, Font, Rectangle.Round(rect), textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }
}
