-- =============================================
-- Database & Table Creation Script for InventoryOOP2
-- Course: CSC 2210 Object Oriented Programming 2
-- =============================================

-- 1. Create the Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'InventoryOOP2_AssignmentDB')
BEGIN
    CREATE DATABASE InventoryOOP2_AssignmentDB;
    PRINT 'Database InventoryOOP2_AssignmentDB created successfully.';
END
GO

USE InventoryOOP2_AssignmentDB;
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

-- 5. Create the Users Table (Authentication with Salted SHA-256 Password Hashing)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = N'Users')
BEGIN
    CREATE TABLE Users (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        FullName NVARCHAR(100) NOT NULL,
        PasswordHash NVARCHAR(256) NOT NULL,
        Role NVARCHAR(30) NOT NULL DEFAULT 'Staff',
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
    PRINT 'Table Users created successfully.';
END
GO

IF NOT EXISTS (SELECT 1 FROM Users)
BEGIN
    INSERT INTO Users (Username, FullName, PasswordHash, Role)
    VALUES
        ('ethila', 'Torsa Tabassum Ethila', 'a10nBQClblj1vDsdNqsd9Q==:iseOjY24eF4iE0FMs/nxA7fhl0JvlASQJBc3OQKLrZs=', 'Admin'),
        ('staff', 'Ethila Staff', '3c2grs0ybhcn6phXoISezA==:3kZX61gds8mxsOv4mSHHUI3rGBqDyLdZNRxCl8L4aYs=', 'Staff');
    PRINT 'Initial users seeded into Users table.';
END
GO

-- 6. Verify data
SELECT * FROM Products;
SELECT Id, Username, FullName, PasswordHash, Role, CreatedAt FROM Users;
GO
