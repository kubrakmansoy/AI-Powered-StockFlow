using System;
using Microsoft.Data.SqlClient;
using AI_Powered_StockFlow.Data;

namespace AI_Powered_StockFlow.Services
{
    public class DashboardService
    {
        // Toplam aktif ürün sayısı.
        public int GetActiveProductCount()
        {
            const string query = """
                SELECT COUNT(*)
                FROM dbo.Products
                WHERE IsActive = 1;
                """;

            return Convert.ToInt32(ExecuteScalar(query));
        }

        // Toplam kategori sayısı.
        public int GetCategoryCount()
        {
            const string query = """
                SELECT COUNT(*)
                FROM dbo.Categories;
                """;

            return Convert.ToInt32(ExecuteScalar(query));
        }

        // Kritik stok seviyesinde veya altında olan aktif ürün sayısı.
        public int GetCriticalStockProductCount()
        {
            const string query = """
                SELECT COUNT(*)
                FROM dbo.Products
                WHERE IsActive = 1
                  AND StockQuantity <= CriticalStockLevel;
                """;

            return Convert.ToInt32(ExecuteScalar(query));
        }

        // Bugünkü satış işlemi sayısı.
        public int GetDailySalesCount()
        {
            const string query = """
                SELECT COUNT(*)
                FROM dbo.Sales
                WHERE SaleDate >= CONVERT(date, SYSDATETIME())
                  AND SaleDate < DATEADD(
                      day, 1, CONVERT(date, SYSDATETIME())
                  );
                """;

            return Convert.ToInt32(ExecuteScalar(query));
        }

        // Bugünkü toplam satış tutarı.
        public decimal GetDailySalesTotal()
        {
            const string query = """
                SELECT COALESCE(SUM(TotalAmount), 0.00)
                FROM dbo.Sales
                WHERE SaleDate >= CONVERT(date, SYSDATETIME())
                  AND SaleDate < DATEADD(
                      day, 1, CONVERT(date, SYSDATETIME())
                  );
                """;

            return Convert.ToDecimal(ExecuteScalar(query));
        }

        // Tek değer döndüren sorguları çalıştıran ortak metot.
        private static object? ExecuteScalar(string query)
        {
            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            return command.ExecuteScalar();
        }
    }
}