using System.Drawing;
using System.Windows.Forms;

namespace mert_can_stok_takip_sistemi
{
    internal sealed class CenteredButton : Button
    {
        // WinForms + TextRenderer dikey ortalama bazı DPI/fontlarda optik olarak aşağı kayık görünür.
        // Bu küçük offset, buton metnini görsel olarak daha iyi ortalar.
        public int VerticalTextOffset { get; set; } = -1;

        public CenteredButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw, true);
            UpdateStyles();

            TextAlign = ContentAlignment.MiddleCenter;
            UseCompatibleTextRendering = false;
            Padding = new Padding(0);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.Clear(BackColor);

            // Border
            var borderColor = FlatStyle == FlatStyle.Flat ? FlatAppearance.BorderColor : SystemColors.ControlDark;
            var borderSize = FlatStyle == FlatStyle.Flat ? FlatAppearance.BorderSize : 1;
            if (borderSize > 0)
            {
                using (var p = new Pen(borderColor))
                {
                    var r = ClientRectangle;
                    r.Width -= 1;
                    r.Height -= 1;
                    pevent.Graphics.DrawRectangle(p, r);
                }
            }

            // Text (centered)
            var textColor = Enabled ? ForeColor : SystemColors.GrayText;
            var rect = ClientRectangle;
            rect.Inflate(-3, -3); // DPI/font farklarında kaymayı azalt
            rect.Offset(0, VerticalTextOffset);
            TextRenderer.DrawText(
                pevent.Graphics,
                Text ?? "",
                Font,
                rect,
                textColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.NoPadding |
                TextFormatFlags.NoClipping |
                TextFormatFlags.EndEllipsis);
        }
    }
}

