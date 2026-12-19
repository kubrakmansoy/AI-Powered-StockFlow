USE [StockSalesDB];
GO

CREATE TABLE dbo.SaleDetails
(
    SaleDetailID INT IDENTITY(1,1) NOT NULL,
    SaleID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    LineTotal AS
        CAST(Quantity * UnitPrice AS DECIMAL(18,2)) PERSISTED,

    CONSTRAINT PK_SaleDetails
        PRIMARY KEY (SaleDetailID),

    CONSTRAINT FK_SaleDetails_Sales
        FOREIGN KEY (SaleID)
        REFERENCES dbo.Sales(SaleID),

    CONSTRAINT FK_SaleDetails_Products
        FOREIGN KEY (ProductID)
        REFERENCES dbo.Products(ProductID),

    CONSTRAINT CK_SaleDetails_Quantity_Positive
        CHECK (Quantity > 0),

    CONSTRAINT CK_SaleDetails_UnitPrice_NonNegative
        CHECK (UnitPrice >= 0)
);
GO