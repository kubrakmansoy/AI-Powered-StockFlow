using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using AI_Powered_StockFlow.Data;
using System.Threading;
using System.Data;
using System.Globalization;
using AI_Powered_StockFlow.Models;
using System.IO;
using System.Text.Json;














namespace AI_Powered_StockFlow.Services
{
    public class AIStockAssistantService
    {





        public (
    int PeriodDays,
    int TargetDays,
    int TimeoutSeconds,
    int MaxProducts
) ReadSettings()
        {
            string path = Path.Combine(
                AppContext.BaseDirectory,
                "appsettings.json"
            );

            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    "appsettings.json dosyası bulunamadı.",
                    path
                );
            }

            string json = File.ReadAllText(path);

            using JsonDocument document = JsonDocument.Parse(json);

            JsonElement settings =
                document.RootElement.GetProperty("StockAssistant");

            int periodDays =
                settings.GetProperty("AnalysisPeriodDays").GetInt32();

            int targetDays =
                settings.GetProperty("TargetStockDays").GetInt32();

            int timeoutSeconds =
                settings.GetProperty("AnalysisTimeoutSeconds").GetInt32();

            int maxProducts =
                settings.GetProperty("MaxProducts").GetInt32();

            if (periodDays < 1 || periodDays > 3650)
            {
                throw new ArgumentException(
                    "AnalysisPeriodDays 1–3650 arasında olmalıdır."
                );
            }

            if (targetDays < 1 || targetDays > 3650)
            {
                throw new ArgumentException(
                    "TargetStockDays 1–3650 arasında olmalıdır."
                );
            }

            if (timeoutSeconds < 1 || timeoutSeconds > 300)
            {
                throw new ArgumentException(
                    "AnalysisTimeoutSeconds 1–300 arasında olmalıdır."
                );
            }

            if (maxProducts < 1 || maxProducts > 100000)
            {
                throw new ArgumentException(
                    "MaxProducts 1–100000 arasında olmalıdır."
                );
            }

            return (
                periodDays,
                targetDays,
                timeoutSeconds,
                maxProducts
            );
        }

        public StockAnalysisResult Analyze(
    StockAnalysisData data,
    int targetStockDays = 14,
    CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(data);
            ArgumentNullException.ThrowIfNull(data.Products);

            cancellationToken.ThrowIfCancellationRequested();

            int periodDays =
                (data.EndDate.Date - data.StartDate.Date).Days + 1;

            if (periodDays < 1 || periodDays > 3650)
            {
                throw new ArgumentException(
                    "Analiz dönemi 1 ile 3650 gün arasında olmalıdır."
                );
            }

            if (targetStockDays < 1 || targetStockDays > 3650)
            {
                throw new ArgumentException(
                    "Stok hedefi 1 ile 3650 gün arasında olmalıdır."
                );
            }

            CultureInfo culture =
                CultureInfo.GetCultureInfo("tr-TR");

            StockAnalysisResult result = new StockAnalysisResult();

            HashSet<int> productIds = new HashSet<int>();

            foreach (StockAnalysisProduct product in data.Products)
            {
                cancellationToken.ThrowIfCancellationRequested();

                ArgumentNullException.ThrowIfNull(product);

                if (!product.IsActive)
                {
                    continue;
                }

                if (product.ProductID <= 0 ||
                    !productIds.Add(product.ProductID))
                {
                    throw new ArgumentException(
                        "Analiz verisinde geçersiz veya tekrarlanan ürün var."
                    );
                }

                if (product.StockQuantity < 0 ||
                    product.CriticalStockLevel < 0 ||
                    product.SoldQuantity < 0 ||
                    product.SalesTotal < 0)
                {
                    throw new ArgumentException(
                        $"\"{product.ProductName}\" için " +
                        "negatif analiz verisi bulundu."
                    );
                }

                StockRecommendation recommendation =
                    new StockRecommendation
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName
                    };

                List<string> reasons = new List<string>
                {
                    $"Mevcut stok: {product.StockQuantity:N0}. " +
                    $"Kritik seviye: {product.CriticalStockLevel:N0}.",

                    "Analiz dönemi: " +
                    data.StartDate.ToString("dd.MM.yyyy", culture) +
                    " - " +
                    data.EndDate.ToString("dd.MM.yyyy", culture) +
                    $" ({periodDays} gün)."
                };

                decimal? coverageDays = null;

                if (product.SoldQuantity > 0)
                {
                    decimal dailyAverage =
                        (decimal)product.SoldQuantity / periodDays;

                    coverageDays =
                        product.StockQuantity / dailyAverage;

                    decimal salesBasedTarget = decimal.Ceiling(
                        dailyAverage * targetStockDays
                    );

                    // Hedef, kritik seviyenin de üzerinde olmalı.
                    decimal minimumTarget =
                        (decimal)product.CriticalStockLevel + 1;

                    decimal targetStock = Math.Max(
                        salesBasedTarget,
                        minimumTarget
                    );

                    decimal orderQuantity = Math.Max(
                        0m,
                        targetStock - product.StockQuantity
                    );

                    reasons.Add(
                        "Dönemde satılan: " +
                        product.SoldQuantity.ToString("N0", culture) +
                        " adet. Günlük ortalama yaklaşık " +
                        dailyAverage.ToString("0.####", culture) +
                        " adet."
                    );

                    reasons.Add(
                        "Dönem satış tutarı: " +
                        product.SalesTotal.ToString("C2", culture) + "."
                    );

                    reasons.Add(
                        "Tahmini stok yeterliliği: " +
                        coverageDays.Value.ToString("N1", culture) +
                        $" gün. Stok hedefi: {targetStockDays} gün."
                    );

                    reasons.Add(
                        "Hedef stok: " +
                        targetStock.ToString("N0", culture) +
                        " adet. Satış hızına göre hedef ile " +
                        "kritik seviyenin bir fazlasından büyük olanı kullanıldı."
                    );

                    if (orderQuantity <= int.MaxValue)
                    {
                        recommendation.SuggestedOrderQuantity =
                            (int)orderQuantity;

                        reasons.Add(
                            "Önerilen sipariş miktarı: " +
                            orderQuantity.ToString("N0", culture) +
                            " adet."
                        );
                    }
                    else
                    {
                        recommendation.SuggestedOrderQuantity = null;

                        reasons.Add(
                            "Hesaplanan sipariş miktarı desteklenen " +
                            "sayı sınırını aşıyor. Sayısal öneri verilemedi."
                        );
                    }

                    reasons.Add(
                        "Satış hızına dayalı hesaplar tahminidir; " +
                        "gelecekteki talebi garanti etmez."
                    );
                }
                else
                {
                    recommendation.SuggestedOrderQuantity = null;

                    reasons.Add(
                        "Seçilen dönemde satış bulunmadığı için " +
                        "satış hızı, stok tükenme süresi ve " +
                        "sipariş miktarı tahmini hesaplanamadı."
                    );
                }

                // En yüksek önceliğe sahip ana kuralı seç.
                if (product.StockQuantity == 0)
                {
                    recommendation.Priority =
                        StockRecommendationPriority.Critical;

                    recommendation.Title = "Stok tükendi";

                    reasons.Add(
                        "Mevcut stok sıfır. Ürün için stok " +
                        "tedariği değerlendirilmelidir."
                    );
                }
                else if (product.IsCriticalStock)
                {
                    recommendation.Priority =
                        StockRecommendationPriority.High;

                    recommendation.Title = "Kritik stok seviyesi";

                    reasons.Add(
                        "Mevcut stok kritik seviyeye eşit veya altında."
                    );
                }
                else if (coverageDays.HasValue &&
                         coverageDays.Value < targetStockDays)
                {
                    recommendation.Priority =
                        StockRecommendationPriority.Medium;

                    recommendation.Title =
                        "Stok hedef süreden önce tükenebilir";
                }
                else if (product.SoldQuantity == 0)
                {
                    recommendation.Priority =
                        StockRecommendationPriority.Low;

                    recommendation.Title =
                        "Satış hızına dayalı tahmin yapılamadı";
                }
                else
                {
                    recommendation.Priority =
                        StockRecommendationPriority.Low;

                    recommendation.Title =
                        "Stok hedefi karşılanıyor";
                }

                recommendation.Reason = string.Join(
                    Environment.NewLine,
                    reasons
                );

                result.Recommendations.Add(recommendation);
            }

            cancellationToken.ThrowIfCancellationRequested();

            // Önce yüksek öncelik, eşitlikte ürün numarası.
            result.Recommendations.Sort((first, second) =>
            {
                int priorityComparison =
                    second.Priority.CompareTo(first.Priority);

                return priorityComparison != 0
                    ? priorityComparison
                    : first.ProductID.CompareTo(second.ProductID);
            });

            cancellationToken.ThrowIfCancellationRequested();

            return result;
        }

        public StockAnalysisData PrepareAnalysisData(
    int analysisPeriodDays = 30,
    CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (analysisPeriodDays < 1 || analysisPeriodDays > 3650)
            {
                throw new ArgumentException(
                    "Analiz dönemi 1 ile 3650 gün arasında olmalıdır."
                );
            }

            // Tarihi bir kez al; dönem bugün dahil hesaplanır.
            DateTime today = DateTime.Today;

            StockAnalysisData data = new StockAnalysisData
            {
                StartDate = today.AddDays(1 - analysisPeriodDays),
                EndDate = today
            };

            // Aktif ürünlerin güncel stok bilgileri.
            data.Products = GetActiveProducts(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            // Aynı ürünlerin seçilen dönemdeki satış özetleri.
            LoadSalesSummaries(data, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            return data;
        }

        public void LoadSalesSummaries(
    StockAnalysisData data,
    CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(data);
            ArgumentNullException.ThrowIfNull(data.Products);

            cancellationToken.ThrowIfCancellationRequested();

            DateTime start = data.StartDate.Date;
            DateTime end = data.EndDate.Date;

            if (end < start)
            {
                throw new ArgumentException(
                    "Bitiş tarihi başlangıç tarihinden önce olamaz."
                );
            }

            if (end == DateTime.MaxValue.Date)
            {
                throw new ArgumentException(
                    "Lütfen daha erken bir bitiş tarihi seçin."
                );
            }

            DateTime endExclusive = end.AddDays(1);

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                SELECT
                    d.ProductID,
                    SUM(CAST(d.Quantity AS BIGINT)) AS SoldQuantity,
                    SUM(d.LineTotal) AS SalesTotal
                FROM dbo.SaleDetails AS d
                INNER JOIN dbo.Sales AS s
                    ON s.SaleID = d.SaleID
                WHERE s.SaleDate >= @StartDate
                  AND s.SaleDate < @EndExclusive
                GROUP BY d.ProductID;
                """;

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.CommandTimeout = 30;

            command.Parameters.Add(
                "@StartDate",
                SqlDbType.DateTime2
            ).Value = start;

            command.Parameters.Add(
                "@EndExclusive",
                SqlDbType.DateTime2
            ).Value = endExclusive;

            using CancellationTokenRegistration registration =
                cancellationToken.Register(() => command.Cancel());

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                Dictionary<int, (long Quantity, decimal Total)> summaries =
                    new Dictionary<int, (long Quantity, decimal Total)>();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        summaries[reader.GetInt32(0)] =
                        (
                            reader.GetInt64(1),
                            reader.GetDecimal(2)
                        );
                    }
                }

                // Sorgu başarılı olduktan sonra analiz verisini doldur.
                foreach (StockAnalysisProduct product in data.Products)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (summaries.TryGetValue(
                            product.ProductID,
                            out var summary))
                    {
                        product.SoldQuantity = summary.Quantity;
                        product.SalesTotal = summary.Total;
                    }
                    else
                    {
                        // Seçilen dönemde bu ürünün satışı yok.
                        product.SoldQuantity = 0;
                        product.SalesTotal = 0;
                    }
                }
            }
            catch (SqlException ex)
                when (cancellationToken.IsCancellationRequested)
            {
                throw new OperationCanceledException(
                    "Analiz iptal edildi.",
                    ex,
                    cancellationToken
                );
            }
        }

        public List<StockAnalysisProduct> GetActiveProducts(
    CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int maxProducts = ReadSettings().MaxProducts;

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                SELECT TOP (@FetchLimit)
                    p.ProductID,
                    p.CategoryID,
                    p.ProductName,
                    c.CategoryName,
                    p.StockQuantity,
                    p.CriticalStockLevel,
                    p.IsActive
                FROM dbo.Products AS p
                INNER JOIN dbo.Categories AS c
                    ON c.CategoryID = p.CategoryID
                WHERE p.IsActive = 1
                ORDER BY p.ProductID;
                """;

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.CommandTimeout = 30;

            // Bir fazla kayıt, sınırın aşıldığını anlamamızı sağlar.
            command.Parameters.Add(
                "@FetchLimit",
                SqlDbType.Int
            ).Value = maxProducts + 1;

            // İptal istenirse devam eden SQL komutunu iptal etmeyi dene.
            using CancellationTokenRegistration registration =
                cancellationToken.Register(() => command.Cancel());

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                List<StockAnalysisProduct> products =
                    new List<StockAnalysisProduct>();

                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    products.Add(new StockAnalysisProduct
                    {
                        ProductID = reader.GetInt32(0),
                        CategoryID = reader.GetInt32(1),
                        ProductName = reader.GetString(2),
                        CategoryName = reader.GetString(3),
                        StockQuantity = reader.GetInt32(4),
                        CriticalStockLevel = reader.GetInt32(5),
                        IsActive = reader.GetBoolean(6)
                    });
                }

                cancellationToken.ThrowIfCancellationRequested();







                if (products.Count > maxProducts)
                {
                    throw new InvalidOperationException(
                        "Aktif ürün sayısı analiz sınırını aşıyor.\n\n" +
                        $"Ayarlanan sınır: {maxProducts}\n" +
                        $"Bulunan aktif ürün: en az {maxProducts + 1}\n\n" +
                        "Analiz oluşturulmadı. MaxProducts ayarını " +
                        "kontrol edip tekrar deneyin."
                    );
                }

                return products;
            }
            catch (SqlException ex)
                when (cancellationToken.IsCancellationRequested)
            {
                throw new OperationCanceledException(
                    "Analiz iptal edildi.",
                    ex,
                    cancellationToken
                );
            }
        }
        public Task<StockAnalysisResult> RunAnalysisAsync(
    Func<CancellationToken, StockAnalysisResult> analysis,
    CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(analysis);

            return Task.Run(() =>
            {
                // Başlamadan önce iptal edilmiş mi?
                cancellationToken.ThrowIfCancellationRequested();

                // Verilen yerel analiz işlemini arka planda çalıştır.
                StockAnalysisResult result =
                    analysis(cancellationToken);

                // İşlem sırasında iptal geldiyse sonucu gösterme.
                cancellationToken.ThrowIfCancellationRequested();

                return result;
            }, cancellationToken);
        }






    }
}
