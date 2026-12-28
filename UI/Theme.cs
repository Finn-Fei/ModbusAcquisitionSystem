using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace ModbusAcquisitionSystem.UI
{
    /// <summary>
    /// 全局视觉规范：配色、字体、圆角绘制、表格与图表统一样式。
    /// 颜色不再是常量，而是由 <see cref="Skin"/> 在切换皮肤时整体替换；
    /// 所有自绘控件都是"画的时候现取颜色"，所以换肤后重绘即可生效。
    /// </summary>
    internal static class Theme
    {
        /// <summary>当前是否为深色皮肤（决定表格里的下拉/复选要不要自绘）。</summary>
        public static bool IsDark = false;

        // ---------- 底色 / 层次 ----------
        public static Color AppBg = Color.FromArgb(242, 245, 250);       // 应用底色
        public static Color Surface = Color.FromArgb(255, 255, 255);     // 卡片
        public static Color SurfaceAlt = Color.FromArgb(248, 250, 253);  // 输入框 / 次级面
        public static Color Border = Color.FromArgb(231, 235, 242);      // 卡片描边
        public static Color BorderStrong = Color.FromArgb(214, 221, 232); // 输入框描边
        public static Color Divider = Color.FromArgb(238, 241, 246);     // 分隔线 / 行线
        public static Color Hover = Color.FromArgb(244, 247, 252);       // 悬停底色
        public static Color Shadow = Color.FromArgb(7, 30, 45, 70);      // 卡片投影

        // ---------- 文字 ----------
        public static Color Text = Color.FromArgb(31, 41, 55);
        public static Color TextMuted = Color.FromArgb(91, 102, 120);
        public static Color TextFaint = Color.FromArgb(112, 122, 138);

        // ---------- 主色 / 语义色 ----------
        public static Color Primary = Color.FromArgb(29, 78, 216);
        public static Color PrimaryHover = Color.FromArgb(31, 90, 240);
        public static Color PrimarySoft = Color.FromArgb(234, 241, 255);
        public static Color NavActiveBorder = Color.FromArgb(210, 226, 255); // 导航选中态描边
        public static Color LogoFrom = Color.FromArgb(79, 132, 255);
        public static Color LogoTo = Color.FromArgb(37, 99, 235);

        public static Color Success = Color.FromArgb(4, 120, 87);
        public static Color SuccessHover = Color.FromArgb(6, 95, 70);
        public static Color SuccessSoft = Color.FromArgb(231, 248, 241);
        public static Color SuccessFore = Color.FromArgb(4, 120, 87);        // 绿底上的文字

        public static Color Danger = Color.FromArgb(239, 75, 92);
        public static Color DangerHover = Color.FromArgb(219, 53, 71);
        public static Color DangerSoft = Color.FromArgb(253, 236, 238);
        public static Color DangerFore = Color.FromArgb(180, 35, 52);       // 红底上的文字

        public static Color Warning = Color.FromArgb(245, 158, 11);

        // ---------- 禁用态 / 表格细项 ----------
        public static Color DisabledFill = Color.FromArgb(238, 242, 247);
        public static Color DisabledBorder = Color.FromArgb(232, 237, 244);
        public static Color CellDisabledBg = Color.FromArgb(246, 248, 251);  // 表格中不可编辑的格子
        public static Color GridHeaderBg = Color.FromArgb(247, 249, 252);
        public static Color GridRowAltBg = Color.FromArgb(251, 252, 254);

        // ---------- 状态胶囊 ----------
        public static Color PillNeutralFill = Color.FromArgb(238, 242, 248);
        public static Color PillNeutralDot = Color.FromArgb(112, 122, 138);
        public static Color PillNeutralFore = Color.FromArgb(91, 102, 120);
        public static Color WarningFore = Color.FromArgb(146, 64, 14);       // 琥珀底上的文字（部分在线）

        // ---------- 曲线配色（柔和但可区分） ----------
        public static Color[] ChartPalette =
        {
            Color.FromArgb(47, 107, 255),   // 蓝
            Color.FromArgb(239, 75, 92),    // 玫红
            Color.FromArgb(16, 185, 129),   // 翠绿
            Color.FromArgb(245, 158, 11),   // 琥珀
            Color.FromArgb(139, 92, 246),   // 紫
            Color.FromArgb(6, 182, 212),    // 青
            Color.FromArgb(236, 72, 153),   // 粉
            Color.FromArgb(100, 116, 139),  // 石板灰
        };

        // ---------- 图表 ----------
        public static Color PlotBackground = Color.FromArgb(255, 255, 255);
        public static Color PlotGrid = Color.FromArgb(237, 241, 247);
        public static Color PlotAxis = Color.FromArgb(215, 222, 234);
        public static Color PlotLabel = Color.FromArgb(107, 118, 136);
        public static Color Crosshair = Color.FromArgb(154, 164, 178);

        // ---------- 字体 ----------
        private const string Family = "Microsoft YaHei UI";
        public static readonly Font BodyFont = new Font(Family, 10F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font SmallFont = new Font(Family, 9F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font CardTitleFont = new Font(Family, 11F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font BrandFont = new Font(Family, 13F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font GridFont = new Font(Family, 10F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font GridHeaderFont = new Font(Family, 10F, FontStyle.Bold, GraphicsUnit.Point);

        /// <summary>把一套皮肤令牌整体套用到 Theme 上。</summary>
        public static void Use(SkinPalette p)
        {
            IsDark = p.IsDark;
            AppBg = p.AppBg;
            Surface = p.Surface;
            SurfaceAlt = p.SurfaceAlt;
            Border = p.Border;
            BorderStrong = p.BorderStrong;
            Divider = p.Divider;
            Hover = p.Hover;
            Shadow = p.Shadow;

            Text = p.Text;
            TextMuted = p.TextMuted;
            TextFaint = p.TextFaint;

            Primary = p.Primary;
            PrimaryHover = p.PrimaryHover;
            PrimarySoft = p.PrimarySoft;
            NavActiveBorder = p.NavActiveBorder;
            LogoFrom = p.LogoFrom;
            LogoTo = p.LogoTo;

            Success = p.Success;
            SuccessHover = p.SuccessHover;
            SuccessSoft = p.SuccessSoft;
            SuccessFore = p.SuccessFore;

            Danger = p.Danger;
            DangerHover = p.DangerHover;
            DangerSoft = p.DangerSoft;
            DangerFore = p.DangerFore;
            Warning = p.Warning;

            DisabledFill = p.DisabledFill;
            DisabledBorder = p.DisabledBorder;
            CellDisabledBg = p.CellDisabledBg;
            GridHeaderBg = p.GridHeaderBg;
            GridRowAltBg = p.GridRowAltBg;

            PillNeutralFill = p.PillNeutralFill;
            PillNeutralDot = p.PillNeutralDot;
            PillNeutralFore = p.PillNeutralFore;

            ChartPalette = p.ChartPalette;

            PlotBackground = p.PlotBackground;
            PlotGrid = p.PlotGrid;
            PlotAxis = p.PlotAxis;
            PlotLabel = p.PlotLabel;
            Crosshair = p.Crosshair;
        }

        /// <summary>统一窗口外观。</summary>
        public static void ApplyForm(Form form)
        {
            form.BackColor = AppBg;
            form.Font = BodyFont;
            SetDoubleBuffered(form);
        }

        /// <summary>圆角矩形路径。</summary>
        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>填充圆角矩形，可选描边。</summary>
        public static void FillRounded(Graphics g, RectangleF r, float radius, Color fill,
                                       Color? border = null, float borderWidth = 1f)
        {
            var old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundRect(r, radius))
            {
                using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
                if (border.HasValue && borderWidth > 0)
                {
                    using (var pen = new Pen(border.Value, borderWidth)) g.DrawPath(pen, path);
                }
            }
            g.SmoothingMode = old;
        }

        /// <summary>柔和投影（分层半透明，避免生硬描边）。</summary>
        public static void DrawSoftShadow(Graphics g, RectangleF r, float radius)
        {
            var old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 3; i >= 1; i--)
            {
                var rect = new RectangleF(r.X - i, r.Y - i + 1, r.Width + i * 2, r.Height + i * 2);
                using (var path = RoundRect(rect, radius + i))
                using (var pen = new Pen(Shadow, 1.4f))
                {
                    g.DrawPath(pen, path);
                }
            }
            g.SmoothingMode = old;
        }

        /// <summary>统一表格外观：扁平表头、无竖线、圆角卡片内留白。换肤时会重新调用。</summary>
        public static void StyleGrid(DataGridView grid)
        {
            grid.SuspendLayout();
            try
            {
                grid.EnableHeadersVisualStyles = false;
                grid.BorderStyle = BorderStyle.None;
                grid.BackgroundColor = Surface;
                grid.GridColor = Divider;
                grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                grid.RowHeadersVisible = false;
                grid.AllowUserToResizeRows = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.MultiSelect = false;
                grid.ScrollBars = ScrollBars.Both;
                grid.RowTemplate.Height = 36;

                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                grid.ColumnHeadersHeight = 42;

                grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = GridHeaderBg,
                    ForeColor = TextMuted,
                    Font = GridHeaderFont,
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    SelectionBackColor = GridHeaderBg,
                    SelectionForeColor = TextMuted,
                    WrapMode = DataGridViewTriState.False,
                    Padding = new Padding(4, 0, 4, 0),
                };

                grid.DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Surface,
                    ForeColor = Text,
                    Font = GridFont,
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    SelectionBackColor = PrimarySoft,
                    SelectionForeColor = Text,
                    WrapMode = DataGridViewTriState.False,
                    Padding = new Padding(4, 0, 4, 0),
                };

                grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = GridRowAltBg,
                    ForeColor = Text,
                    SelectionBackColor = PrimarySoft,
                    SelectionForeColor = Text,
                };

                // 下拉/复选列默认用系统风格绘制（白底按钮，深色皮肤下很扎眼）：
                // 下拉列改为不自绘按钮，由 PaintComboCell 自己画箭头；复选列用 Flat。
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    // 三种皮肤统一处理：系统按钮在深色下是白块、浅色下带一圈系统蓝边，
                    // 都不用，交给 PaintComboCell / PaintCheckCell 按皮肤画
                    if (col is DataGridViewComboBoxColumn combo)
                    {
                        combo.FlatStyle = FlatStyle.Flat;
                        combo.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                    }
                    else if (col is DataGridViewCheckBoxColumn check)
                    {
                        check.FlatStyle = FlatStyle.Flat;
                    }
                }

                // 幂等挂载：换肤会重复调用 StyleGrid，先摘再挂，避免重复订阅
                grid.CellPainting -= PaintComboCell;
                grid.CellPainting += PaintComboCell!;
                grid.CellPainting -= PaintCheckCell;
                grid.CellPainting += PaintCheckCell!;
                grid.CellMouseDown -= ArrowComboMouseDown;
                grid.CellMouseDown += ArrowComboMouseDown!;
                grid.EditingControlShowing -= StyleComboEditor;
                grid.EditingControlShowing += StyleComboEditor!;

                SetDoubleBuffered(grid);
            }
            finally
            {
                grid.ResumeLayout();
            }
        }

        /// <summary>复选列也自绘：系统勾选框在深色皮肤下是一块白，太跳。</summary>
        private static void PaintCheckCell(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var grid = sender as DataGridView;
            if (grid == null || !(grid.Columns[e.ColumnIndex] is DataGridViewCheckBoxColumn)) return;

            e.PaintBackground(e.CellBounds, true);

            bool isChecked = false;
            try { isChecked = Convert.ToBoolean(e.Value ?? false); } catch { /* 非布尔值按未选中画 */ }

            const int size = 15;
            var box = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - size) / 2,
                                    e.CellBounds.Y + (e.CellBounds.Height - size) / 2,
                                    size, size);
            if (e.Graphics == null) return;
            Theme.FillRounded(e.Graphics, box, 3.5f,
                isChecked ? Theme.Primary : Theme.SurfaceAlt,
                isChecked ? Theme.Primary : Theme.BorderStrong, 1f);

            if (isChecked)
            {
                var g = e.Graphics;
                var old = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.White, 1.8f))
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

            e.Handled = true;
        }

        /// <summary>只有点在右侧箭头上才展开列表，点正文仍是普通选中，不改变原有编辑习惯。</summary>
        private static void ArrowComboMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var grid = sender as DataGridView;
            if (grid == null) return;
            var col = grid.Columns[e.ColumnIndex];
            if (!(col is DataGridViewComboBoxColumn) || col.ReadOnly) return;

            var bounds = grid.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            if (bounds.Width <= 0) return;
            if (e.X < bounds.Width - 28) return; // 没点在箭头上

            if (!grid.IsCurrentCellInEditMode) grid.BeginEdit(true);
            if (grid.EditingControl is ComboBox combo && combo.Items.Count > 0) combo.DroppedDown = true;
        }

        /// <summary>下拉列进入编辑时，把编辑器也刷成皮肤色，避免弹出白色方块。</summary>
        private static void StyleComboEditor(object? sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is ComboBox combo)
            {
                combo.BackColor = Theme.SurfaceAlt;
                combo.ForeColor = Theme.Text;
                combo.FlatStyle = FlatStyle.Flat;
            }
        }

        /// <summary>给下拉列画一个跟随皮肤的小箭头（系统按钮在深色皮肤下是白块）。</summary>
        private static void PaintComboCell(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var grid = sender as DataGridView;
            if (grid == null || !(grid.Columns[e.ColumnIndex] is DataGridViewComboBoxColumn)) return;

            e.PaintBackground(e.CellBounds, true);
            e.PaintContent(e.CellBounds);

            var g = e.Graphics;
            if (g == null || e.CellStyle == null) return;
            // 整块盖住系统画的按钮（含上下 1px 边），否则深色皮肤下会漏白边
            var btn = new Rectangle(e.CellBounds.Right - 28, e.CellBounds.Y, 28, e.CellBounds.Height);
            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            Color fill;
            if (selected)
            {
                fill = e.CellStyle.SelectionBackColor;
            }
            else if (e.RowIndex % 2 == 1 && e.CellStyle.BackColor == grid.DefaultCellStyle.BackColor)
            {
                // 斑马纹行：单元格样式仍是默认白，直接用它会露出一条白缝
                fill = grid.AlternatingRowsDefaultCellStyle.BackColor;
            }
            else
            {
                fill = e.CellStyle.BackColor;
            }
            using (var brush = new SolidBrush(fill)) g.FillRectangle(brush, btn);
            using (var line = new Pen(Theme.Divider, 1f))
            {
                g.DrawLine(line, btn.X + 0.5f, btn.Y + 8, btn.X + 0.5f, btn.Bottom - 8);
            }

            var old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(Theme.TextMuted, 1.3f))
            {
                int cx = btn.X + btn.Width / 2 + 1;
                int cy = btn.Y + btn.Height / 2;
                g.DrawLines(pen, new[]
                {
                    new Point(cx - 4, cy - 2),
                    new Point(cx, cy + 2),
                    new Point(cx + 4, cy - 2),
                });
            }
            g.SmoothingMode = old;

            e.Handled = true;
        }

        private static void SetDoubleBuffered(Control control)
        {
            try
            {
                typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                    ?.SetValue(control, true);
            }
            catch { /* 忽略：仅影响滚动流畅度 */ }
        }

        /// <summary>左侧导航高亮切换。</summary>
        public static void SetActiveNav(Control container, Button? active)
        {
            foreach (Control c in container.Controls)
            {
                if (c is NavButton nav)
                {
                    nav.IsActive = nav == active;
                }
                else if (c is Button btn)
                {
                    btn.ForeColor = btn == active ? Color.White : TextMuted;
                    btn.BackColor = btn == active ? Primary : AppBg;
                }
            }
        }

        /// <summary>图表主题：底色、网格、坐标轴一并跟随皮肤。</summary>
        public static void StylePlot(ScottPlot.WinForms.FormsPlot fp)
        {
            try
            {
                var plot = fp.Plot;
                fp.BackColor = PlotBackground;

                plot.FigureBackground.Color = ScottPlot.Color.FromColor(PlotBackground);
                plot.DataBackground.Color = ScottPlot.Color.FromColor(PlotBackground);

                plot.Grid.MajorLineColor = ScottPlot.Color.FromColor(PlotGrid);
                plot.Grid.MinorLineColor = ScottPlot.Colors.Transparent; // 只保留主网格，避免画面发花
                plot.Grid.MajorLineWidth = 1;
                plot.Grid.MinorLineWidth = 1;

                var axisColor = ScottPlot.Color.FromColor(PlotAxis);
                var labelColor = ScottPlot.Color.FromColor(PlotLabel);
                plot.Axes.Bottom.FrameLineStyle.Color = axisColor;
                plot.Axes.Left.FrameLineStyle.Color = axisColor;
                plot.Axes.Right.FrameLineStyle.Color = axisColor;
                plot.Axes.Top.FrameLineStyle.Color = axisColor;

                plot.Axes.Bottom.TickLabelStyle.ForeColor = labelColor;
                plot.Axes.Left.TickLabelStyle.ForeColor = labelColor;
                plot.Axes.Bottom.TickLabelStyle.FontName = Family;
                plot.Axes.Left.TickLabelStyle.FontName = Family;
                plot.Axes.Bottom.TickLabelStyle.FontSize = 11;
                plot.Axes.Left.TickLabelStyle.FontSize = 11;

                plot.Legend.FontName = Family;
                plot.Legend.FontSize = 11;
                plot.Legend.IsVisible = false; // 右侧曲线开关已充当图例
            }
            catch { /* 图表样式失败不影响采集功能 */ }
        }

        /// <summary>右键/提示文本等使用的次级文字。</summary>
        public static Color Muted => TextMuted;
    }
}
