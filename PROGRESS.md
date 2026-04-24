# WarehouseMaster — Learning Progress

## Project Overview

A full Inventory / Warehouse Management System built to learn C# and SQL
with a focus on all JOIN types.

| Item | Detail |
|------|--------|
| **Frontend** | Blazor Web App (.NET 10) |
| **Database** | SQL Server 2025 in Docker |
| **Data Access** | EF Core (simple CRUD) + Dapper (complex joins/reports) |
| **IDE** | Windsurf on Nobara Linux |
| **UI Library** | MudBlazor |

---

## Session 1 — 24 April 2026

### Concepts Covered

#### Architecture
| Concept | Summary |
|---------|---------|
| Separation of concerns | Why the solution has two projects |
| WarehouseMaster.Data | The "kitchen" — owns all database logic |
| WarehouseMaster.Web | The "dining room" — owns all UI logic |
| Three-layer sandwich | UI → Service Layer → DbContext + Entities |

---

#### C# Concepts
| Concept | Summary |
|---------|---------|
| Entity classes | One class per database table — properties not methods |
| Nullable reference types | `string` vs `string?`, `int` vs `int?` |
| Navigation properties | Raw FK (`int`) + object reference (`= null!`) |
| Collections | `ICollection<T> = new List<T>()` for one-to-many relationships |
| `decimal` vs `double` vs `float` | Always use `decimal` for money — never `float` or `double` |
| `async`/`await` and `Task<T>` | Non-blocking database calls — keeps app responsive |
| Dependency injection | Declaring needs rather than creating them |
| Service lifetimes | Singleton, Scoped, Transient — DbContext and services are Scoped |
| Expression-bodied properties | `decimal Total => Quantity * UnitPrice` |
| ValueTuples | `List<(int ProductId, int Quantity, decimal UnitPrice)>` |
| Discard operator | `_ = await ...` — explicitly ignoring a return value |
| `is null` vs `== null` | Pattern matching (`is null`) preferred in modern C# |
| Null-forgiving operator | `= null!` for required navigation properties |

---

#### EF Core Concepts
| Concept | Summary |
|---------|---------|
| `DbContext` | The gatekeeper between C# and SQL Server |
| `DbSet<T>` | EF Core's representation of a database table |
| `OnModelCreating` | Resolving naming convention mismatches |
| `HasPrecision(18, 2)` | Matching SQL `DECIMAL(18,2)` — prevents silent truncation |
| `HasKey()` | Explicit primary key when name doesn't follow convention |
| Eager loading | `.Include()` loads navigation properties in the same query |
| Change tracker | EF Core detects modified properties automatically |
| Migrations | Version control for database schema |
| Baseline migration | Syncing EF Core to a database whose tables already exist |

---

#### SQL Concepts
| Concept | Summary |
|---------|---------|
| `INNER JOIN` | Only matched rows from both tables |
| `LEFT JOIN` | All rows from left table, matched from right — NULL if no match |
| `RIGHT JOIN` | All rows from right table, matched from left — NULL if no match |
| `FULL OUTER JOIN` | All rows from both tables — NULLs fill gaps on either side |
| `CROSS JOIN` | Every possible combination of rows — the Cartesian product |
| `GROUP BY` | Collapse rows sharing the same values into one row |
| `SUM`, `COUNT` | Aggregate functions — must be used with `GROUP BY` |
| `COALESCE` | Replace NULL with a default value e.g. `COALESCE(SUM(...), 0)` |
| `CASE WHEN` | SQL's if/else expression |
| Table aliases | `FROM Products AS product` |
| Column aliases | `product.Name AS ProductName` — must match DTO property name for Dapper |
| Parameterised queries | `@WarehouseId` — prevents SQL injection |
| SQL injection | Never concatenate user input into SQL strings |
| CTE | Common Table Expression — named temporary result set |
| Recursive CTE | Anchor + recursive member + `UNION ALL` — traverses hierarchies |
| Self-join | A table joining to itself e.g. `Locations` hierarchy |
| Infinite recursion | SQL Server default `MAXRECURSION` is 100 — circular references cause this |

---

#### Dapper Concepts
| Concept | Summary |
|---------|---------|
| `QueryAsync<T>` | Execute SQL and map results to a C# class |
| Column name matching | SQL alias must match DTO property name exactly |
| Multi-mapping | Splitting flat rows into header + line objects |
| `splitOn` | Tells Dapper where to split a row into multiple objects |
| `dynamic` return type | For ad-hoc queries without a fixed DTO |
| `using var connection` | Auto-dispose pattern — connection closes when method exits |

---

#### Design Patterns
| Pattern | Summary |
|---------|---------|
| Junction table | `Inventory` sits between `Products` and `Locations` |
| Header-line pattern | `PurchaseOrder` + `PurchaseOrderLines` — one header, many lines |
| Audit trail | `StockTransactions` as permanent history — never updated or deleted |
| Price snapshotting | `UnitPrice` on order lines preserves historical price |
| Polymorphic association | `ReferenceId` + `ReferenceType` — one column serves multiple purposes |
| DTO | Data Transfer Object — purpose-built container for a specific query result |
| Soft delete safety | Check `ChildLocations.Any()` before deleting a location |

---

## What Was Built

### Entities (`WarehouseMaster.Data/Entities/`)

| File | Key Points |
|------|------------|
| `Category.cs` | Simplest entity — `CategoryId`, `Name`, navigation to `Products` |
| `Supplier.cs` | Nullable `ContactName` and `Email` — navigation to `Products` and `PurchaseOrders` |
| `Warehouse.cs` | Nullable `Address` — navigation to `Locations`, `PurchaseOrders`, `SalesOrders` |
| `Location.cs` | Self-referencing — `ParentLocationId` + `ParentLocation` + `ChildLocations` |
| `Product.cs` | Most connected entity — FK to `Category` and `Supplier`, navigation to 4 collections |
| `Inventory.cs` | Junction table — FK to `Product` and `Location`, holds `Quantity` |
| `StockTransaction.cs` | Audit trail — `QuantityDelta` (positive = in, negative = out), polymorphic `ReferenceId` |
| `PurchaseOrder.cs` | Header — FK to `Supplier` and `Warehouse`, navigation to `Lines` |
| `PurchaseOrderLine.cs` | Line — FK to `PurchaseOrder` and `Product`, `UnitPrice` snapshot |
| `Customer.cs` | Simple — `CustomerId`, `Name`, navigation to `SalesOrders` |
| `SalesOrder.cs` | Header — FK to `Customer` and `Warehouse`, navigation to `Lines` |
| `SalesOrderLine.cs` | Line — FK to `SalesOrder` and `Product`, `UnitPrice` snapshot |

---

### DTOs (`WarehouseMaster.Data/DTOs/`)

| File | Purpose | Key Fields |
|------|---------|------------|
| `ProductSummaryDto.cs` | Flat product list with category, supplier, total stock | `TotalStock` computed by `SUM` + `GROUP BY` |
| `InventoryDetailDto.cs` | Full inventory view across all locations | `IsBelowReorderLevel` computed by `CASE WHEN` |
| `LocationHierarchyDto.cs` | Full location tree with paths and depth | `FullPath` built by recursive CTE e.g. `Lusaka Central > Aisle A > Shelf A1` |
| `PurchaseOrderSummaryDto.cs` | One row per order for list view | `TotalLines`, `TotalUnits`, `TotalValue` via aggregates |
| `PurchaseOrderDetailDto.cs` | Full order header with lines collection | `TotalValue` expression-bodied property — `Lines.Sum(...)` |
| `PurchaseOrderLineDto.cs` | Individual line within a purchase order | `LineTotal` expression-bodied property — `Quantity * UnitPrice` |
| `SalesOrderSummaryDto.cs` | One row per order for list view | Mirrors `PurchaseOrderSummaryDto` |
| `SalesOrderDetailDto.cs` | Full order header with lines collection | Mirrors `PurchaseOrderDetailDto` |
| `SalesOrderLineDto.cs` | Individual line within a sales order | Mirrors `PurchaseOrderLineDto` |

---

### Services (`WarehouseMaster.Data/Services/`)

| File | Written | JOIN Types Used | Key Concepts Introduced |
|------|---------|-----------------|------------------------|
| `CategoryService.cs` | Independently | None — EF Core only | Full EF Core CRUD pattern |
| `SupplierService.cs` | Independently | None — EF Core only | Nullable parameters, price snapshotting lesson |
| `WarehouseService.cs` | Independently | None — EF Core only | Pattern consolidation |
| `CustomerService.cs` | Independently | None — EF Core only | Pattern consolidation |
| `ProductService.cs` | With guidance | `INNER JOIN`, `LEFT JOIN` | First Dapper query, DTOs, `GROUP BY`, `COALESCE` |
| `InventoryService.cs` | With guidance | Chained `INNER JOIN` × 4 | `CASE WHEN`, parameterised queries, SQL injection |
| `PurchaseOrderService.cs` | With guidance | `INNER JOIN`, `LEFT JOIN`, `FULL OUTER JOIN` | Multi-mapping, `splitOn`, `dynamic`, `RemoveRange` |
| `SalesOrderService.cs` | With guidance | `INNER JOIN`, `LEFT JOIN`, `CROSS JOIN` | CROSS JOIN + LEFT JOIN matrix pattern |
| `LocationService.cs` | With guidance | Recursive CTE, Self-join | Recursive CTE, `FullPath` building, `Depth` tracking |

---

### DbContext (`WarehouseMaster.Data/WarehouseMasterContext.cs`)

| Configuration | Reason |
|---------------|--------|
| `HasKey(po => po.POId)` | `POId` doesn't follow `[ClassName]Id` convention |
| `HasKey(pol => pol.POLineId)` | `POLineId` doesn't follow convention |
| `HasKey(so => so.SOId)` | `SOId` doesn't follow convention |
| `HasKey(sol => sol.SOLineId)` | `SOLineId` doesn't follow convention |
| `HasPrecision(18, 2)` on all `UnitPrice` properties | Matches SQL `DECIMAL(18,2)` — prevents truncation warnings |
| `HasOne / WithMany / HasForeignKey` on `Location` | Explicit self-referencing relationship configuration |
| `OnDelete(DeleteBehavior.Restrict)` on `Location` | Prevents deleting a parent that still has children |

---

### Migrations (`WarehouseMaster.Data/Migrations/`)

| Migration | Type | Notes |
|-----------|------|-------|
| `20260407125653_InitialSchema` | Baseline | Tables pre-existed from SQL script — inserted into `__EFMigrationsHistory` manually |

---

### Database (`WarehouseMaster/db/`)

| File | Purpose |
|------|---------|
| `docker-compose.yml` | SQL Server 2025 Developer edition in Docker on port 1433 |
| `initial_db_setup.sql` | Creates all 11 tables with correct schema and foreign keys |
| `seed_data.sql` | Realistic Zambian warehouse data — see breakdown below |

#### Seed Data Summary

| Table | Records | Notes |
|-------|---------|-------|
| `Categories` | 5 | Dry Goods, Beverages, Household Supplies, Personal Care, Agricultural Inputs |
| `Suppliers` | 5 | Zambeef, National Milling, Coca-Cola, Unilever, Omnia — Omnia has no contact details |
| `Warehouses` | 3 | Lusaka Central, Kitwe Depot, Ndola Distribution |
| `Locations` | 15 | Two-level hierarchy — aisles/zones at level 0, shelves/bays at level 1 |
| `Products` | 16 | Realistic Zambian grocery and agricultural products |
| `Customers` | 5 | Shoprite, Pick n Pay, Spar, Choppies, Melissa Grocery |
| `Inventory` | 22 | Spread across multiple locations — several deliberately below reorder level |
| `PurchaseOrders` | 6 | Mix of Received and Pending |
| `PurchaseOrderLines` | 18 | Price snapshots differ slightly from current product prices in some cases |
| `SalesOrders` | 6 | Mix of Fulfilled and Pending |
| `SalesOrderLines` | 17 | — |
| `StockTransactions` | 26 | Full audit trail for all received POs and fulfilled SOs |

---

### Web Project (`WarehouseMaster.Web/`)

| File | State |
|------|-------|
| `Program.cs` | DbContext + all 9 services registered with `AddScoped` |
| `appsettings.json` | Connection string pointing to Docker SQL Server on `localhost,1433` |
| Blazor pages | Default template only — no warehouse pages built yet |

---

## Current State

| Layer | Status |
|-------|--------|
| Entities | ✅ Complete — 12 classes |
| DTOs | ✅ Complete — 9 classes |
| Services | ✅ Complete — 9 classes |
| DbContext | ✅ Complete and configured |
| Migrations | ✅ Baseline in sync |
| Database | ✅ Running in Docker with seed data |
| Blazor UI | ⏳ Not started — default template only |

---

## What Comes Next

| Step | Description |
|------|-------------|
| 1 | MudBlazor setup — replace default layout with MudBlazor theme and navigation |
| 2 | Categories page — first Blazor page, introduces the Blazor component model |
| 3 | Products page — displays `ProductSummaryDto` from Dapper query |
| 4 | Inventory dashboard — low stock alerts, warehouse filter |
| 5 | Purchase orders — header-line UI with order detail view |
| 6 | Sales orders — mirrors purchase orders |
| 7 | Location hierarchy — tree view using recursive CTE results |
| 8 | Supplier performance dashboard — advanced reporting queries |
| 9 | Stock transaction history — audit trail viewer |
| 10 | Authentication — ASP.NET Identity, Admin and WarehouseStaff roles |

---

## Key Rules to Never Forget

| Rule | Why |
|------|-----|
| Always use parameterised queries (`@Param`) | Prevents SQL injection — non-negotiable |
| EF Core for simple CRUD, Dapper for complex joins | Hybrid approach — right tool for the right job |
| Entities are singular, DbSets and tables are plural | `Product` class, `Products` DbSet and table |
| `= null!` for required navigation properties | Tells compiler EF Core will always populate it |
| `decimal` for all money values | `float` and `double` are imprecise — never use for currency |
| `async`/`await` on every database call | Keeps the application responsive — never block the thread |
| Recursive CTEs need `UNION ALL` not `UNION` | `UNION` removes duplicates and breaks recursion logic |
| `MAXRECURSION` default is 100 | Circular references cause infinite recursion and an error |
| `LEFT JOIN` keeps rows with no match on the right | `INNER JOIN` would silently hide products with no inventory |
| `GROUP BY` required with `SUM`, `COUNT` etc. | Every non-aggregated column must be in `GROUP BY` |
| `COALESCE(SUM(...), 0)` pattern | `SUM` of zero rows returns NULL — `COALESCE` converts it to 0 |
| Check `ChildLocations.Any()` before deleting | Never orphan child location records |
| Price snapshotting on order lines | Historical prices must be preserved — product price can change |
