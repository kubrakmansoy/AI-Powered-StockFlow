USE [StockSalesDB];
GO

-- 1. Örnek kategorileri ekle.
-- Aynı isimde kategori varsa tekrar ekleme.

INSERT INTO dbo.Categories (CategoryName, Description)
SELECT v.CategoryName, v.Description
FROM (VALUES
    (N'Elektronik', N'Elektronik cihazlar ve aksesuarlar'),
    (N'Kırtasiye', N'Ofis ve okul malzemeleri'),
    (N'Gıda', N'Paketli yiyecek ve içecekler'),
    (N'Temizlik', N'Ev ve iş yeri temizlik ürünleri'),
    (N'Ev ve Yaşam', N'Günlük ev ihtiyaçları')
) AS v(CategoryName, Description)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Categories AS c
    WHERE c.CategoryName = v.CategoryName
);
GO

-- 2. Örnek ürünleri ekle.
-- Kategori kimliklerini kategori adından bul.
-- Aynı kategoride aynı isimde ürün varsa tekrar ekleme.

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
SELECT
    c.CategoryID,
    v.ProductName,
    v.PurchasePrice,
    v.SalePrice,
    v.StockQuantity,
    v.CriticalStockLevel,
    v.Description,
    1
FROM (VALUES
    (N'Elektronik', N'Kablosuz Mouse',
     150.00, 250.00, 30, 5,
     N'USB alıcılı kablosuz mouse'),

    (N'Kırtasiye', N'A5 Defter',
     25.00, 45.00, 50, 10,
     N'Çizgili A5 defter'),

    (N'Gıda', N'Filtre Kahve 250 g',
     120.00, 180.00, 8, 10,
     N'250 gram paket filtre kahve'),

    (N'Temizlik', N'Bulaşık Deterjanı',
     40.00, 65.00, 0, 5,
     N'500 ml bulaşık deterjanı'),

    (N'Ev ve Yaşam', N'Seramik Kupa',
     60.00, 100.00, 15, 5,
     N'300 ml seramik kupa')
) AS v
(
    CategoryName,
    ProductName,
    PurchasePrice,
    SalePrice,
    StockQuantity,
    CriticalStockLevel,
    Description
)
INNER JOIN dbo.Categories AS c
    ON c.CategoryName = v.CategoryName
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Products AS p
    WHERE p.CategoryID = c.CategoryID
      AND p.ProductName = v.ProductName
);
GO

-- 3. Kategorileri listele.

SELECT CategoryID, CategoryName, Description
FROM dbo.Categories
ORDER BY CategoryID;
GO

-- 4. Ürünleri ve stok miktarlarını listele.

SELECT
    p.ProductID,
    p.ProductName,
    c.CategoryName,
    p.PurchasePrice,
    p.SalePrice,
    p.StockQuantity,
    p.CriticalStockLevel,
    p.IsActive
FROM dbo.Products AS p
INNER JOIN dbo.Categories AS c
    ON c.CategoryID = p.CategoryID
ORDER BY p.ProductID;
GO

-- 5. Kritik stok seviyesinin altındaki ürünleri listele.

SELECT
    ProductID,
    ProductName,
    StockQuantity,
    CriticalStockLevel
FROM dbo.Products
WHERE StockQuantity < CriticalStockLevel
ORDER BY StockQuantity, ProductID;
GO