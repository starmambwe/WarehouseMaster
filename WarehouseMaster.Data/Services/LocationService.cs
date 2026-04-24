using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WarehouseMaster.Data.DTOs;
using WarehouseMaster.Data.Entities;

namespace WarehouseMaster.Data.Services;

public class LocationService(WarehouseMasterContext context, IConfiguration configuration)
{
    private readonly WarehouseMasterContext _context = context;
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string not found.");

    // ─── READ — Dapper + Raw SQL ──────────────────────────────────────────

    // Get the full location hierarchy for all warehouses
    // Demonstrates RECURSIVE CTE + SELF JOIN
    public async Task<List<LocationHierarchyDto>> GetFullHierarchyAsync()
    {
        const string sql =
        """
            WITH LocationHierarchy AS
            (
                -- ANCHOR: top-level locations (no parent)
                SELECT
                    location.LocationId,
                    location.Name AS LocationName,
                    location.ParentLocationId,
                    location.WarehouseId,
                    CAST(location.Name AS NVARCHAR(MAX)) AS FullPath,
                    0 AS Depth
                FROM
                    Locations AS location
                WHERE
                    location.ParentLocationId IS NULL

                UNION ALL

                -- RECURSIVE MEMBER: find children of current level
                SELECT
                    child.LocationId,
                    child.Name AS LocationName,
                    child.ParentLocationId,
                    child.WarehouseId,
                    CAST
                    (
                       hierarchy.FullPath + ' > ' + child.Name AS NVARCHAR(MAX)
                    ) AS FullPath,
                    hierarchy.Depth +1 AS Depth
                FROM
                    locations AS child
                        INNER JOIN
                            LocationHierarchy AS hierarchy ON child.ParentLocationId = hierarchy.LocationId
            )
            SELECT
                hierarchy.LocationId,
                hierarchy.LocationName,
                warehouse.Name AS WarehouseName,
                hierarchy.FullPath,
                hierarchy.Depth,
                hierarchy.ParentLocationId,
                COALESCE(SUM(inventory.Quantity), 0) AS TotalStock
            FROM
                LocationHierarchy AS hierarchy
                    INNER JOIN
                        Warehouses AS warehouse ON hierarchy.WarehouseId = warehouse.WarehouseId
                    LEFT JOIN
                        Inventory AS inventory ON inventory.LocationId = hierarchy.LocationId
            GROUP BY
                hierarchy.LocationId,
                hierarchy.LocationName,
                warehouse.Name,
                hierarchy.FullPath,
                hierarchy.Depth,
                hierarchy.ParentLocationId
            ORDER BY
                hierarchy.FullPath
        """;

        using var connection = new SqlConnection(_connectionString);
        var results = await connection.QueryAsync<LocationHierarchyDto>(sql);

        return [.. results];
    }

    // Get hierarchy for a specific warehouse only
    public async Task<List<LocationHierarchyDto>> GetHierarchyByWarehouse(int warehouseId)
    {
        const string sql =
        """
            WITH LocationHierarchy AS
            (
                -- ANCHOR: top-level locations in this warehouse
                SELECT
                    location.LocationId,
                    location.Name AS LocationName,
                    location.ParentLocationId,
                    location.WarehouseId,
                    CAST(location.Name AS NVARCHAR(MAX)) AS FullPath,
                    0 AS Depth
                FROM
                    Locations As location
                WHERE
                    location.ParentLocationId IS NULL
                    AND
                    location.WarehouseId = @warehouseId
                
                UNION ALL

                -- RECURSIVE MEMBER: children of current level
                SELECT
                    child.LocationId,
                    child.Name AS LocationName,
                    child.ParentLocationId,
                    child.WarehouseId,
                    CAST
                    (
                        hierarchy.FullPath + ' > ' + child.Name AS NVARCHAR(MAX)
                    ) AS FullPath,
                    hierarchy.Depth + 1 AS Depth
                FROM
                    Locations AS child
                        INNER JOIN
                            LocationHierarchy AS hierarchy ON child.ParentLocationId = hierarchy.LocationId
            )
            SELECT
                hierarchy.LocationId,
                hierarchy.LocationName,
                warehouse.Name AS WarehouseName,
                hierarchy.FullPath,
                hierarchy.Depth,
                hierarchy.ParentLocationId,
                COALESCE(SUM(inventory.Quantity), 0) AS TotalStock
            FROM
                LocationHierarchy AS hierarchy
                    INNER JOIN
                        Warehouses AS warehouse ON hierarchy.WarehouseId = warehouse.WarehouseId
                    LEFT JOIN
                        Inventory AS inventory ON inventory.LocationId = hierarchy.LocationId
            GROUP BY
                hierarchy.LocationId,
                hierarchy.LocationName
                hierarchy.Name,
                hierarchy.FullPath,
                hierarchy.Depth,
                hierarchy.ParentLocationId
            ORDER BY
            hierarchy.FullPath
        """;

        using var connection = new SqlConnection(_connectionString);
        var results = await connection.QueryAsync<LocationHierarchyDto>
            (
                sql,
                new { WarehouseId = warehouseId }
            );
        
        return [.. results];
    }

    // ─── READ — EF Core ───────────────────────────────────────────────────

    public async Task<List<Location>> GetByWarehouseAsync(int warehouseId)
    {
        return await _context.Locations
            .Include(location => location.ChildLocations)
            .Where  (location =>    location.WarehouseId == warehouseId
                                    &&
                                    location.ParentLocationId == null
                    )
            .OrderBy(location => location.Name)
            .ToListAsync();
    }

    public async Task<Location?> GetByIdAsync(int locationId)
    {
        return await _context.Locations
            .Include(location => location.ParentLocation)
            .Include(location => location.ChildLocations)
            .FirstOrDefaultAsync(location => location.LocationId == locationId);
    }

    // ─── CREATE ───────────────────────────────────────────────────────────

    public async Task<bool> UpdateAsync(int locationId, string newName)
    {
        var location = await _context.Locations
            .FirstOrDefaultAsync(location => location.LocationId == locationId);

        if (location is null) return false;

        location.Name = newName;
        await _context.SaveChangesAsync();

        return true;
    }

    // ─── DELETE ───────────────────────────────────────────────────────────

    public async Task<bool> DeleteAsync(int locationId)
    {
        var location = await _context.Locations
            .Include(location => location.ChildLocations)
            .FirstOrDefaultAsync(location => location.LocationId == locationId);

        if (location is null) return false;

        if (location.ChildLocations.Any())
            return false;

        _context.Locations.Remove(location);
        await _context.SaveChangesAsync();

        return true;
    }
}