using Microsoft.EntityFrameworkCore;
using WarehouseMaster.Data.Entities;

namespace WarehouseMaster.Data.Services;

public class CategoryService(WarehouseMasterContext context)
{
    private readonly WarehouseMasterContext _context = context;

    // ─── READ ─────────────────────────────────────────────────────────────

    // Get every category — simple, no joins needed
    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    // Get one Category by its ID
    public async Task<Category?> GetByIdAsync (int categoryId)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(category => category.CategoryId == categoryId);
    }

    // ─── CREATE ───────────────────────────────────────────────────────────

    public async Task<Category> CreateAsync(string name)
    {
        var category = new Category
                            {
                                Name = name
                            };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return category;
    }

    // ─── UPDATE ───────────────────────────────────────────────────────────

    public async Task<bool> UpdateAsync(int categoryId, string newName)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(category => category.CategoryId == categoryId);

        if (category is null) return false;

        category.Name = newName;
        await _context.SaveChangesAsync();

        return true;
    }

    // ─── DELETE ───────────────────────────────────────────────────────────

    public async Task<bool> DeleteAsync(int categoryId)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(category => category.CategoryId == categoryId);

        if (category is null) return false;

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return true;
    }
}