using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace mert_can_stok_takip_sistemi
{
    public sealed class GradientPanel : Panel
    {
        public Color ColorTop { get; set; } = Color.FromArgb(245, 247, 250);
        public Color ColorBottom { get; set; } = Color.FromArgb(224, 231, 255);

        public GradientPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0)
            {
                base.OnPaintBackground(e);
                return;
            }

            using (var brush = new LinearGradientBrush(ClientRectangle, ColorTop, ColorBottom, LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }
    }
}

