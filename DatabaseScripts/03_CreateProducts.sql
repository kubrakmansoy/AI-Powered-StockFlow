USE [StockSalesDB];
GO

CREATE TABLE dbo.Products
(
    ProductID INT IDENTITY(1,1) NOT NULL,
    CategoryID INT NOT NULL,
    ProductName NVARCHAR(150) NOT NULL,
    PurchasePrice DECIMAL(18,2) NOT NULL,
    SalePrice DECIMAL(18,2) NOT NULL,
    StockQuantity INT NOT NULL
        CONSTRAINT DF_Products_StockQuantity DEFAULT (0),
    CriticalStockLevel INT NOT NULL
        CONSTRAINT DF_Products_CriticalStockLevel DEFAULT (0),
    Description NVARCHAR(500) NULL,
    IsActive BIT NOT NULL
        CONSTRAINT DF_Products_IsActive DEFAULT (1),

    CONSTRAINT PK_Products
        PRIMARY KEY (ProductID),

    CONSTRAINT FK_Products_Categories
        FOREIGN KEY (CategoryID)
        REFERENCES dbo.Categories(CategoryID),

    CONSTRAINT CK_Products_ProductName_NotBlank
        CHECK (LEN(LTRIM(RTRIM(ProductName))) > 0),

    CONSTRAINT CK_Products_PurchasePrice_NonNegative
        CHECK (PurchasePrice >= 0),

    CONSTRAINT CK_Products_SalePrice_NonNegative
        CHECK (SalePrice >= 0),

    CONSTRAINT CK_Products_StockQuantity_NonNegative
        CHECK (StockQuantity >= 0),

    CONSTRAINT CK_Products_CriticalStockLevel_NonNegative
        CHECK (CriticalStockLevel >= 0)
);
GO