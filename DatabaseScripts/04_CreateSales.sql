USE [StockSalesDB];
GO

CREATE TABLE dbo.Sales
(
    SaleID INT IDENTITY(1,1) NOT NULL,

    SaleDate DATETIME2(0) NOT NULL
        CONSTRAINT DF_Sales_SaleDate
        DEFAULT (SYSDATETIME()),

    TotalAmount DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_Sales
        PRIMARY KEY (SaleID),

    CONSTRAINT CK_Sales_TotalAmount_NonNegative
        CHECK (TotalAmount >= 0)
);
GO