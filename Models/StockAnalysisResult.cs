using System;
using System.Collections.Generic;

namespace AI_Powered_StockFlow.Models
{
    // Analizin ürettiği bütün öneriler.
    public class StockAnalysisResult
    {
        public DateTime GeneratedAt { get; set; } = DateTime.Now;

        public List<StockRecommendation> Recommendations { get; set; } =
            new List<StockRecommendation>();
    }

    // Tek bir ürün için üretilen öneri.
    public class StockRecommendation
    {
        public int ProductID { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public StockRecommendationPriority Priority { get; set; } =
            StockRecommendationPriority.Low;

        // Hesaplanamıyorsa null kalacak.
        public int? SuggestedOrderQuantity { get; set; }
    }

    public enum StockRecommendationPriority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Critical = 3
    }
}