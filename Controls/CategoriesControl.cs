using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using AI_Powered_StockFlow.Models;
using AI_Powered_StockFlow.Repositories;





namespace AI_Powered_StockFlow.Controls
{
    public partial class CategoriesControl : UserControl
    {



        private Label lblTitle = null!;
        private Label lblCategoryName = null!;
        private TextBox txtCategoryName = null!;

        private Label lblDescription = null!;
        private TextBox txtDescription = null!;

        private Button btnAdd = null!;
        private Button btnUpdate = null!;

        private Button btnDelete = null!;
        private Button btnClear = null!;
        private DataGridView dgvCategories = null!;

        private int selectedCategoryId = 0;







        private void InitializeCategoryLayout()
        {
            SuspendLayout();

            TableLayoutPanel categoryLayout = new TableLayoutPanel
            {
                Name = "categoryLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            categoryLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            // Başlık.
            categoryLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60F)
            );

            // Kategori adı ve açıklama.
            categoryLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 170F)
            );

            // İşlem butonları.
            categoryLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 64F)
            );

            // Kategori tablosu kalan alanı doldursun.
            categoryLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            TableLayoutPanel fieldsLayout = new TableLayoutPanel
            {
                Name = "fieldsLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0, 0, 0, 16),
                Padding = new Padding(0)
            };

            fieldsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 130F)
            );

            fieldsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            fieldsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40F)
            );

            fieldsLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            lblCategoryName.AutoSize = false;
            lblCategoryName.Dock = DockStyle.Fill;
            lblCategoryName.TextAlign = ContentAlignment.MiddleLeft;
            lblCategoryName.Margin = new Padding(0, 0, 12, 8);

            txtCategoryName.Dock = DockStyle.Fill;
            txtCategoryName.Margin = new Padding(0, 4, 0, 8);

            lblDescription.AutoSize = false;
            lblDescription.Dock = DockStyle.Fill;
            lblDescription.TextAlign = ContentAlignment.TopLeft;
            lblDescription.Margin = new Padding(0, 4, 12, 0);

            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Margin = new Padding(0);

            fieldsLayout.Controls.Add(lblCategoryName, 0, 0);
            fieldsLayout.Controls.Add(txtCategoryName, 1, 0);
            fieldsLayout.Controls.Add(lblDescription, 0, 1);
            fieldsLayout.Controls.Add(txtDescription, 1, 1);

            FlowLayoutPanel buttonsLayout = new FlowLayoutPanel
            {
                Name = "buttonsLayout",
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
                button.Size = new Size(110, 40);
                button.Margin = new Padding(0, 0, 10, 0);
                buttonsLayout.Controls.Add(button);
            }

            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Margin = new Padding(0);

            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.Margin = new Padding(0);

            categoryLayout.Controls.Add(lblTitle, 0, 0);
            categoryLayout.Controls.Add(fieldsLayout, 0, 1);
            categoryLayout.Controls.Add(buttonsLayout, 0, 2);
            categoryLayout.Controls.Add(dgvCategories, 0, 3);

            Controls.Add(categoryLayout);

            ResumeLayout(true);
        }




        private List<Category> GetCategories()
        {
            CategoryRepository repository = new CategoryRepository();

            return repository.GetAll();
        }




        private void LoadCategories()
        {
            try
            {
                dgvCategories.DataSource = GetCategories();

                dgvCategories.ClearSelection();
                dgvCategories.CurrentCell = null;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Kategoriler yüklenemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Kategoriler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }




        private void BtnAdd_Click(object? sender, System.EventArgs e)
        {
            string categoryName = txtCategoryName.Text.Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                MessageBox.Show(
                    "Lütfen kategori adını girin.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCategoryName.Focus();
                return;
            }

            try
            {
                Category category = new Category
                {
                    CategoryName = categoryName,
                    Description = txtDescription.Text.Trim()
                };

                CategoryRepository repository = new CategoryRepository();

                repository.Add(category);

                MessageBox.Show(
                    "Kategori başarıyla eklendi.",
                    "StockFlow - Kategoriler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadCategories();

                selectedCategoryId = 0;
                txtCategoryName.Clear();
                txtDescription.Clear();
                txtCategoryName.Focus();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Kategori kaydedilemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Kategoriler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }






        private void DgvCategories_SelectionChanged(
    object? sender,
    System.EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                selectedCategoryId = 0;
                txtCategoryName.Clear();
                txtDescription.Clear();
                return;
            }

            if (dgvCategories.SelectedRows[0].DataBoundItem
                is Category category)
            {
                selectedCategoryId = category.CategoryID;

                txtCategoryName.Text = category.CategoryName;

                txtDescription.Text =
                    category.Description ?? string.Empty;
            }
        }




        private void BtnUpdate_Click(object? sender, System.EventArgs e)
        {
            if (selectedCategoryId <= 0)
            {
                MessageBox.Show(
                    "Lütfen güncellemek istediğiniz kategoriyi tablodan seçin.",
                    "Kategori Seçilmedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string categoryName = txtCategoryName.Text.Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                MessageBox.Show(
                    "Lütfen kategori adını girin.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCategoryName.Focus();
                return;
            }

            try
            {
                Category category = new Category
                {
                    CategoryID = selectedCategoryId,
                    CategoryName = categoryName,
                    Description = txtDescription.Text.Trim()
                };

                CategoryRepository repository = new CategoryRepository();

                bool updated = repository.Update(category);

                if (!updated)
                {
                    MessageBox.Show(
                        "Kategori bulunamadı. Liste yenilenecek.",
                        "StockFlow - Kategoriler",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    LoadCategories();
                    return;
                }

                MessageBox.Show(
                    "Kategori başarıyla güncellendi.",
                    "StockFlow - Kategoriler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadCategories();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Kategori güncellenemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Kategoriler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }




        private void BtnDelete_Click(object? sender, System.EventArgs e)
        {
            if (selectedCategoryId <= 0)
            {
                MessageBox.Show(
                    "Lütfen silmek istediğiniz kategoriyi tablodan seçin.",
                    "Kategori Seçilmedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                $"\"{txtCategoryName.Text}\" kategorisini " +
                "silmek istediğinize emin misiniz?",
                "Kategori Silme Onayı",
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
                CategoryRepository repository = new CategoryRepository();

                if (repository.HasProducts(selectedCategoryId))
                {
                    MessageBox.Show(
                        "Bu kategoriye bağlı ürünler bulunduğu için " +
                        "kategori silinemez.\n\n" +
                        "Önce ilgili ürünleri başka bir kategoriye taşıyın.",
                        "Kategori Silinemedi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                bool deleted = repository.Delete(selectedCategoryId);

                if (!deleted)
                {
                    MessageBox.Show(
                        "Kategori silinemedi. Kayıt daha önce kaldırılmış " +
                        "veya kategoriye yeni bir ürün bağlanmış olabilir.\n\n" +
                        "Liste yenilenecek.",
                        "StockFlow - Kategoriler",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    LoadCategories();
                    return;
                }

                MessageBox.Show(
                    "Kategori başarıyla silindi.",
                    "StockFlow - Kategoriler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadCategories();
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
                when (ex.Number == 547)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Kategoriye bağlı kayıtlar bulunduğu için " +
                    "kategori silinemedi.",
                    "Kategori Silinemedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Kategori silinemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Kategoriler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }




        private void BtnClear_Click(object? sender, System.EventArgs e)
        {
            dgvCategories.ClearSelection();
            dgvCategories.CurrentCell = null;

            selectedCategoryId = 0;

            txtCategoryName.Clear();
            txtDescription.Clear();

            txtCategoryName.Focus();
        }

        public CategoriesControl()
        {
            Dock = DockStyle.Fill;
            Margin = new Padding(0);
            Padding = new Padding(20);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            lblTitle = new Label
            {
                Name = "lblTitle",
                Text = "Kategori Yönetimi",
                Dock = DockStyle.Top,
                Height = 60,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };


            lblCategoryName = new Label
            {
                Name = "lblCategoryName",
                Text = "Kategori Adı",
                Location = new Point(20, 100),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            txtCategoryName = new TextBox
            {
                Name = "txtCategoryName",
                Location = new Point(20, 130),
                Size = new Size(350, 30),
                MaxLength = 100,
                TabIndex = 0
            };

            Controls.Add(lblCategoryName);
            Controls.Add(txtCategoryName);



            lblDescription = new Label
            {
                Name = "lblDescription",
                Text = "Açıklama",
                Location = new Point(20, 180),
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            txtDescription = new TextBox
            {
                Name = "txtDescription",
                Location = new Point(20, 210),
                Size = new Size(350, 100),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 500,
                TabIndex = 1
            };

            Controls.Add(lblDescription);
            Controls.Add(txtDescription);



            btnAdd = new Button
            {
                Name = "btnAdd",
                Text = "Ekle",
                Location = new Point(20, 330),
                Size = new Size(110, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 2,
                UseVisualStyleBackColor = false
            };

            btnAdd.FlatAppearance.BorderSize = 0;

            btnAdd.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(239, 200, 215);

            btnAdd.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(228, 177, 197);

            Controls.Add(btnAdd);

            btnAdd.Click += BtnAdd_Click;



            btnUpdate = new Button
            {
                Name = "btnUpdate",
                Text = "Güncelle",
                Location = new Point(140, 330),
                Size = new Size(110, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 3,
                UseVisualStyleBackColor = false
            };

            btnUpdate.FlatAppearance.BorderSize = 0;

            btnUpdate.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(239, 200, 215);

            btnUpdate.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(228, 177, 197);

            Controls.Add(btnUpdate);
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button
            {
                Name = "btnDelete",
                Text = "Sil",
                Location = new Point(260, 330),
                Size = new Size(110, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(160, 55, 75),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 4,
                UseVisualStyleBackColor = false
            };

            btnDelete.FlatAppearance.BorderSize = 0;

            btnDelete.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(239, 200, 215);

            btnDelete.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(228, 177, 197);

            Controls.Add(btnDelete);
            btnDelete.Click += BtnDelete_Click;


            btnClear = new Button
            {
                Name = "btnClear",
                Text = "Temizle",
                Location = new Point(380, 330),
                Size = new Size(110, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 5,
                UseVisualStyleBackColor = false
            };

            btnClear.FlatAppearance.BorderSize = 0;

            btnClear.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(239, 200, 215);

            btnClear.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(228, 177, 197);

            Controls.Add(btnClear);
            btnClear.Click += BtnClear_Click;
            dgvCategories = new DataGridView
            {
                Name = "dgvCategories",
                Location = new Point(20, 390),
                Size = new Size(700, 200),
                Anchor = AnchorStyles.Top |
             AnchorStyles.Bottom |
             AnchorStyles.Left |
             AnchorStyles.Right,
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
                TabIndex = 6
            };


            dgvCategories.Columns.AddRange(
    new DataGridViewColumn[]
    {
                    new DataGridViewTextBoxColumn
                    {
                        Name = "colCategoryID",
                        HeaderText = "Kategori No",
                        DataPropertyName = "CategoryID",
                        FillWeight = 15,
                        MinimumWidth = 90
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colCategoryName",
                        HeaderText = "Kategori Adı",
                        DataPropertyName = "CategoryName",
                        FillWeight = 30,
                        MinimumWidth = 150
                    },

                    new DataGridViewTextBoxColumn
                    {
                        Name = "colDescription",
                        HeaderText = "Açıklama",
                        DataPropertyName = "Description",
                        FillWeight = 55,
                        MinimumWidth = 200
                    }
    }
);

            dgvCategories.EnableHeadersVisualStyles = false;

            dgvCategories.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 226, 233),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    SelectionBackColor = Color.FromArgb(248, 226, 233),
                    SelectionForeColor = Color.FromArgb(65, 45, 55)
                };

            dgvCategories.ColumnHeadersHeight = 40;
            dgvCategories.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvCategories.DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                    SelectionBackColor = Color.FromArgb(239, 200, 215),
                    SelectionForeColor = Color.FromArgb(65, 45, 55)
                };

            dgvCategories.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(255, 247, 250);

            dgvCategories.RowTemplate.Height = 32;

            Controls.Add(dgvCategories);

            dgvCategories.SelectionChanged +=
    DgvCategories_SelectionChanged;




            Controls.Add(lblTitle);
            InitializeCategoryLayout();
            LoadCategories();

        }
    }
}