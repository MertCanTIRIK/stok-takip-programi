using System.Drawing;
using System.Windows.Forms;

namespace mert_can_stok_takip_sistemi
{
    public sealed class RegisterForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtPassword2;
        private Label lblError;
        private Button btnRegister;
        private Button btnCancel;
        public string RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
            AcceptButton = btnRegister;
            CancelButton = btnCancel;
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormBase(this, "Kayıt Ol");
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 340);
            BackColor = ThemeHelper.Background;

            var card = ThemeHelper.CreateCard(16);
            card.Dock = DockStyle.Fill;
            Controls.Add(card);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); // title
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18)); // u label
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // u input
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18)); // p label
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // p input
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18)); // p2 label
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // p2 input
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // error
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, ThemeHelper.ButtonHeight + 6)); // buttons
            card.Controls.Add(layout);

            var lblTitle = new Label { Text = "Hesap oluştur", AutoSize = true, Dock = DockStyle.Fill };
            lblTitle.Font = new Font("Segoe UI Semibold", 14F);
            lblTitle.ForeColor = ThemeHelper.Text;

            var lblU = new Label { Text = "Kullanıcı adı", AutoSize = true, ForeColor = ThemeHelper.Text, Dock = DockStyle.Fill };
            txtUsername = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 10) };
            ThemeHelper.StyleTextBox(txtUsername);

            var lblP = new Label { Text = "Şifre", AutoSize = true, ForeColor = ThemeHelper.Text, Dock = DockStyle.Fill };
            txtPassword = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 10), UseSystemPasswordChar = true };
            ThemeHelper.StyleTextBox(txtPassword);

            var lblP2 = new Label { Text = "Şifre (tekrar)", AutoSize = true, ForeColor = ThemeHelper.Text, Dock = DockStyle.Fill };
            txtPassword2 = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 10), UseSystemPasswordChar = true };
            ThemeHelper.StyleTextBox(txtPassword2);

            btnRegister = new Button
            {
                Text = "Kayıt Ol",
                Dock = DockStyle.Right,
                Width = 150
            };
            ThemeHelper.StylePrimaryButton(btnRegister);
            btnRegister.Click += (_, __) => Register();

            btnCancel = new Button
            {
                Text = "İptal",
                Dock = DockStyle.Left,
                Width = 110
            };
            ThemeHelper.StyleButtonBase(btnCancel);
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = ThemeHelper.Text;
            btnCancel.Click += (_, __) => { DialogResult = DialogResult.Cancel; Close(); };

            lblError = new Label
            {
                AutoSize = true,
                ForeColor = ThemeHelper.Danger,
                Visible = false,
                Dock = DockStyle.Top,
                Margin = new Padding(0, 10, 0, 10)
            };

            txtUsername.TextChanged += (_, __) => ClearInlineError();
            txtPassword.TextChanged += (_, __) => ClearInlineError();
            txtPassword2.TextChanged += (_, __) => ClearInlineError();

            var buttons = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttons.Controls.Add(btnCancel, 0, 0);
            buttons.Controls.Add(btnRegister, 1, 0);

            layout.Controls.Add(lblTitle, 0, 0);
            layout.Controls.Add(lblU, 0, 1);
            layout.Controls.Add(txtUsername, 0, 2);
            layout.Controls.Add(lblP, 0, 3);
            layout.Controls.Add(txtPassword, 0, 4);
            layout.Controls.Add(lblP2, 0, 5);
            layout.Controls.Add(txtPassword2, 0, 6);
            layout.Controls.Add(lblError, 0, 7);
            layout.Controls.Add(buttons, 0, 8);
        }

        private void Register()
        {
            var u = (txtUsername.Text ?? "").Trim();
            var p1 = txtPassword.Text ?? "";
            var p2 = txtPassword2.Text ?? "";

            if (p1 != p2)
            {
                ShowInlineError("Şifreler eşleşmiyor.");
                return;
            }

            try
            {
                if (!AppState.Instance.Auth.TryRegister(u, p1, out var error))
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

            RegisteredUsername = u;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowInlineError(string msg)
        {
            lblError.Text = msg ?? "Kayıt başarısız.";
            lblError.Visible = true;
        }

        private void ClearInlineError()
        {
            lblError.Visible = false;
            lblError.Text = "";
        }
    }
}

