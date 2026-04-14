using System;
using System.Drawing;
using System.Windows.Forms;

namespace mert_can_stok_takip_sistemi
{
    internal sealed class HeaderActionButton : Control
    {
        public HeaderActionButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);
            UpdateStyles();

            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
            Cursor = Cursors.Hand;

            BackColor = Color.White;
            ForeColor = ThemeHelper.Text;
            Font = ThemeHelper.FontBase;
            BorderColor = ThemeHelper.Border;
            BorderSize = 1;
            Padding = new Padding(0);
            MinimumSize = new Size(90, 34);
        }

        public Color BorderColor { get; set; }
        public int BorderSize { get; set; }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            Invalidate();
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);
            Invalidate();
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);

            if (BorderSize > 0)
            {
                using (var p = new Pen(BorderColor, BorderSize))
                {
                    var r = ClientRectangle;
                    r.Width -= 1;
                    r.Height -= 1;
                    e.Graphics.DrawRectangle(p, r);
                }
            }

            var textColor = Enabled ? ForeColor : SystemColors.GrayText;
            var rect = ClientRectangle;
            rect.Inflate(-3, -3); // Metnin rahat sığması için (daha az daralma)
            rect.Offset(0, -1); // Optik olarak dikeyde tam ortalama ayarlaması (öncekinde aşağıda kalıyordu)
            TextRenderer.DrawText(
                e.Graphics,
                Text ?? "",
                Font,
                rect,
                textColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.NoPadding |
                TextFormatFlags.NoClipping |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left && ClientRectangle.Contains(e.Location))
            {
                OnClick(EventArgs.Empty);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                OnClick(EventArgs.Empty);
            }
        }
    }
}

