using MyApp.Models;
 
public class FavoriteService : IFavoriteService
{
    private readonly IFavoriteRepository _repo;
 
    public FavoriteService(IFavoriteRepository repo)
    {
        _repo = repo;
    }
 
    public async Task<List<FavoriteBookDto>> GetFavoriteBooksAsync(int userId)
    {
        var favorites = await _repo.GetFavoritesByUserAsync(userId);
 
        return favorites
            .Where(f => f.Book != null)
            .Select(f => new FavoriteBookDto
            {
                Bookid = f.Book.Bookid,
                Title = f.Book.Title,
                Imagepath = f.Book.Imagepath,
                Authorname = f.Book.Author?.Authorname,
                Publishername = f.Book.Publisher?.Publishername,
                Publishyear = f.Book.Publishyear
            })
            .ToList();
    }
 
    public async Task<bool> AddFavoriteAsync(int userId, int bookId)
    {
        if (await _repo.ExistsAsync(userId, bookId)) return false;
 
        var favorite = new Favoritebook
        {
            Userid = userId,
            Bookid = bookId,
            Createdat = DateTime.Now
        };
 
        return await _repo.AddAsync(favorite);
    }
 
    public async Task<bool> RemoveFavoriteAsync(int userId, int bookId)
    {
        return await _repo.RemoveAsync(userId, bookId);
    }
}