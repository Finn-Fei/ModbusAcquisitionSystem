using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ModbusAcquisitionSystem.UI
{
    /// <summary>可选皮肤。</summary>
    public enum SkinKind
    {
        /// <summary>浅色（默认）：淡蓝灰底 + 主蓝。</summary>
        Light,
        /// <summary>深色：深石墨底 + 亮蓝。</summary>
        Dark,
        /// <summary>工业绿：浅绿底 + 青绿主色，适合车间/产线环境。</summary>
        Industrial,
    }

    /// <summary>一套完整的皮肤令牌。字段与 <see cref="Theme"/> 一一对应。</summary>
    public sealed class SkinPalette
    {
        public string Name = "";
        public bool DarkTitleBar;
        public bool IsDark;

        public Color AppBg, Surface, SurfaceAlt, Border, BorderStrong, Divider, Hover, Shadow;
        public Color Text, TextMuted, TextFaint;

        public Color Primary, PrimaryHover, PrimarySoft, NavActiveBorder, LogoFrom, LogoTo;
        public Color Success, SuccessHover, SuccessSoft, SuccessFore;
        public Color Danger, DangerHover, DangerSoft, DangerFore;
        public Color Warning;

        public Color DisabledFill, DisabledBorder, CellDisabledBg;
        public Color GridHeaderBg, GridRowAltBg;

        public Color PillNeutralFill, PillNeutralDot, PillNeutralFore;

        public Color[] ChartPalette = Array.Empty<Color>();

        public Color PlotBackground, PlotGrid, PlotAxis, PlotLabel, Crosshair;
    }

    /// <summary>
    /// 一键换肤：切换 Theme 令牌 → 重新着色整个窗体的非自绘控件 → 重绘自绘控件。
    /// 选择保存在 exe 同目录的 ui.skin 里，下次启动自动沿用。
    /// </summary>
    public static class Skin
    {
        private static readonly SkinPalette Light = new SkinPalette
        {
            Name = "浅色",
            DarkTitleBar = false,

            AppBg = Color.FromArgb(242, 245, 250),
            Surface = Color.FromArgb(255, 255, 255),
            SurfaceAlt = Color.FromArgb(248, 250, 253),
            Border = Color.FromArgb(231, 235, 242),
            BorderStrong = Color.FromArgb(214, 221, 232),
            Divider = Color.FromArgb(238, 241, 246),
            Hover = Color.FromArgb(244, 247, 252),
            Shadow = Color.FromArgb(7, 30, 45, 70),

            Text = Color.FromArgb(31, 41, 55),
            TextMuted = Color.FromArgb(107, 118, 136),
            TextFaint = Color.FromArgb(152, 162, 178),

            Primary = Color.FromArgb(47, 107, 255),
            PrimaryHover = Color.FromArgb(31, 90, 240),
            PrimarySoft = Color.FromArgb(234, 241, 255),
            NavActiveBorder = Color.FromArgb(210, 226, 255),
            LogoFrom = Color.FromArgb(79, 132, 255),
            LogoTo = Color.FromArgb(37, 99, 235),

            Success = Color.FromArgb(16, 185, 129),
            SuccessHover = Color.FromArgb(5, 150, 105),
            SuccessSoft = Color.FromArgb(231, 248, 241),
            SuccessFore = Color.FromArgb(4, 120, 87),

            Danger = Color.FromArgb(239, 75, 92),
            DangerHover = Color.FromArgb(219, 53, 71),
            DangerSoft = Color.FromArgb(253, 236, 238),
            DangerFore = Color.FromArgb(180, 35, 52),
            Warning = Color.FromArgb(245, 158, 11),

            DisabledFill = Color.FromArgb(238, 242, 247),
            DisabledBorder = Color.FromArgb(232, 237, 244),
            CellDisabledBg = Color.FromArgb(246, 248, 251),
            GridHeaderBg = Color.FromArgb(247, 249, 252),
            GridRowAltBg = Color.FromArgb(251, 252, 254),

            PillNeutralFill = Color.FromArgb(238, 242, 248),
            PillNeutralDot = Color.FromArgb(152, 162, 178),
            PillNeutralFore = Color.FromArgb(107, 118, 136),

            ChartPalette = new[]
            {
                Color.FromArgb(47, 107, 255),
                Color.FromArgb(239, 75, 92),
                Color.FromArgb(16, 185, 129),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(139, 92, 246),
                Color.FromArgb(6, 182, 212),
                Color.FromArgb(236, 72, 153),
                Color.FromArgb(100, 116, 139),
            },

            PlotBackground = Color.FromArgb(255, 255, 255),
            PlotGrid = Color.FromArgb(237, 241, 247),
            PlotAxis = Color.FromArgb(215, 222, 234),
            PlotLabel = Color.FromArgb(107, 118, 136),
            Crosshair = Color.FromArgb(154, 164, 178),
        };

        private static readonly SkinPalette Dark = new SkinPalette
        {
            Name = "深色",
            DarkTitleBar = true,
            IsDark = true,

            AppBg = Color.FromArgb(22, 26, 33),
            Surface = Color.FromArgb(30, 35, 44),
            SurfaceAlt = Color.FromArgb(35, 42, 53),
            Border = Color.FromArgb(44, 52, 65),
            BorderStrong = Color.FromArgb(58, 69, 87),
            Divider = Color.FromArgb(38, 45, 56),
            Hover = Color.FromArgb(38, 46, 58),
            Shadow = Color.FromArgb(46, 0, 0, 0),

            Text = Color.FromArgb(230, 234, 242),
            TextMuted = Color.FromArgb(154, 164, 182),
            TextFaint = Color.FromArgb(108, 119, 137),

            Primary = Color.FromArgb(91, 141, 255),
            PrimaryHover = Color.FromArgb(124, 165, 255),
            PrimarySoft = Color.FromArgb(38, 51, 77),
            NavActiveBorder = Color.FromArgb(58, 76, 110),
            LogoFrom = Color.FromArgb(110, 155, 255),
            LogoTo = Color.FromArgb(59, 111, 224),

            Success = Color.FromArgb(52, 211, 153),
            SuccessHover = Color.FromArgb(16, 185, 129),
            SuccessSoft = Color.FromArgb(22, 54, 45),
            SuccessFore = Color.FromArgb(110, 231, 183),

            Danger = Color.FromArgb(248, 113, 113),
            DangerHover = Color.FromArgb(239, 68, 68),
            DangerSoft = Color.FromArgb(58, 34, 41),
            DangerFore = Color.FromArgb(252, 165, 165),
            Warning = Color.FromArgb(251, 191, 36),

            DisabledFill = Color.FromArgb(38, 45, 56),
            DisabledBorder = Color.FromArgb(44, 52, 65),
            CellDisabledBg = Color.FromArgb(27, 32, 41),
            GridHeaderBg = Color.FromArgb(26, 31, 39),
            GridRowAltBg = Color.FromArgb(34, 40, 50),

            PillNeutralFill = Color.FromArgb(38, 46, 58),
            PillNeutralDot = Color.FromArgb(108, 119, 137),
            PillNeutralFore = Color.FromArgb(154, 164, 182),

            ChartPalette = new[]
            {
                Color.FromArgb(91, 141, 255),
                Color.FromArgb(248, 113, 113),
                Color.FromArgb(52, 211, 153),
                Color.FromArgb(251, 191, 36),
                Color.FromArgb(167, 139, 250),
                Color.FromArgb(34, 211, 238),
                Color.FromArgb(244, 114, 182),
                Color.FromArgb(148, 163, 184),
            },

            PlotBackground = Color.FromArgb(27, 32, 41),
            PlotGrid = Color.FromArgb(42, 50, 64),
            PlotAxis = Color.FromArgb(58, 69, 87),
            PlotLabel = Color.FromArgb(154, 164, 182),
            Crosshair = Color.FromArgb(138, 149, 168),
        };

        private static readonly SkinPalette Industrial = new SkinPalette
        {
            Name = "工业绿",
            DarkTitleBar = false,

            AppBg = Color.FromArgb(238, 243, 239),
            Surface = Color.FromArgb(255, 255, 255),
            SurfaceAlt = Color.FromArgb(246, 249, 246),
            Border = Color.FromArgb(219, 229, 221),
            BorderStrong = Color.FromArgb(196, 211, 200),
            Divider = Color.FromArgb(228, 236, 230),
            Hover = Color.FromArgb(239, 245, 241),
            Shadow = Color.FromArgb(8, 24, 62, 42),

            Text = Color.FromArgb(31, 42, 37),
            TextMuted = Color.FromArgb(97, 115, 106),
            TextFaint = Color.FromArgb(148, 163, 155),

            Primary = Color.FromArgb(47, 125, 99),
            PrimaryHover = Color.FromArgb(38, 106, 84),
            PrimarySoft = Color.FromArgb(230, 241, 235),
            NavActiveBorder = Color.FromArgb(200, 226, 213),
            LogoFrom = Color.FromArgb(63, 156, 123),
            LogoTo = Color.FromArgb(36, 102, 79),

            Success = Color.FromArgb(31, 169, 122),
            SuccessHover = Color.FromArgb(23, 138, 100),
            SuccessSoft = Color.FromArgb(228, 246, 238),
            SuccessFore = Color.FromArgb(11, 107, 76),

            Danger = Color.FromArgb(206, 91, 74),
            DangerHover = Color.FromArgb(185, 75, 59),
            DangerSoft = Color.FromArgb(251, 237, 234),
            DangerFore = Color.FromArgb(158, 58, 44),
            Warning = Color.FromArgb(217, 139, 43),

            DisabledFill = Color.FromArgb(237, 242, 238),
            DisabledBorder = Color.FromArgb(220, 230, 223),
            CellDisabledBg = Color.FromArgb(243, 247, 244),
            GridHeaderBg = Color.FromArgb(244, 248, 245),
            GridRowAltBg = Color.FromArgb(250, 252, 250),

            PillNeutralFill = Color.FromArgb(232, 239, 234),
            PillNeutralDot = Color.FromArgb(148, 163, 155),
            PillNeutralFore = Color.FromArgb(97, 115, 106),

            ChartPalette = new[]
            {
                Color.FromArgb(47, 125, 99),
                Color.FromArgb(206, 91, 74),
                Color.FromArgb(217, 160, 43),
                Color.FromArgb(60, 126, 168),
                Color.FromArgb(123, 107, 176),
                Color.FromArgb(79, 163, 160),
                Color.FromArgb(176, 113, 62),
                Color.FromArgb(111, 127, 118),
            },

            PlotBackground = Color.FromArgb(255, 255, 255),
            PlotGrid = Color.FromArgb(231, 239, 233),
            PlotAxis = Color.FromArgb(207, 220, 211),
            PlotLabel = Color.FromArgb(97, 115, 106),
            Crosshair = Color.FromArgb(154, 170, 161),
        };

        private static readonly string SkinFile =
            Path.Combine(Application.StartupPath, "ui.skin");

        /// <summary>当前皮肤。</summary>
        public static SkinKind Current { get; private set; } = SkinKind.Light;

        public static SkinPalette PaletteOf(SkinKind kind)
        {
            switch (kind)
            {
                case SkinKind.Dark: return Dark;
                case SkinKind.Industrial: return Industrial;
                default: return Light;
            }
        }

        public static string NameOf(SkinKind kind) => PaletteOf(kind).Name;

        /// <summary>读取上次选择的皮肤；文件不存在或内容非法时返回浅色。</summary>
        public static SkinKind Load()
        {
            try
            {
                if (!File.Exists(SkinFile)) return SkinKind.Light;
                string raw = File.ReadAllText(SkinFile).Trim();
                if (Enum.TryParse(raw, true, out SkinKind kind) && Enum.IsDefined(typeof(SkinKind), kind))
                {
                    return kind;
                }
            }
            catch { /* 读取失败就用默认主题 */ }
            return SkinKind.Light;
        }

        private static void Save(SkinKind kind)
        {
            try { File.WriteAllText(SkinFile, kind.ToString()); }
            catch { /* 目录只读时忽略，不影响本次使用 */ }
        }

        /// <summary>切换皮肤并立即应用到窗体。</summary>
        public static void Apply(SkinKind kind, Form form, bool persist = true)
        {
            Current = kind;
            Theme.Use(PaletteOf(kind));

            if (form != null)
            {
                Theme.ApplyForm(form);
                ApplyTree(form);
                SetTitleBar(form, PaletteOf(kind).DarkTitleBar);
                form.Invalidate(true);
                form.Refresh();
            }

            if (persist) Save(kind);
        }

        // ---------- 逐个控件重新着色 ----------

        private static void ApplyTree(Control root)
        {
            foreach (Control c in root.Controls)
            {
                ApplyControl(c);
                // 表格、图表、输入框内部不需要继续遍历（避免碰到系统绘制的子窗口）
                if (!(c is DataGridView) && !(c is ScottPlot.WinForms.FormsPlot))
                {
                    ApplyTree(c);
                }
            }
        }

        private static void ApplyControl(Control c)
        {
            switch (c)
            {
                case PanelCard card:
                    card.CardColor = Theme.Surface;
                    card.CardBorderColor = Theme.Border;
                    card.BackColor = Theme.Surface;
                    break;

                case InputHost input:
                    input.BackColor = Theme.Surface;
                    break;

                case ScottPlot.WinForms.FormsPlot plot:
                    Theme.StylePlot(plot);
                    plot.Refresh();
                    return;

                case DataGridView grid:
                    Theme.StyleGrid(grid);
                    break;

                case SplitContainer split:
                    split.BackColor = Theme.AppBg;
                    split.Panel1.BackColor = Theme.AppBg;
                    split.Panel2.BackColor = Theme.AppBg;
                    break;

                case TableLayoutPanel tlp:
                    tlp.BackColor = Theme.AppBg;
                    break;

                case TextBox tb:
                    tb.BackColor = Theme.SurfaceAlt;
                    tb.ForeColor = Theme.Text;
                    break;

                case ThemedCheckBox _:
                    break; // 自绘，重绘即可

                case CheckBox cb:
                    cb.BackColor = Theme.Surface;
                    cb.ForeColor = Theme.TextMuted;
                    cb.FlatStyle = FlatStyle.Flat;
                    break;

                case PillLabel _:
                    break; // 自绘，重绘即可

                case Label lbl:
                    lbl.ForeColor = LabelColor(lbl.Name);
                    break;

                case Panel p:
                    p.BackColor = PanelColor(p.Name);
                    break;
            }

            c.Invalidate();
        }

        private static Color LabelColor(string name)
        {
            switch (name)
            {
                case "lblBrandSub":
                case "lblMenu":
                case "lblVersion":
                case "lblSkin":
                    return Theme.TextFaint;
                default:
                    return Theme.Text;
            }
        }

        private static Color PanelColor(string name)
        {
            switch (name)
            {
                case "panelTopDivider":
                    return Theme.Border;
                case "panelTop":
                case "panelLeft":
                case "panelNavFooter":
                case "panelDeviceToolbar":
                case "panelRegistertoolbar":
                case "flowLayoutCurves":
                    return Theme.Surface;
                default:
                    return Theme.AppBg;
            }
        }

        /// <summary>按当前皮肤刷新标题栏（窗体显示之后再调一次，否则会被系统重置）。</summary>
        public static void ApplyTitleBar(Form form)
        {
            SetTitleBar(form, PaletteOf(Current).DarkTitleBar);
        }

        // ---------- 标题栏跟随深色 ----------

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        /// <summary>Win10 1809+ / Win11 支持把标题栏变深；不支持时静默忽略。</summary>
        public static void SetTitleBar(Form form, bool dark)
        {
            if (form == null || !form.IsHandleCreated) return;
            try
            {
                int v = dark ? 1 : 0;
                // 20 = DWMWA_USE_IMMERSIVE_DARK_MODE（Win11 / Win10 2004+），19 = 旧版 Win10
                if (DwmSetWindowAttribute(form.Handle, 20, ref v, sizeof(int)) != 0)
                {
                    DwmSetWindowAttribute(form.Handle, 19, ref v, sizeof(int));
                }
            }
            catch { /* 老系统没有 dwmapi 或参数不支持 */ }
        }
    }
}
