using MyApp.Models;
 
public interface IFavoriteRepository
{
    Task<List<Favoritebook>> GetFavoritesByUserAsync(int userId);
    Task<bool> ExistsAsync(int userId, int bookId);
    Task<bool> AddAsync(Favoritebook favorite);
    Task<bool> RemoveAsync(int userId, int bookId);
}