USE [StockSalesDB];
GO

-- Toplam aktif ürün sayısı.
SELECT COUNT(*) AS ActiveProductCount
FROM dbo.Products
WHERE IsActive = 1;
GO