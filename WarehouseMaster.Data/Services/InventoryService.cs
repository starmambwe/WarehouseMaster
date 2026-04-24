using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WarehouseMaster.Data.DTOs;
using WarehouseMaster.Data.Entities;

namespace WarehouseMaster.Data.Services;

public class InventoryService(WarehouseMasterContext context, IConfiguration configuration)
{
    private readonly WarehouseMasterContext _context = context;
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string not found.");

    // ─── READ — Dapper + Raw SQL ──────────────────────────────────────────

    // Get full inventory detail across all warehouses
    // Demonstrates INNER JOIN across four tables
    public async Task<List<InventoryDetailDto>> GetInventoryDetailAsync()
    {
        const string sql =
        """
            SELECT
                inventory.InventoryId,
                product.Name AS ProductName,
                category.Name AS CategoryName,
                warehouse.Name AS WarehouseName,
                location.Name AS LocationName,
                inventory.Quantity,
                product.ReorderLevel
                    CASE
                        WHEN
                            inventory.Quantity < product.ReorderLevel
                        THEN
                            1
                        ELSE
                            0
                    END AS
                        IsBelowReorderLevel
            FROM
                Inventory AS inventory
                    INNER JOIN
                        Products AS product ON inventory.ProductId = product.ProductId
                    INNER JOIN
                        Categories AS category ON product.CategoryId = category.CategoryId
                    INNER JOIN
                        Locations AS location ON inventory.LocationId = location.LocationId
                    INNER JOIN
                        Warehouses AS warehouse ON location.WarehouseId = warehouse.WarehouseId
            ORDER BY
                warehouse.Name,
                location.Name,
                product.Name;
        """;

        using var connection = new SqlConnection(_connectionString);
        var results = await connection.QueryAsync<InventoryDetailDto>(sql);
        
        return [.. results];
    }

    // Get only items below their reorder level — low stock alert
    // Same joins, filtered with WHERE
    public async Task<List<InventoryDetailDto>> GetLowStockAsync()
    {
        const string sql =
        """
            SELECT
                inventory.InventoryId,
                product.Name AS ProductName,
                category.Name AS CategoryName,
                warehouse.Name AS WarehouseName,
                location.Name AS LocationName,
                inventory.Quantity,
                product.ReorderLevel,
                    CAST
                        (1 AS BIT)
                    AS
                        IsBelowReorderLevel
            FROM
                Inventory AS inventory
                    INNER JOIN
                        Products AS product ON inventory.ProductId = product.ProductId
                    INNER JOIN
                        Categories AS category ON product.CategoryId = category.CategoryId
                    INNER JOIN
                        Locations AS location ON inventory.LocationId = location.LocationId
                    INNER JOIN
                        Warehouses AS warehouse ON location.WarehouseId = warehouse.WarehouseId
            WHERE
                inventory.Quantity < product.ReorderLevel
            ORDER BY
                inventory.Quantity ASC,
                product.Name;
        """;

        using var connection = new SqlConnection(_connectionString);
        var results = await connection.QueryAsync<InventoryDetailDto>(sql);

        return [.. results];
    }

    // Get inventory for a specific warehouse
    public async Task<List<InventoryDetailDto>> GetByWarehouseAsync(int warehouseId)
    {
        const string sql =
        """
            SELECT
                inventory.InventoryId,
                product.Name AS ProductName,
                category.Name AS CategoryName,
                warehouse.Name AS WarehouseName,
                location.Name AS LocationName,
                invetory.Quantity,
                product.ReorderLevel,
                    CASE
                        WHEN
                            inventory.Quantity < product.ReorderLevel
                        THEN
                            1
                        ELSE
                            0
                    END AS
                        IsBelowReorderLevel
            FROM
                Inventory AS inventory
                    INNER JOIN
                        Products AS product ON inventory.ProductId = product.ProductId
                    INNER JOIN
                        Categories AS category ON product.CategoryId = category.CategoryId
                    INNER JOIN
                        Locations AS location ON inventory.LocationId = location.LocationId
                    INNER JOIN
                        Warehouses AS warehouse ON location.WarehouseId = warehouse.WarehouseId
            WHERE
                warehouse.WarehouseId = @warehouseId
            ORDER BY
                location.Name,
                product.Name;
        """;
        
        using var connection = new SqlConnection(_connectionString);
        var results = await connection.QueryAsync<InventoryDetailDto>(sql, new { WarehouseId = warehouseId });
        
        return [.. results];
    }

    // ─── READ — EF Core ───────────────────────────────────────────────────

    // Get a single inventory record by ID — simple EF Core lookup
    public async Task<Inventory?> GetByIdAsync(int inventoryId)
    {
        return await _context.Inventories
            .Include(inventory => inventory.Product)
            .Include(inventory => inventory.Location)
            .FirstOrDefaultAsync(inventory => inventory.InventoryId == inventoryId);
    }

    // ─── CREATE ───────────────────────────────────────────────────────────

    public async Task<Inventory> CreateAsync(int productId, int locationId, int quantity)
    {
        var inventory = new Inventory
        {
            ProductId = productId,
            LocationId = locationId,
            Quantity = quantity
        };

        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();

        return inventory;
    }

    // ─── UPDATE ───────────────────────────────────────────────────────────

    public async Task<bool> UpdateQuantityAsync(int inventoryId, int newQuantity)
    {
        var inventory = await _context.Inventories
            .FirstOrDefaultAsync(inventory => inventory.InventoryId == inventoryId);

        if (inventory is null) return false;

        inventory.Quantity = newQuantity;
        await _context.SaveChangesAsync();

        return true;
    }

    // ─── DELETE ───────────────────────────────────────────────────────────
    public async Task<bool> DeleteAsync(int inventoryId)
    {
        var inventory = await _context.Inventories
            .FirstOrDefaultAsync(inventory => inventory.InventoryId == inventoryId);

        if (inventory is null) return false;

        _context.Inventories.Remove(inventory);
        await _context.SaveChangesAsync();

        return true;
    }
}