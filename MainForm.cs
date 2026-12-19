using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using AI_Powered_StockFlow.Data;

namespace AI_Powered_StockFlow
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            InitializeMainLayout();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection =
                       DatabaseConnection.OpenConnection())
                {
                    const string query =
                        "SELECT COUNT(*) FROM dbo.Products;";

                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        int productCount =
                            Convert.ToInt32(command.ExecuteScalar());

                        MessageBox.Show(
                            $"Veritabanı bağlantısı başarılı!\n" +
                            $"Toplam ürün sayısı: {productCount}",
                            "StockFlow - Bağlantı Testi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                // Teknik ayrıntılar geliştirme sırasında Output'ta görünür.
                Debug.WriteLine(ex);

                MessageBox.Show(
                    GetDatabaseErrorMessage(ex),
                    "StockFlow - Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private static string GetDatabaseErrorMessage(Exception exception)
        {
            return exception switch
            {
                FileNotFoundException =>
                    "Bağlantı ayarları dosyası bulunamadı.\n\n" +
                    "appsettings.json dosyasının uygulama klasöründe " +
                    "bulunduğunu kontrol edin.",

                JsonException =>
                    "Bağlantı ayarları dosyasının biçimi hatalı.\n\n" +
                    "appsettings.json içindeki tırnakları, virgülleri " +
                    "ve süslü parantezleri kontrol edin.",

                KeyNotFoundException =>
                    "Bağlantı ayarlarında gerekli bir alan eksik.\n\n" +
                    "appsettings.json dosyasında ConnectionStrings " +
                    "ve StockSalesDB alanlarını kontrol edin.",

                SqlException sql when sql.Number == -2 =>
                    "Veritabanı işlemi zaman aşımına uğradı.\n\n" +
                    "SQL Server'ın çalıştığını kontrol edip tekrar deneyin.",

                SqlException sql when sql.Number == 4060 =>
                    "StockSalesDB veritabanı açılamadı.\n\n" +
                    "Veritabanının mevcut olduğunu ve Windows hesabınızın " +
                    "erişim izni bulunduğunu kontrol edin.",

                SqlException sql when
                    sql.Number == 18456 || sql.Number == 18452 =>
                    "SQL Server oturum açma işlemi başarısız oldu.\n\n" +
                    "Windows hesabınızın SQL Server'a erişim iznini " +
                    "kontrol edin.",

                SqlException sql when
                    sql.Number == 2 ||
                    sql.Number == 26 ||
                    sql.Number == 40 ||
                    sql.Number == 53 =>
                    "SQL Server'a ulaşılamadı.\n\n" +
                    "LocalDB bağlantısını ve appsettings.json " +
                    "dosyasındaki sunucu adını kontrol edin.",

                SqlException =>
                    "Veritabanı işlemi tamamlanamadı.\n\n" +
                    "SQL Server bağlantısını ve veritabanı kurulumunu " +
                    "kontrol edin.",

                UnauthorizedAccessException =>
                    "Bağlantı ayarları dosyası okunamıyor.\n\n" +
                    "Dosyayı okuma izninizin bulunduğunu kontrol edin.",

                ArgumentException or InvalidOperationException =>
                    "Veritabanı bağlantı ayarları geçersiz.\n\n" +
                    "appsettings.json içindeki bağlantı dizesinin " +
                    "boş olmadığını ve doğru yazıldığını kontrol edin.",

                _ =>
                    "Beklenmeyen bir hata nedeniyle veritabanı testi " +
                    "tamamlanamadı.\n\n" +
                    "Tekrar deneyin. Sorun devam ederse teknik destek alın."
            };
        }
    }
}