using System;
using System.Collections.Generic;

namespace AI_Powered_StockFlow.Models
{
    // Analizin dönemi ve analiz edilecek ürünler.
    public class StockAnalysisData
    {
        public DateTime StartDate { get; set; } =
    DateTime.Today.AddDays(-29);

        public DateTime EndDate { get; set; } =
    DateTime.Today;

        public List<StockAnalysisProduct> Products { get; set; } =
            new List<StockAnalysisProduct>();
    }

    // Tek bir ürünün stok ve dönem içi satış özeti.
    public class StockAnalysisProduct
    {
        public int ProductID { get; set; }

        public int CategoryID { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public int StockQuantity { get; set; }

        public int CriticalStockLevel { get; set; }

        // Aktif ürünün stoğu kritik seviyeye eşit veya altında mı?
        public bool IsCriticalStock =>
            IsActive && StockQuantity <= CriticalStockLevel;










        // Analiz döneminde satılan toplam ürün adedi.
        public long SoldQuantity { get; set; }

        // Analiz döneminde bu üründen elde edilen satış tutarı.
        public decimal SalesTotal { get; set; }
    }
}