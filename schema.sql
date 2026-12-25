-- ============================================================================
-- Database Schema: Inventory Management System (InventoryOOP2)
-- Course: CSC 2210 - Object Oriented Programming 2
-- Platform: Microsoft SQL Server / LocalDB / SQL Server Express
-- ============================================================================

-- 1. Database Creation
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'InventoryDB')
BEGIN
    CREATE DATABASE InventoryDB;
    PRINT 'Database [InventoryDB] created successfully.';
END
GO

USE InventoryDB;
GO

-- 2. Products Table Definition
-- Represents concrete entities of abstract Product (GeneralProduct & PerishableProduct)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = N'Products')
BEGIN
    CREATE TABLE Products (
        Id          NVARCHAR(50)    NOT NULL,
        Name        NVARCHAR(100)   NOT NULL,
        Price       DECIMAL(18, 2)  NOT NULL,
        Quantity    INT             NOT NULL,
        Type        NVARCHAR(50)    NOT NULL,
        ExpiryDate  DATETIME        NULL,
        StockStatus NVARCHAR(50)    NULL,

        CONSTRAINT PK_Products_Id PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT CK_Products_Price CHECK (Price > 0),
        CONSTRAINT CK_Products_Quantity CHECK (Quantity >= 0)
    );
    PRINT 'Table [Products] created successfully with constraints.';
END
GO

-- 3. Ensure StockStatus Column Exists (Migration helper)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Products') AND name = 'StockStatus')
BEGIN
    ALTER TABLE Products ADD StockStatus NVARCHAR(50) NULL;
    PRINT 'Column [StockStatus] added to [Products] table.';
END
GO

-- 4. Initial Seed Data (Standard Academic Demo Items)
IF NOT EXISTS (SELECT 1 FROM Products)
BEGIN
    INSERT INTO Products (Id, Name, Price, Quantity, Type, ExpiryDate, StockStatus)
    VALUES 
        ('P01', 'Rice 5kg', 450.00, 30, 'General', NULL, 'In Stock'),
        ('P02', 'Soybean Oil 2L', 380.00, 18, 'General', NULL, 'In Stock'),
        ('P03', 'Fresh Milk 1L', 95.00, 40, 'Perishable', DATEADD(DAY, 2, GETDATE()), 'In Stock'),
        ('P04', 'Bread', 60.00, 25, 'Perishable', DATEADD(DAY, 6, GETDATE()), 'In Stock');
    PRINT 'Sample initial seed products inserted.';
END
GO

-- 5. Data Migration (Optional: Align legacy IDs to P01-P04 format)
UPDATE Products SET Id = 'P01' WHERE Id = 'P101';
UPDATE Products SET Id = 'P02' WHERE Id = 'P102';
UPDATE Products SET Id = 'P03' WHERE Id = 'P201';
UPDATE Products SET Id = 'P04' WHERE Id = 'P202';
GO

-- 6. Schema Verification Query
SELECT 
    Id, 
    Name, 
    Price, 
    Quantity, 
    Type, 
    ExpiryDate, 
    StockStatus
FROM Products;
GO
