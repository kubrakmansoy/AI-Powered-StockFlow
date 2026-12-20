using System.Drawing;
using System.Windows.Forms;
using System;
using System.Globalization;
using AI_Powered_StockFlow.Services;



namespace AI_Powered_StockFlow.Controls
{
    public partial class DashboardControl : UserControl
    {

        private TableLayoutPanel dashboardLayout = null!;

        private TableLayoutPanel cardsLayout = null!;

        private Panel pnlTotalProducts = null!;
        private Panel pnlTotalCategories = null!;
        private Panel pnlCriticalStock = null!;
        private Panel pnlDailySales = null!;

        private Label lblTotalProductsTitle = null!;
        private Label lblTotalProductsValue = null!;

        private Label lblTotalCategoriesTitle = null!;
        private Label lblTotalCategoriesValue = null!;

        private Label lblCriticalStockTitle = null!;
        private Label lblCriticalStockValue = null!;

        private Label lblDailySalesCountTitle = null!;
        private Label lblDailySalesCountValue = null!;

        private Panel pnlDailySalesAmount = null!;
        private Label lblDailySalesAmountTitle = null!;
        private Label lblDailySalesAmountValue = null!;


        public void RefreshDashboardData()
        {
            try
            {
                DashboardService service = new DashboardService();

                // Önce bütün değerleri getir.
                int activeProductCount =
                    service.GetActiveProductCount();

                int categoryCount =
                    service.GetCategoryCount();

                int criticalStockCount =
                    service.GetCriticalStockProductCount();

                int dailySalesCount =
                    service.GetDailySalesCount();

                decimal dailySalesTotal =
                    service.GetDailySalesTotal();

                CultureInfo culture =
                    CultureInfo.GetCultureInfo("tr-TR");

                // 192 - Toplam aktif ürün.
                lblTotalProductsValue.Text =
                    activeProductCount.ToString("N0", culture);

                // 193 - Kategori sayısı.
                lblTotalCategoriesValue.Text =
                    categoryCount.ToString("N0", culture);

                // 194 - Kritik stoktaki ürün sayısı.
                lblCriticalStockValue.Text =
                    criticalStockCount.ToString("N0", culture);

                // 195 - Günlük satış işlemi sayısı.
                lblDailySalesCountValue.Text =
                    dailySalesCount.ToString("N0", culture);

                // 196 - Günlük satış tutarı.
                lblDailySalesAmountValue.Text =
                    dailySalesTotal.ToString("C2", culture);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                lblTotalProductsValue.Text = "—";
                lblTotalCategoriesValue.Text = "—";
                lblCriticalStockValue.Text = "—";
                lblDailySalesCountValue.Text = "—";
                lblDailySalesAmountValue.Text = "—";

                MessageBox.Show(
                    "Dashboard bilgileri yüklenemedi.\n\n" +
                    "Veritabanı bağlantısını kontrol edip tekrar deneyin.",
                    "StockFlow - Dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        public DashboardControl()
        {
            Dock = DockStyle.Fill;
            Margin = new Padding(0);
            Padding = new Padding(20);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dashboardLayout = new TableLayoutPanel
            {
                Name = "dashboardLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            dashboardLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            // Üst bölüm: Dashboard başlığı.
            dashboardLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60F)
            );

            // Alt bölüm: Dashboard içeriği.
            dashboardLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );



            // Dört bilgi kartı için 2 sütun ve 2 satır.
            cardsLayout = new TableLayoutPanel
            {
                Name = "cardsLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            cardsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F)
            );

            cardsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F)
            );

            cardsLayout.RowStyles.Add(
    new RowStyle(SizeType.Percent, 33.33F)
);

            cardsLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 33.33F)
            );

            cardsLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 33.34F)
            );

            pnlTotalProducts = new Panel
            {
                Name = "pnlTotalProducts",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 226, 233),
                Margin = new Padding(0, 0, 8, 8),
                Padding = new Padding(20)
            };

            pnlTotalCategories = new Panel
            {
                Name = "pnlTotalCategories",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 226, 233),
                Margin = new Padding(8, 0, 0, 8),
                Padding = new Padding(20)
            };

            pnlCriticalStock = new Panel
            {
                Name = "pnlCriticalStock",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 226, 233),
                Margin = new Padding(0, 8, 8, 0),
                Padding = new Padding(20)
            };

            pnlDailySales = new Panel
            {
                Name = "pnlDailySales",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 226, 233),
                Margin = new Padding(8, 8, 0, 0),
                Padding = new Padding(20)
            };


            // Toplam aktif ürün kartının başlığı.
            lblTotalProductsTitle = new Label
            {
                Name = "lblTotalProductsTitle",
                Text = "Toplam Aktif Ürün",
                Dock = DockStyle.Top,
                Height = 40,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            // Ürün sayısı daha sonra veritabanından yüklenecek.
            lblTotalProductsValue = new Label
            {
                Name = "lblTotalProductsValue",
                Text = "—",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            pnlTotalProducts.Controls.Add(lblTotalProductsValue);
            pnlTotalProducts.Controls.Add(lblTotalProductsTitle);
            cardsLayout.Controls.Add(pnlTotalProducts, 0, 0);


            // Toplam kategori kartının başlığı.
            lblTotalCategoriesTitle = new Label
            {
                Name = "lblTotalCategoriesTitle",
                Text = "Toplam Kategori",
                Dock = DockStyle.Top,
                Height = 40,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            // Kategori sayısı daha sonra veritabanından yüklenecek.
            lblTotalCategoriesValue = new Label
            {
                Name = "lblTotalCategoriesValue",
                Text = "—",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            pnlTotalCategories.Controls.Add(lblTotalCategoriesValue);
            pnlTotalCategories.Controls.Add(lblTotalCategoriesTitle);
            cardsLayout.Controls.Add(pnlTotalCategories, 1, 0);


            // Kritik stok kartının başlığı.
            lblCriticalStockTitle = new Label
            {
                Name = "lblCriticalStockTitle",
                Text = "Kritik Stoktaki Ürünler",
                Dock = DockStyle.Top,
                Height = 40,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            // Kritik stoktaki ürün sayısı daha sonra yüklenecek.
            lblCriticalStockValue = new Label
            {
                Name = "lblCriticalStockValue",
                Text = "—",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = Color.FromArgb(160, 55, 75),
                Margin = new Padding(0)
            };

            pnlCriticalStock.Controls.Add(lblCriticalStockValue);
            pnlCriticalStock.Controls.Add(lblCriticalStockTitle);
            cardsLayout.Controls.Add(pnlCriticalStock, 0, 1);


            // Günlük satış sayısı kartının başlığı.
            lblDailySalesCountTitle = new Label
            {
                Name = "lblDailySalesCountTitle",
                Text = "Günlük Satış Sayısı",
                Dock = DockStyle.Top,
                Height = 40,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            // Bugünkü satış işlemi sayısı daha sonra yüklenecek.
            lblDailySalesCountValue = new Label
            {
                Name = "lblDailySalesCountValue",
                Text = "—",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            pnlDailySales.Controls.Add(lblDailySalesCountValue);
            pnlDailySales.Controls.Add(lblDailySalesCountTitle);
            cardsLayout.Controls.Add(pnlDailySales, 1, 1);




            // Günlük satış tutarı için beşinci kart.
            pnlDailySalesAmount = new Panel
            {
                Name = "pnlDailySalesAmount",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 226, 233),
                Margin = new Padding(0, 16, 0, 0),
                Padding = new Padding(20)
            };

            lblDailySalesAmountTitle = new Label
            {
                Name = "lblDailySalesAmountTitle",
                Text = "Günlük Satış Tutarı",
                Dock = DockStyle.Top,
                Height = 40,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            lblDailySalesAmountValue = new Label
            {
                Name = "lblDailySalesAmountValue",
                Text = "—",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            pnlDailySalesAmount.Controls.Add(
                lblDailySalesAmountValue
            );

            pnlDailySalesAmount.Controls.Add(
                lblDailySalesAmountTitle
            );

            // Son satırda iki sütun boyunca uzansın.
            cardsLayout.Controls.Add(pnlDailySalesAmount, 0, 2);
            cardsLayout.SetColumnSpan(pnlDailySalesAmount, 2);




            // Beş kartın başlıklarını aynı biçime getir.
            Label[] cardTitles =
            {
                lblTotalProductsTitle,
                lblTotalCategoriesTitle,
                lblCriticalStockTitle,
                lblDailySalesCountTitle,
                lblDailySalesAmountTitle
            };

            foreach (Label title in cardTitles)
            {
                title.Font = new Font(
                    "Segoe UI", 11F, FontStyle.Bold
                );

                title.ForeColor = Color.FromArgb(65, 45, 55);
                title.TextAlign = ContentAlignment.MiddleLeft;
                title.Height = 36;
                title.AutoEllipsis = true;
            }

            // Beş kartın değer alanlarını aynı biçime getir.
            Label[] cardValues =
            {
                lblTotalProductsValue,
                lblTotalCategoriesValue,
                lblCriticalStockValue,
                lblDailySalesCountValue,
                lblDailySalesAmountValue
            };

            foreach (Label value in cardValues)
            {
                value.Font = new Font(
                    "Segoe UI", 28F, FontStyle.Bold
                );

                value.TextAlign = ContentAlignment.MiddleLeft;
                value.AutoEllipsis = true;
            }

            dashboardLayout.Controls.Add(cardsLayout, 0, 1);


            Controls.Add(dashboardLayout);
            RefreshDashboardData();
        }
    }
}