using System;
using System.IO;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace AI_Powered_StockFlow.Data
{
    public static class DatabaseConnection
    {
        public static SqlConnection CreateConnection(string connectionString)
        {
            return new SqlConnection(connectionString);
        }

        public static SqlConnection OpenConnection()
        {
            string settingsPath = Path.Combine(
                AppContext.BaseDirectory,
                "appsettings.json"
            );

            if (!File.Exists(settingsPath))
            {
                throw new FileNotFoundException(
                    "Veritabanı yapılandırma dosyası bulunamadı.",
                    settingsPath
                );
            }

            string json = File.ReadAllText(settingsPath);

            using JsonDocument document = JsonDocument.Parse(json);

            string? connectionString = document.RootElement
                .GetProperty("ConnectionStrings")
                .GetProperty("StockSalesDB")
                .GetString();

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Veritabanı bağlantı dizesi boş bırakılamaz."
                );
            }

            SqlConnection connection = CreateConnection(connectionString);

            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public static void TestConnection()
        {
            using (SqlConnection connection = OpenConnection())
            {
                // Bağlantı başarıyla açıldı.
            }
            // using bloğu bitince bağlantı kapatılır ve kaynakları temizlenir.
        }
    }
}