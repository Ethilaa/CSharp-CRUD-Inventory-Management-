-- =============================================
-- Database & Table Creation Script for InventoryOOP2
-- Course: CSC 2210 Object Oriented Programming 2
-- =============================================

-- 1. Create the Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'InventoryDB')
BEGIN
    CREATE DATABASE InventoryDB;
    PRINT 'Database InventoryDB created successfully.';
END
GO

USE InventoryDB;
GO

-- 2. Create the Products Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = N'Products')
BEGIN
    CREATE TABLE Products (
        Id NVARCHAR(50) NOT NULL PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Price DECIMAL(18, 2) NOT NULL,
        Quantity INT NOT NULL,
        Type NVARCHAR(50) NOT NULL,
        ExpiryDate DATETIME NULL,
        StockStatus NVARCHAR(50) NULL
    );
    PRINT 'Table Products created successfully.';
END
GO

-- Ensure StockStatus column exists if table was created previously
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Products') AND name = 'StockStatus')
BEGIN
    ALTER TABLE Products ADD StockStatus NVARCHAR(50) NULL;
    PRINT 'Added StockStatus column to Products table.';
END
GO

-- 3. Insert Initial Starting Products (P01, P02, P03, P04...)
IF NOT EXISTS (SELECT 1 FROM Products)
BEGIN
    INSERT INTO Products (Id, Name, Price, Quantity, Type, ExpiryDate, StockStatus)
    VALUES 
        ('P01', 'Rice 5kg', 450.00, 30, 'General', NULL, 'In Stock'),
        ('P02', 'Soybean Oil 2L', 380.00, 18, 'General', NULL, 'In Stock'),
        ('P03', 'Fresh Milk 1L', 95.00, 40, 'Perishable', DATEADD(DAY, 2, GETDATE()), 'In Stock'),
        ('P04', 'Bread', 60.00, 25, 'Perishable', DATEADD(DAY, 6, GETDATE()), 'In Stock');
    PRINT 'Sample initial products inserted.';
END
GO

-- 4. Update legacy IDs if present
UPDATE Products SET Id = 'P01' WHERE Id = 'P101';
UPDATE Products SET Id = 'P02' WHERE Id = 'P102';
UPDATE Products SET Id = 'P03' WHERE Id = 'P201';
UPDATE Products SET Id = 'P04' WHERE Id = 'P202';
GO

-- 5. Verify data
SELECT * FROM Products;
GO
