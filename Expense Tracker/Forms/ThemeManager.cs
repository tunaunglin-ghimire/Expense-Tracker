using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Expense_Tracker.Forms
{
    internal sealed class ThemePalette
    {
        public Color Canvas { get; set; }
        public Color Surface { get; set; }
        public Color SurfaceAlt { get; set; }
        public Color Input { get; set; }
        public Color Text { get; set; }
        public Color Muted { get; set; }
        public Color Accent { get; set; }
        public Color AccentHover { get; set; }
        public Color Border { get; set; }
        public Color Danger { get; set; }
        public Color Success { get; set; }

        public static ThemePalette Create(bool dark)
        {
            return dark
                ? new ThemePalette
                {
                    Canvas = Color.FromArgb(16, 25, 40),
                    Surface = Color.FromArgb(25, 37, 56),
                    SurfaceAlt = Color.FromArgb(32, 47, 69),
                    Input = Color.FromArgb(20, 31, 48),
                    Text = Color.FromArgb(233, 241, 250),
                    Muted = Color.FromArgb(155, 174, 197),
                    Accent = Color.FromArgb(66, 153, 225),
                    AccentHover = Color.FromArgb(91, 170, 235),
                    Border = Color.FromArgb(54, 72, 96),
                    Danger = Color.FromArgb(211, 86, 105),
                    Success = Color.FromArgb(75, 181, 145)
                }
                : new ThemePalette
                {
                    Canvas = Color.FromArgb(242, 247, 252),
                    Surface = Color.White,
                    SurfaceAlt = Color.FromArgb(232, 241, 250),
                    Input = Color.White,
                    Text = Color.FromArgb(31, 49, 72),
                    Muted = Color.FromArgb(105, 126, 151),
                    Accent = Color.FromArgb(39, 111, 181),
                    AccentHover = Color.FromArgb(28, 91, 153),
                    Border = Color.FromArgb(215, 226, 239),
                    Danger = Color.FromArgb(190, 65, 82),
                    Success = Color.FromArgb(34, 139, 106)
                };
        }
    }

    internal static class ThemeManager
    {
        public static void Apply(Control root, ThemePalette palette)
        {
            root.BackColor = palette.Canvas;
            root.ForeColor = palette.Text;
            ApplyChildren(root, palette);
        }

        private static void ApplyChildren(Control parent, ThemePalette palette)
        {
            foreach (Control control in parent.Controls)
            {
                var role = control.Tag as string;
                if (control is Button button)
                {
                    var isAccent = role == "accent";
                    var isDanger = role == "danger";
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = isAccent || isDanger ? 0 : 1;
                    button.FlatAppearance.BorderColor = palette.Border;
                    button.FlatAppearance.MouseOverBackColor = isAccent ? palette.AccentHover : palette.SurfaceAlt;
                    button.BackColor = isAccent ? palette.Accent : isDanger ? palette.Danger : palette.Surface;
                    button.ForeColor = isAccent || isDanger ? Color.White : palette.Text;
                    button.Cursor = Cursors.Hand;
                }
                else if (control is TextBox || control is ComboBox)
                {
                    control.BackColor = palette.Input;
                    control.ForeColor = palette.Text;
                }
                else if (control is Chart chart)
                {
                    chart.BackColor = palette.Surface;
                    chart.BorderlineColor = palette.Border;
                    foreach (var area in chart.ChartAreas)
                    {
                        area.BackColor = palette.Surface;
                        area.AxisX.LabelStyle.ForeColor = palette.Muted;
                        area.AxisY.LabelStyle.ForeColor = palette.Muted;
                        area.AxisX.LineColor = palette.Border;
                        area.AxisY.LineColor = palette.Border;
                        area.AxisY.MajorGrid.LineColor = palette.Border;
                        area.AxisX.MajorGrid.LineColor = palette.Border;
                    }
                    foreach (var legend in chart.Legends)
                    {
                        legend.BackColor = palette.Surface;
                        legend.ForeColor = palette.Text;
                    }
                }
                else if (control is Label label)
                {
                    label.ForeColor = role == "muted" ? palette.Muted : palette.Text;
                    label.BackColor = Color.Transparent;
                }
                else
                {
                    control.BackColor = role == "surface-alt" ? palette.SurfaceAlt : palette.Surface;
                    control.ForeColor = palette.Text;
                }

                if (role == "input") control.BackColor = palette.Input;
                if (role == "surface") control.BackColor = palette.Surface;
                if (role == "surface-alt") control.BackColor = palette.SurfaceAlt;
                if (role == "canvas") control.BackColor = palette.Canvas;
                if (role == "header") control.BackColor = palette.Surface;
                if (role == "accent") control.BackColor = palette.Accent;
                if (role == "danger") control.BackColor = palette.Danger;
                if (role == "muted" && !(control is Label)) control.ForeColor = palette.Muted;

                ApplyChildren(control, palette);
            }
        }
    }
}
