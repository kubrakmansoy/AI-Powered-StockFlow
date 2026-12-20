using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using AI_Powered_StockFlow.Models;
using AI_Powered_StockFlow.Repositories;

namespace AI_Powered_StockFlow.Controls
{
    public partial class ProductsControl : UserControl
    {

        private Label lblTitle = null!;

        private Label lblProductName = null!;
        private TextBox txtProductName = null!;

        private Label lblCategory = null!;
        private ComboBox cmbCategory = null!;

        private Label lblPurchasePrice = null!;
        private NumericUpDown numPurchasePrice = null!;

        private Label lblSalePrice = null!;
        private NumericUpDown numSalePrice = null!;

        private Label lblStockQuantity = null!;
        private NumericUpDown numStockQuantity = null!;

        private Label lblCriticalStockLevel = null!;
        private NumericUpDown numCriticalStockLevel = null!;

        private Label lblDescription = null!;
        private TextBox txtDescription = null!;
        private CheckBox chkIsActive = null!;

        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;


        private DataGridView dgvProducts = null!;

        private Label lblSearch = null!;
        private TextBox txtSearch = null!;

        private Label lblCategoryFilter = null!;
        private ComboBox cmbCategoryFilter = null!;
        private Button btnClearFilters = null!;
        private bool isLoadingFilters = true;















        private void InitializeProductLayout()
        {
            SuspendLayout();

            // Küçük pencerelerde ekranın aşağı kaydırılmasını sağlar.
            Panel viewport = new Panel
            {
                Name = "productsViewport",
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Margin = new Padding(0)
            };

            TableLayoutPanel productLayout = new TableLayoutPanel
            {
                Name = "productLayout",
                Dock = DockStyle.Top,
                Height = 600,
                ColumnCount = 1,
                RowCount = 5,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            productLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            productLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52F)
            );

            productLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 236F)
            );

            productLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 56F)
            );

            productLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 68F)
            );

            productLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            // Ürün bilgileri için dört sütun.
            TableLayoutPanel fieldsLayout = new TableLayoutPanel
            {
                Name = "productFieldsLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 7,
                Margin = new Padding(0, 0, 0, 16),
                Padding = new Padding(0)
            };

            for (int i = 0; i < 4; i++)
            {
                fieldsLayout.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25F)
                );
            }

            fieldsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F)
            );

            fieldsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F)
            );

            fieldsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F)
            );

            fieldsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F)
            );

            fieldsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F)
            );

            fieldsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 56F)
            );

            fieldsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F)
            );

            Label[] fieldLabels =
            {
                lblProductName,
                lblCategory,
                lblPurchasePrice,
                lblSalePrice,
                lblStockQuantity,
                lblCriticalStockLevel,
                lblDescription
            };

            foreach (Label label in fieldLabels)
            {
                label.AutoSize = false;
                label.Dock = DockStyle.Fill;
                label.TextAlign = ContentAlignment.MiddleLeft;
                label.Margin = new Padding(0, 0, 12, 0);
            }

            Control[] fieldInputs =
            {
                txtProductName,
                cmbCategory,
                numPurchasePrice,
                numSalePrice,
                numStockQuantity,
                numCriticalStockLevel,
                txtDescription,
                chkIsActive
            };

            foreach (Control input in fieldInputs)
            {
                input.Dock = DockStyle.Fill;
                input.Margin = new Padding(0, 0, 12, 6);
            }

            chkIsActive.AutoSize = false;

            // Ürün adı ve kategori.
            fieldsLayout.Controls.Add(lblProductName, 0, 0);
            fieldsLayout.SetColumnSpan(lblProductName, 2);

            fieldsLayout.Controls.Add(lblCategory, 2, 0);
            fieldsLayout.SetColumnSpan(lblCategory, 2);

            fieldsLayout.Controls.Add(txtProductName, 0, 1);
            fieldsLayout.SetColumnSpan(txtProductName, 2);

            fieldsLayout.Controls.Add(cmbCategory, 2, 1);
            fieldsLayout.SetColumnSpan(cmbCategory, 2);

            // Fiyat ve stok alanları.
            fieldsLayout.Controls.Add(lblPurchasePrice, 0, 2);
            fieldsLayout.Controls.Add(lblSalePrice, 1, 2);
            fieldsLayout.Controls.Add(lblStockQuantity, 2, 2);
            fieldsLayout.Controls.Add(lblCriticalStockLevel, 3, 2);

            fieldsLayout.Controls.Add(numPurchasePrice, 0, 3);
            fieldsLayout.Controls.Add(numSalePrice, 1, 3);
            fieldsLayout.Controls.Add(numStockQuantity, 2, 3);
            fieldsLayout.Controls.Add(numCriticalStockLevel, 3, 3);

            // Açıklama.
            fieldsLayout.Controls.Add(lblDescription, 0, 4);
            fieldsLayout.SetColumnSpan(lblDescription, 4);

            fieldsLayout.Controls.Add(txtDescription, 0, 5);
            fieldsLayout.SetColumnSpan(txtDescription, 4);

            // Aktiflik durumu.
            fieldsLayout.Controls.Add(chkIsActive, 0, 6);
            fieldsLayout.SetColumnSpan(chkIsActive, 4);

            // İşlem butonları.
            FlowLayoutPanel buttonsLayout = new FlowLayoutPanel
            {
                Name = "productButtonsLayout",
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(0)
            };

            Button[] buttons =
            {
                btnAdd,
                btnUpdate,
                btnDelete,
                btnClear
            };

            foreach (Button button in buttons)
            {
                button.Margin = new Padding(0, 0, 10, 0);
                buttonsLayout.Controls.Add(button);
            }

            // Arama ve kategori filtresi.
            TableLayoutPanel filtersLayout = new TableLayoutPanel
            {
                Name = "productFiltersLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(0)
            };

            filtersLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F)
            );

            filtersLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F)
            );

            filtersLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F)
            );

            filtersLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            lblSearch.AutoSize = false;
            lblSearch.Dock = DockStyle.Fill;
            lblSearch.Margin = new Padding(0);

            lblCategoryFilter.AutoSize = false;
            lblCategoryFilter.Dock = DockStyle.Fill;
            lblCategoryFilter.Margin = new Padding(0);

            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Margin = new Padding(0, 0, 12, 0);

            cmbCategoryFilter.Dock = DockStyle.Fill;
            cmbCategoryFilter.Margin = new Padding(0);


            // Üçüncü sütun: filtre temizleme butonu.
            filtersLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 160F)
            );

            cmbCategoryFilter.Margin = new Padding(0, 0, 12, 0);

            btnClearFilters = new Button
            {
                Name = "btnClearFilters",
                Text = "Filtreleri Temizle",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 14,
                UseVisualStyleBackColor = false
            };

            btnClearFilters.FlatAppearance.BorderSize = 0;

            btnClearFilters.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(239, 200, 215);

            btnClearFilters.Click += BtnClearFilters_Click;

            dgvProducts.TabIndex = 15;

            filtersLayout.Controls.Add(btnClearFilters, 2, 1);
            filtersLayout.Controls.Add(lblSearch, 0, 0);
            filtersLayout.Controls.Add(lblCategoryFilter, 1, 0);
            filtersLayout.Controls.Add(txtSearch, 0, 1);
            filtersLayout.Controls.Add(cmbCategoryFilter, 1, 1);

            // Başlık ve ürün tablosu.
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Margin = new Padding(0);

            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Margin = new Padding(0);

            productLayout.Controls.Add(lblTitle, 0, 0);
            productLayout.Controls.Add(fieldsLayout, 0, 1);
            productLayout.Controls.Add(buttonsLayout, 0, 2);
            productLayout.Controls.Add(filtersLayout, 0, 3);
            productLayout.Controls.Add(dgvProducts, 0, 4);

            viewport.Controls.Add(productLayout);

            viewport.ClientSizeChanged += (sender, e) =>
            {
                productLayout.Height = System.Math.Max(
                    600,
                    viewport.ClientSize.Height
                );
            };

            Controls.Add(viewport);

            productLayout.Height = System.Math.Max(
                600,
                viewport.ClientSize.Height
            );

            ResumeLayout(true);
        }

        private void LoadCategories()
        {
            try
            {
                CategoryRepository repository = new CategoryRepository();

                List<Category> categories = repository.GetAll();

                // Ürün eklerken veya güncellerken seçilecek kategori.
                cmbCategory.DataSource = categories;
                cmbCategory.SelectedIndex = -1;

                // Filtre için ayrı bir liste kullanıyoruz.
                List<Category> filterCategories = new List<Category>
                {
                    new Category
                    {
                        CategoryID = 0,
                        CategoryName = "Tüm Kategoriler"
                    }
                };

                filterCategories.AddRange(categories);

                cmbCategoryFilter.DataSource = filterCategories;
                cmbCategoryFilter.SelectedIndex = 0;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Kategoriler yüklenemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Ürünler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ConfigureProductsGrid()
        {
            dgvProducts.Columns.Clear();

            dgvProducts.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn
                    {
                        Name = "colProductID",
                        HeaderText = "Ürün No",
                        DataPropertyName = "ProductID",
                        MinimumWidth = 70,
                        FillWeight = 7
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colProductName",
                        HeaderText = "Ürün Adı",
                        DataPropertyName = "ProductName",
                        MinimumWidth = 160,
                        FillWeight = 20
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colCategoryID",
                        HeaderText = "Kategori No",
                        DataPropertyName = "CategoryID",
                        MinimumWidth = 100,
                        FillWeight = 10
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colPurchasePrice",
                        HeaderText = "Alış Fiyatı",
                        DataPropertyName = "PurchasePrice",
                        MinimumWidth = 110,
                        FillWeight = 10,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "N2",
                            Alignment =
                                DataGridViewContentAlignment.MiddleRight
                        }
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colSalePrice",
                        HeaderText = "Satış Fiyatı",
                        DataPropertyName = "SalePrice",
                        MinimumWidth = 110,
                        FillWeight = 10,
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
                        HeaderText = "Stok",
                        DataPropertyName = "StockQuantity",
                        MinimumWidth = 80,
                        FillWeight = 8
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colCriticalStockLevel",
                        HeaderText = "Kritik Seviye",
                        DataPropertyName = "CriticalStockLevel",
                        MinimumWidth = 110,
                        FillWeight = 10
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colDescription",
                        HeaderText = "Açıklama",
                        DataPropertyName = "Description",
                        MinimumWidth = 180,
                        FillWeight = 20
                    },

                    new DataGridViewCheckBoxColumn
                    {
                        Name = "colIsActive",
                        HeaderText = "Aktif",
                        DataPropertyName = "IsActive",
                        MinimumWidth = 60,
                        FillWeight = 5
                    }
                }
            );

            dgvProducts.EnableHeadersVisualStyles = false;

            dgvProducts.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 226, 233),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    SelectionBackColor = Color.FromArgb(248, 226, 233),
                    SelectionForeColor = Color.FromArgb(65, 45, 55)
                };

            dgvProducts.ColumnHeadersHeight = 40;

            dgvProducts.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvProducts.DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(65, 45, 55),
                    SelectionBackColor = Color.FromArgb(239, 200, 215),
                    SelectionForeColor = Color.FromArgb(65, 45, 55),
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular)
                };

            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(255, 247, 250);

            dgvProducts.RowTemplate.Height = 32;
        }

        private void LoadProducts()
        {
            try
            {
                ProductRepository repository = new ProductRepository();

                int? categoryId = null;

                if (cmbCategoryFilter.SelectedItem is Category category &&
                    category.CategoryID > 0)
                {
                    categoryId = category.CategoryID;
                }

                dgvProducts.DataSource = repository.Search(
                    txtSearch.Text.Trim(),
                    categoryId
                );

                ClearProductForm();

                dgvProducts.ClearSelection();
                dgvProducts.CurrentCell = null;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Ürünler yüklenemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Ürünler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }




        // Formdaki bilgileri bir Product nesnesine dönüştürür.
        private Product ReadProductFromForm(int productId = 0)
        {
            string name = txtProductName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                txtProductName.Focus();

                throw new System.ArgumentException(
                    "Lütfen ürün adını girin."
                );
            }

            if (cmbCategory.SelectedItem is not Category category ||
                category.CategoryID <= 0)
            {
                cmbCategory.Focus();

                throw new System.ArgumentException(
                    "Lütfen bir kategori seçin."
                );
            }

            return new Product
            {
                ProductID = productId,
                CategoryID = category.CategoryID,
                ProductName = name,
                PurchasePrice = numPurchasePrice.Value,
                SalePrice = numSalePrice.Value,
                StockQuantity =
                    decimal.ToInt32(numStockQuantity.Value),
                CriticalStockLevel =
                    decimal.ToInt32(numCriticalStockLevel.Value),
                Description = txtDescription.Text.Trim(),
                IsActive = chkIsActive.Checked
            };
        }

        // 246 - Ürün ekleme.
        private void BtnAdd_Click(object? sender, System.EventArgs e)
        {
            try
            {
                Product product = ReadProductFromForm();

                ProductRepository repository = new ProductRepository();

                repository.Add(product);

                MessageBox.Show(
                    "Ürün başarıyla eklendi.",
                    "StockFlow - Ürünler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadProducts();
                ClearProductForm();
            }
            catch (System.ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Geçersiz Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Ürün eklenemedi.\n\n" +
                    "Veritabanı bağlantısını ve seçilen kategorinin " +
                    "hâlâ mevcut olduğunu kontrol edin.",
                    "StockFlow - Ürünler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // 247 - Seçilen ürünü güncelleme.
        private void BtnUpdate_Click(object? sender, System.EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0 ||
                dgvProducts.SelectedRows[0].DataBoundItem
                    is not Product selectedProduct)
            {
                MessageBox.Show(
                    "Lütfen güncellemek istediğiniz ürünü tablodan seçin.",
                    "Ürün Seçilmedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                Product product =
                    ReadProductFromForm(selectedProduct.ProductID);

                ProductRepository repository = new ProductRepository();

                bool updated = repository.Update(product);

                if (!updated)
                {
                    MessageBox.Show(
                        "Ürün bulunamadı. Liste yenilenecek.",
                        "StockFlow - Ürünler",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    LoadProducts();
                    ClearProductForm();
                    return;
                }

                MessageBox.Show(
                    "Ürün başarıyla güncellendi.",
                    "StockFlow - Ürünler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadProducts();
                ClearProductForm();
            }
            catch (System.ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Geçersiz Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Ürün güncellenemedi.\n\n" +
                    "Veritabanı bağlantısını ve seçilen kategorinin " +
                    "hâlâ mevcut olduğunu kontrol edin.",
                    "StockFlow - Ürünler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // 248 - Satış geçmişi yoksa sil, varsa pasifleştir.
        private void BtnDelete_Click(object? sender, System.EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0 ||
                dgvProducts.SelectedRows[0].DataBoundItem
                    is not Product selectedProduct)
            {
                MessageBox.Show(
                    "Lütfen işlem yapmak istediğiniz ürünü tablodan seçin.",
                    "Ürün Seçilmedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                $"\"{selectedProduct.ProductName}\" ürünü için " +
                "işlem yapmak istiyor musunuz?\n\n" +
                "Satış geçmişi yoksa ürün silinecek.\n" +
                "Satış geçmişi varsa ürün pasifleştirilecek.",
                "Silme / Pasifleştirme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                ProductRepository repository = new ProductRepository();

                bool deleted = repository.Delete(
                    selectedProduct.ProductID
                );

                if (deleted)
                {
                    MessageBox.Show(
                        "Ürün başarıyla silindi.",
                        "StockFlow - Ürünler",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    bool deactivated = repository.Deactivate(
                        selectedProduct.ProductID
                    );

                    MessageBox.Show(
                        deactivated
                            ? "Satış geçmişi bulunan ürün pasifleştirildi."
                            : "Ürün bulunamadı. Liste yenilenecek.",
                        "StockFlow - Ürünler",
                        MessageBoxButtons.OK,
                        deactivated
                            ? MessageBoxIcon.Information
                            : MessageBoxIcon.Warning
                    );
                }

                LoadProducts();
                ClearProductForm();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Silme veya pasifleştirme işlemi tamamlanamadı.\n\n" +
                    "Veritabanı bağlantısını kontrol edip listeyi " +
                    "yenileyerek tekrar deneyin.",
                    "StockFlow - Ürünler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Seçilen ürünün bilgilerini giriş alanlarına doldurur.
        private void DgvProducts_SelectionChanged(
            object? sender,
            System.EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0 ||
                dgvProducts.SelectedRows[0].DataBoundItem
                    is not Product product)
            {
                return;
            }

            txtProductName.Text = product.ProductName;
            cmbCategory.SelectedValue = product.CategoryID;

            numPurchasePrice.Value = product.PurchasePrice;
            numSalePrice.Value = product.SalePrice;
            numStockQuantity.Value = product.StockQuantity;
            numCriticalStockLevel.Value = product.CriticalStockLevel;

            txtDescription.Text = product.Description ?? string.Empty;
            chkIsActive.Checked = product.IsActive;
        }

        // Formu yeni ürün girişine hazırlar.
        private void ClearProductForm()
        {
            dgvProducts.ClearSelection();
            dgvProducts.CurrentCell = null;

            txtProductName.Clear();
            cmbCategory.SelectedIndex = -1;

            numPurchasePrice.Value = 0;
            numSalePrice.Value = 0;
            numStockQuantity.Value = 0;
            numCriticalStockLevel.Value = 0;

            txtDescription.Clear();
            chkIsActive.Checked = true;

            txtProductName.Focus();
        }



        private void TxtSearch_TextChanged(
    object? sender,
    System.EventArgs e)
        {
            try
            {
                if (isLoadingFilters)
                {
                    return;
                }

                LoadProducts();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Ürün araması tamamlanamadı.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Ürün Arama",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void CmbCategoryFilter_SelectedIndexChanged(
    object? sender,
    System.EventArgs e)
        {
            if (isLoadingFilters)
            {
                return;
            }

            LoadProducts();
        }

        private void BtnClearFilters_Click(
            object? sender,
            System.EventArgs e)
        {
            isLoadingFilters = true;

            try
            {
                txtSearch.Clear();

                cmbCategoryFilter.SelectedIndex =
                    cmbCategoryFilter.Items.Count > 0 ? 0 : -1;
            }
            finally
            {
                isLoadingFilters = false;
            }

            LoadProducts();
            txtSearch.Focus();
        }
        private void DgvProducts_DataBindingComplete(
    object? sender,
    DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.DataBoundItem is not Product product)
                {
                    continue;
                }

                if (!product.IsActive)
                {
                    // Pasif ürünler: gri arka plan ve gri yazı.
                    row.DefaultCellStyle.BackColor =
                        Color.FromArgb(238, 238, 238);

                    row.DefaultCellStyle.ForeColor =
                        Color.FromArgb(110, 110, 110);

                    row.DefaultCellStyle.SelectionBackColor =
                        Color.FromArgb(210, 210, 210);

                    row.DefaultCellStyle.SelectionForeColor =
                        Color.FromArgb(65, 65, 65);
                }
                else
                {
                    // Aktif ürünler: mevcut pembe-beyaz görünüm.
                    row.DefaultCellStyle.BackColor =
                        row.Index % 2 == 0
                            ? Color.White
                            : Color.FromArgb(255, 247, 250);

                    row.DefaultCellStyle.ForeColor =
                        Color.FromArgb(65, 45, 55);

                    row.DefaultCellStyle.SelectionBackColor =
                        Color.FromArgb(239, 200, 215);

                    row.DefaultCellStyle.SelectionForeColor =
                        Color.FromArgb(65, 45, 55);
                }
            }
        }

        public ProductsControl()
        {
            Dock = DockStyle.Fill;
            Margin = new Padding(0);
            Padding = new Padding(20);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            lblTitle = new Label
            {
                Name = "lblTitle",
                Text = "Ürün Yönetimi",
                Dock = DockStyle.Top,
                Height = 60,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            lblProductName = new Label
            {
                Name = "lblProductName",
                Text = "Ürün Adı",
                Location = new Point(20, 100),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            txtProductName = new TextBox
            {
                Name = "txtProductName",
                Location = new Point(20, 130),
                Size = new Size(350, 30),
                MaxLength = 150,
                TabIndex = 0
            };

            Controls.Add(lblProductName);
            Controls.Add(txtProductName);

            lblCategory = new Label
            {
                Name = "lblCategory",
                Text = "Kategori",
                Location = new Point(390, 100),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            cmbCategory = new ComboBox
            {
                Name = "cmbCategory",
                Location = new Point(390, 130),
                Size = new Size(250, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "CategoryName",
                ValueMember = "CategoryID",
                TabIndex = 1
            };

            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);


            lblPurchasePrice = new Label
            {
                Name = "lblPurchasePrice",
                Text = "Alış Fiyatı (₺)",
                Location = new Point(20, 180),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            numPurchasePrice = new NumericUpDown
            {
                Name = "numPurchasePrice",
                Location = new Point(20, 210),
                Size = new Size(160, 30),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 9999999999999999.99m,
                Increment = 1.00m,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right,
                TabIndex = 2
            };

            Controls.Add(lblPurchasePrice);
            Controls.Add(numPurchasePrice);


            lblSalePrice = new Label
            {
                Name = "lblSalePrice",
                Text = "Satış Fiyatı (₺)",
                Location = new Point(200, 180),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            numSalePrice = new NumericUpDown
            {
                Name = "numSalePrice",
                Location = new Point(200, 210),
                Size = new Size(160, 30),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 9999999999999999.99m,
                Increment = 1.00m,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right,
                TabIndex = 3
            };

            Controls.Add(lblSalePrice);
            Controls.Add(numSalePrice);


            lblStockQuantity = new Label
            {
                Name = "lblStockQuantity",
                Text = "Stok Miktarı",
                Location = new Point(390, 180),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            numStockQuantity = new NumericUpDown
            {
                Name = "numStockQuantity",
                Location = new Point(390, 210),
                Size = new Size(160, 30),
                DecimalPlaces = 0,
                Minimum = 0,
                Maximum = int.MaxValue,
                Increment = 1,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right,
                TabIndex = 4
            };

            Controls.Add(lblStockQuantity);
            Controls.Add(numStockQuantity);


            lblCriticalStockLevel = new Label
            {
                Name = "lblCriticalStockLevel",
                Text = "Kritik Stok Seviyesi",
                Location = new Point(570, 180),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            numCriticalStockLevel = new NumericUpDown
            {
                Name = "numCriticalStockLevel",
                Location = new Point(570, 210),
                Size = new Size(160, 30),
                DecimalPlaces = 0,
                Minimum = 0,
                Maximum = int.MaxValue,
                Increment = 1,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right,
                TabIndex = 5
            };

            Controls.Add(lblCriticalStockLevel);
            Controls.Add(numCriticalStockLevel);


            lblDescription = new Label
            {
                Name = "lblDescription",
                Text = "Açıklama",
                Location = new Point(20, 260),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            txtDescription = new TextBox
            {
                Name = "txtDescription",
                Location = new Point(20, 290),
                Size = new Size(710, 90),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 500,
                TabIndex = 6
            };

            Controls.Add(lblDescription);
            Controls.Add(txtDescription);


            chkIsActive = new CheckBox
            {
                Name = "chkIsActive",
                Text = "Ürün Aktif",
                Location = new Point(20, 400),
                AutoSize = true,
                Checked = true,
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                TabIndex = 7
            };

            Controls.Add(chkIsActive);

            // 236 - Ürün ekleme butonu.
            btnAdd = new Button
            {
                Name = "btnAdd",
                Text = "Ekle",
                Location = new Point(20, 440),
                Size = new Size(110, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 8,
                UseVisualStyleBackColor = false
            };

            // 237 - Ürün güncelleme butonu.
            btnUpdate = new Button
            {
                Name = "btnUpdate",
                Text = "Güncelle",
                Location = new Point(140, 440),
                Size = new Size(110, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 9,
                UseVisualStyleBackColor = false
            };

            // 238 - Ürün silme veya pasifleştirme butonu.
            btnDelete = new Button
            {
                Name = "btnDelete",
                Text = "Sil / Pasifleştir",
                Location = new Point(260, 440),
                Size = new Size(160, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(160, 55, 75),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 10,
                UseVisualStyleBackColor = false
            };

            // 239 - Form temizleme butonu.
            btnClear = new Button
            {
                Name = "btnClear",
                Text = "Temizle",
                Location = new Point(430, 440),
                Size = new Size(110, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 11,
                UseVisualStyleBackColor = false
            };

            Button[] actionButtons =
            {
                btnAdd,
                btnUpdate,
                btnDelete,
                btnClear
            };

            foreach (Button button in actionButtons)
            {
                button.FlatAppearance.BorderSize = 0;

                button.FlatAppearance.MouseOverBackColor =
                    Color.FromArgb(239, 200, 215);

                button.FlatAppearance.MouseDownBackColor =
                    Color.FromArgb(228, 177, 197);

                Controls.Add(button);
            }


            // 241 - Ürün arama alanı.
            lblSearch = new Label
            {
                Name = "lblSearch",
                Text = "Ürün Ara",
                Location = new Point(20, 500),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            txtSearch = new TextBox
            {
                Name = "txtSearch",
                Location = new Point(20, 530),
                Size = new Size(350, 30),
                MaxLength = 150,
                PlaceholderText = "Ürün adı yazın...",
                TabIndex = 12
            };

            // 242 - Kategori filtreleme alanı.
            lblCategoryFilter = new Label
            {
                Name = "lblCategoryFilter",
                Text = "Kategoriye Göre Filtrele",
                Location = new Point(390, 500),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            cmbCategoryFilter = new ComboBox
            {
                Name = "cmbCategoryFilter",
                Location = new Point(390, 530),
                Size = new Size(250, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "CategoryName",
                ValueMember = "CategoryID",
                TabIndex = 13
            };

            // 240 - Ürün listeleme tablosu.
            dgvProducts = new DataGridView
            {
                Name = "dgvProducts",
                Location = new Point(20, 580),
                Size = new Size(710, 220),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                TabIndex = 14
            };

            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            txtSearch.TextChanged += TxtSearch_TextChanged;


            Controls.Add(lblCategoryFilter);
            Controls.Add(cmbCategoryFilter);
            cmbCategoryFilter.SelectedIndexChanged +=
    CmbCategoryFilter_SelectedIndexChanged;
            Controls.Add(dgvProducts);
            dgvProducts.DataBindingComplete +=
    DgvProducts_DataBindingComplete;

            Controls.Add(lblTitle);
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;

            btnClear.Click += (sender, e) => ClearProductForm();

            dgvProducts.SelectionChanged +=
                DgvProducts_SelectionChanged;





            InitializeProductLayout();
            ConfigureProductsGrid();
            LoadCategories();
            LoadProducts();
            ClearProductForm();
            isLoadingFilters = false;


        }
    }
}