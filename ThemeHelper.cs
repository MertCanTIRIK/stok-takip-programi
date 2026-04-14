using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace mert_can_stok_takip_sistemi
{
    internal static class ThemeHelper
    {
        public static readonly Color Primary = ColorTranslator.FromHtml("#2563EB");
        public static readonly Color Success = ColorTranslator.FromHtml("#10B981");
        public static readonly Color Background = ColorTranslator.FromHtml("#F3F4F6");
        public static readonly Color Card = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color Text = ColorTranslator.FromHtml("#111827");
        public static readonly Color MutedText = Color.FromArgb(107, 114, 128);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Border = Color.FromArgb(229, 231, 235);
        public static readonly Font FontBase = new Font("Segoe UI", 9F);
        public static readonly Font FontTitle = new Font("Segoe UI Semibold", 16F);
        public static readonly Font FontSubtitle = new Font("Segoe UI", 9.5F);

        public const int Radius = 6;
        public const int ButtonHeight = 36;

        public static void ApplyFormBase(Form f, string title)
        {
            f.Font = FontBase;
            f.Text = title;
            f.BackColor = Background;
            f.StartPosition = FormStartPosition.CenterScreen;
        }

        public static Panel CreateCard(int padding = 16)
        {
            var p = new Panel
            {
                BackColor = Card,
                Padding = new Padding(padding),
                Margin = new Padding(16),
                BorderStyle = BorderStyle.FixedSingle
            };

            Round(p, Radius);
            return p;
        }

        public static void StyleLabelTitle(Label l)
        {
            l.Font = FontTitle;
            l.ForeColor = Text;
        }

        public static void StyleLabelSubtitle(Label l)
        {
            l.Font = FontSubtitle;
            l.ForeColor = MutedText;
        }

        public static void StyleTextBox(TextBox t)
        {
            t.Font = new Font("Segoe UI", 10F);
            t.BorderStyle = BorderStyle.FixedSingle;
            t.BackColor = Card;
            t.ForeColor = Text;
        }

        public static void StylePrimaryButton(Button b)
        {
            StyleButtonBase(b);
            b.BackColor = Primary;
            b.ForeColor = Color.White;
        }

        public static void StyleSuccessButton(Button b)
        {
            StyleButtonBase(b);
            b.BackColor = Success;
            b.ForeColor = Color.White;
        }

        public static void StyleDangerButton(Button b)
        {
            StyleButtonBase(b);
            b.BackColor = Color.White;
            b.ForeColor = Danger;
            b.FlatAppearance.BorderColor = Border;
        }

        public static void StyleButtonBase(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Border;
            b.Height = ButtonHeight;
            b.Cursor = Cursors.Hand;
        }

        public static void StyleLink(LinkLabel l)
        {
            l.LinkColor = Primary;
            l.ActiveLinkColor = Primary;
            l.VisitedLinkColor = Primary;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Card;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.RowTemplate.Height = 34;
            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(249, 250, 251) };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                ForeColor = Text,
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Text
            };
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(243, 244, 246),
                ForeColor = Text,
                Font = new Font("Segoe UI Semibold", 9F)
            };
        }

        public static void Round(Control c, int radius)
        {
            void apply()
            {
                if (c.Width <= 0 || c.Height <= 0) return;
                using (var path = RoundedRect(new Rectangle(0, 0, c.Width, c.Height), radius))
                {
                    c.Region = new Region(path);
                }
            }

            c.Resize += (_, __) => apply();
            apply();
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var diameter = radius * 2;
            var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
            var path = new GraphicsPath();

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}

