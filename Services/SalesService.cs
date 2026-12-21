using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using Microsoft.Data.SqlClient;
using AI_Powered_StockFlow.Repositories;
using System.Collections.Generic;
using AI_Powered_StockFlow.Models;

using AI_Powered_StockFlow.Data;















namespace AI_Powered_StockFlow.Services
{
    public class SalesService
    {
        public int CompleteSale(IEnumerable<CartItem> cartItems)
        {
            System.ArgumentNullException.ThrowIfNull(cartItems);

            // Sepeti kopyala; güncel fiyatları alırken ekrandaki
            // sepet nesnelerini değiştirme.
            List<CartItem> saleItems = new List<CartItem>();
            HashSet<int> productIds = new HashSet<int>();

            foreach (CartItem item in cartItems)
            {
                System.ArgumentNullException.ThrowIfNull(item);

                if (item.ProductID <= 0 || item.Quantity <= 0)
                {
                    throw new System.ArgumentException(
                        "Sepette geçersiz ürün veya miktar bulunuyor."
                    );
                }

                if (!productIds.Add(item.ProductID))
                {
                    throw new System.ArgumentException(
                        "Aynı ürün sepette birden fazla satırda bulunamaz."
                    );
                }

                saleItems.Add(new CartItem
                {
                    ProductID = item.ProductID,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity
                });
            }

            if (saleItems.Count == 0)
            {
                throw new System.InvalidOperationException(
                    "Boş sepet için satış oluşturulamaz."
                );
            }

            // Ürünleri tutarlı sırada işleyerek kilit çakışmalarını azalt.
            saleItems.Sort(
                (first, second) =>
                    first.ProductID.CompareTo(second.ProductID)
            );

            using SqlConnection connection =
                DatabaseConnection.OpenConnection();

            using SqlTransaction transaction =
                BeginTransaction(connection);

            try
            {
                const decimal maximumTotal = 9999999999999999.99m;
                decimal totalAmount = 0;

                // Güncel fiyatları aynı transaction içinde al.
                // GetCurrentUnitPrice aktiflik kontrolünü de yapar.
                foreach (CartItem item in saleItems)
                {
                    item.UnitPrice = GetCurrentUnitPrice(
                        item.ProductID,
                        connection,
                        transaction
                    );

                    decimal lineTotal = item.LineTotal;

                    if (lineTotal > maximumTotal - totalAmount)
                    {
                        throw new System.InvalidOperationException(
                            "Satış toplamı veritabanının desteklediği " +
                            "tutar sınırını aşıyor."
                        );
                    }

                    totalAmount += lineTotal;
                }

                // Ana satış kaydı.
                int saleId = AddSale(
                    totalAmount,
                    connection,
                    transaction
                );

                // Satış detayları.
                AddSaleDetails(
                    saleId,
                    saleItems,
                    connection,
                    transaction
                );

                // Her ürünün stoğunu yalnızca bir kez azalt.
                // Yetersiz stokta bu metot hata verir.
                foreach (CartItem item in saleItems)
                {
                    DecreaseStock(
                        item.ProductID,
                        item.Quantity,
                        connection,
                        transaction
                    );
                }

                // 316 - Bütün işlemler başarılı: kalıcı olarak kaydet.
                transaction.Commit();

                return saleId;
            }
            catch
            {
                // Herhangi bir hata varsa bütün değişiklikleri geri al.
                try
                {
                    if (transaction.Connection != null)
                    {
                        transaction.Rollback();
                    }
                }
                catch (System.Exception rollbackException)
                {
                    System.Diagnostics.Debug.WriteLine(
                        rollbackException
                    );
                }

                // Asıl hatayı çağıran ekrana ilet.
                throw;
            }
        }
        public void DecreaseStock(
    int productId,
    int quantity,
    SqlConnection connection,
    SqlTransaction transaction)
        {
            System.ArgumentNullException.ThrowIfNull(connection);
            System.ArgumentNullException.ThrowIfNull(transaction);

            if (productId <= 0)
            {
                throw new System.ArgumentException(
                    "Geçerli bir ürün ID değeri gerekir."
                );
            }

            if (quantity <= 0)
            {
                throw new System.ArgumentException(
                    "Satılan miktar sıfırdan büyük olmalıdır."
                );
            }

            if (!System.Object.ReferenceEquals(
                    transaction.Connection,
                    connection))
            {
                throw new System.InvalidOperationException(
                    "Aktif transaction aynı bağlantıya ait olmalıdır."
                );
            }

            const string query = """
                UPDATE dbo.Products
                SET StockQuantity = StockQuantity - @Quantity
                WHERE ProductID = @ProductID
                  AND IsActive = 1
                  AND StockQuantity >= @Quantity;
                """;

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            command.Parameters.Add("@ProductID", SqlDbType.Int)
                .Value = productId;

            command.Parameters.Add("@Quantity", SqlDbType.Int)
                .Value = quantity;

            int affectedRows = command.ExecuteNonQuery();

            if (affectedRows != 1)
            {
                throw new System.InvalidOperationException(
                    $"Ürün No {productId} için stok azaltılamadı. " +
                    "Ürün mevcut olmayabilir, pasifleştirilmiş " +
                    "veya stok yetersiz olabilir."
                );
            }
        }
        public decimal GetCurrentUnitPrice(
        int productId,
        SqlConnection connection,
        SqlTransaction transaction)
        {
            System.ArgumentNullException.ThrowIfNull(connection);
            System.ArgumentNullException.ThrowIfNull(transaction);

            if (productId <= 0)
            {
                throw new System.ArgumentException(
                    "Geçerli bir ürün ID değeri gerekir."
                );
            }

            if (!System.Object.ReferenceEquals(
                    transaction.Connection,
                    connection))
            {
                throw new System.InvalidOperationException(
                    "Aktif transaction aynı bağlantıya ait olmalıdır."
                );
            }

            const string query = """
                SELECT SalePrice
                FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)
                WHERE ProductID = @ProductID
                  AND IsActive = 1;
                """;

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            command.Parameters.Add("@ProductID", SqlDbType.Int)
                .Value = productId;

            object? result = command.ExecuteScalar();

            if (result == null || result == System.DBNull.Value)
            {
                throw new System.InvalidOperationException(
                    "Ürün bulunamadı veya pasifleştirilmiş."
                );
            }

            return System.Convert.ToDecimal(result);
        }
        public void AddSaleDetails(
    int saleId,
    IEnumerable<CartItem> cartItems,
    SqlConnection connection,
    SqlTransaction transaction)
        {
            System.ArgumentNullException.ThrowIfNull(cartItems);

            if (saleId <= 0)
            {
                throw new System.ArgumentException(
                    "Geçerli bir satış ID değeri gerekir."
                );
            }

            SaleRepository repository = new SaleRepository();

            foreach (CartItem item in cartItems)
            {
                System.ArgumentNullException.ThrowIfNull(item);

                SaleDetail detail = new SaleDetail
                {
                    SaleID = saleId,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                };

                repository.AddDetail(
                    detail,
                    connection,
                    transaction
                );
            }
        }
        public int AddSale(
    decimal totalAmount,
    SqlConnection connection,
    SqlTransaction transaction)
        {
            SaleRepository repository = new SaleRepository();

            return repository.Add(
                totalAmount,
                connection,
                transaction
            );
        }
        public SqlTransaction BeginTransaction(SqlConnection connection)
        {
            System.ArgumentNullException.ThrowIfNull(connection);

            if (connection.State != ConnectionState.Open)
            {
                throw new System.InvalidOperationException(
                    "Transaction başlatmak için açık bir bağlantı gerekir."
                );
            }

            return connection.BeginTransaction(
                IsolationLevel.Serializable
            );
        }












    }
}
