using Microsoft.EntityFrameworkCore;
using WarehouseMaster.Data.Entities;

namespace WarehouseMaster.Data.Services;

public class CustomerService(WarehouseMasterContext context)
{
    private readonly WarehouseMasterContext _context = context;

    // ─── READ ─────────────────────────────────────────────────────────────

    // Get every Customer — simple, no joins needed
    public async Task<List<Customer>> GetAllAsync()
    {
        return await _context.Customers
            .OrderBy(customer => customer.Name)
            .ToListAsync();
    }

    // Get one Customer by its ID
    public async Task<Customer?> GetByIdAsync (int customerId)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(customer => customer.CustomerId == customerId);
    }

    // ─── CREATE ───────────────────────────────────────────────────────────

    public async Task<Customer> CreateAsync(string name)
    {
        var customer = new Customer
                            {
                                Name = name
                            };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return customer;
    }

    // ─── UPDATE ───────────────────────────────────────────────────────────

    public async Task<bool> UpdateAsync(int customerId, string newName)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(customer => customer.CustomerId == customerId);

        if (customer is null) return false;

        customer.Name = newName;
        await _context.SaveChangesAsync();

        return true;
    }

    // ─── DELETE ───────────────────────────────────────────────────────────

    public async Task<bool> DeleteAsync(int customerId)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(customer => customer.CustomerId == customerId);

        if (customer is null) return false;

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        return true;
    }
}