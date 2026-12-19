using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using AI_Powered_StockFlow.Data;
using AI_Powered_StockFlow.Models;

namespace AI_Powered_StockFlow.Repositories
{
    public class ProductRepository
    {
        // 134 - Ürün ekle ve yeni ürünün ID değerini döndür.
        public int Add(Product product)
        {
            ValidateProduct(product);

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                INSERT INTO dbo.Products
                (
                    CategoryID,
                    ProductName,
                    PurchasePrice,
                    SalePrice,
                    StockQuantity,
                    CriticalStockLevel,
                    Description,
                    IsActive
                )
                OUTPUT INSERTED.ProductID
                VALUES
                (
                    @CategoryID,
                    @ProductName,
                    @PurchasePrice,
                    @SalePrice,
                    @StockQuantity,
                    @CriticalStockLevel,
                    @Description,
                    @IsActive
                );
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            AddProductParameters(command, product);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // 135 - Aktif ve pasif bütün ürünleri listele.
        public List<Product> GetAll()
        {
            return LoadProducts();
        }

        // 136 - ID ile ürün getir. Bulunamazsa null döndür.
        public Product? GetById(int productId)
        {
            ValidateId(productId, "Ürün");

            List<Product> products = LoadProducts(productId: productId);

            return products.Count > 0 ? products[0] : null;
        }

        // 137 - Ürün bilgilerini güncelle.
        public bool Update(Product product)
        {
            ValidateProduct(product);
            ValidateId(product.ProductID, "Ürün");

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                UPDATE dbo.Products
                SET CategoryID = @CategoryID,
                    ProductName = @ProductName,
                    PurchasePrice = @PurchasePrice,
                    SalePrice = @SalePrice,
                    StockQuantity = @StockQuantity,
                    CriticalStockLevel = @CriticalStockLevel,
                    Description = @Description,
                    IsActive = @IsActive
                WHERE ProductID = @ProductID;
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            AddProductParameters(command, product);

            command.Parameters.Add("@ProductID", SqlDbType.Int)
                .Value = product.ProductID;

            return command.ExecuteNonQuery() > 0;
        }

        // 138 - Satış geçmişi bulunmayan ürünü fiziksel olarak sil.
        // Ürün yoksa veya satış geçmişi varsa false döndür.
        public bool Delete(int productId)
        {
            ValidateId(productId, "Ürün");

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                DELETE FROM dbo.Products
                WHERE ProductID = @ProductID
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM dbo.SaleDetails
                      WHERE ProductID = @ProductID
                  );
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@ProductID", SqlDbType.Int)
                .Value = productId;

            return command.ExecuteNonQuery() > 0;
        }

        // 139 - Ürünü silmeden pasifleştir.
        public bool Deactivate(int productId)
        {
            ValidateId(productId, "Ürün");

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                UPDATE dbo.Products
                SET IsActive = 0
                WHERE ProductID = @ProductID;
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@ProductID", SqlDbType.Int)
                .Value = productId;

            return command.ExecuteNonQuery() > 0;
        }

        // 140 - Ürün adının içinde geçen metne göre ara.
        // İsteğe bağlı kategori filtresiyle birlikte kullanılabilir.
        public List<Product> Search(
            string searchText,
            int? categoryId = null)
        {
            if (categoryId.HasValue)
            {
                ValidateId(categoryId.Value, "Kategori");
            }

            return LoadProducts(
                searchText: searchText,
                categoryId: categoryId
            );
        }

        // 141 - Bir kategorideki ürünleri getir.
        public List<Product> GetByCategory(int categoryId)
        {
            ValidateId(categoryId, "Kategori");

            return LoadProducts(categoryId: categoryId);
        }

        // 142 - Yalnızca aktif ürünleri getir.
        public List<Product> GetActive()
        {
            return LoadProducts(onlyActive: true);
        }

        // 143 - Kritik seviyede veya altında olan aktif ürünleri getir.
        public List<Product> GetCriticalStock()
        {
            return LoadProducts(
                onlyActive: true,
                onlyCritical: true
            );
        }

        // Listeleme metotlarının kullandığı ortak sorgu.
        private static List<Product> LoadProducts(
            string? searchText = null,
            int? categoryId = null,
            bool onlyActive = false,
            bool onlyCritical = false,
            int? productId = null)
        {
            List<Product> products = new List<Product>();

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                SELECT
                    ProductID,
                    CategoryID,
                    ProductName,
                    PurchasePrice,
                    SalePrice,
                    StockQuantity,
                    CriticalStockLevel,
                    Description,
                    IsActive
                FROM dbo.Products
                WHERE
                    (@ProductID IS NULL OR ProductID = @ProductID)
                    AND
                    (@CategoryID IS NULL OR CategoryID = @CategoryID)
                    AND
                    (
                        @SearchText IS NULL
                        OR CHARINDEX(@SearchText, ProductName) > 0
                    )
                    AND
                    (@OnlyActive = 0 OR IsActive = 1)
                    AND
                    (
                        @OnlyCritical = 0
                        OR StockQuantity <= CriticalStockLevel
                    )
                ORDER BY ProductName, ProductID;
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@ProductID", SqlDbType.Int)
                .Value = productId.HasValue
                    ? (object)productId.Value
                    : DBNull.Value;

            command.Parameters.Add("@CategoryID", SqlDbType.Int)
                .Value = categoryId.HasValue
                    ? (object)categoryId.Value
                    : DBNull.Value;

            string? search = searchText?.Trim();

            if (search?.Length > 150)
            {
                throw new ArgumentException(
                    "Arama metni en fazla 150 karakter olabilir."
                );
            }

            command.Parameters.Add(
                "@SearchText",
                SqlDbType.NVarChar,
                150
            ).Value = string.IsNullOrEmpty(search)
                ? (object)DBNull.Value
                : search;

            command.Parameters.Add("@OnlyActive", SqlDbType.Bit)
                .Value = onlyActive;

            command.Parameters.Add("@OnlyCritical", SqlDbType.Bit)
                .Value = onlyCritical;

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                products.Add(ReadProduct(reader));
            }

            return products;
        }

        // Ekleme ve güncelleme için ortak parametreler.
        private static void AddProductParameters(
            SqlCommand command,
            Product product)
        {
            command.Parameters.Add("@CategoryID", SqlDbType.Int)
                .Value = product.CategoryID;

            command.Parameters.Add(
                "@ProductName",
                SqlDbType.NVarChar,
                150
            ).Value = product.ProductName.Trim();

            SqlParameter purchasePriceParameter =
                command.Parameters.Add(
                    "@PurchasePrice",
                    SqlDbType.Decimal
                );

            purchasePriceParameter.Precision = 18;
            purchasePriceParameter.Scale = 2;
            purchasePriceParameter.Value = product.PurchasePrice;

            SqlParameter salePriceParameter =
                command.Parameters.Add(
                    "@SalePrice",
                    SqlDbType.Decimal
                );

            salePriceParameter.Precision = 18;
            salePriceParameter.Scale = 2;
            salePriceParameter.Value = product.SalePrice;

            command.Parameters.Add("@StockQuantity", SqlDbType.Int)
                .Value = product.StockQuantity;

            command.Parameters.Add("@CriticalStockLevel", SqlDbType.Int)
                .Value = product.CriticalStockLevel;

            string description =
                product.Description?.Trim() ?? string.Empty;

            command.Parameters.Add(
                "@Description",
                SqlDbType.NVarChar,
                500
            ).Value = string.IsNullOrEmpty(description)
                ? (object)DBNull.Value
                : description;

            command.Parameters.Add("@IsActive", SqlDbType.Bit)
                .Value = product.IsActive;
        }

        // Veritabanındaki bir satırı Product nesnesine dönüştür.
        private static Product ReadProduct(SqlDataReader reader)
        {
            return new Product
            {
                ProductID = reader.GetInt32(0),
                CategoryID = reader.GetInt32(1),
                ProductName = reader.GetString(2),
                PurchasePrice = reader.GetDecimal(3),
                SalePrice = reader.GetDecimal(4),
                StockQuantity = reader.GetInt32(5),
                CriticalStockLevel = reader.GetInt32(6),
                Description = reader.IsDBNull(7)
                    ? string.Empty
                    : reader.GetString(7),
                IsActive = reader.GetBoolean(8)
            };
        }

        private static void ValidateProduct(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            ValidateId(product.CategoryID, "Kategori");

            string name = product.ProductName?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Ürün adı boş bırakılamaz."
                );
            }

            if (name.Length > 150)
            {
                throw new ArgumentException(
                    "Ürün adı en fazla 150 karakter olabilir."
                );
            }

            string description =
                product.Description?.Trim() ?? string.Empty;

            if (description.Length > 500)
            {
                throw new ArgumentException(
                    "Ürün açıklaması en fazla 500 karakter olabilir."
                );
            }

            const decimal maximumPrice = 9999999999999999.99m;

            if (product.PurchasePrice < 0 ||
                product.PurchasePrice > maximumPrice)
            {
                throw new ArgumentException(
                    "Alış fiyatı sıfır ile " +
                    "9999999999999999.99 arasında olmalıdır."
                );
            }

            if (product.SalePrice < 0 ||
                product.SalePrice > maximumPrice)
            {
                throw new ArgumentException(
                    "Satış fiyatı sıfır ile " +
                    "9999999999999999.99 arasında olmalıdır."
                );
            }

            if (product.StockQuantity < 0)
            {
                throw new ArgumentException(
                    "Stok miktarı negatif olamaz."
                );
            }

            if (product.CriticalStockLevel < 0)
            {
                throw new ArgumentException(
                    "Kritik stok seviyesi negatif olamaz."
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
    }
}