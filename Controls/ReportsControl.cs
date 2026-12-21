using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using AI_Powered_StockFlow.Models;
using AI_Powered_StockFlow.Services;
using System.Data;






namespace AI_Powered_StockFlow.Controls
{
    public partial class ReportsControl : UserControl
    {








        private Label lblTitle = null!;
        private TableLayoutPanel reportsLayout = null!;
        private TableLayoutPanel filtersLayout = null!;
        private Panel pnlReportResults = null!;
        private Panel pnlReportSummary = null!;

        private Label lblReportType = null!;
        private ComboBox cmbReportType = null!;

        private Label lblStartDate = null!;
        private DateTimePicker dtpStartDate = null!;
        private Label lblEndDate = null!;
        private DateTimePicker dtpEndDate = null!;


        private Button btnGenerateReport = null!;

        private DataGridView dgvReportResults = null!;
        private Label lblTotalSales = null!;






        private void InitializeReportLayout()
        {
            SuspendLayout();

            reportsLayout = new TableLayoutPanel
            {
                Name = "reportsLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            reportsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            reportsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60F)
            );

            reportsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 96F)
            );

            reportsLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            reportsLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52F)
            );

            lblTitle = new Label
            {
                Name = "lblTitle",
                Text = "Raporlar",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            // Rapor türü, tarihler ve rapor oluşturma butonu.
            filtersLayout = new TableLayoutPanel
            {
                Name = "reportFiltersLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2,
                Margin = new Padding(0, 0, 0, 16),
                Padding = new Padding(0)
            };

            filtersLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 34F)
            );

            filtersLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33F)
            );

            filtersLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33F)
            );

            filtersLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 160F)
            );

            filtersLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F)
            );

            filtersLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            // Sonuç tablosu sonraki adımlarda buraya eklenecek.
            pnlReportResults = new Panel
            {
                Name = "pnlReportResults",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                BackColor = Color.White
            };

            // Toplam ve özet bilgileri burada gösterilecek.
            pnlReportSummary = new Panel
            {
                Name = "pnlReportSummary",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 8, 0, 0),
                BackColor = Color.FromArgb(248, 226, 233),
                Padding = new Padding(12, 0, 12, 0)
            };

            reportsLayout.Controls.Add(lblTitle, 0, 0);
            reportsLayout.Controls.Add(filtersLayout, 0, 1);
            reportsLayout.Controls.Add(pnlReportResults, 0, 2);
            reportsLayout.Controls.Add(pnlReportSummary, 0, 3);

            Controls.Add(reportsLayout);

            ResumeLayout(true);
        }

        private void BtnGenerateReport_Click(
    object? sender,
    System.EventArgs e)
        {

            if (cmbReportType.SelectedIndex == 2)
            {
                ShowCriticalStockReport();
                return;
            }






            if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
            {
                MessageBox.Show(
                    "Bitiş tarihi başlangıç tarihinden önce olamaz.\n\n" +
                    "Lütfen tarih aralığını düzeltin.",
                    "Geçersiz Tarih Aralığı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                dtpEndDate.Focus();
                return;
            }


            if (cmbReportType.SelectedIndex == 1)
            {
                ShowBestSellingReport();
                return;
            }


            if (cmbReportType.SelectedIndex != 0)
            {
                MessageBox.Show(
                    "Lütfen Tarih Aralığı Satışları raporunu seçin.",
                    "Rapor Türü",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            dgvReportResults.DataSource = null;
            lblTotalSales.Text = "Toplam Satış: —";

            try
            {
                ReportService service = new ReportService();

                List<Sale> sales = service.GetSalesByDateRange(
                    dtpStartDate.Value.Date,
                    dtpEndDate.Value.Date
                );

                dgvReportResults.DataSource = sales;
                decimal totalSales = 0;

                foreach (Sale sale in sales)
                {
                    totalSales += sale.TotalAmount;
                }

                var culture =
                    System.Globalization.CultureInfo.GetCultureInfo(
                        "tr-TR"
                    );

                int saleCount = sales.Count;

                lblTotalSales.Text =
                    "Toplam Satış: " +
                    totalSales.ToString("C2", culture) +
                    "   |   Satış İşlemi: " +
                    saleCount.ToString("N0", culture);

                dgvReportResults.Columns["SaleID"].HeaderText =
                    "Satış No";

                dgvReportResults.Columns["SaleDate"].HeaderText =
                    "Satış Tarihi";

                dgvReportResults.Columns["SaleDate"]
                    .DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

                dgvReportResults.Columns["TotalAmount"].HeaderText =
                    "Toplam Tutar";

                dgvReportResults.Columns["TotalAmount"]
                    .DefaultCellStyle.Format = "C2";

                dgvReportResults.Columns["TotalAmount"]
                    .DefaultCellStyle.FormatProvider =
                        System.Globalization.CultureInfo
                            .GetCultureInfo("tr-TR");

                dgvReportResults.Columns["TotalAmount"]
                    .DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;

                dgvReportResults.ClearSelection();
                dgvReportResults.CurrentCell = null;
                NotifyIfReportEmpty();
            }
            catch (System.ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Geçersiz Rapor Bilgisi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Rapor oluşturulamadı.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Raporlar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void ShowBestSellingReport()
        {
            dgvReportResults.DataSource = null;
            dgvReportResults.Columns.Clear();
            lblTotalSales.Text = "Toplam Satış: —";

            try
            {
                ReportService service = new ReportService();

                DataTable report = service.GetBestSellingProducts(
                    dtpStartDate.Value.Date,
                    dtpEndDate.Value.Date
                );

                dgvReportResults.DataSource = report;

                var culture =
                    System.Globalization.CultureInfo.GetCultureInfo(
                        "tr-TR"
                    );

                dgvReportResults.Columns["ProductID"].Visible = false;

                dgvReportResults.Columns["ProductName"].HeaderText =
                    "Ürün Adı";

                dgvReportResults.Columns["TotalQuantity"].HeaderText =
                    "Toplam Satılan Adet";

                dgvReportResults.Columns["TotalQuantity"]
                    .DefaultCellStyle.Format = "N0";

                dgvReportResults.Columns["TotalQuantity"]
                    .DefaultCellStyle.FormatProvider = culture;

                dgvReportResults.Columns["TotalQuantity"]
                    .DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;

                dgvReportResults.Columns["TotalSales"].HeaderText =
                    "Toplam Satış Tutarı";

                dgvReportResults.Columns["TotalSales"]
                    .DefaultCellStyle.Format = "C2";

                dgvReportResults.Columns["TotalSales"]
                    .DefaultCellStyle.FormatProvider = culture;

                dgvReportResults.Columns["TotalSales"]
                    .DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;

                decimal totalSales = 0;

                foreach (DataRow row in report.Rows)
                {
                    totalSales += System.Convert.ToDecimal(
                        row["TotalSales"]
                    );
                }

                lblTotalSales.Text =
                    "Toplam Satış: " +
                    totalSales.ToString("C2", culture) +
                    "   |   Ürün Çeşidi: " +
                    report.Rows.Count.ToString("N0", culture);

                dgvReportResults.ClearSelection();
                dgvReportResults.CurrentCell = null;
                NotifyIfReportEmpty();
            }
            catch (System.ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Geçersiz Rapor Bilgisi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                dgvReportResults.DataSource = null;
                dgvReportResults.Columns.Clear();
                lblTotalSales.Text = "Toplam Satış: —";

                MessageBox.Show(
                    "En çok satılan ürünler raporu oluşturulamadı.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Raporlar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void ShowCriticalStockReport()
        {
            dgvReportResults.DataSource = null;
            dgvReportResults.Columns.Clear();
            lblTotalSales.Text = "Kritik Stoktaki Ürün: —";

            try
            {
                ReportService service = new ReportService();

                DataTable report = service.GetCriticalStockReport();

                dgvReportResults.DataSource = report;

                var culture =
                    System.Globalization.CultureInfo.GetCultureInfo(
                        "tr-TR"
                    );

                dgvReportResults.Columns["ProductID"].Visible = false;

                dgvReportResults.Columns["ProductName"].HeaderText =
                    "Ürün Adı";

                dgvReportResults.Columns["CategoryName"].HeaderText =
                    "Kategori";

                dgvReportResults.Columns["StockQuantity"].HeaderText =
                    "Mevcut Stok";

                dgvReportResults.Columns["CriticalStockLevel"].HeaderText =
                    "Kritik Stok Seviyesi";

                dgvReportResults.Columns["StockQuantity"]
                    .DefaultCellStyle.Format = "N0";

                dgvReportResults.Columns["StockQuantity"]
                    .DefaultCellStyle.FormatProvider = culture;

                dgvReportResults.Columns["StockQuantity"]
                    .DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;

                dgvReportResults.Columns["CriticalStockLevel"]
                    .DefaultCellStyle.Format = "N0";

                dgvReportResults.Columns["CriticalStockLevel"]
                    .DefaultCellStyle.FormatProvider = culture;

                dgvReportResults.Columns["CriticalStockLevel"]
                    .DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;

                lblTotalSales.Text =
                    "Kritik Stoktaki Ürün: " +
                    report.Rows.Count.ToString("N0", culture);

                dgvReportResults.ClearSelection();
                dgvReportResults.CurrentCell = null;
                NotifyIfReportEmpty();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                dgvReportResults.DataSource = null;
                dgvReportResults.Columns.Clear();
                lblTotalSales.Text = "Kritik Stoktaki Ürün: —";

                MessageBox.Show(
                    "Kritik stok raporu oluşturulamadı.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Raporlar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ReportFilters_Changed(
    object? sender,
    System.EventArgs e)
        {
            UpdateReportSelection();
        }

        private void UpdateReportSelection()
        {
            bool usesDates =
                cmbReportType.SelectedIndex == 0 ||
                cmbReportType.SelectedIndex == 1;

            dtpStartDate.Enabled = usesDates;
            dtpEndDate.Enabled = usesDates;

            lblStartDate.Enabled = usesDates;
            lblEndDate.Enabled = usesDates;

            btnGenerateReport.Enabled =
                cmbReportType.SelectedIndex >= 0 &&
                cmbReportType.SelectedIndex <= 2;

            // Önceki raporun sonuçlarını yeni seçimle karıştırma.
            dgvReportResults.DataSource = null;
            dgvReportResults.Columns.Clear();

            lblTotalSales.Text = cmbReportType.SelectedIndex switch
            {
                0 => "Tarih aralığı seçip Rapor Oluştur'a basın.",

                1 => "Seçilen dönemde en çok satılan ürünler listelenecek.",

                2 => "Güncel stoklar raporlanır; tarih aralığı kullanılmaz.",

                _ => "Lütfen bir rapor türü seçin."
            };
        }

        private void NotifyIfReportEmpty()
        {
            if (dgvReportResults.DataSource == null ||
                dgvReportResults.Rows.Count > 0)
            {
                return;
            }

            string message = cmbReportType.SelectedIndex switch
            {
                0 => "Seçilen tarih aralığında satış kaydı bulunamadı.",

                1 => "Seçilen tarih aralığında satılan ürün bulunamadı.",

                2 => "Kritik stok seviyesinde veya altında aktif ürün bulunmuyor.",

                _ => "Rapor için kayıt bulunamadı."
            };

            MessageBox.Show(
                message,
                "StockFlow - Rapor Sonucu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }











        public ReportsControl()
        {
            Dock = DockStyle.Fill;
            Margin = new Padding(0);
            Padding = new Padding(20);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            InitializeReportLayout();
            dgvReportResults = new DataGridView
            {
                Name = "dgvReportResults",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = true,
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
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode =
        DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                TabIndex = 4
            };

            dgvReportResults.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 226, 233),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };

            dgvReportResults.DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(65, 45, 55),
                    SelectionBackColor = Color.FromArgb(239, 200, 215),
                    SelectionForeColor = Color.FromArgb(65, 45, 55)
                };

            dgvReportResults.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(255, 247, 250);

            dgvReportResults.RowTemplate.Height = 32;

            pnlReportResults.Controls.Add(dgvReportResults);
            lblTotalSales = new Label
            {
                Name = "lblTotalSales",
                Text = "Toplam Satış: —",
                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Margin = new Padding(0)
            };

            pnlReportSummary.Controls.Add(lblTotalSales);
            lblReportType = new Label
            {
                Name = "lblReportType",
                Text = "Rapor Türü",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0, 0, 12, 0)
            };

            cmbReportType = new ComboBox
            {
                Name = "cmbReportType",
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                DropDownWidth = 260,
                Margin = new Padding(0, 4, 12, 0),
                TabIndex = 0
            };

            cmbReportType.Items.AddRange(new object[]
            {
                "Tarih Aralığı Satışları",
                "En Çok Satılanlar",
                "Kritik Stok"
            });

            cmbReportType.SelectedIndex = 0;

            filtersLayout.Controls.Add(lblReportType, 0, 0);
            filtersLayout.Controls.Add(cmbReportType, 0, 1);
            lblStartDate = new Label
            {
                Name = "lblStartDate",
                Text = "Başlangıç Tarihi",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0, 0, 12, 0)
            };

            dtpStartDate = new DateTimePicker
            {
                Name = "dtpStartDate",
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy",
                Value = new System.DateTime(
                    System.DateTime.Today.Year,
                    System.DateTime.Today.Month,
                    1
                ),
                Margin = new Padding(0, 4, 12, 0),
                TabIndex = 1
            };

            filtersLayout.Controls.Add(lblStartDate, 1, 0);
            filtersLayout.Controls.Add(dtpStartDate, 1, 1);

            lblEndDate = new Label
            {
                Name = "lblEndDate",
                Text = "Bitiş Tarihi",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0, 0, 12, 0)
            };

            dtpEndDate = new DateTimePicker
            {
                Name = "dtpEndDate",
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy",
                Value = System.DateTime.Today,
                Margin = new Padding(0, 4, 12, 0),
                TabIndex = 2
            };

            filtersLayout.Controls.Add(lblEndDate, 2, 0);
            filtersLayout.Controls.Add(dtpEndDate, 2, 1);
            btnGenerateReport = new Button
            {
                Name = "btnGenerateReport",
                Text = "Rapor Oluştur",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 0, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 3,
                UseVisualStyleBackColor = false
            };

            btnGenerateReport.FlatAppearance.BorderSize = 0;

            btnGenerateReport.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(239, 200, 215);

            btnGenerateReport.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(228, 177, 197);

            filtersLayout.Controls.Add(btnGenerateReport, 3, 1);
            cmbReportType.SelectedIndexChanged += ReportFilters_Changed;
            dtpStartDate.ValueChanged += ReportFilters_Changed;
            dtpEndDate.ValueChanged += ReportFilters_Changed;

            UpdateReportSelection();
            btnGenerateReport.Click += BtnGenerateReport_Click;








        }
    }
}