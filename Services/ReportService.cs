using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using AI_Powered_StockFlow.Data;
using AI_Powered_StockFlow.Models;
namespace AI_Powered_StockFlow.Services
{
    public class ReportService
    {

        public DataTable GetCriticalStockReport()
        {
            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                SELECT
                    p.ProductID,
                    p.ProductName,
                    c.CategoryName,
                    p.StockQuantity,
                    p.CriticalStockLevel
                FROM dbo.Products AS p
                INNER JOIN dbo.Categories AS c
                    ON c.CategoryID = p.CategoryID
                WHERE p.IsActive = 1
                  AND p.StockQuantity <= p.CriticalStockLevel
                ORDER BY
                    p.StockQuantity ASC,
                    p.ProductName,
                    p.ProductID;
                """;

            using SqlCommand command =
                new SqlCommand(query, connection);

            DataTable report = new DataTable();

            using SqlDataReader reader = command.ExecuteReader();

            report.Load(reader);

            return report;
        }



        public DataTable GetBestSellingProducts(
    DateTime startDate,
    DateTime endDate)
        {
            DateTime start = startDate.Date;
            DateTime end = endDate.Date;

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
                    p.ProductID,
                    p.ProductName,
                    SUM(CAST(d.Quantity AS BIGINT)) AS TotalQuantity,
                    SUM(d.LineTotal) AS TotalSales
                FROM dbo.SaleDetails AS d
                INNER JOIN dbo.Sales AS s
                    ON s.SaleID = d.SaleID
                INNER JOIN dbo.Products AS p
                    ON p.ProductID = d.ProductID
                WHERE s.SaleDate >= @StartDate
                  AND s.SaleDate < @EndExclusive
                GROUP BY p.ProductID, p.ProductName
                ORDER BY
                    TotalQuantity DESC,
                    TotalSales DESC,
                    p.ProductID;
                """;

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@StartDate",
                SqlDbType.DateTime2
            ).Value = start;

            command.Parameters.Add(
                "@EndExclusive",
                SqlDbType.DateTime2
            ).Value = endExclusive;

            DataTable report = new DataTable();

            using SqlDataReader reader = command.ExecuteReader();

            report.Load(reader);

            return report;
        }

        public List<Sale> GetSalesByDateRange(
    DateTime startDate,
    DateTime endDate)
        {
            DateTime start = startDate.Date;
            DateTime end = endDate.Date;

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

            // Bitiş gününün tamamını kapsamak için
            // ertesi günün başlangıcını üst sınır olarak kullan.
            DateTime endExclusive = end.AddDays(1);

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                SELECT SaleID, SaleDate, TotalAmount
                FROM dbo.Sales
                WHERE SaleDate >= @StartDate
                  AND SaleDate < @EndExclusive
                ORDER BY SaleDate DESC, SaleID DESC;
                """;

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@StartDate",
                SqlDbType.DateTime2
            ).Value = start;

            command.Parameters.Add(
                "@EndExclusive",
                SqlDbType.DateTime2
            ).Value = endExclusive;

            List<Sale> sales = new List<Sale>();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                sales.Add(new Sale
                {
                    SaleID = reader.GetInt32(0),
                    SaleDate = reader.GetDateTime(1),
                    TotalAmount = reader.GetDecimal(2)
                });
            }

            return sales;
        }

















    }
}
