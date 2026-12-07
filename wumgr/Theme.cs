using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace wumgr
{
    static class Theme
    {
        public static bool Dark = false;

        public static readonly Color Back = Color.FromArgb(50, 50, 50);
        public static readonly Color Field = Color.FromArgb(40, 40, 40);
        public static readonly Color Button = Color.FromArgb(72, 72, 72);
        public static readonly Color Pressed = Color.FromArgb(95, 95, 95);
        public static readonly Color Border = Color.FromArgb(100, 100, 100);
        public static readonly Color Text = Color.FromArgb(220, 220, 220);
        public static readonly Color DimText = Color.FromArgb(150, 150, 150);
        public static readonly Color Link = Color.FromArgb(130, 175, 235);

        public static Color ListText { get { return Dark ? Text : Color.Black; } }
        public static Color ListDimText { get { return Dark ? DimText : Color.Gray; } }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);

        private const int LVM_GETTOOLTIPS = 0x1000 + 78;

        // true when Windows is set to dark app mode, false on versions without the setting
        public static bool IsSystemDark()
        {
            try
            {
                var subKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", false);
                object value = subKey == null ? null : subKey.GetValue("AppsUseLightTheme");
                return value != null && (int)value == 0;
            }
            catch { }
            return false;
        }

        // colors ctl and all its children, in light mode everything goes back to the system defaults
        public static void Apply(Control ctl)
        {
            ButtonBase btn = ctl as ButtonBase;
            bool pushButton = ctl is Button || (ctl is CheckBox && ((CheckBox)ctl).Appearance == Appearance.Button);

            if (pushButton)
            {
                btn.FlatStyle = Dark ? FlatStyle.Flat : FlatStyle.Standard;
                btn.FlatAppearance.BorderColor = Dark ? Border : Color.Empty;
                btn.FlatAppearance.CheckedBackColor = Dark ? Pressed : Color.Empty;
                btn.FlatAppearance.MouseDownBackColor = Dark ? Pressed : Color.Empty;
            }
            else if (ctl is ComboBox)
                ((ComboBox)ctl).FlatStyle = Dark ? FlatStyle.Flat : FlatStyle.Standard;
            else if (ctl is LinkLabel)
            {
                LinkLabel link = (LinkLabel)ctl;
                link.LinkColor = link.VisitedLinkColor = Dark ? Link : Color.Empty;
                link.ActiveLinkColor = Dark ? Text : Color.Empty;
            }
            else if (btn != null)
            {
                btn.Paint -= PaintDisabledText;
                btn.Paint += PaintDisabledText;
            }
            else if (ctl is ListViewExtended)
                ((ListViewExtended)ctl).SetHeaderColors(Dark ? Button : Color.Empty, Text, Border);
            else if (ctl is TabControlEx)
                ((TabControlEx)ctl).ApplyTheme();

            if (Dark)
            {
                ctl.BackColor = pushButton ? Button : (ctl is TextBoxBase || ctl is ListView || ctl is ComboBox) ? Field : Back;
                ctl.ForeColor = Text;
            }
            else
            {
                ctl.ResetBackColor();
                ctl.ResetForeColor();
                if (btn != null)
                    btn.UseVisualStyleBackColor = true;
                if (ctl is TabPage)
                    ((TabPage)ctl).UseVisualStyleBackColor = true;
            }

            foreach (Control child in ctl.Controls)
                Apply(child);
        }

        // WinForms derives the disabled text color of check boxes and radio buttons from BackColor, too dark to read here
        private static void PaintDisabledText(object sender, PaintEventArgs e)
        {
            ButtonBase btn = (ButtonBase)sender;
            if (!Dark || btn.Enabled)
                return;

            int glyph = CheckBoxRenderer.GetGlyphSize(e.Graphics, System.Windows.Forms.VisualStyles.CheckBoxState.UncheckedNormal).Width;
            Rectangle rect = new Rectangle(glyph + 1, 0, btn.Width - glyph - 1, btn.Height);
            using (SolidBrush brush = new SolidBrush(btn.BackColor))
                e.Graphics.FillRectangle(brush, rect);
            TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, rect, DimText, TextFormatFlags.VerticalCenter);
        }

        public static void SetTitleBar(IntPtr hwnd)
        {
            try
            {
                int value = Dark ? 1 : 0;
                // DWMWA_USE_IMMERSIVE_DARK_MODE is 20, Windows 10 builds before 2004 used 19
                if (DwmSetWindowAttribute(hwnd, 20, ref value, sizeof(int)) != 0)
                    DwmSetWindowAttribute(hwnd, 19, ref value, sizeof(int));
            }
            catch { }
        }

        // dark scroll bars and, for a list, its own tooltip window, ignored by Windows versions that do not have the theme
        public static void SetScrollBars(Control ctl)
        {
            try
            {
                string theme = Dark ? "DarkMode_Explorer" : null;
                SetWindowTheme(ctl.Handle, theme, null);
                if (ctl is ListView)
                    SetWindowTheme(SendMessage(ctl.Handle, LVM_GETTOOLTIPS, IntPtr.Zero, IntPtr.Zero), theme, null);
            }
            catch { }
        }

        // Windows ignores the tooltip colors while visual styles are on, so the tooltips are drawn here in dark mode
        public static void SetToolTip(ToolTip tip)
        {
            tip.OwnerDraw = Dark;
            tip.BackColor = Dark ? Button : SystemColors.Info;
            tip.ForeColor = Dark ? Text : SystemColors.InfoText;
            tip.Draw -= DrawToolTip;
            tip.Draw += DrawToolTip;
        }

        private static void DrawToolTip(object sender, DrawToolTipEventArgs e)
        {
            e.DrawBackground();
            using (Pen pen = new Pen(Border))
                e.Graphics.DrawRectangle(pen, 0, 0, e.Bounds.Width - 1, e.Bounds.Height - 1);
            e.DrawText();
        }

        // resizes an icon, in dark mode black line art is turned into the text color
        public static Bitmap ScaleImage(Image image, Size size)
        {
            if (!Dark)
                return new Bitmap(image, size);

            Bitmap bitmap = new Bitmap(size.Width, size.Height);
            using (Graphics g = Graphics.FromImage(bitmap))
            using (ImageAttributes attr = new ImageAttributes())
            {
                float v = Text.R / 255f;
                attr.SetColorMatrix(new ColorMatrix(new float[][] {
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 1, 0 },
                    new float[] { v, v, v, 0, 1 } }));
                g.DrawImage(image, new Rectangle(Point.Empty, size), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attr);
            }
            return bitmap;
        }
    }
}
