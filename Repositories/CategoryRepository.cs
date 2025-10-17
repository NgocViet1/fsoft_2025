using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;
 
public class CategoryRepository : ICategoryRepository
{
    private readonly Books2Context _context;
    public CategoryRepository(Books2Context context)
    {
        _context = context;
    }
 
    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }
 
    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories.FindAsync(id);
    }
 
    public async Task<Category> AddAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }
 
    public async Task<bool> UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        return await _context.SaveChangesAsync() > 0;
    }
 
    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return false;
        _context.Categories.Remove(category);
        return await _context.SaveChangesAsync() > 0;
    }
 
    public async Task<IEnumerable<Category>> SearchAsync(string keyword)
    {
        return await _context.Categories
            .Where(c => c.Categoryname.Contains(keyword))
            .ToListAsync();
    }
 
        public async Task<Category?> GetByNameAsync(string name)
    {
       
        var normalizedName = name.Trim().ToLower();
        return await _context.Categories
            .FirstOrDefaultAsync(c => c.Categoryname.ToLower() == normalizedName);
    }
}