using System.Drawing;
using System.Windows.Forms;

namespace AI_Powered_StockFlow
{
    public partial class MainForm
    {
        private TableLayoutPanel mainLayout = null!;

        private Panel pnlNavigation = null!;
        private Panel pnlHeader = null!;
        private Panel pnlContent = null!;

        private Label lblPageTitle = null!;

        private Button btnDashboard = null!;
        private Button btnProducts = null!;
        private Button btnCategories = null!;
        private Button btnSales = null!;
        private Button btnReports = null!;
        private Button btnAIStockAssistant = null!;

        private void InitializeMainLayout()
        {
            SuspendLayout();

            Text = "StockFlow";

            mainLayout = new TableLayoutPanel
            {
                Name = "mainLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.WhiteSmoke
            };

            mainLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 220F)
            );

            mainLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 72F)
            );

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            pnlNavigation = new Panel
            {
                Name = "pnlNavigation",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                BackColor = Color.FromArgb(248, 226, 233)
            };

            FlowLayoutPanel navigationButtons = new FlowLayoutPanel
            {
                Name = "navigationButtons",
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(12, 20, 12, 12),
                Margin = new Padding(0)
            };

            btnDashboard = CreateNavigationButton(
                "btnDashboard", "Dashboard", 0
            );

            btnProducts = CreateNavigationButton(
                "btnProducts", "Products", 1
            );

            btnCategories = CreateNavigationButton(
                "btnCategories", "Categories", 2
            );

            btnSales = CreateNavigationButton(
                "btnSales", "Sales", 3
            );

            btnReports = CreateNavigationButton(
                "btnReports", "Reports", 4
            );

            btnAIStockAssistant = CreateNavigationButton(
                "btnAIStockAssistant", "Yerel Stok Asistanı", 5
            );

            navigationButtons.Controls.AddRange(new Control[]
            {
                btnDashboard,
                btnProducts,
                btnCategories,
                btnSales,
                btnReports,
                btnAIStockAssistant
            });

            pnlNavigation.Controls.Add(navigationButtons);

            pnlHeader = new Panel
            {
                Name = "pnlHeader",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(24, 0, 16, 0),
                BackColor = Color.White
            };

            lblPageTitle = new Label
            {
                Name = "lblPageTitle",
                Text = "StockFlow",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55)
            };

            pnlHeader.Controls.Add(lblPageTitle);

            pnlContent = new Panel
            {
                Name = "pnlContent",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(20),
                BackColor = Color.WhiteSmoke
            };

            mainLayout.Controls.Add(pnlNavigation, 0, 0);
            mainLayout.SetRowSpan(pnlNavigation, 2);

            mainLayout.Controls.Add(pnlHeader, 1, 0);
            mainLayout.Controls.Add(pnlContent, 1, 1);

            Controls.Add(mainLayout);









            btnReports.Click += (sender, e) =>
            {
                UserControl reports = new UserControl
                {
                    BackColor = Color.White
                };

                Label reportsTitle = new Label
                {
                    Text = "Reports",
                    Dock = DockStyle.Top,
                    Height = 60,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Padding = new Padding(20, 0, 0, 0)
                };

                reports.Controls.Add(reportsTitle);

                ShowContent(new AI_Powered_StockFlow.Controls.ReportsControl(), "Reports");
            };

            btnAIStockAssistant.Click += (sender, e) =>
            {
                UserControl aiStockAssistant = new UserControl
                {
                    BackColor = Color.White
                };

                Label aiTitle = new Label
                {
                    Text = "AI Stock Assistant",
                    Dock = DockStyle.Top,
                    Height = 60,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Padding = new Padding(20, 0, 0, 0)
                };

                aiStockAssistant.Controls.Add(aiTitle);

                ShowContent(new AI_Powered_StockFlow.Controls.AIStockAssistantControl(), "Yerel Stok Asistanı");
            };


            btnReports.Click += (sender, e) =>
            {
                UserControl reports = new UserControl
                {
                    BackColor = Color.White
                };

                Label reportsTitle = new Label
                {
                    Text = "Reports",
                    Dock = DockStyle.Top,
                    Height = 60,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Padding = new Padding(20, 0, 0, 0)
                };

                reports.Controls.Add(reportsTitle);

                
            };

            btnAIStockAssistant.Click += (sender, e) =>
            {
                UserControl aiStockAssistant = new UserControl
                {
                    BackColor = Color.White
                };

                Label aiTitle = new Label
                {
                    Text = "AI Stock Assistant",
                    Dock = DockStyle.Top,
                    Height = 60,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Padding = new Padding(20, 0, 0, 0)
                };

                aiStockAssistant.Controls.Add(aiTitle);

                ShowContent(new AI_Powered_StockFlow.Controls.AIStockAssistantControl(), "Yerel Stok Asistanı");
            };

            btnSales.Click += (sender, e) =>
            {
                UserControl sales = new UserControl
                {
                    BackColor = Color.White
                };

                Label salesTitle = new Label
                {
                    Text = "Sales",
                    Dock = DockStyle.Top,
                    Height = 60,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Padding = new Padding(20, 0, 0, 0)
                };

                sales.Controls.Add(salesTitle);

                ShowContent(new AI_Powered_StockFlow.Controls.SalesControl(), "Sales");
            };

            btnCategories.Click += (sender, e) =>
            {
                UserControl categories = new UserControl
                {
                    BackColor = Color.White
                };

                Label categoriesTitle = new Label
                {
                    Text = "Categories",
                    Dock = DockStyle.Top,
                    Height = 60,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Padding = new Padding(20, 0, 0, 0)
                };

                categories.Controls.Add(categoriesTitle);

                ShowContent(new AI_Powered_StockFlow.Controls.CategoriesControl(), "Categories");
            };


            btnProducts.Click += (sender, e) =>
            {
                UserControl products = new UserControl
                {
                    BackColor = Color.White
                };

                Label productsTitle = new Label
                {
                    Text = "Products",
                    Dock = DockStyle.Top,
                    Height = 60,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Padding = new Padding(20, 0, 0, 0)
                };

                products.Controls.Add(productsTitle);

                ShowContent(new AI_Powered_StockFlow.Controls.ProductsControl(), "Products");
            };

            btnDashboard.Click += (sender, e) =>
            {
                UserControl dashboard = new UserControl
                {
                    BackColor = Color.White
                };

                Label dashboardTitle = new Label
                {
                    Text = "Dashboard",
                    Dock = DockStyle.Top,
                    Height = 60,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(65, 45, 55),
                    Padding = new Padding(20, 0, 0, 0)
                };

                dashboard.Controls.Add(dashboardTitle);

                ShowContent(new AI_Powered_StockFlow.Controls.DashboardControl(), "Dashboard");
            };

            ResumeLayout(true);
        }


        private void ShowContent(UserControl content, string title)
        {
            System.ArgumentNullException.ThrowIfNull(content);

            pnlContent.SuspendLayout();

            try
            {
                if (content.Parent == pnlContent)
                {
                    lblPageTitle.Text = title;
                    return;
                }

                while (pnlContent.Controls.Count > 0)
                {
                    Control previousContent = pnlContent.Controls[0];

                    pnlContent.Controls.Remove(previousContent);
                    previousContent.Dispose();
                }

                content.Dock = DockStyle.Fill;
                content.Margin = new Padding(0);

                pnlContent.Controls.Add(content);

                lblPageTitle.Text = title;
            }
            finally
            {
                pnlContent.ResumeLayout(true);
            }
        }

        private static Button CreateNavigationButton(
            string name,
            string text,
            int tabIndex)
        {
            Button button = new Button
            {
                Name = name,
                Text = text,
                Width = 190,
                Height = 48,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(12, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 247, 250),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                TabIndex = tabIndex,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(239, 200, 215);

            button.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(228, 177, 197);

            return button;
        }
    }
}