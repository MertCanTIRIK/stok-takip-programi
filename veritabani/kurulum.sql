-- Stok Takip Sistemi - SQL Server veritabanı kurulumu
-- SQL Server Management Studio'da açıp çalıştırın (F5).

IF DB_ID('StokTakipDB') IS NULL
    CREATE DATABASE StokTakipDB;
GO

USE StokTakipDB;
GO

-- Kullanıcılar
IF OBJECT_ID('dbo.Users') IS NULL
CREATE TABLE dbo.Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    IsActive     BIT           NOT NULL DEFAULT 1
);
GO

-- Depolar (silinen depo IsDeleted = 1 olur, kayıt silinmez)
IF OBJECT_ID('dbo.Warehouses') IS NULL
CREATE TABLE dbo.Warehouses (
    WarehouseId INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    CreatedAt   DATETIME2(0)  NOT NULL DEFAULT SYSDATETIME(),
    IsDeleted   BIT           NOT NULL DEFAULT 0
);
GO

-- Stok kalemleri
IF OBJECT_ID('dbo.StockItems') IS NULL
CREATE TABLE dbo.StockItems (
    StockItemId INT IDENTITY(1,1) PRIMARY KEY,
    WarehouseId INT            NOT NULL REFERENCES dbo.Warehouses(WarehouseId),
    ProductName NVARCHAR(150)  NOT NULL,
    Quantity    INT            NOT NULL DEFAULT 0,
    UnitPrice   DECIMAL(18,2)  NOT NULL DEFAULT 0,
    CreatedAt   DATETIME2(0)   NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt   DATETIME2(0)   NOT NULL DEFAULT SYSDATETIME(),
    ImagePath   NVARCHAR(260)  NULL,
    IsDeleted   BIT            NOT NULL DEFAULT 0
);
GO
