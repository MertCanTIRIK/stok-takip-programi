using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace mert_can_stok_takip_sistemi
{
    public sealed class StockItemDialog : Form
    {
        private TextBox txtName;
        private NumericUpDown nudQty;
        private RadioButton rdoUnit;
        private RadioButton rdoPallet;
        private Panel pnlUnit;
        private Panel pnlPallet;
        private NumericUpDown nudPalletCount;
        private NumericUpDown nudUnitsPerPallet;
        private TextBox txtPrice;
        private Label lblPrice;
        private TextBox txtUnitPrice;
        private Label lblUnitPrice;
        private TextBox txtImagePath;
        private Button btnPickImage;
        private Label lblError;
        private Button btnOk;
        private Button btnCancel;

        public string ItemName => (txtName.Text ?? "").Trim();
        public int Quantity
        {
            get
            {
                if (IsPalletMode)
                {
                    var pallets = (int)nudPalletCount.Value;
                    var per = (int)nudUnitsPerPallet.Value;
                    return pallets * per;
                }

                return (int)nudQty.Value;
            }
        }
        public decimal UnitPrice { get; private set; }
        public string ImagePath => string.IsNullOrWhiteSpace(txtImagePath.Text) ? null : txtImagePath.Text.Trim();
        private bool IsPalletMode => rdoPallet != null && rdoPallet.Checked;
        private bool _syncingPrices;

        public StockItemDialog(string title, StockItem existing = null)
        {
            InitializeComponent();
            Text = title;
            if (existing != null)
            {
                txtName.Text = existing.ProductName;
                nudQty.Value = Math.Max(nudQty.Minimum, Math.Min(nudQty.Maximum, existing.Quantity));
                txtPrice.Text = existing.UnitPrice.ToString("0.00", CultureInfo.CurrentCulture);
                txtImagePath.Text = existing.ImagePath ?? "";
            }

            ValidateInputs(showError: false);
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormBase(this, "");
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 520);
            BackColor = ThemeHelper.Background;

            var card = ThemeHelper.CreateCard(16);
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(16);
            Controls.Add(card);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 13
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18)); // Ürün adı label
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Ürün adı input
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18)); // Ekleme tipi
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // radio row
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72)); // Unit/Palet panel
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18)); // Fiyat label
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Fiyat input
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18)); // Birim fiyat label (pallet mod)
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Birim fiyat input (pallet mod)
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18)); // foto label
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // foto row
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // error
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, ThemeHelper.ButtonHeight + 2)); // buttons
            card.Controls.Add(layout);

            var lblN = new Label { Text = "Ürün adı", AutoSize = true, ForeColor = ThemeHelper.Text, Dock = DockStyle.Fill };
            txtName = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 10) };
            ThemeHelper.StyleTextBox(txtName);
            txtName.TextChanged += (_, __) => ValidateInputs(showError: false);

            var lblMode = new Label { Text = "Ekleme tipi", AutoSize = true, ForeColor = ThemeHelper.Text, Dock = DockStyle.Fill };
            rdoUnit = new RadioButton { Text = "Birimle ekle", AutoSize = true, Checked = true, ForeColor = ThemeHelper.Text };
            rdoPallet = new RadioButton { Text = "Paletle ekle", AutoSize = true, ForeColor = ThemeHelper.Text, Left = 140 };
            rdoUnit.CheckedChanged += (_, __) => SwitchMode();
            rdoPallet.CheckedChanged += (_, __) => SwitchMode();

            var modeRow = new Panel { Dock = DockStyle.Fill };
            modeRow.Controls.Add(rdoUnit);
            modeRow.Controls.Add(rdoPallet);

            // Unit panel
            pnlUnit = new Panel { Dock = DockStyle.Fill };
            var lblQ = new Label { Text = "Adet", AutoSize = true, ForeColor = ThemeHelper.Text, Dock = DockStyle.Top };
            nudQty = new NumericUpDown { Dock = DockStyle.Left, Width = 160, Minimum = 0, Maximum = 1000000 };
            nudQty.ValueChanged += (_, __) => ValidateInputs(showError: false);
            pnlUnit.Controls.Add(nudQty);
            pnlUnit.Controls.Add(lblQ);

            // Pallet panel
            pnlPallet = new Panel { Dock = DockStyle.Fill, Visible = false };
            var palletGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };
            palletGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            palletGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            palletGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
            palletGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

            var lblPc = new Label { Text = "Kaç palet", AutoSize = true, ForeColor = ThemeHelper.Text, Dock = DockStyle.Fill };
            var lblPer = new Label { Text = "Palette kaç tane", AutoSize = true, ForeColor = ThemeHelper.Text, Dock = DockStyle.Fill };

            nudPalletCount = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 1000000 };
            nudUnitsPerPallet = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 1000000 };
            nudPalletCount.ValueChanged += (_, __) => ValidateInputs(showError: false);
            nudUnitsPerPallet.ValueChanged += (_, __) => ValidateInputs(showError: false);

            palletGrid.Controls.Add(lblPc, 0, 0);
            palletGrid.Controls.Add(lblPer, 1, 0);
            palletGrid.Controls.Add(nudPalletCount, 0, 1);
            palletGrid.Controls.Add(nudUnitsPerPallet, 1, 1);
            pnlPallet.Controls.Add(palletGrid);

            lblPrice = new Label { Text = "Birim fiyat", AutoSize = true, ForeColor = ThemeHelper.Text, Dock = DockStyle.Fill };
            txtPrice = new TextBox { Dock = DockStyle.Left, Width = 160 };
            ThemeHelper.StyleTextBox(txtPrice);
            txtPrice.TextChanged += (_, __) => OnPriceChanged(sourceIsPalletPrice: IsPalletMode);

            lblUnitPrice = new Label { Text = "Birim fiyat", AutoSize = true, ForeColor = ThemeHelper.Text, Dock = DockStyle.Fill, Visible = false };
            txtUnitPrice = new TextBox { Dock = DockStyle.Left, Width = 160, Visible = false };
            ThemeHelper.StyleTextBox(txtUnitPrice);
            txtUnitPrice.TextChanged += (_, __) => OnUnitPriceChanged();

            var lblImage = new Label { Text = "Ürün fotoğrafı", AutoSize = true, ForeColor = ThemeHelper.Text, Dock = DockStyle.Fill };
            txtImagePath = new TextBox { Dock = DockStyle.Fill, ReadOnly = true };
            ThemeHelper.StyleTextBox(txtImagePath);
            btnPickImage = new Button { Text = "Dosya Seç", Dock = DockStyle.Right, Width = 110 };
            ThemeHelper.StyleButtonBase(btnPickImage);
            btnPickImage.BackColor = Color.White;
            btnPickImage.ForeColor = ThemeHelper.Text;
            btnPickImage.Click += (_, __) => PickImage();

            var imageRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            imageRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            imageRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
            imageRow.Controls.Add(txtImagePath, 0, 0);
            imageRow.Controls.Add(btnPickImage, 1, 0);

            layout.Controls.Add(lblN, 0, 0);
            layout.SetColumnSpan(lblN, 2);
            layout.Controls.Add(txtName, 0, 1);
            layout.SetColumnSpan(txtName, 2);

            layout.Controls.Add(lblMode, 0, 2);
            layout.SetColumnSpan(lblMode, 2);
            layout.Controls.Add(modeRow, 0, 3);
            layout.SetColumnSpan(modeRow, 2);

            // Quantity area (switchable)
            layout.Controls.Add(pnlUnit, 0, 4);
            layout.SetColumnSpan(pnlUnit, 2);
            layout.Controls.Add(pnlPallet, 0, 4);
            layout.SetColumnSpan(pnlPallet, 2);

            layout.Controls.Add(lblPrice, 0, 5);
            layout.SetColumnSpan(lblPrice, 2);
            layout.Controls.Add(txtPrice, 0, 6);
            layout.SetColumnSpan(txtPrice, 2);

            btnOk = new Button
            {
                Text = "Kaydet",
                Dock = DockStyle.Right,
                Width = 140
            };
            ThemeHelper.StylePrimaryButton(btnOk);
            btnOk.Click += (_, __) => Save();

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

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            lblError = new Label
            {
                AutoSize = true,
                ForeColor = ThemeHelper.Danger,
                Visible = false,
                Dock = DockStyle.Top,
                Margin = new Padding(0, 10, 0, 10)
            };

            var buttons = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttons.Controls.Add(btnCancel, 0, 0);
            buttons.Controls.Add(btnOk, 1, 0);

            layout.Controls.Add(lblUnitPrice, 0, 7);
            layout.SetColumnSpan(lblUnitPrice, 2);
            layout.Controls.Add(txtUnitPrice, 0, 8);
            layout.SetColumnSpan(txtUnitPrice, 2);

            layout.Controls.Add(lblImage, 0, 9);
            layout.SetColumnSpan(lblImage, 2);
            layout.Controls.Add(imageRow, 0, 10);
            layout.SetColumnSpan(imageRow, 2);

            layout.Controls.Add(lblError, 0, 11);
            layout.SetColumnSpan(lblError, 2);
            layout.Controls.Add(buttons, 0, 12);
            layout.SetColumnSpan(buttons, 2);

            SwitchMode();
        }

        private void Save()
        {
            if (!ValidateInputs(showError: true, out var price)) return;

            UnitPrice = price;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void SwitchMode()
        {
            var pallet = IsPalletMode;
            pnlUnit.Visible = !pallet;
            pnlPallet.Visible = pallet;
            lblPrice.Text = pallet ? "Palet fiyat" : "Birim fiyat";

            lblUnitPrice.Visible = pallet;
            txtUnitPrice.Visible = pallet;

            // Palet moduna geçince birim fiyatı otomatik üretmeye çalış
            if (pallet)
            {
                TrySyncUnitFromPalletPrice();
            }

            ValidateInputs(showError: false);
        }

        private void OnPriceChanged(bool sourceIsPalletPrice)
        {
            if (_syncingPrices) return;
            if (IsPalletMode && sourceIsPalletPrice)
            {
                TrySyncUnitFromPalletPrice();
            }
            ValidateInputs(showError: false);
        }

        private void OnUnitPriceChanged()
        {
            if (_syncingPrices) return;
            if (!IsPalletMode)
            {
                ValidateInputs(showError: false);
                return;
            }

            // Birim fiyat değişince palet fiyatını güncelle
            var per = (int)nudUnitsPerPallet.Value;
            if (per <= 0)
            {
                ValidateInputs(showError: false);
                return;
            }

            if (!TryParseMoney(txtUnitPrice.Text, out var unit) || unit < 0)
            {
                ValidateInputs(showError: false);
                return;
            }

            var pallet = unit * per;
            _syncingPrices = true;
            try
            {
                txtPrice.Text = pallet.ToString("0.00", CultureInfo.CurrentCulture);
            }
            finally
            {
                _syncingPrices = false;
            }
            ValidateInputs(showError: false);
        }

        private void TrySyncUnitFromPalletPrice()
        {
            if (!IsPalletMode) return;
            var per = (int)nudUnitsPerPallet.Value;
            if (per <= 0) return;
            if (!TryParseMoney(txtPrice.Text, out var palletPrice) || palletPrice < 0) return;

            var unit = palletPrice / per;
            _syncingPrices = true;
            try
            {
                txtUnitPrice.Text = unit.ToString("0.00", CultureInfo.CurrentCulture);
            }
            finally
            {
                _syncingPrices = false;
            }
        }

        private bool ValidateInputs(bool showError)
        {
            return ValidateInputs(showError, out _);
        }

        private bool ValidateInputs(bool showError, out decimal parsedPrice)
        {
            parsedPrice = 0m;
            var nameOk = ItemName.Length >= 2;
            var priceOk = TryParseMoney(txtPrice.Text, out parsedPrice) && parsedPrice >= 0;

            if (IsPalletMode)
            {
                var pallets = (int)nudPalletCount.Value;
                var per = (int)nudUnitsPerPallet.Value;
                var palletOk = pallets > 0 && per > 0;
                var unitOk = TryParseMoney(txtUnitPrice.Text, out var unitPrice) && unitPrice >= 0;

                // Palet modunda hem palet fiyat hem birim fiyat gösteriyoruz.
                // Kullanıcı iki alanı da görebilsin diye senkron yapıyoruz; kaydetme için en az birinin geçerli olması yeterli.
                var anyPriceOk = priceOk || unitOk;

                if (nameOk && palletOk && anyPriceOk)
                {
                    // Model UnitPrice bekliyor: birim fiyatı öncele, yoksa paletten hesapla.
                    if (unitOk) parsedPrice = unitPrice;
                    else parsedPrice = per > 0 ? (parsedPrice / per) : 0m;

                    lblError.Visible = false;
                    lblError.Text = "";
                    btnOk.Enabled = true;
                    return true;
                }

                btnOk.Enabled = false;
                if (!showError) return false;

                if (!nameOk) ShowInlineError("Ürün adı en az 2 karakter olmalı.");
                else if (!palletOk) ShowInlineError("Palet ve adet bilgisi geçersiz.");
                else if (!anyPriceOk) ShowInlineError("Palet fiyat veya birim fiyat geçersiz. Örnek: 12,50");
                return false;
            }

            if (nameOk && priceOk)
            {
                lblError.Visible = false;
                lblError.Text = "";
                btnOk.Enabled = true;
                return true;
            }

            btnOk.Enabled = false;
            if (!showError) return false;

            if (!nameOk) ShowInlineError("Ürün adı en az 2 karakter olmalı.");
            else if (!priceOk) ShowInlineError("Birim fiyat geçersiz. Örnek: 12,50");
            return false;
        }

        private void ShowInlineError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }

        private static bool TryParseMoney(string input, out decimal value)
        {
            input = (input ?? "").Trim();
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
                return true;
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out value))
                return true;
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
                return true;
            return false;
        }

        private void PickImage()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Ürün fotoğrafı seç";
                dlg.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp|Tüm Dosyalar|*.*";
                dlg.CheckFileExists = true;
                dlg.Multiselect = false;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    txtImagePath.Text = dlg.FileName;
                }
            }
        }
    }
}

