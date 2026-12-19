USE master;
GO

IF DB_ID(N'StockSalesDB') IS NULL
BEGIN
    CREATE DATABASE [StockSalesDB];
END;
GO

USE [StockSalesDB];
GO