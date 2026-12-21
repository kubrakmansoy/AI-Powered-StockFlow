using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using AI_Powered_StockFlow.Data;
using AI_Powered_StockFlow.Models;

namespace AI_Powered_StockFlow.Repositories
{
    public class SaleRepository
    {
        // SQL tablolarındaki DECIMAL(18,2) üst sınırı.
        private const decimal MaximumAmount = 9999999999999999.99m;

        // 145 - Satış ana kaydını oluştur ve yeni SaleID değerini döndür.
        // Bağlantı ve transaction, çağıran servis tarafından yönetilir.
        public int Add(
            decimal totalAmount,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            ValidateAmount(totalAmount, "Satış toplamı");
            ValidateTransaction(connection, transaction);

            const string query = """
                INSERT INTO dbo.Sales (TotalAmount)
                OUTPUT INSERTED.SaleID
                VALUES (@TotalAmount);
                """;

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            AddMoneyParameter(command, "@TotalAmount", totalAmount);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // 146 - Satış detayını oluştur ve yeni SaleDetailID değerini döndür.
        // LineTotal veritabanında otomatik hesaplanır.
        public int AddDetail(
            SaleDetail detail,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            ArgumentNullException.ThrowIfNull(detail);

            ValidateId(detail.SaleID, "Satış");
            ValidateId(detail.ProductID, "Ürün");

            if (detail.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Satış miktarı sıfırdan büyük olmalıdır."
                );
            }

            ValidateAmount(detail.UnitPrice, "Birim fiyat");

            if (detail.UnitPrice > MaximumAmount / detail.Quantity)
            {
                throw new ArgumentException(
                    "Satır toplamı veritabanının desteklediği sınırı aşıyor."
                );
            }

            ValidateTransaction(connection, transaction);

            const string query = """
                INSERT INTO dbo.SaleDetails
                (
                    SaleID,
                    ProductID,
                    Quantity,
                    UnitPrice
                )
                OUTPUT INSERTED.SaleDetailID
                VALUES
                (
                    @SaleID,
                    @ProductID,
                    @Quantity,
                    @UnitPrice
                );
                """;

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            command.Parameters.Add("@SaleID", SqlDbType.Int)
                .Value = detail.SaleID;

            command.Parameters.Add("@ProductID", SqlDbType.Int)
                .Value = detail.ProductID;

            command.Parameters.Add("@Quantity", SqlDbType.Int)
                .Value = detail.Quantity;

            AddMoneyParameter(command, "@UnitPrice", detail.UnitPrice);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // 147 - Satış geçmişini en yeni satıştan başlayarak listele.
        public List<Sale> GetAll()
        {
            List<Sale> sales = new List<Sale>();

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                SELECT SaleID, SaleDate, TotalAmount
                FROM dbo.Sales
                ORDER BY SaleDate DESC, SaleID DESC;
                """;

            using SqlCommand command = new SqlCommand(query, connection);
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

        // 148 - Seçilen satışın detaylarını getir.
        public List<SaleDetail> GetDetailsBySaleId(int saleId)
        {
            ValidateId(saleId, "Satış");

            List<SaleDetail> details = new List<SaleDetail>();

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                SELECT
                    d.SaleDetailID,
                    d.SaleID,
                    d.ProductID,
                    d.Quantity,
                    d.UnitPrice,
                    d.LineTotal,
                    p.ProductName
                FROM dbo.SaleDetails AS d
                INNER JOIN dbo.Products AS p
                    ON p.ProductID = d.ProductID
                WHERE d.SaleID = @SaleID
                ORDER BY d.SaleDetailID;
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@SaleID", SqlDbType.Int)
                .Value = saleId;

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                details.Add(new SaleDetail
                {
                    SaleDetailID = reader.GetInt32(0),
                    SaleID = reader.GetInt32(1),
                    ProductID = reader.GetInt32(2),
                    ProductName = reader.GetString(6),
                    Quantity = reader.GetInt32(3),
                    UnitPrice = reader.GetDecimal(4),
                    LineTotal = reader.GetDecimal(5)
                });
            }

            return details;
        }

        private static void AddMoneyParameter(
            SqlCommand command,
            string parameterName,
            decimal value)
        {
            SqlParameter parameter =
                command.Parameters.Add(
                    parameterName,
                    SqlDbType.Decimal
                );

            parameter.Precision = 18;
            parameter.Scale = 2;
            parameter.Value = value;
        }

        private static void ValidateAmount(
            decimal amount,
            string fieldName)
        {
            if (amount < 0 || amount > MaximumAmount)
            {
                throw new ArgumentException(
                    $"{fieldName} sıfır ile " +
                    "9999999999999999.99 arasında olmalıdır."
                );
            }

            if (decimal.Round(amount, 2) != amount)
            {
                throw new ArgumentException(
                    $"{fieldName} en fazla iki ondalık basamak içerebilir."
                );
            }
        }

        private static void ValidateId(int id, string entityName)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    $"{entityName} ID değeri sıfırdan büyük olmalıdır."
                );
            }
        }

        private static void ValidateTransaction(
            SqlConnection connection,
            SqlTransaction transaction)
        {
            ArgumentNullException.ThrowIfNull(connection);
            ArgumentNullException.ThrowIfNull(transaction);

            if (connection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException(
                    "Satış işlemi için açık bir veritabanı bağlantısı gerekir."
                );
            }

            if (!ReferenceEquals(transaction.Connection, connection))
            {
                throw new InvalidOperationException(
                    "Transaction, verilen bağlantıya ait ve devam ediyor olmalıdır."
                );
            }
        }
    }
}