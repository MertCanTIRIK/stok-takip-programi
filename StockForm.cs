using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace mert_can_stok_takip_sistemi
{
    public sealed class StockForm : Form
    {
        private readonly Warehouse _warehouse;
        private DataGridView grid;
        private Label lblSummary;
        private Label lblTitle;
        private HeaderActionButton btnBack;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnDetails;

        public StockForm(Warehouse warehouse)
        {
            _warehouse = warehouse;
            InitializeComponent();
            Bind();
            UpdateSummary();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormBase(this, "Stok - " + (_warehouse != null ? _warehouse.Name : ""));
            StartPosition = FormStartPosition.CenterParent;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(980, 600);
            ClientSize = new Size(1000, 640);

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
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            shell.Controls.Add(root);

            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10));
            root.Controls.Add(header, 0, 0);

            btnBack = new HeaderActionButton { Text = "Geri", Dock = DockStyle.Fill, Margin = new Padding(0, 16, 10, 16) };
            btnBack.BackColor = Color.White;
            btnBack.ForeColor = ThemeHelper.Text;
            btnBack.BorderColor = ThemeHelper.Border;
            btnBack.Click += (_, __) => Close();
            header.Controls.Add(btnBack, 0, 0);

            var titleWrap = new Panel { Dock = DockStyle.Fill };
            header.Controls.Add(titleWrap, 1, 0);

            lblTitle = new Label { Text = _warehouse != null ? _warehouse.Name : "Depo", AutoSize = true, Location = new Point(0, 4) };
            ThemeHelper.StyleLabelTitle(lblTitle);
            titleWrap.Controls.Add(lblTitle);

            lblSummary = new Label
            {
                Text = "",
                ForeColor = ThemeHelper.MutedText,
                AutoSize = true,
                Location = new Point(2, 38)
            };
            titleWrap.Controls.Add(lblSummary);

            var card = ThemeHelper.CreateCard(16);
            card.Dock = DockStyle.Fill;
            root.Controls.Add(card, 0, 1);

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            card.Controls.Add(content);

            var gridWrap = new Panel { Dock = DockStyle.Fill };
            content.Controls.Add(gridWrap, 0, 0);
            content.SetColumnSpan(gridWrap, 1);

            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 0, 0) };
            content.Controls.Add(right, 1, 0);

            btnAdd = new Button { Text = "Ürün Ekle", Dock = DockStyle.Top, Margin = new Padding(0, 0, 0, 10) };
            ThemeHelper.StyleSuccessButton(btnAdd);
            btnAdd.Click += (_, __) => AddItem();

            btnEdit = new Button { Text = "Düzenle", Dock = DockStyle.Top, Margin = new Padding(0, 0, 0, 10) };
            ThemeHelper.StylePrimaryButton(btnEdit);
            btnEdit.Click += (_, __) => EditItem();

            btnDelete = new Button { Text = "Sil", Dock = DockStyle.Top };
            ThemeHelper.StyleDangerButton(btnDelete);
            btnDelete.Click += (_, __) => DeleteItem();

            btnDetails = new Button { Text = "Detaylar", Dock = DockStyle.Top, Margin = new Padding(0, 0, 0, 10) };
            ThemeHelper.StyleButtonBase(btnDetails);
            btnDetails.BackColor = Color.White;
            btnDetails.ForeColor = ThemeHelper.Text;
            btnDetails.Click += (_, __) => ShowDetails();

            right.Controls.Add(btnDelete);
            right.Controls.Add(btnDetails);
            right.Controls.Add(btnEdit);
            right.Controls.Add(btnAdd);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            ThemeHelper.StyleGrid(grid);
            grid.CellDoubleClick += (_, __) => EditItem();
            grid.SelectionChanged += (_, __) => UpdateButtons();

            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Ürün", FillWeight = 44 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Adet", FillWeight = 14 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Birim fiyat", FillWeight = 14, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalValue", HeaderText = "Toplam", FillWeight = 14, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UpdatedAt", HeaderText = "Güncelleme", FillWeight = 14, DefaultCellStyle = new DataGridViewCellStyle { Format = "g" } });

            gridWrap.Controls.Add(grid);

            var footer = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(2, 10, 2, 0) };
            content.Controls.Add(footer, 0, 1);
            content.SetColumnSpan(footer, 2);

            var lblFooter = new Label
            {
                AutoSize = true,
                ForeColor = ThemeHelper.MutedText,
                Text = ""
            };
            footer.Controls.Add(lblFooter);

            // lblSummary zaten header'da; footer metnini de aynı özetle tutalım.
            lblSummary.TextChanged += (_, __) => lblFooter.Text = lblSummary.Text;
        }

        private void Bind()
        {
            grid.DataSource = _warehouse.Items;
            _warehouse.Items.ListChanged += (_, __) => UpdateSummary();
            UpdateButtons();
        }

        private StockItem Selected => grid.CurrentRow != null ? (grid.CurrentRow.DataBoundItem as StockItem) : null;

        private void UpdateButtons()
        {
            var has = Selected != null;
            btnEdit.Enabled = has;
            btnDelete.Enabled = has;
            btnDetails.Enabled = has;
        }

        private void UpdateSummary()
        {
            var count = _warehouse.Items.Count;
            var totalQty = _warehouse.Items.Sum(i => i.Quantity);
            var totalVal = _warehouse.Items.Sum(i => i.TotalValue);
            lblSummary.Text = $"Ürün: {count} | Toplam adet: {totalQty} | Toplam değer: {totalVal:N2}";
        }

        private void AddItem()
        {
            using (var dlg = new StockItemDialog("Ürün Ekle"))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    var id = Database.InsertStockItem(_warehouse.DbId, dlg.ItemName, dlg.Quantity, dlg.UnitPrice, dlg.ImagePath);
                    var item = new StockItem(id, dlg.ItemName, dlg.Quantity, dlg.UnitPrice)
                    {
                        UpdatedAt = DateTime.Now,
                        CreatedAt = DateTime.Now,
                        ImagePath = dlg.ImagePath
                    };
                    _warehouse.Items.Add(item);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void EditItem()
        {
            var item = Selected;
            if (item == null) return;

            using (var dlg = new StockItemDialog("Ürünü Düzenle", item))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    Database.UpdateStockItem(item.DbId, dlg.ItemName, dlg.Quantity, dlg.UnitPrice, dlg.ImagePath);
                    item.ProductName = dlg.ItemName;
                    item.Quantity = dlg.Quantity;
                    item.UnitPrice = dlg.UnitPrice;
                    item.ImagePath = dlg.ImagePath;
                    item.UpdatedAt = DateTime.Now;

                    // BindingList ile grid güncellenmesi için
                    var idx = _warehouse.Items.IndexOf(item);
                    if (idx >= 0)
                    {
                        _warehouse.Items.ResetItem(idx);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteItem()
        {
            var item = Selected;
            if (item == null) return;
            var res = MessageBox.Show($"\"{item.ProductName}\" silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;
            try
            {
                Database.SoftDeleteStockItem(item.DbId);
                _warehouse.Items.Remove(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowDetails()
        {
            var item = Selected;
            if (item == null) return;

            MessageBox.Show(
                "Ürün: " + item.ProductName + Environment.NewLine +
                "Kayıt tarihi: " + item.CreatedAt.ToString("g") + Environment.NewLine +
                "Son düzenleme: " + item.UpdatedAt.ToString("g") + Environment.NewLine +
                "Fotoğraf: " + (string.IsNullOrWhiteSpace(item.ImagePath) ? "Yok" : item.ImagePath),
                "Ürün Detayları",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}

