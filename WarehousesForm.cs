using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace mert_can_stok_takip_sistemi
{
    public sealed class WarehousesForm : Form
    {
        private DataGridView gridWarehouses;
        private TextBox txtNewWarehouse;
        private Button btnAdd;
        private Button btnOpen;
        private Button btnDelete;
        private Button btnDetails;
        private HeaderActionButton btnLogout;
        private Label lblInlineError;
        private Label lblUser;

        public WarehousesForm()
        {
            InitializeComponent();
            Bind();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormBase(this, "Stok Takip - Depolar");
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(920, 560);
            ClientSize = new Size(940, 600);

            var shell = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.Background,
                Padding = new Padding(18)
            };
            Controls.Add(shell);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            shell.Controls.Add(root);

            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(0, 0, 0, 10)
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            root.Controls.Add(header, 0, 0);

            var headerLeft = new Panel { Dock = DockStyle.Fill };
            header.Controls.Add(headerLeft, 0, 0);

            var lblTitle = new Label { Text = "Mevcut Depolar", AutoSize = true, Location = new Point(0, 2) };
            ThemeHelper.StyleLabelTitle(lblTitle);
            headerLeft.Controls.Add(lblTitle);

            lblUser = new Label { AutoSize = true, Location = new Point(2, 38) };
            ThemeHelper.StyleLabelSubtitle(lblUser);
            headerLeft.Controls.Add(lblUser);

            btnLogout = new HeaderActionButton { Text = "Çıkış Yap", Dock = DockStyle.Fill, Margin = new Padding(5) };
            btnLogout.BackColor = Color.White;
            btnLogout.ForeColor = ThemeHelper.Danger;
            btnLogout.BorderColor = ThemeHelper.Border;
            btnLogout.Click += (s, e) =>
            {
                AppState.Instance.Auth.Logout();
                var login = new Form1();
                login.FormClosed += (s2, e2) => Close();
                Hide();
                login.Show();
            };
            header.Controls.Add(btnLogout, 1, 0);

            /*
              btnLogout = new HeaderActionButton { Text = "Çıkış Yap", Dock = DockStyle.Fill, Margin = new Padding(10, 12, 0, 12) };
            btnLogout.BackColor = Color.White;
            btnLogout.ForeColor = ThemeHelper.Danger;
            btnLogout.BorderColor = ThemeHelper.Border;
            btnLogout.Click += (s, e) =>
            {
                AppState.Instance.Auth.Logout();
                var login = new Form1();
                login.FormClosed += (s2, e2) => Close();
                Hide();
                login.Show();
            };
            header.Controls.Add(btnLogout, 1, 0);
             */

            var card = ThemeHelper.CreateCard(16);
            card.Dock = DockStyle.Fill;
            root.Controls.Add(card, 0, 1);

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            card.Controls.Add(content);

            var left = new Panel { Dock = DockStyle.Fill };
            content.Controls.Add(left, 0, 0);

            gridWarehouses = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToResizeRows = false
            };
            ThemeHelper.StyleGrid(gridWarehouses);
            gridWarehouses.RowHeadersVisible = false;
            gridWarehouses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridWarehouses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Depo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            gridWarehouses.CellDoubleClick += (_, __) => OpenSelected();
            gridWarehouses.SelectionChanged += (_, __) => UpdateButtons();
            left.Controls.Add(gridWarehouses);

            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 0, 0) };
            content.Controls.Add(right, 1, 0);

            var rightStack = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 9
            };
            right.Controls.Add(rightStack);

            var lblAdd = new Label { Text = "Yeni depo ekle", AutoSize = true, Padding = new Padding(0, 2, 0, 6) };
            lblAdd.Font = new Font("Segoe UI Semibold", 10F);
            lblAdd.ForeColor = ThemeHelper.Text;

            txtNewWarehouse = new TextBox { Dock = DockStyle.Top, Height = 28, Margin = new Padding(0, 0, 0, 8) };
            ThemeHelper.StyleTextBox(txtNewWarehouse);
            txtNewWarehouse.TextChanged += (_, __) => ClearInlineError();

            lblInlineError = new Label
            {
                AutoSize = true,
                ForeColor = ThemeHelper.Danger,
                Visible = false,
                Margin = new Padding(0, 0, 0, 10)
            };

            btnAdd = new Button { Text = "Ekle", Dock = DockStyle.Top, Margin = new Padding(0, 0, 0, 12) };
            ThemeHelper.StyleSuccessButton(btnAdd);
            btnAdd.Click += (_, __) => AddWarehouse();

            btnOpen = new Button { Text = "Depoyu Aç", Dock = DockStyle.Top, Margin = new Padding(0, 0, 0, 10) };
            ThemeHelper.StylePrimaryButton(btnOpen);
            btnOpen.Click += (_, __) => OpenSelected();

            btnDelete = new Button { Text = "Depoyu Sil", Dock = DockStyle.Top };
            ThemeHelper.StyleDangerButton(btnDelete);
            btnDelete.Click += (_, __) => DeleteSelected();

            btnDetails = new Button { Text = "Detaylar", Dock = DockStyle.Top, Margin = new Padding(0, 0, 0, 10) };
            ThemeHelper.StyleButtonBase(btnDetails);
            btnDetails.BackColor = Color.White;
            btnDetails.ForeColor = ThemeHelper.Text;
            btnDetails.Click += (_, __) => ShowDetails();

            rightStack.Controls.Add(lblAdd);
            rightStack.Controls.Add(txtNewWarehouse);
            rightStack.Controls.Add(lblInlineError);
            rightStack.Controls.Add(btnAdd);
            rightStack.Controls.Add(new Panel { Height = 8, Dock = DockStyle.Top });
            rightStack.Controls.Add(btnOpen);
            rightStack.Controls.Add(btnDetails);
            rightStack.Controls.Add(btnDelete);
        }

        private void Bind()
        {
            lblUser.Text = AppState.Instance.Auth.CurrentUser != null ? ("Kullanıcı: " + AppState.Instance.Auth.CurrentUser.Username) : "";
            gridWarehouses.DataSource = AppState.Instance.Warehouses;
            UpdateButtons();
        }

        private Warehouse SelectedWarehouse =>
            gridWarehouses.CurrentRow != null ? (gridWarehouses.CurrentRow.DataBoundItem as Warehouse) : null;

        private void UpdateButtons()
        {
            var has = SelectedWarehouse != null;
            btnOpen.Enabled = has;
            btnDelete.Enabled = has;
            btnDetails.Enabled = has;
        }

        private void ShowInlineError(string msg)
        {
            lblInlineError.Text = msg;
            lblInlineError.Visible = true;
        }

        private void ClearInlineError()
        {
            lblInlineError.Visible = false;
            lblInlineError.Text = "";
        }

        private void AddWarehouse()
        {
            var name = (txtNewWarehouse.Text ?? "").Trim();
            if (name.Length < 2)
            {
                ShowInlineError("Depo adı en az 2 karakter olmalı.");
                return;
            }

            if (AppState.Instance.Warehouses.Any(w => string.Equals(w.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                ShowInlineError("Bu isimde bir depo zaten var.");
                return;
            }

            try
            {
                var id = Database.InsertWarehouse(name);
                AppState.Instance.Warehouses.Add(new Warehouse(id, name, DateTime.Now));
                txtNewWarehouse.Text = "";
                ClearInlineError();
            }
            catch (Exception ex)
            {
                ShowInlineError("Veritabanı hatası: " + ex.Message);
            }
        }

        private void DeleteSelected()
        {
            var w = SelectedWarehouse;
            if (w == null) return;

            var res = MessageBox.Show($"\"{w.Name}\" deposu silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;

            try
            {
                Database.SoftDeleteWarehouse(w.DbId);
                AppState.Instance.Warehouses.Remove(w);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenSelected()
        {
            var w = SelectedWarehouse;
            if (w == null)
            {
                MessageBox.Show("Lütfen bir depo seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var f = new StockForm(w))
            {
                f.ShowDialog(this);
            }
        }

        private void ShowDetails()
        {
            var w = SelectedWarehouse;
            if (w == null) return;

            var latestProduct = w.Items.OrderByDescending(i => i.CreatedAt).FirstOrDefault();
            var latestText = latestProduct != null
                ? latestProduct.ProductName + " (" + latestProduct.CreatedAt.ToString("g") + ")"
                : "Bu depoda ürün yok";

            MessageBox.Show(
                "Depo: " + w.Name + Environment.NewLine +
                "Depo oluşturulma: " + w.CreatedAt.ToString("g") + Environment.NewLine +
                "Son kaydedilen ürün: " + latestText,
                "Depo Detayları",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}

