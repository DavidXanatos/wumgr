using System;
using System.Drawing;
using System.Windows.Forms;

namespace wumgr
{
    // TabControl that paints its own tabs and border in dark mode, a standard TabControl otherwise
    public class TabControlEx : TabControl
    {
        public void ApplyTheme()
        {
            // the handle has to exist first, see OnHandleCreated
            if (!IsHandleCreated)
                CreateHandle();
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, Theme.Dark);
            Invalidate();
        }

        // WinForms only passes the font to the native control, which sizes the tabs with it, while UserPaint is off
        protected override void OnHandleCreated(EventArgs e)
        {
            SetStyle(ControlStyles.UserPaint, false);
            base.OnHandleCreated(e);
            SetStyle(ControlStyles.UserPaint, Theme.Dark);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            SetStyle(ControlStyles.UserPaint, false);
            base.OnFontChanged(e);
            SetStyle(ControlStyles.UserPaint, Theme.Dark);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Theme.Back);
            if (TabCount == 0)
                return;

            using (Pen pen = new Pen(Theme.Border))
            using (SolidBrush tab = new SolidBrush(Theme.Button), selected = new SolidBrush(Theme.Pressed))
            {
                int top = GetTabRect(0).Bottom;
                e.Graphics.DrawRectangle(pen, 0, top, Width - 1, Height - top - 1);
                for (int i = 0; i < TabCount; i++)
                {
                    Rectangle rect = GetTabRect(i);
                    e.Graphics.FillRectangle(i == SelectedIndex ? selected : tab, rect);
                    e.Graphics.DrawRectangle(pen, rect);
                    TextRenderer.DrawText(e.Graphics, TabPages[i].Text, Font, rect, Enabled ? Theme.Text : Theme.DimText, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }
    }

    // ComboBox that paints its closed state in dark mode, Windows draws it light when the box is disabled
    public class ComboBoxEx : ComboBox
    {
        private const int WM_PAINT = 0x000F;

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg != WM_PAINT || !Theme.Dark || DropDownStyle != ComboBoxStyle.DropDownList)
                return;

            Rectangle rect = ClientRectangle;
            using (Graphics screen = Graphics.FromHwnd(Handle))
            using (BufferedGraphics buffer = BufferedGraphicsManager.Current.Allocate(screen, rect))
            using (Pen pen = new Pen(Theme.Border))
            using (SolidBrush back = new SolidBrush(Theme.Field), text = new SolidBrush(Enabled ? Theme.Text : Theme.DimText))
            {
                Graphics g = buffer.Graphics;
                g.FillRectangle(back, rect);
                g.DrawRectangle(pen, 0, 0, rect.Width - 1, rect.Height - 1);

                int size = rect.Height / 6;
                int x = rect.Right - rect.Height / 2, y = rect.Height / 2 - size / 2;
                g.FillPolygon(text, new Point[] { new Point(x - size, y), new Point(x + size + 1, y), new Point(x, y + size + 1) });

                rect.Width -= rect.Height;
                TextRenderer.DrawText(g, Text, Font, rect, text.Color, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                buffer.Render();
            }
        }
    }
}
