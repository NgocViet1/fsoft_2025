public interface IFavoriteService
{
    Task<List<FavoriteBookDto>> GetFavoriteBooksAsync(int userId);
    Task<bool> AddFavoriteAsync(int userId, int bookId);
    Task<bool> RemoveFavoriteAsync(int userId, int bookId);
}
 