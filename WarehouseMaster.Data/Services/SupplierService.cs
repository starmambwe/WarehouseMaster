using Microsoft.EntityFrameworkCore;
using WarehouseMaster.Data.Entities;

namespace WarehouseMaster.Data.Services;

public class SupplierService(WarehouseMasterContext context)
{
    private readonly WarehouseMasterContext _context = context;

    // ─── READ ─────────────────────────────────────────────────────────────

    // Get every Supplier — simple, no joins needed
    public async Task<List<Supplier>> GetAllAsync()
    {
        return await _context.Suppliers
            .OrderBy(supplier => supplier.Name)
            .ToListAsync();
    }

    // Get one Supplier by its ID
    public async Task<Supplier?> GetByIdAsync (int supplierId)
    {
        return await _context.Suppliers
            .FirstOrDefaultAsync(supplier => supplier.SupplierId == supplierId);
    }

    // ─── CREATE ───────────────────────────────────────────────────────────

    public async Task<Supplier> CreateAsync(string name, string? contactName, string? email)
    {
        var supplier = new Supplier
                            {
                                Name = name,
                                ContactName = contactName,
                                Email = email
                            };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        return supplier;
    }

    // ─── UPDATE ───────────────────────────────────────────────────────────

    public async Task<bool> UpdateAsync(int supplierId, string newName,string? newContactName, string? newEmail)
    {
        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(supplier => supplier.SupplierId == supplierId);

        if (supplier is null) return false;

        supplier.Name = newName;
        supplier.ContactName = newContactName;
        supplier.Email = newEmail;
        await _context.SaveChangesAsync();

        return true;
    }

    // ─── DELETE ───────────────────────────────────────────────────────────

    public async Task<bool> DeleteAsync(int supplierId)
    {
        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(supplier => supplier.SupplierId == supplierId);

        if (supplier is null) return false;

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();

        return true;
    }
}