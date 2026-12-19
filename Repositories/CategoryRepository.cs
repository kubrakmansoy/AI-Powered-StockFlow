using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using AI_Powered_StockFlow.Data;
using AI_Powered_StockFlow.Models;

namespace AI_Powered_StockFlow.Repositories
{
    public class CategoryRepository
    {
        // 127 - Kategori ekle ve yeni kategorinin ID değerini döndür.
        public int Add(Category category)
        {
            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                INSERT INTO dbo.Categories (CategoryName, Description)
                OUTPUT INSERTED.CategoryID
                VALUES (@CategoryName, @Description);
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            AddCategoryParameters(command, category);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        // 128 - Tüm kategorileri listele.
        public List<Category> GetAll()
        {
            List<Category> categories = new List<Category>();

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                SELECT CategoryID, CategoryName, Description
                FROM dbo.Categories
                ORDER BY CategoryName, CategoryID;
                """;

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                categories.Add(ReadCategory(reader));
            }

            return categories;
        }

        // 129 - ID ile kategori getir. Bulunamazsa null döndür.
        public Category? GetById(int categoryId)
        {
            ValidateId(categoryId);

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                SELECT CategoryID, CategoryName, Description
                FROM dbo.Categories
                WHERE CategoryID = @CategoryID;
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@CategoryID", SqlDbType.Int)
                .Value = categoryId;

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return ReadCategory(reader);
            }

            return null;
        }

        // 130 - Kategoriyi güncelle.
        // Kayıt güncellendiyse true, bulunamadıysa false döndür.
        public bool Update(Category category)
        {
            ArgumentNullException.ThrowIfNull(category);
            ValidateId(category.CategoryID);

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                UPDATE dbo.Categories
                SET CategoryName = @CategoryName,
                    Description = @Description
                WHERE CategoryID = @CategoryID;
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@CategoryID", SqlDbType.Int)
                .Value = category.CategoryID;

            AddCategoryParameters(command, category);

            return command.ExecuteNonQuery() > 0;
        }

        // 131 - Bağlı ürünü olmayan kategoriyi sil.
        // Silindiyse true döndür.
        // Kategori yoksa veya bağlı ürünü varsa false döndür.
        public bool Delete(int categoryId)
        {
            ValidateId(categoryId);

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                DELETE FROM dbo.Categories
                WHERE CategoryID = @CategoryID
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM dbo.Products
                      WHERE CategoryID = @CategoryID
                  );
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@CategoryID", SqlDbType.Int)
                .Value = categoryId;

            return command.ExecuteNonQuery() > 0;
        }

        // 132 - Kategoriye bağlı herhangi bir ürün var mı?
        // Aktif ve pasif ürünlerin tamamı kontrol edilir.
        public bool HasProducts(int categoryId)
        {
            ValidateId(categoryId);

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            const string query = """
                SELECT CAST(
                    CASE WHEN EXISTS
                    (
                        SELECT 1
                        FROM dbo.Products
                        WHERE CategoryID = @CategoryID
                    )
                    THEN 1 ELSE 0 END
                AS BIT);
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@CategoryID", SqlDbType.Int)
                .Value = categoryId;

            return Convert.ToBoolean(command.ExecuteScalar());
        }

        // Ekleme ve güncellemede kullanılan ortak parametreler.
        private static void AddCategoryParameters(
            SqlCommand command,
            Category category)
        {
            ArgumentNullException.ThrowIfNull(category);

            string name = category.CategoryName?.Trim() ?? string.Empty;
            string description =
                category.Description?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Kategori adı boş bırakılamaz."
                );
            }

            if (name.Length > 100)
            {
                throw new ArgumentException(
                    "Kategori adı en fazla 100 karakter olabilir."
                );
            }

            if (description.Length > 500)
            {
                throw new ArgumentException(
                    "Kategori açıklaması en fazla 500 karakter olabilir."
                );
            }

            command.Parameters.Add(
                "@CategoryName",
                SqlDbType.NVarChar,
                100
            ).Value = name;

            command.Parameters.Add(
                "@Description",
                SqlDbType.NVarChar,
                500
            ).Value = string.IsNullOrEmpty(description)
                ? (object)DBNull.Value
                : description;
        }

        // Veritabanındaki bir satırı Category nesnesine dönüştür.
        private static Category ReadCategory(SqlDataReader reader)
        {
            return new Category
            {
                CategoryID = reader.GetInt32(0),
                CategoryName = reader.GetString(1),
                Description = reader.IsDBNull(2)
                    ? string.Empty
                    : reader.GetString(2)
            };
        }

        private static void ValidateId(int categoryId)
        {
            if (categoryId <= 0)
            {
                throw new ArgumentException(
                    "Kategori ID değeri sıfırdan büyük olmalıdır."
                );
            }
        }
    }
}