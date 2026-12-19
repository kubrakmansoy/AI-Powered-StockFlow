USE [StockSalesDB];
GO

CREATE INDEX IX_Products_CategoryID
    ON dbo.Products (CategoryID);
GO

CREATE INDEX IX_Sales_SaleDate
    ON dbo.Sales (SaleDate);
GO

CREATE INDEX IX_SaleDetails_SaleID
    ON dbo.SaleDetails (SaleID);
GO

CREATE INDEX IX_SaleDetails_ProductID
    ON dbo.SaleDetails (ProductID);
GO