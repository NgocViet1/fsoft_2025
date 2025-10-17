using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;
 
public class PublisherRepository : IPublisherRepository
{
    private readonly Books2Context _context;
    public PublisherRepository(Books2Context context)
    {
        _context = context;
    }
 
    public async Task<IEnumerable<Publisher>> GetAllAsync()
    {
        return await _context.Publishers.ToListAsync();
    }
 
    public async Task<Publisher?> GetByIdAsync(int id)
    {
        return await _context.Publishers.FindAsync(id);
    }
 
    public async Task<Publisher> AddAsync(Publisher publisher)
    {
        _context.Publishers.Add(publisher);
        await _context.SaveChangesAsync();
        return publisher;
    }
 
    public async Task<bool> UpdateAsync(Publisher publisher)
    {
        _context.Publishers.Update(publisher);
        return await _context.SaveChangesAsync() > 0;
    }
 
    public async Task<bool> DeleteAsync(int id)
    {
        var publisher = await _context.Publishers.FindAsync(id);
        if (publisher == null) return false;
        _context.Publishers.Remove(publisher);
        return await _context.SaveChangesAsync() > 0;
    }
 
    public async Task<IEnumerable<Publisher>> SearchAsync(string keyword)
    {
        return await _context.Publishers
            .Where(p => p.Publishername.Contains(keyword))
            .ToListAsync();
    }
   
     public async Task<Publisher?> GetByNameAsync(string name)
    {
        var normalizedName = name.Trim().ToLower();
        return await _context.Publishers
            .FirstOrDefaultAsync(p => p.Publishername.ToLower() == normalizedName);
    }
}