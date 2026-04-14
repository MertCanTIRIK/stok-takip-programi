using System.Drawing;
using System.Windows.Forms;

namespace mert_can_stok_takip_sistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormBase(this, "Stok Takip - Giriş");
            panelShell.ColorTop = ThemeHelper.Background;
            panelShell.ColorBottom = Color.FromArgb(224, 231, 255);

            panelCard.BackColor = ThemeHelper.Card;
            ThemeHelper.Round(panelCard, ThemeHelper.Radius);

            lblTitle.ForeColor = ThemeHelper.Text;
            lblSubtitle.ForeColor = ThemeHelper.MutedText;
            lblUsername.ForeColor = Color.FromArgb(55, 65, 81);
            lblPassword.ForeColor = Color.FromArgb(55, 65, 81);

            ThemeHelper.StyleTextBox(txtUsername);
            ThemeHelper.StyleTextBox(txtPassword);

            ThemeHelper.StylePrimaryButton(btnLogin);
            btnLogin.Height = ThemeHelper.ButtonHeight;

            ThemeHelper.StyleButtonBase(btnTogglePassword);
            btnTogglePassword.BackColor = Color.White;
            btnTogglePassword.ForeColor = ThemeHelper.Text;

            ThemeHelper.StyleLink(lnkRegister);
        }

        private void btnLogin_Click(object sender, System.EventArgs e)
        {
            var username = txtUsername.Text?.Trim() ?? "";
            var password = txtPassword.Text ?? "";
            string error;
            try
            {
                if (!AppState.Instance.Auth.TryLogin(username, password, out error))
                {
                    ShowInlineError(error);
                    return;
                }
            }
            catch (System.Exception ex)
            {
                ShowInlineError("Veritabanı hatası: " + ex.Message);
                return;
            }

            var depolar = new WarehousesForm();
            depolar.FormClosed += (_, __) => Close();
            Hide();
            depolar.Show();
        }

        private void ShowInlineError(string msg)
        {
            lblError.Text = msg ?? "Giriş başarısız.";
            lblError.Visible = true;
        }

        private void ClearInlineError()
        {
            lblError.Visible = false;
            lblError.Text = "";
        }

        private void CredentialsChanged(object sender, System.EventArgs e)
        {
            ClearInlineError();
        }

        private void btnTogglePassword_Click(object sender, System.EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            btnTogglePassword.Text = txtPassword.UseSystemPasswordChar ? "Göster" : "Gizle";
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var f = new RegisterForm())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = f.RegisteredUsername ?? "";
                    txtPassword.Focus();
                }
            }
        }
    }
}
