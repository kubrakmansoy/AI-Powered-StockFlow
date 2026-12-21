using System.Drawing;
using System.Windows.Forms;
using System;
using System.Text;
using System.Threading;
using AI_Powered_StockFlow.Models;
using AI_Powered_StockFlow.Services;
namespace AI_Powered_StockFlow.Controls
{
    public partial class AIStockAssistantControl : UserControl
    {

        private Label lblTitle = null!;
        private TableLayoutPanel assistantLayout = null!;
        private Panel pnlAnalysisActions = null!;
        private Panel pnlAnalysisStatus = null!;
        private Panel pnlAnalysisResult = null!;

        private Button btnAnalyze = null!;

        private RichTextBox txtAnalysisResult = null!;

        private Label lblAnalysisStatus = null!;

        private CancellationTokenSource? analysisCancellation;
        private Button btnCancelAnalysis = null!;
        private bool cancellationRequestedByUser;



        private string? cachedAnalysisSignature;
        private StockAnalysisResult? cachedAnalysisResult;












        private void InitializeAssistantLayout()
        {
            SuspendLayout();

            assistantLayout = new TableLayoutPanel
            {
                Name = "assistantLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            assistantLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            // Başlık.
            assistantLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60F)
            );

            // Analiz butonu alanı.
            assistantLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 56F)
            );

            // Durum mesajı alanı.
            assistantLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48F)
            );

            // Yanıt alanı kalan yüksekliği doldurur.
            assistantLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            lblTitle = new Label
            {
                Name = "lblTitle",
                Text = "Yerel Stok Asistanı",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 45, 55),
                Margin = new Padding(0)
            };

            pnlAnalysisActions = new Panel
            {
                Name = "pnlAnalysisActions",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 8),
                BackColor = Color.White
            };

            pnlAnalysisStatus = new Panel
            {
                Name = "pnlAnalysisStatus",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 8),
                Padding = new Padding(12, 0, 12, 0),
                BackColor = Color.FromArgb(248, 226, 233)
            };

            pnlAnalysisResult = new Panel
            {
                Name = "pnlAnalysisResult",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                BackColor = Color.White
            };

            assistantLayout.Controls.Add(lblTitle, 0, 0);
            assistantLayout.Controls.Add(pnlAnalysisActions, 0, 1);
            assistantLayout.Controls.Add(pnlAnalysisStatus, 0, 2);
            assistantLayout.Controls.Add(pnlAnalysisResult, 0, 3);

            Controls.Add(assistantLayout);

            ResumeLayout(true);
        }

        private async void BtnAnalyze_Click(
    object? sender,
    EventArgs e)
        {
            // Devam eden analiz varsa ikinci kez başlatma.
            if (analysisCancellation != null)
            {
                return;
            }

            CancellationTokenSource? cancellation = null;

            btnAnalyze.Enabled = false;
            cancellationRequestedByUser = false;
            btnCancelAnalysis.Enabled = true;
            lblAnalysisStatus.Text = "Analiz yapılıyor…";
            txtAnalysisResult.Clear();

            try
            {
                AIStockAssistantService service =
                    new AIStockAssistantService();

                var settings = service.ReadSettings();
                string? currentSignature = null;
                bool reusedResult = false;

                string? previousSignature = cachedAnalysisSignature;
                StockAnalysisResult? previousResult =
                    cachedAnalysisResult;

                cancellation = new CancellationTokenSource();
                analysisCancellation = cancellation;

                cancellation.CancelAfter(
                    TimeSpan.FromSeconds(settings.TimeoutSeconds)
                );

                StockAnalysisResult result =
                    await service.RunAnalysisAsync(token =>
                    {
                        StockAnalysisData data =
                            service.PrepareAnalysisData(
                                settings.PeriodDays,
                                token
                            );

                        if (data.Products.Count > settings.MaxProducts)
                        {
                            throw new InvalidOperationException(
                                $"Aktif ürün sayısı: {data.Products.Count}. " +
                                $"Analiz sınırı: {settings.MaxProducts}.\n\n" +
                                "Analiz başlatılmadı. MaxProducts ayarını " +
                                "uygun bir değere getirip tekrar deneyin."
                            );
                        }





                        // Sonucu etkileyen verilerin karşılaştırma metni.
                        currentSignature =
                            System.Text.Json.JsonSerializer.Serialize(
                                new
                                {
                                    RulesVersion = 1,
                                    StartDate = data.StartDate.Date,
                                    EndDate = data.EndDate.Date,
                                    TargetStockDays = settings.TargetDays,
                                    Products = data.Products
                                }
                            );

                        if (previousResult != null &&
                            currentSignature == previousSignature)
                        {
                            token.ThrowIfCancellationRequested();

                            reusedResult = true;
                            return previousResult;
                        }


                        return service.Analyze(
                            data,
                            settings.TargetDays,
                            token
                        );
                    }, cancellation.Token);

                // Kullanıcı başka ekrana geçtiyse kontrollere erişme.
                if (IsDisposed || Disposing)
                {
                    return;
                }

                txtAnalysisResult.Text = FormatAnalysisResult(result);
                // Yalnızca başarıyla tamamlanan sonucu sakla.
                cachedAnalysisSignature = currentSignature;
                cachedAnalysisResult = result;

                btnAnalyze.Text = "Analizi Yenile";

                lblAnalysisStatus.Text =
    reusedResult
        ? "Veriler değişmedi. Önceki analiz sonucu gösteriliyor."
        : result.Recommendations.Count == 0
            ? "Analiz tamamlandı. Aktif ürün bulunamadı."
            : $"Analiz tamamlandı. " +
              $"{result.Recommendations.Count} ürün değerlendirildi.";
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblAnalysisStatus.Text =
    cancellationRequestedByUser
        ? "Analiz kullanıcı tarafından iptal edildi."
        : "Analiz süre sınırını aştığı için durduruldu.";

                    txtAnalysisResult.Text =
                        "Analiz tamamlanmadığı için sonuç gösterilmiyor.";
                }
            }

            catch (Microsoft.Data.SqlClient.SqlException ex)
    when (ex.Number == -2)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                if (!IsDisposed && !Disposing)
                {
                    lblAnalysisStatus.Text =
                        "Veritabanı sorgusu süre sınırını aştı.";

                    txtAnalysisResult.Text =
                        "Analiz tamamlanmadı. Veritabanının " +
                        "erişilebilir olduğunu kontrol edip tekrar deneyin.";
                }
            }

            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                if (!IsDisposed && !Disposing)
                {
                    lblAnalysisStatus.Text = "Analiz tamamlanamadı.";

                    txtAnalysisResult.Text =
                        "Sorunu giderip analizi tekrar başlatabilirsiniz.";

                    string message = ex switch
                    {

                        OverflowException =>
    "Analizdeki sayısal değerlerden biri " +
    "desteklenen sınırı aşıyor. Analiz " +
    "tamamlanmadı. Verileri kontrol edin.",

                        FormatException =>
                            "Yapılandırmadaki sayısal ayarlardan biri " +
                            "geçersiz veya desteklenen sınırın dışında. " +
                            "StockAssistant ayarlarını kontrol edin.",

                        Microsoft.Data.SqlClient.SqlException sql
                            when sql.Number == 8115 =>
                            "Satış toplamı veya miktar hesabı " +
                            "veritabanının sayısal sınırını aşıyor. " +
                            "Analiz tamamlanmadı. Verileri kontrol edin.",


                        System.Text.Json.JsonException =>
                            "appsettings.json dosyasının biçimi hatalı.",

                        System.IO.FileNotFoundException =>
                            "appsettings.json dosyası bulunamadı.",

                        System.Collections.Generic.KeyNotFoundException =>
                            "appsettings.json içindeki StockAssistant " +
                            "bölümünü ve gerekli ayarları kontrol edin.",

                        ArgumentException or InvalidOperationException =>
                            ex.Message,

                        _ =>
                            "Yerel ayarları ve veritabanı bağlantısını " +
                            "kontrol edip tekrar deneyin."
                    };

                    MessageBox.Show(
                        message,
                        "StockFlow - Yerel Stok Asistanı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            finally
            {
                analysisCancellation = null;
                cancellation?.Dispose();

                if (!IsDisposed && !Disposing)
                {
                    btnAnalyze.Enabled = true;
                    btnCancelAnalysis.Enabled = false;
                }
            }
        }

        private string FormatAnalysisResult(StockAnalysisResult result)
        {
            StringBuilder text = new StringBuilder();

            text.AppendLine("YEREL STOK ANALİZİ");

            text.AppendLine(
                "Oluşturulma: " +
                result.GeneratedAt.ToString("dd.MM.yyyy HH:mm")
            );

            text.AppendLine();

            text.AppendLine(
                "Bu öneriler bilgisayarda çalışan kurallarla üretilmiştir."
            );

            text.AppendLine(
                "Harici API veya dil modeli kullanılmaz. " +
                "Son karar kullanıcıya aittir."
            );

            text.AppendLine();

            if (result.Recommendations.Count == 0)
            {
                text.AppendLine(
                    "Analiz edilecek aktif ürün bulunamadı."
                );

                return text.ToString();
            }

            int index = 1;

            foreach (StockRecommendation recommendation
                     in result.Recommendations)
            {
                string priority = recommendation.Priority switch
                {
                    StockRecommendationPriority.Critical => "ACİL",
                    StockRecommendationPriority.High => "YÜKSEK",
                    StockRecommendationPriority.Medium => "ORTA",
                    _ => "BİLGİ"
                };

                text.AppendLine(
                    $"{index}. {recommendation.ProductName}"
                );

                text.AppendLine(recommendation.Title);

                text.AppendLine(
                    $"Öncelik: {priority} | " +
                    $"Ürün No: {recommendation.ProductID}"
                );

                text.AppendLine();
                text.AppendLine(recommendation.Reason);
                text.AppendLine();
                text.AppendLine();

                index++;
            }

            return text.ToString();
        }


        public AIStockAssistantControl()
        {
            Dock = DockStyle.Fill;
            Margin = new Padding(0);
            Padding = new Padding(20);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);











            InitializeAssistantLayout();

            btnAnalyze = new Button
            {
                Name = "btnAnalyze",
                Text = "Analizi Başlat",
                Location = new Point(0, 4),
                Size = new Size(180, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabIndex = 0,
                UseVisualStyleBackColor = false
            };

            btnAnalyze.FlatAppearance.BorderSize = 0;

            btnAnalyze.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(239, 200, 215);

            btnAnalyze.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(228, 177, 197);

            pnlAnalysisActions.Controls.Add(btnAnalyze);
            btnCancelAnalysis = new Button
            {
                Name = "btnCancelAnalysis",
                Text = "İptal Et",
                Location = new Point(200, 4),
                Size = new Size(140, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 226, 233),
                ForeColor = Color.FromArgb(160, 55, 75),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false,
                TabIndex = 2,
                UseVisualStyleBackColor = false
            };

            btnCancelAnalysis.FlatAppearance.BorderSize = 0;

            btnCancelAnalysis.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(239, 200, 215);

            btnCancelAnalysis.Click += (sender, e) =>
            {
                if (analysisCancellation == null)
                {
                    return;
                }

                cancellationRequestedByUser = true;

                btnCancelAnalysis.Enabled = false;
                lblAnalysisStatus.Text = "İptal ediliyor…";

                analysisCancellation.Cancel();
            };

            pnlAnalysisActions.Controls.Add(btnCancelAnalysis);

            txtAnalysisResult = new RichTextBox
            {
                Name = "txtAnalysisResult",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.FromArgb(255, 247, 250),
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap = true,
                DetectUrls = false,
                Text = "Stok analizi sonuçları burada gösterilecek.",
                TabIndex = 1
            };

            pnlAnalysisResult.Controls.Add(txtAnalysisResult);

            lblAnalysisStatus = new Label
            {
                Name = "lblAnalysisStatus",
                Text = "Analize hazır.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(65, 45, 55),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Margin = new Padding(0)
            };

            pnlAnalysisStatus.Controls.Add(lblAnalysisStatus);


            btnAnalyze.Click += BtnAnalyze_Click;

            // Ekran kapatılırsa devam eden analize iptal bildir.
            Disposed += (sender, e) =>
            {
                analysisCancellation?.Cancel();
            };


        }
    }
}