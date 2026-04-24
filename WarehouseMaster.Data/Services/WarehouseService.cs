using Microsoft.EntityFrameworkCore;
using WarehouseMaster.Data.Entities;

namespace WarehouseMaster.Data.Services;

public class WarehouseService(WarehouseMasterContext context)
{
    private readonly WarehouseMasterContext _context = context;

    // ─── READ ─────────────────────────────────────────────────────────────

    // Get every Warehouse — simple, no joins needed
    public async Task<List<Warehouse>> GetAllAsync()
    {
        return await _context.Warehouses
            .OrderBy(warehouse => warehouse.Name)
            .ToListAsync();
    }

    // Get one Warehouse by its ID
    public async Task<Warehouse?> GetByIdAsync (int warehouseId)
    {
        return await _context.Warehouses
            .FirstOrDefaultAsync(warehouse => warehouse.WarehouseId == warehouseId);
    }

    // ─── CREATE ───────────────────────────────────────────────────────────

    public async Task<Warehouse> CreateAsync(string name, string? address)
    {
        var warehouse = new Warehouse
                            {
                                Name = name,
                                Address = address
                            };

        _context.Warehouses.Add(warehouse);
        await _context.SaveChangesAsync();

        return warehouse;
    }

    // ─── UPDATE ───────────────────────────────────────────────────────────

    public async Task<bool> UpdateAsync(int warehouseId, string newName,string? newAddress)
    {
        var warehouse = await _context.Warehouses
            .FirstOrDefaultAsync(warehouse => warehouse.WarehouseId == warehouseId);

        if (warehouse is null) return false;

        warehouse.Name = newName;
        warehouse.Address = newAddress;
        await _context.SaveChangesAsync();

        return true;
    }

    // ─── DELETE ───────────────────────────────────────────────────────────

    public async Task<bool> DeleteAsync(int warehouseId)
    {
        var warehouse = await _context.Warehouses
            .FirstOrDefaultAsync(warehouse => warehouse.WarehouseId == warehouseId);

        if (warehouse is null) return false;

        _context.Warehouses.Remove(warehouse);
        await _context.SaveChangesAsync();

        return true;
    }
}