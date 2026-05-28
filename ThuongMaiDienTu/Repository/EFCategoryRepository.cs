using Microsoft.EntityFrameworkCore;
using ThuongMaiDienTu.Models;
using ThuongMaiDienTu.Repository;

public class EFCategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public EFCategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task<Category> GetByIdAsync(int id)
    {
        return await _context.Categories.SingleOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category != null)
        {
            // Delete all products that belong to this category first
            var products = _context.Products.Where(p => p.CategoryId == id);
            _context.Products.RemoveRange(products);

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}