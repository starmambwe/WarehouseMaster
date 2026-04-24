-- =============================================
-- CREATE THE DATABASE
-- =============================================
CREATE DATABASE WarehouseMaster;
GO

USE WarehouseMaster;
GO

-- =============================================
-- 1. Categories
-- =============================================
CREATE TABLE Categories
(
    CategoryId INT IDENTITY(1, 1) PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL
);

-- =============================================
-- 2. Suppliers
-- =============================================
CREATE TABLE Suppliers
(
    SupplierId INT IDENTITY PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL,
    ContactName NVARCHAR(100),
    Email NVARCHAR(100)
);

-- =============================================
-- 3. Products (INNER JOIN practice with Categories + Suppliers)
-- =============================================
CREATE TABLE Products
(
    ProductId INT IDENTITY PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(MAX),
    CategoryId INT FOREIGN KEY REFERENCES Categories(CategoryId),
    SupplierId INT FOREIGN KEY REFERENCES Suppliers(SupplierId),
    UnitPrice DECIMAL(18, 2) NOT NULL,
    ReorderLevel INT NOT NULL DEFAULT 10
);

-- =============================================
-- 4. Warehouses
-- =============================================
CREATE TABLE Warehouses
(
    WarehouseId INT PRIMARY KEY IDENTITY,
    [Name] NVARCHAR(100) NOT NULL,
    [Address] NVARCHAR(200)
);

-- =============================================
-- 5. Locations (SELF JOIN + recursive CTE for hierarchy)
-- =============================================
CREATE TABLE Locations
(
    LocationId INT PRIMARY KEY IDENTITY,
    [Name] NVARCHAR(100) NOT NULL,
    WarehouseId INT FOREIGN KEY REFERENCES Warehouses(WarehouseId),
    ParentLocationId INT FOREIGN KEY REFERENCES Locations(LocationId)
);

-- =============================================
-- 6. Current Inventory
-- =============================================
CREATE TABLE Inventory
(
    InventoryId INT PRIMARY KEY IDENTITY,
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    LocationId INT FOREIGN KEY REFERENCES Locations(LocationId),
    Quantity INT NOT NULL DEFAULT 0
);

-- =============================================
-- 7. Stock Transactions (audit trail)
-- =============================================
CREATE TABLE StockTransactions
(
    TransactionId INT PRIMARY KEY IDENTITY,
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    LocationId INT FOREIGN KEY REFERENCES Locations(LocationId),
    QuantityDelta INT NOT NULL,
    TransactionType NVARCHAR(20) NOT NULL,
    TransactionDate DATETIME NOT NULL DEFAULT GETDATE(),
    ReferenceId INT NOT NULL,
    ReferenceType NVARCHAR(10) NULL
);

-- =============================================
-- 8. Purchase Orders + Lines
-- =============================================
CREATE TABLE PurchaseOrders
(
    POId INT PRIMARY KEY IDENTITY,
    SupplierId INT FOREIGN KEY REFERENCES Suppliers(SupplierId),
    WarehouseId INT FOREIGN KEY REFERENCES Warehouses(WarehouseId),
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    [Status] NVARCHAR(20) NOT NULL DEFAULT 'Pending'
);

CREATE TABLE PurchaseOrderLines
(
    POLineId INT PRIMARY KEY IDENTITY,
    POId INT FOREIGN KEY REFERENCES PurchaseOrders(POId),
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18, 2) NOT NULL
);

-- =============================================
-- 9. Customers + Sales Orders + Lines
-- =============================================
CREATE TABLE Customers
(
    CustomerId INT PRIMARY KEY IDENTITY,
    [Name] NVARCHAR(200) NOT NULL
);

CREATE TABLE SalesOrders
(
    SOId INT PRIMARY KEY IDENTITY,
    CustomerId INT FOREIGN KEY REFERENCES Customers(CustomerId),
    WarehouseId INT FOREIGN KEY REFERENCES Warehouses(WarehouseId),
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    [Status] NVARCHAR(20) NOT NULL DEFAULT 'Pending'
);

CREATE TABLE SalesOrderLines
(
    SOLineId INT PRIMARY KEY IDENTITY,
    SOId INT FOREIGN KEY REFERENCES SalesOrders(SOId),
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18, 2) NOT NULL
);

PRINT '✅ WarehouseMaster database and all tables created successfully!';