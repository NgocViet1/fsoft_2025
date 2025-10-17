using Microsoft.EntityFrameworkCore;
using MyApp.Models;
 
public class FavoriteRepository : IFavoriteRepository
{
    private readonly Books2Context _context;
 
    public FavoriteRepository(Books2Context context)
    {
        _context = context;
    }
 
    public async Task<List<Favoritebook>> GetFavoritesByUserAsync(int userId)
    {
        return await _context.Favoritebooks
            .Where(f => f.Userid == userId)
            .Include(f => f.Book)
                .ThenInclude(b => b.Author)
            .Include(f => f.Book)
                .ThenInclude(b => b.Publisher)
            .ToListAsync();
    }
 
    public async Task<bool> ExistsAsync(int userId, int bookId)
    {
        return await _context.Favoritebooks
            .AnyAsync(f => f.Userid == userId && f.Bookid == bookId);
    }
 
    public async Task<bool> AddAsync(Favoritebook favorite)
    {
        _context.Favoritebooks.Add(favorite);
        return await _context.SaveChangesAsync() > 0;
    }
 
    public async Task<bool> RemoveAsync(int userId, int bookId)
    {
        var favorite = await _context.Favoritebooks
            .FirstOrDefaultAsync(f => f.Userid == userId && f.Bookid == bookId);
 
        if (favorite == null) return false;
 
        _context.Favoritebooks.Remove(favorite);
        return await _context.SaveChangesAsync() > 0;
    }
}
 