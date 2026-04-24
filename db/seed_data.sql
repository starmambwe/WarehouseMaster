USE WarehouseMaster;
GO

-- =============================================
-- CATEGORIES
-- =============================================
INSERT INTO Categories ([Name]) VALUES
('Dry Goods'),
('Beverages'),
('Household Supplies'),
('Personal Care'),
('Agricultural Inputs');
GO

-- =============================================
-- SUPPLIERS
-- =============================================
INSERT INTO Suppliers ([Name], ContactName, Email) VALUES
('Zambeef Products PLC',      'Chanda Mutale',   'chanda@zambeef.co.zm'),
('National Milling Corp',     'Bwalya Kapasa',   'bwalya@nmc.co.zm'),
('Coca-Cola Beverages Zambia','Thandiwe Phiri',  'thandiwe@cocacola.co.zm'),
('Unilever Zambia',           'Mwape Musonda',   'mwape@unilever.co.zm'),
('Omnia Zambia Ltd',          NULL,              NULL);
GO

-- =============================================
-- WAREHOUSES
-- =============================================
INSERT INTO Warehouses ([Name], [Address]) VALUES
('Lusaka Central',   'Plot 15, Cairo Road, Lusaka'),
('Kitwe Depot',      '23 Independence Avenue, Kitwe'),
('Ndola Distribution','7 Broadway, Ndola');
GO

-- =============================================
-- LOCATIONS
-- (ParentLocationId NULL = top-level location inside warehouse)
-- =============================================

-- Lusaka Central (WarehouseId = 1)
INSERT INTO Locations ([Name], WarehouseId, ParentLocationId) VALUES
('Aisle A',     1, NULL),
('Aisle B',     1, NULL),
('Cold Storage',1, NULL);
GO

-- Children of Aisle A (LocationId 1)
INSERT INTO Locations ([Name], WarehouseId, ParentLocationId) VALUES
('Shelf A1', 1, 1),
('Shelf A2', 1, 1),
('Shelf A3', 1, 1);
GO

-- Children of Aisle B (LocationId 2)
INSERT INTO Locations ([Name], WarehouseId, ParentLocationId) VALUES
('Shelf B1', 1, 2),
('Shelf B2', 1, 2);
GO

-- Children of Cold Storage (LocationId 3)
INSERT INTO Locations ([Name], WarehouseId, ParentLocationId) VALUES
('Rack C1', 1, 3),
('Rack C2', 1, 3);
GO

-- Kitwe Depot (WarehouseId = 2)
INSERT INTO Locations ([Name], WarehouseId, ParentLocationId) VALUES
('Zone 1', 2, NULL),
('Zone 2', 2, NULL);
GO

-- Children of Zone 1 (LocationId 11)
INSERT INTO Locations ([Name], WarehouseId, ParentLocationId) VALUES
('Bay 1A', 2, 11),
('Bay 1B', 2, 11);
GO

-- Ndola Distribution (WarehouseId = 3)
INSERT INTO Locations ([Name], WarehouseId, ParentLocationId) VALUES
('Section North', 3, NULL),
('Section South', 3, NULL);
GO

-- =============================================
-- PRODUCTS
-- =============================================
INSERT INTO Products ([Name], [Description], CategoryId, SupplierId, UnitPrice, ReorderLevel) VALUES
('Maize Meal 25kg',        'Super refined maize meal',         1, 2, 185.00, 20),
('Maize Meal 10kg',        'Standard maize meal bag',          1, 2,  78.00, 30),
('Sunflower Oil 2L',       'Pure sunflower cooking oil',       1, 4,  65.00, 25),
('Sugar 2kg',              'White refined sugar',              1, 2,  38.00, 40),
('Sugar 10kg',             'White refined sugar bulk bag',     1, 2, 175.00, 15),
('Coca-Cola 330ml 24-pack','Carbonated soft drink case',       2, 3,  95.00, 30),
('Fanta Orange 330ml 24-pack','Carbonated soft drink case',    2, 3,  95.00, 20),
('Sprite 330ml 24-pack',   'Carbonated soft drink case',       2, 3,  95.00, 20),
('Aqua Pure Water 500ml',  'Still mineral water 500ml bottle', 2, 3,  45.00, 50),
('Omo Washing Powder 2kg', 'Multi-action laundry powder',      3, 4,  72.00, 20),
('Sunlight Soap Bar 6-pack','Multi-purpose soap bars',         3, 4,  35.00, 30),
('Pampers Size 3 56-pack', 'Baby dry nappies',                 3, 4, 195.00, 10),
('Close-Up Toothpaste',    'Red hot flavour 100ml',            4, 4,  22.00, 40),
('Vaseline Body Lotion',   'Healthy white 400ml',              4, 4,  48.00, 25),
('D-Compound Fertiliser',  '50kg bag NPK compound',            5, 5, 320.00,  5),
('Urea Fertiliser 50kg',   'Granular urea for top dressing',   5, 5, 290.00,  5);
GO

-- =============================================
-- CUSTOMERS
-- =============================================
INSERT INTO Customers ([Name]) VALUES
('Shoprite Zambia Ltd'),
('Pick n Pay Zambia'),
('Spar Zambia'),
('Choppies Enterprises'),
('Melissa Grocery Lusaka');
GO

-- =============================================
-- INVENTORY
-- (ProductId, LocationId, Quantity)
-- =============================================
INSERT INTO Inventory (ProductId, LocationId, Quantity) VALUES
-- Shelf A1 (LocationId 4) — dry goods
(1, 4, 45),   -- Maize Meal 25kg
(2, 4, 80),   -- Maize Meal 10kg
(3, 4, 60),   -- Sunflower Oil 2L
(4, 4, 120),  -- Sugar 2kg
(5, 4, 8),    -- Sugar 10kg      ← below reorder level
-- Shelf A2 (LocationId 5) — more dry goods
(1, 5, 30),   -- Maize Meal 25kg
(6, 5, 55),   -- Coca-Cola
(7, 5, 40),   -- Fanta
(8, 5, 35),   -- Sprite
-- Shelf B1 (LocationId 7) — household
(10, 7, 18),  -- Omo Washing Powder
(11, 7, 50),  -- Sunlight Soap
(12, 7,  7),  -- Pampers          ← below reorder level
-- Shelf B2 (LocationId 8) — personal care
(13, 8, 90),  -- Close-Up Toothpaste
(14, 8, 30),  -- Vaseline
-- Cold Storage Rack C1 (LocationId 9)
(9,  9, 200), -- Aqua Pure Water
-- Kitwe Bay 1A (LocationId 12)
(1, 12, 100), -- Maize Meal 25kg
(2, 12,  60), -- Maize Meal 10kg
(15,12,  3),  -- D-Compound Fertiliser ← below reorder level
(16,12, 10),  -- Urea Fertiliser
-- Ndola Section North (LocationId 14)
(1, 14, 50),  -- Maize Meal 25kg
(3, 14, 25),  -- Sunflower Oil
(4, 14, 70);  -- Sugar 2kg
GO

-- =============================================
-- PURCHASE ORDERS
-- =============================================
INSERT INTO PurchaseOrders (SupplierId, WarehouseId, OrderDate, [Status]) VALUES
(2, 1, '2026-03-01', 'Received'),   -- National Milling → Lusaka
(3, 1, '2026-03-10', 'Received'),   -- Coca-Cola → Lusaka
(4, 1, '2026-03-15', 'Received'),   -- Unilever → Lusaka
(2, 2, '2026-03-20', 'Received'),   -- National Milling → Kitwe
(5, 2, '2026-04-01', 'Pending'),    -- Omnia → Kitwe
(2, 1, '2026-04-05', 'Pending');    -- National Milling → Lusaka
GO

-- =============================================
-- PURCHASE ORDER LINES
-- =============================================
INSERT INTO PurchaseOrderLines (POId, ProductId, Quantity, UnitPrice) VALUES
-- PO 1 (National Milling → Lusaka)
(1, 1, 50, 180.00),
(1, 2, 80, 75.00),
(1, 4, 150, 36.00),
-- PO 2 (Coca-Cola → Lusaka)
(2, 6, 60, 90.00),
(2, 7, 40, 90.00),
(2, 8, 40, 90.00),
(2, 9, 200, 42.00),
-- PO 3 (Unilever → Lusaka)
(3, 10, 30, 68.00),
(3, 11, 60, 32.00),
(3, 12, 20, 185.00),
(3, 13, 100, 20.00),
(3, 14, 40, 45.00),
-- PO 4 (National Milling → Kitwe)
(4, 1, 100, 180.00),
(4, 2,  60,  75.00),
-- PO 5 (Omnia → Kitwe) — still pending
(5, 15, 20, 310.00),
(5, 16, 20, 280.00),
-- PO 6 (National Milling → Lusaka) — still pending
(6, 1,  50, 182.00),
(6, 5,  30, 170.00);
GO

-- =============================================
-- SALES ORDERS
-- =============================================
INSERT INTO SalesOrders (CustomerId, WarehouseId, OrderDate, [Status]) VALUES
(1, 1, '2026-03-05', 'Fulfilled'),  -- Shoprite ← Lusaka
(2, 1, '2026-03-12', 'Fulfilled'),  -- Pick n Pay ← Lusaka
(3, 2, '2026-03-18', 'Fulfilled'),  -- Spar ← Kitwe
(4, 1, '2026-03-25', 'Fulfilled'),  -- Choppies ← Lusaka
(1, 2, '2026-04-02', 'Pending'),    -- Shoprite ← Kitwe
(5, 1, '2026-04-06', 'Pending');    -- Melissa ← Lusaka
GO

-- =============================================
-- SALES ORDER LINES
-- =============================================
INSERT INTO SalesOrderLines (SOId, ProductId, Quantity, UnitPrice) VALUES
-- SO 1 (Shoprite ← Lusaka)
(1, 1, 20, 195.00),
(1, 2, 30, 82.00),
(1, 6, 24, 100.00),
-- SO 2 (Pick n Pay ← Lusaka)
(2, 3, 15, 70.00),
(2, 4, 50, 42.00),
(2, 10, 10, 78.00),
-- SO 3 (Spar ← Kitwe)
(3, 1, 30, 195.00),
(3, 2, 20, 82.00),
-- SO 4 (Choppies ← Lusaka)
(4, 7, 20, 100.00),
(4, 8, 20, 100.00),
(4, 13, 40, 25.00),
(4, 14, 15, 52.00),
-- SO 5 (Shoprite ← Kitwe) — pending
(5, 1, 40, 195.00),
(5, 16, 5, 298.00),
-- SO 6 (Melissa ← Lusaka) — pending
(6, 2, 10, 82.00),
(6, 4, 20, 42.00),
(6, 11, 12, 38.00);
GO

-- =============================================
-- STOCK TRANSACTIONS
-- (audit trail for received purchase orders)
-- =============================================
INSERT INTO StockTransactions (ProductId, LocationId, QuantityDelta, TransactionType, TransactionDate, ReferenceId, ReferenceType) VALUES
-- PO 1 received into Shelf A1 (LocationId 4)
(1, 4,  50, 'PurchaseReceipt', '2026-03-01', 1, 'PO'),
(2, 4,  80, 'PurchaseReceipt', '2026-03-01', 1, 'PO'),
(4, 4, 150, 'PurchaseReceipt', '2026-03-01', 1, 'PO'),
-- PO 2 received into Shelf A2 (LocationId 5)
(6, 5,  60, 'PurchaseReceipt', '2026-03-10', 2, 'PO'),
(7, 5,  40, 'PurchaseReceipt', '2026-03-10', 2, 'PO'),
(8, 5,  40, 'PurchaseReceipt', '2026-03-10', 2, 'PO'),
(9, 9, 200, 'PurchaseReceipt', '2026-03-10', 2, 'PO'),
-- PO 3 received into Shelf B1 and B2 (LocationId 7, 8)
(10, 7,  30, 'PurchaseReceipt', '2026-03-15', 3, 'PO'),
(11, 7,  60, 'PurchaseReceipt', '2026-03-15', 3, 'PO'),
(12, 7,  20, 'PurchaseReceipt', '2026-03-15', 3, 'PO'),
(13, 8, 100, 'PurchaseReceipt', '2026-03-15', 3, 'PO'),
(14, 8,  40, 'PurchaseReceipt', '2026-03-15', 3, 'PO'),
-- PO 4 received into Kitwe Bay 1A (LocationId 12)
(1, 12, 100, 'PurchaseReceipt', '2026-03-20', 4, 'PO'),
(2, 12,  60, 'PurchaseReceipt', '2026-03-20', 4, 'PO'),
-- SO 1 fulfilled from Shelf A1 and A2
(1, 4, -20, 'SalesFulfillment', '2026-03-05', 1, 'SO'),
(2, 4, -30, 'SalesFulfillment', '2026-03-05', 1, 'SO'),
(6, 5, -24, 'SalesFulfillment', '2026-03-05', 1, 'SO'),
-- SO 2 fulfilled
(3, 4, -15, 'SalesFulfillment', '2026-03-12', 2, 'SO'),
(4, 4, -50, 'SalesFulfillment', '2026-03-12', 2, 'SO'),
(10,7, -10, 'SalesFulfillment', '2026-03-12', 2, 'SO'),
-- SO 3 fulfilled from Kitwe
(1, 12, -30, 'SalesFulfillment', '2026-03-18', 3, 'SO'),
(2, 12, -20, 'SalesFulfillment', '2026-03-18', 3, 'SO'),
-- SO 4 fulfilled
(7, 5, -20, 'SalesFulfillment', '2026-03-25', 4, 'SO'),
(8, 5, -20, 'SalesFulfillment', '2026-03-25', 4, 'SO'),
(13,8, -40, 'SalesFulfillment', '2026-03-25', 4, 'SO'),
(14,8, -15, 'SalesFulfillment', '2026-03-25', 4, 'SO');
GO

PRINT '✅ Seed data inserted successfully!';