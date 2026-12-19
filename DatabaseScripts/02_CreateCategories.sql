USE [StockSalesDB];
GO

CREATE TABLE dbo.Categories
(
    CategoryID INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,

    CONSTRAINT PK_Categories
        PRIMARY KEY (CategoryID),

    CONSTRAINT CK_Categories_CategoryName_NotBlank
        CHECK (LEN(LTRIM(RTRIM(CategoryName))) > 0)
);
GO