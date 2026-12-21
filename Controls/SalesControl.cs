using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using AI_Powered_StockFlow.Models;
using AI_Powered_StockFlow.Repositories;

using System.ComponentModel;
using AI_Powered_StockFlow.Services;


















namespace AI_Powered_StockFlow.Controls
{
    public partial class SalesControl : UserControl
    {
        private Label lblTitle = null!;
        private Label lblAvailableProducts = null!;
        private DataGridView dgvAvailableProducts = null!;
        private Label lblQuantity = null!;
        private NumericUpDown numQuantity = null!;

        private Label lblSelectedPrice = null!;
        private Label lblSelectedStock = null!;

        private Button btnAddToCart = null!;
        private Label lblCart = null!;
        private DataGridView dgvCart = null!;
        private Button btnRemoveFromCart = null!;

        private Button btnClearCart = null!;
        private Label lblTotalTitle = null!;
        private Label lblTotalAmount = null!;
        private Button btnCompleteSale = null!;

        private Label lblSalesHistory = null!;
        private DataGridView dgvSalesHistory = null!;

        private Button btnRefreshSalesHistory = null!;
        private int selectedSaleId = 0;
        private Label lblSaleDetails = null!;
        private DataGridView dgvSaleDetails = null!;












        private List<SaleDetail> selectedSaleDetails =
    new List<SaleDetail>();


        private readonly BindingList<CartItem> cartItems =
    new BindingList<CartItem>();


        private void InitializeSalesLayout()
        {
            SuspendLayout();

            // Küçük pencerelerde ekranı kaydırabilmek için.
            Panel viewport = new Panel
            {
                Name = "salesViewport",
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Margin = new Padding(0)
            };

            TableLayoutPanel salesLayout = new TableLayoutPanel
            {
                Name = "salesLayout",
                Dock = DockStyle.Top,
                Height = 640,
                ColumnCount = 1,
                RowCount = 8,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            salesLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            // Ekran başlığı.
            salesLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52F)
            );

            // Satılabilir ürünler başlığı.
            salesLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F)
            );

            // Ürün tablosu.
            salesLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F)
            );

            // Miktar ve sepete ekleme.
            salesLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 56F)
            );

            // Sepet başlığı.
            salesLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F)
            );

            // Sepet tablosu.
            salesLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F)
            );

            // Sepetten kaldır ve sepeti temizle.
            salesLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 56F)
            );

            // Toplam tutar ve satışı tamamla.
            salesLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 80F)
            );

            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Margin = new Padding(0);

            lblAvailableProducts.AutoSize = false;
            lblAvailableProducts.Dock = DockStyle.Fill;
            lblAvailableProducts.Margin = new Padding(0);
            lblAvailableProducts.TextAlign =
                ContentAlignment.MiddleLeft;

            dgvAvailableProducts.Dock = DockStyle.Fill;
            dgvAvailableProducts.Margin = new Padding(0, 0, 0, 8);

            // Miktar ve sepete ekleme satırı.
            TableLayoutPanel selectionLayout = new TableLayoutPanel
            {
                Name = "salesSelectionLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            selectionLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 120F)
            );

            selectionLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 160F)
            );

            selectionLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 170F)
            );

            selectionLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            selectionLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            lblQuantity.AutoSize = false;
            lblQuantity.Dock = DockStyle.Fill;
            lblQuantity.Margin = new Padding(0);
            lblQuantity.TextAlign = ContentAlignment.MiddleLeft;

            numQuantity.Dock = DockStyle.None;
            numQuantity.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;
            numQuantity.Margin = new Padding(0, 0, 16, 0);

            btnAddToCart.Dock = DockStyle.Fill;
            btnAddToCart.Margin = new Padding(0, 8, 0, 8);





            TableLayoutPanel selectedProductInfo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(12, 0, 0, 0)
            };

            selectedProductInfo.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            selectedProductInfo.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F)
            );

            selectedProductInfo.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F)
            );

            lblSelectedPrice = new Label
            {
                Name = "lblSelectedPrice",
                Text = "Birim Fiyat: —",
                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            lblSelectedStock = new Label
            {
                Name = "lblSelectedStock",
                Text = "Mevcut Stok: —",
                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            selectedProductInfo.Controls.Add(lblSelectedPrice, 0, 0);
            selectedProductInfo.Controls.Add(lblSelectedStock, 0, 1);

            selectionLayout.Controls.Add(selectedProductInfo, 3, 0);
            selectionLayout.Controls.Add(lblQuantity, 0, 0);
            selectionLayout.Controls.Add(numQuantity, 1, 0);
            selectionLayout.Controls.Add(btnAddToCart, 2, 0);

            lblCart.AutoSize = false;
            lblCart.Dock = DockStyle.Fill;
            lblCart.Margin = new Padding(0);
            lblCart.TextAlign = ContentAlignment.MiddleLeft;

            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Margin = new Padding(0);

            // Sepet işlem butonları.
            FlowLayoutPanel cartActionsLayout = new FlowLayoutPanel
            {
                Name = "cartActionsLayout",
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                Margin = new Padding(0),
                Padding = new Padding(0, 8, 0, 8)
            };

            btnRemoveFromCart.Margin = new Padding(0, 0, 10, 0);
            btnClearCart.Margin = new Padding(0);

            cartActionsLayout.Controls.Add(btnRemoveFromCart);
            cartActionsLayout.Controls.Add(btnClearCart);

            // Satış özeti.
            TableLayoutPanel summaryLayout = new TableLayoutPanel
            {
                Name = "salesSummaryLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            summaryLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            summaryLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 220F)
            );

            summaryLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F)
            );

            summaryLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            lblTotalTitle.AutoSize = false;
            lblTotalTitle.Dock = DockStyle.Fill;
            lblTotalTitle.Margin = new Padding(0);
            lblTotalTitle.TextAlign = ContentAlignment.MiddleLeft;

            lblTotalAmount.Dock = DockStyle.Fill;
            lblTotalAmount.Margin = new Padding(0);
            lblTotalAmount.AutoEllipsis = true;

            btnCompleteSale.Dock = DockStyle.Fill;
            btnCompleteSale.Margin = new Padding(12, 16, 0, 16);

            summaryLayout.Controls.Add(lblTotalTitle, 0, 0);
            summaryLayout.Controls.Add(lblTotalAmount, 0, 1);
            summaryLayout.Controls.Add(btnCompleteSale, 1, 0);
            summaryLayout.SetRowSpan(btnCompleteSale, 2);

            // Bütün bölümleri ana yerleşime ekle.
            salesLayout.Controls.Add(lblTitle, 0, 0);
            salesLayout.Controls.Add(lblAvailableProducts, 0, 1);
            salesLayout.Controls.Add(dgvAvailableProducts, 0, 2);
            salesLayout.Controls.Add(selectionLayout, 0, 3);
            salesLayout.Controls.Add(lblCart, 0, 4);
            salesLayout.Controls.Add(dgvCart, 0, 5);
            salesLayout.Controls.Add(cartActionsLayout, 0, 6);
            salesLayout.Controls.Add(summaryLayout, 0, 7);

            viewport.Controls.Add(salesLayout);

            viewport.ClientSizeChanged += (sender, e) =>
            {
                salesLayout.Height = System.Math.Max(
                    640,
                    viewport.ClientSize.Height
                );
            };

            Controls.Add(viewport);
            TabControl salesTabs = new TabControl
            {
                Name = "salesTabs",
                Dock = DockStyle.Fill,
                Margin = new Padding(0)
            };

            TabPage newSaleTab = new TabPage
            {
                Name = "newSaleTab",
                Text = "Yeni Satış",
                BackColor = Color.White,
                Padding = new Padding(8)
            };

            TabPage salesHistoryTab = new TabPage
            {
                Name = "salesHistoryTab",
                Text = "Satış Geçmişi",
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            // Mevcut satış ekranını ilk sekmeye taşı.
            newSaleTab.Controls.Add(viewport);

            TableLayoutPanel historyLayout = new TableLayoutPanel
            {
                Name = "salesHistoryLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            historyLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            historyLayout.RowStyles.Add(
    new RowStyle(SizeType.Absolute, 48F)
);

            historyLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F)
            );

            historyLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F)
            );

            historyLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F)
            );

            lblSalesHistory = new Label
            {
                Name = "lblSalesHistory",
                Text = "Satış Geçmişi",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            dgvSalesHistory = new DataGridView
            {
                Name = "dgvSalesHistory",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                TabIndex = 0
            };





            dgvSalesHistory.Columns.AddRange(
    new DataGridViewColumn[]
    {
                    new DataGridViewTextBoxColumn
                    {
                        Name = "colHistorySaleID",
                        HeaderText = "Satış No",
                        DataPropertyName = "SaleID",
                        MinimumWidth = 90,
                        FillWeight = 20
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colHistorySaleDate",
                        HeaderText = "Satış Tarihi",
                        DataPropertyName = "SaleDate",
                        MinimumWidth = 180,
                        FillWeight = 40
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colHistoryTotalAmount",
                        HeaderText = "Toplam Tutar",
                        DataPropertyName = "TotalAmount",
                        MinimumWidth = 120,
                        FillWeight = 40
                    }
    }
);
            // 329 - Satış tarihi: gün.ay.yıl saat:dakika
            dgvSalesHistory.Columns["colHistorySaleDate"]
                .DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

            // 330 - Satış toplamı: Türk lirası biçimi
            dgvSalesHistory.Columns["colHistoryTotalAmount"]
                .DefaultCellStyle.Format = "C2";

            dgvSalesHistory.Columns["colHistoryTotalAmount"]
                .DefaultCellStyle.FormatProvider =
                    System.Globalization.CultureInfo.GetCultureInfo(
                        "tr-TR"
                    );

            dgvSalesHistory.Columns["colHistoryTotalAmount"]
                .DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            dgvSalesHistory.EnableHeadersVisualStyles = false;

            dgvSalesHistory.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 226, 233),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };

            dgvSalesHistory.ColumnHeadersHeight = 40;

            dgvSalesHistory.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvSalesHistory.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(239, 200, 215);

            dgvSalesHistory.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(65, 45, 55);

            dgvSalesHistory.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(255, 247, 250);

            dgvSalesHistory.RowTemplate.Height = 32;
            dgvSalesHistory.SelectionChanged +=
    DgvSalesHistory_SelectionChanged;
            lblSaleDetails = new Label
            {
                Name = "lblSaleDetails",
                Text = "Seçilen Satışın Detayları",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            dgvSaleDetails = new DataGridView
            {
                Name = "dgvSaleDetails",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                TabIndex = 1
            };

            dgvSaleDetails.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn
                    {
                        Name = "colDetailProductName",
                        HeaderText = "Ürün Adı",
                        DataPropertyName = "ProductName",
                        MinimumWidth = 180,
                        FillWeight = 70
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colDetailQuantity",
                        HeaderText = "Satılan Miktar",
                        DataPropertyName = "Quantity",
                        MinimumWidth = 120,
                        FillWeight = 30,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Alignment =
                                DataGridViewContentAlignment.MiddleRight
                        }
                    }
                }
            );






            // 336 - Satış anındaki birim fiyat.
            dgvSaleDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colDetailUnitPrice",
                    HeaderText = "Birim Fiyat",
                    DataPropertyName = "UnitPrice",
                    MinimumWidth = 120,
                    FillWeight = 25,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "C2",
                        FormatProvider =
                            System.Globalization.CultureInfo
                                .GetCultureInfo("tr-TR"),
                        Alignment =
                            DataGridViewContentAlignment.MiddleRight
                    }
                }
            );

            // 337 - Miktar × birim fiyat.
            dgvSaleDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colDetailLineTotal",
                    HeaderText = "Satır Toplamı",
                    DataPropertyName = "LineTotal",
                    MinimumWidth = 140,
                    FillWeight = 30,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "C2",
                        FormatProvider =
                            System.Globalization.CultureInfo
                                .GetCultureInfo("tr-TR"),
                        Alignment =
                            DataGridViewContentAlignment.MiddleRight
                    }
                }
            );

            // Dört sütunun genişlik oranları.
            dgvSaleDetails.Columns["colDetailProductName"]
                .FillWeight = 50;

            dgvSaleDetails.Columns["colDetailQuantity"]
                .FillWeight = 20;
            dgvSaleDetails.EnableHeadersVisualStyles = false;

            dgvSaleDetails.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 226, 233),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };

            dgvSaleDetails.ColumnHeadersHeight = 36;

            dgvSaleDetails.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvSaleDetails.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(239, 200, 215);

            dgvSaleDetails.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(65, 45, 55);

            dgvSaleDetails.RowTemplate.Height = 32;
            dgvSaleDetails.DataSource = selectedSaleDetails;

            historyLayout.Controls.Add(lblSaleDetails, 0, 2);
            historyLayout.Controls.Add(dgvSaleDetails, 0, 3);
            TableLayoutPanel historyHeader = new TableLayoutPanel
            {
                Name = "historyHeader",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            historyHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            historyHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 140F)
            );

            historyHeader.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            btnRefreshSalesHistory = new Button
            {
                Name = "btnRefreshSalesHistory",
                Text = "Yenile",
                Dock = DockStyle.Fill,
                Margin = new Padding(8, 4, 0, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            btnRefreshSalesHistory.FlatAppearance.BorderSize = 0;

            btnRefreshSalesHistory.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(239, 200, 215);

            btnRefreshSalesHistory.Click += (sender, e) =>
            {
                LoadSalesHistory();
            };

            historyHeader.Controls.Add(lblSalesHistory, 0, 0);
            historyHeader.Controls.Add(btnRefreshSalesHistory, 1, 0);

            historyLayout.Controls.Add(historyHeader, 0, 0);
            historyLayout.Controls.Add(dgvSalesHistory, 0, 1);

            salesHistoryTab.Controls.Add(historyLayout);

            salesTabs.TabPages.Add(newSaleTab);
            salesTabs.TabPages.Add(salesHistoryTab);

            Controls.Add(salesTabs);
            salesTabs.SelectedIndexChanged += (sender, e) =>
            {
                if (salesTabs.SelectedTab == salesHistoryTab)
                {
                    LoadSalesHistory();
                }
            };

            salesLayout.Height = System.Math.Max(
                640,
                viewport.ClientSize.Height
            );

            ResumeLayout(true);
        }





        private List<Product> GetActiveProducts()
        {
            ProductRepository repository = new ProductRepository();

            return repository.GetActive();
        }

        private void LoadAvailableProducts()
        {
            try
            {
                List<Product> activeProducts = GetActiveProducts();

                List<Product> availableProducts = new List<Product>();

                foreach (Product product in activeProducts)
                {
                    if (product.IsActive && product.StockQuantity > 0)
                    {
                        availableProducts.Add(product);
                    }
                }

                dgvAvailableProducts.DataSource = availableProducts;

                dgvAvailableProducts.ClearSelection();
                dgvAvailableProducts.CurrentCell = null;

                numQuantity.Value = 1;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Satılabilir ürünler yüklenemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Satış",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }











        private void DgvAvailableProducts_SelectionChanged(
    object? sender,
    System.EventArgs e)
        {
            if (dgvAvailableProducts.SelectedRows.Count == 0 ||
                dgvAvailableProducts.SelectedRows[0].DataBoundItem
                    is not Product product)
            {
                lblSelectedPrice.Text = "Birim Fiyat: —";
                lblSelectedStock.Text = "Mevcut Stok: —";
                numQuantity.Value = 1;
                numQuantity.Maximum = 1;


                return;
            }

            var culture =
                System.Globalization.CultureInfo.GetCultureInfo("tr-TR");

            lblSelectedPrice.Text =
                "Birim Fiyat: " + product.SalePrice.ToString("C2", culture);

            lblSelectedStock.Text =
                "Mevcut Stok: " +
                product.StockQuantity.ToString("N0", culture);

            numQuantity.Value = 1;

            numQuantity.Maximum =
                System.Math.Max(1, product.StockQuantity);
        }
        private void BtnAddToCart_Click(
    object? sender,
    System.EventArgs e)
        {
            if (dgvAvailableProducts.SelectedRows.Count == 0 ||
                dgvAvailableProducts.SelectedRows[0].DataBoundItem
                    is not Product selectedProduct)
            {
                MessageBox.Show(
                    "Lütfen tablodan bir ürün seçin.",
                    "Ürün Seçilmedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int quantity = decimal.ToInt32(numQuantity.Value);

            if (quantity <= 0)
            {
                MessageBox.Show(
                    "Satış miktarı sıfırdan büyük olmalıdır.",
                    "Geçersiz Miktar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                ProductRepository repository = new ProductRepository();

                // Ekrandaki eski bilgi yerine güncel kaydı kontrol et.
                Product? product =
                    repository.GetById(selectedProduct.ProductID);

                if (product == null || !product.IsActive)
                {
                    MessageBox.Show(
                        "Ürün artık mevcut değil veya pasifleştirilmiş.",
                        "Ürün Eklenemedi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    LoadAvailableProducts();
                    return;
                }

                if (quantity > product.StockQuantity)
                {
                    MessageBox.Show(
                        $"Yeterli stok yok.\n\n" +
                        $"Mevcut stok: {product.StockQuantity}",
                        "Yetersiz Stok",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    LoadAvailableProducts();
                    return;
                }

                // Aynı ürün sepette varsa miktarları birleştir.
                foreach (CartItem item in cartItems)
                {
                    if (item.ProductID == product.ProductID)
                    {
                        // Sepetteki miktar ile yeni miktar birlikte
                        // güncel stok miktarını aşmamalı.
                        if (quantity >
                            product.StockQuantity - item.Quantity)
                        {
                            MessageBox.Show(
                                "Toplam miktar mevcut stoğu aşıyor.\n\n" +
                                $"Mevcut stok: {product.StockQuantity}\n" +
                                $"Sepetteki miktar: {item.Quantity}\n" +
                                $"Eklemek istediğiniz: {quantity}",
                                "Yetersiz Stok",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return;
                        }

                        item.Quantity += quantity;

                        // Satırın tamamında güncel ürün bilgilerini kullan.
                        item.ProductName = product.ProductName;
                        item.UnitPrice = product.SalePrice;

                        // Miktar ve hesaplanan satır toplamını yenile.
                        cartItems.ResetBindings();

                        UpdateCartTotal();

                        numQuantity.Value = 1;

                        return;
                    }
                }

                cartItems.Add(new CartItem
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    Quantity = quantity,
                    UnitPrice = product.SalePrice
                });

                UpdateCartTotal();

                dgvCart.ClearSelection();
                dgvCart.CurrentCell = null;

                numQuantity.Value = 1;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Ürün sepete eklenemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Sepet",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void UpdateCartTotal()
        {
            decimal totalAmount = 0;

            foreach (CartItem item in cartItems)
            {
                totalAmount += item.LineTotal;
            }

            var culture =
                System.Globalization.CultureInfo.GetCultureInfo("tr-TR");

            lblTotalAmount.Text = totalAmount.ToString("C2", culture);
        }
        private void DgvCart_CellValidating(
    object? sender,
    DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvCart.Columns[e.ColumnIndex].Name !=
                    "colCartQuantity" ||
                !dgvCart.IsCurrentCellDirty)
            {
                return;
            }

            if (dgvCart.Rows[e.RowIndex].DataBoundItem
                is not CartItem item)
            {
                return;
            }

            DataGridViewCell cell =
                dgvCart.Rows[e.RowIndex].Cells[e.ColumnIndex];

            try
            {
                if (!int.TryParse(
                        System.Convert.ToString(e.FormattedValue),
                        out int quantity) ||
                    quantity <= 0)
                {
                    throw new System.ArgumentException(
                        "Miktar sıfırdan büyük bir tam sayı olmalıdır."
                    );
                }

                ProductRepository repository = new ProductRepository();

                Product? product = repository.GetById(item.ProductID);

                if (product == null || !product.IsActive)
                {
                    throw new System.ArgumentException(
                        "Ürün artık mevcut değil veya pasifleştirilmiş.\n" +
                        "Bu ürünü sepetten kaldırın."
                    );
                }

                if (quantity > product.StockQuantity)
                {
                    throw new System.ArgumentException(
                        "Girilen miktar mevcut stoğu aşıyor.\n\n" +
                        $"Mevcut stok: {product.StockQuantity}"
                    );
                }

                cell.ErrorText = string.Empty;
            }
            catch (System.ArgumentException ex)
            {
                e.Cancel = true;
                cell.ErrorText = ex.Message;

                MessageBox.Show(
                    ex.Message,
                    "Miktar Değiştirilemedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (System.Exception ex)
            {
                e.Cancel = true;
                cell.ErrorText = "Stok kontrolü yapılamadı.";

                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Miktar değiştirilemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edin.",
                    "StockFlow - Sepet",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void DgvCart_CellEndEdit(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvCart.Columns[e.ColumnIndex].Name !=
                    "colCartQuantity")
            {
                return;
            }

            if (dgvCart.Rows[e.RowIndex].DataBoundItem
                is not CartItem item)
            {
                return;
            }

            item.Quantity = System.Convert.ToInt32(
                dgvCart.Rows[e.RowIndex]
                    .Cells["colCartQuantity"].Value
            );

            dgvCart.Rows[e.RowIndex]
                .Cells["colCartQuantity"].ErrorText = string.Empty;

            // Hesaplanan satır toplamını ve genel toplamı yenile.
            cartItems.ResetItem(e.RowIndex);
            UpdateCartTotal();
        }
        private void BtnRemoveFromCart_Click(
    object? sender,
    System.EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0 ||
                dgvCart.SelectedRows[0].DataBoundItem
                    is not CartItem selectedItem)
            {
                MessageBox.Show(
                    "Lütfen sepetten kaldırmak istediğiniz ürünü seçin.",
                    "Ürün Seçilmedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Hücrede tamamlanmamış bir değişiklik varsa iptal et.
            dgvCart.CancelEdit();

            cartItems.Remove(selectedItem);

            UpdateCartTotal();

            dgvCart.ClearSelection();
            dgvCart.CurrentCell = null;
        }

        private void BtnClearCart_Click(
    object? sender,
    System.EventArgs e)
        {
            // Tamamlanmamış miktar değişikliğini iptal et.
            dgvCart.CancelEdit();

            cartItems.Clear();

            UpdateCartTotal();

            dgvCart.ClearSelection();
            dgvCart.CurrentCell = null;

            numQuantity.Value = 1;
        }

        private void BtnCompleteSale_Click(
    object? sender,
    System.EventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show(
                    "Sepet boş. Satış yapabilmek için sepete ürün ekleyin.",
                    "Boş Sepet",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Sepette düzenlenmekte olan miktarı doğrula ve uygula.
            if (!dgvCart.EndEdit())
            {
                return;
            }

            try
            {
                ProductRepository repository = new ProductRepository();

                foreach (CartItem item in cartItems)
                {
                    Product? product =
                        repository.GetById(item.ProductID);

                    // 306 - Ürün hâlâ mevcut ve aktif mi?
                    if (product == null || !product.IsActive)
                    {
                        MessageBox.Show(
                            $"\"{item.ProductName}\" ürünü artık mevcut " +
                            "değil veya pasifleştirilmiş.\n\n" +
                            "Bu ürünü sepetten kaldırın.",
                            "Satışa Devam Edilemiyor",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        LoadAvailableProducts();
                        return;
                    }

                    // Miktarı kod tarafında da doğrula.
                    if (item.Quantity <= 0)
                    {
                        MessageBox.Show(
                            $"\"{product.ProductName}\" için miktar " +
                            "sıfırdan büyük olmalıdır.",
                            "Geçersiz Miktar",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }

                    // 307 - Güncel stok yeterli mi?
                    if (item.Quantity > product.StockQuantity)
                    {
                        MessageBox.Show(
                            $"\"{product.ProductName}\" için " +
                            "yeterli stok yok.\n\n" +
                            $"Sepetteki miktar: {item.Quantity}\n" +
                            $"Güncel stok: {product.StockQuantity}\n\n" +
                            "Sepetteki miktarı azaltın veya ürünü kaldırın.",
                            "Yetersiz Stok",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        LoadAvailableProducts();
                        return;
                    }
                }

                SalesService service = new SalesService();

                int saleId = service.CompleteSale(cartItems);

                // Commit başarılı olduktan sonra sepeti temizle.
                cartItems.Clear();
                UpdateCartTotal();

                numQuantity.Value = 1;
                LoadAvailableProducts();

                MessageBox.Show(
                    "Satış başarıyla tamamlandı.\n\n" +
                    $"Satış No: {saleId}",
                    "StockFlow - Satış Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (System.InvalidOperationException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Satış tamamlanamadı.\n\n" + ex.Message,
                    "StockFlow - Satış Kontrolü",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                                        "Satış tamamlanamadı.\n\n" +
                    "Veritabanı bağlantısını, ürünlerin aktiflik " +
                    "durumunu ve stoklarını kontrol edip tekrar deneyin.",
                    "StockFlow - Satış",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void LoadSalesHistory()
        {
            try
            {
                SaleRepository repository = new SaleRepository();

                dgvSalesHistory.DataSource = repository.GetAll();

                dgvSalesHistory.ClearSelection();
                dgvSalesHistory.CurrentCell = null;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Satış geçmişi yüklenemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Satış Geçmişi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void DgvSalesHistory_SelectionChanged(
    object? sender,
    System.EventArgs e)
        {
            selectedSaleId = 0;
            selectedSaleDetails = new List<SaleDetail>();
            dgvSaleDetails.DataSource = selectedSaleDetails;



            if (dgvSalesHistory.SelectedRows.Count == 0 ||
                dgvSalesHistory.SelectedRows[0].DataBoundItem
                    is not Sale sale)
            {
                return;
            }

            selectedSaleId = sale.SaleID;
            try
            {
                SaleRepository repository = new SaleRepository();

                selectedSaleDetails =
                    repository.GetDetailsBySaleId(selectedSaleId);
                dgvSaleDetails.DataSource = selectedSaleDetails;

                dgvSaleDetails.ClearSelection();
                dgvSaleDetails.CurrentCell = null;
            }
            catch (System.Exception ex)
            {
                selectedSaleId = 0;
                selectedSaleDetails.Clear();

                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Seçilen satışın detayları yüklenemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Satış Detayları",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void ApplySalesAppearance()
        {
            DataGridView[] tables =
            {
                dgvAvailableProducts,
                dgvCart,
                dgvSalesHistory,
                dgvSaleDetails
            };

            foreach (DataGridView table in tables)
            {
                table.EnableHeadersVisualStyles = false;

                table.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(248, 226, 233);

                table.ColumnHeadersDefaultCellStyle.ForeColor =
                    Color.FromArgb(65, 45, 55);

                table.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 10F, FontStyle.Bold);

                table.ColumnHeadersDefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                // Uzun sütun başlıklarının kesilmesini önle.
                table.ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.AutoSize;

                table.DefaultCellStyle.BackColor = Color.White;

                table.DefaultCellStyle.ForeColor =
                    Color.FromArgb(65, 45, 55);

                table.DefaultCellStyle.SelectionBackColor =
                    Color.FromArgb(239, 200, 215);

                table.DefaultCellStyle.SelectionForeColor =
                    Color.FromArgb(65, 45, 55);

                table.AlternatingRowsDefaultCellStyle.BackColor =
                    Color.FromArgb(255, 247, 250);

                table.CellBorderStyle =
                    DataGridViewCellBorderStyle.SingleHorizontal;

                table.GridColor = Color.FromArgb(235, 225, 230);
                table.ScrollBars = ScrollBars.Both;
            }

            lblAvailableProducts.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            lblCart.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);
        }

        public SalesControl()
        {
            Dock = DockStyle.Fill;
            Margin = new Padding(0);
            Padding = new Padding(20);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            AutoScroll = true;

            lblTitle = new Label
            {
                Name = "lblTitle",
                Text = "Satış Yönetimi",
                Dock = DockStyle.Top,
                Height = 60,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };
            lblAvailableProducts = new Label
            {
                Name = "lblAvailableProducts",
                Text = "Satılabilir Ürünler",
                Location = new Point(20, 100),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            dgvAvailableProducts = new DataGridView
            {
                Name = "dgvAvailableProducts",
                Location = new Point(20, 130),
                Size = new Size(710, 180),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                TabIndex = 0
            };

            dgvAvailableProducts.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn
                    {
                        Name = "colProductID",
                        DataPropertyName = "ProductID",
                        Visible = false
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colProductName",
                        HeaderText = "Ürün Adı",
                        DataPropertyName = "ProductName",
                        MinimumWidth = 180,
                        FillWeight = 50
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colSalePrice",
                        HeaderText = "Birim Fiyat (₺)",
                        DataPropertyName = "SalePrice",
                        MinimumWidth = 120,
                        FillWeight = 25,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "N2",
                            Alignment =
                                DataGridViewContentAlignment.MiddleRight
                        }
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colStockQuantity",
                        HeaderText = "Mevcut Stok",
                        DataPropertyName = "StockQuantity",
                        MinimumWidth = 100,
                        FillWeight = 25
                    }
                }
            );

            dgvAvailableProducts.EnableHeadersVisualStyles = false;

            dgvAvailableProducts.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 226, 233),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };

            dgvAvailableProducts.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(239, 200, 215);

            dgvAvailableProducts.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(65, 45, 55);

            dgvAvailableProducts.RowTemplate.Height = 32;

            Controls.Add(lblAvailableProducts);
            Controls.Add(dgvAvailableProducts);
            dgvAvailableProducts.SelectionChanged +=
    DgvAvailableProducts_SelectionChanged;

            lblQuantity = new Label
            {
                Name = "lblQuantity",
                Text = "Satış Miktarı",
                Location = new Point(20, 330),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            numQuantity = new NumericUpDown
            {
                Name = "numQuantity",
                Location = new Point(20, 360),
                Size = new Size(160, 30),
                DecimalPlaces = 0,
                Minimum = 1,
                Maximum = 1,
                Value = 1,
                Increment = 1,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right,
                TabIndex = 1
            };

            Controls.Add(lblQuantity);
            Controls.Add(numQuantity);

            // 281 - Sepete ekleme butonu.
            btnAddToCart = new Button
            {
                Name = "btnAddToCart",
                Text = "Sepete Ekle",
                Location = new Point(200, 355),
                Size = new Size(150, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 2,
                UseVisualStyleBackColor = false
            };

            lblCart = new Label
            {
                Name = "lblCart",
                Text = "Alışveriş Sepeti",
                Location = new Point(20, 420),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            // 282 - Sepet tablosu.
            dgvCart = new DataGridView
            {
                Name = "dgvCart",
                Location = new Point(20, 450),
                Size = new Size(710, 200),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                TabIndex = 3
            };

            dgvCart.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn
                    {
                        Name = "colCartProductID",
                        DataPropertyName = "ProductID",
                        Visible = false
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colCartProductName",
                        HeaderText = "Ürün Adı",
                        DataPropertyName = "ProductName",
                        MinimumWidth = 180,
                        FillWeight = 40
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colCartQuantity",
                        HeaderText = "Miktar",
                        DataPropertyName = "Quantity",
                        MinimumWidth = 80,
                        FillWeight = 15
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colCartUnitPrice",
                        HeaderText = "Birim Fiyat (₺)",
                        DataPropertyName = "UnitPrice",
                        MinimumWidth = 120,
                        FillWeight = 20,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "N2",
                            Alignment =
                                DataGridViewContentAlignment.MiddleRight
                        }
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colCartLineTotal",
                        HeaderText = "Satır Toplamı (₺)",
                        DataPropertyName = "LineTotal",
                        MinimumWidth = 140,
                        FillWeight = 25,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "N2",
                            Alignment =
                                DataGridViewContentAlignment.MiddleRight
                        }
                    }
                }
            );

            dgvCart.EnableHeadersVisualStyles = false;

            dgvCart.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 226, 233),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };

            dgvCart.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(239, 200, 215);

            dgvCart.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(65, 45, 55);

            dgvCart.RowTemplate.Height = 32;

            // 283 - Seçilen sepet satırını kaldırma butonu.
            btnRemoveFromCart = new Button
            {
                Name = "btnRemoveFromCart",
                Text = "Sepetten Kaldır",
                Location = new Point(20, 670),
                Size = new Size(170, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(160, 55, 75),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 4,
                UseVisualStyleBackColor = false
            };

            Button[] cartButtons =
            {
                btnAddToCart,
                btnRemoveFromCart
            };

            foreach (Button button in cartButtons)
            {
                button.FlatAppearance.BorderSize = 0;

                button.FlatAppearance.MouseOverBackColor =
                    Color.FromArgb(239, 200, 215);

                button.FlatAppearance.MouseDownBackColor =
                    Color.FromArgb(228, 177, 197);
            }

            Controls.Add(btnAddToCart);
            btnAddToCart.Click += BtnAddToCart_Click;
            Controls.Add(lblCart);
            Controls.Add(dgvCart);
            dgvCart.DataSource = cartItems;
            // Yalnızca Miktar sütunu düzenlenebilsin.
            dgvCart.ReadOnly = false;
            dgvCart.EditMode = DataGridViewEditMode.EditOnEnter;

            foreach (DataGridViewColumn column in dgvCart.Columns)
            {
                column.ReadOnly = column.Name != "colCartQuantity";
            }

            dgvCart.CellValidating += DgvCart_CellValidating;
            dgvCart.CellEndEdit += DgvCart_CellEndEdit;
            Controls.Add(btnRemoveFromCart);
            btnRemoveFromCart.CausesValidation = false;

            btnRemoveFromCart.Click += BtnRemoveFromCart_Click;



            // 284 - Sepeti temizleme butonu.
            btnClearCart = new Button
            {
                Name = "btnClearCart",
                Text = "Sepeti Temizle",
                Location = new Point(210, 670),
                Size = new Size(160, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 5,
                UseVisualStyleBackColor = false
            };

            // 285 - Toplam tutar başlığı.
            lblTotalTitle = new Label
            {
                Name = "lblTotalTitle",
                Text = "Toplam Tutar",
                Location = new Point(20, 740),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            // Sepet başlangıçta boş olduğu için toplam sıfır.
            lblTotalAmount = new Label
            {
                Name = "lblTotalAmount",
                Text = "₺0,00",
                Location = new Point(20, 770),
                Size = new Size(350, 50),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 24F, FontStyle.Bold)
            };

            // 286 - Satışı tamamla butonu.
            btnCompleteSale = new Button
            {
                Name = "btnCompleteSale",
                Text = "Satışı Tamamla",
                Location = new Point(530, 770),
                Size = new Size(200, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(228, 177, 197),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 6,
                UseVisualStyleBackColor = false
            };

            Button[] saleButtons =
            {
                btnClearCart,
                btnCompleteSale
            };

            foreach (Button button in saleButtons)
            {
                button.FlatAppearance.BorderSize = 0;

                button.FlatAppearance.MouseOverBackColor =
                    Color.FromArgb(239, 200, 215);

                button.FlatAppearance.MouseDownBackColor =
                    Color.FromArgb(218, 157, 181);
            }

            Controls.Add(btnClearCart);
            btnClearCart.CausesValidation = false;
            btnClearCart.Click += BtnClearCart_Click;
            Controls.Add(lblTotalTitle);
            Controls.Add(lblTotalAmount);
            Controls.Add(btnCompleteSale);
            btnCompleteSale.Click += BtnCompleteSale_Click;
            Controls.Add(lblTitle);
            InitializeSalesLayout();
            ApplySalesAppearance();
            LoadAvailableProducts();





        }
    }
}