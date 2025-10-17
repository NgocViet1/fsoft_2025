using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp2.Models;
 
public class FavoritesModel : PageModel
{
    private readonly IFavoriteService _favoriteService;
 
    public FavoritesModel(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }
 
public List<FavoriteBookDto> FavoriteBooks { get; set; } = new();
    public List<int> FavoriteBookIds { get; set; } = new();
 
    public async Task<IActionResult> OnGetAsync()
    {
        var userId = HttpContext.Session.GetInt32("UserID");
        if (userId == null)
        {
            TempData["ToastMessage"] = "Bạn cần đăng nhập để xem sách yêu thích.";
            TempData["ToastType"] = "error";
            return RedirectToPage("/Account/Login");
        }
 
        FavoriteBooks = await _favoriteService.GetFavoriteBooksAsync(userId.Value);
        FavoriteBookIds = FavoriteBooks.Select(b => b.Bookid).ToList();
 
        return Page();
    }
     public async Task<IActionResult> OnPostFavoriteAsync(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserID");
        if (userId == null) return RedirectToPage("/Account/Login");
 
        var success = await _favoriteService.AddFavoriteAsync(userId.Value, id);
 
        TempData["ToastMessage"] = success
            ? "Đã thêm vào danh sách yêu thích."
            : "Sách đã có trong danh sách yêu thích.";
        TempData["ToastType"] = "success";
 
        return RedirectToPage();
    }
 public async Task<IActionResult> OnPostRemoveFavoriteAsync(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserID");
        if (userId == null) return RedirectToPage("/Account/Login");
 
        var success = await _favoriteService.RemoveFavoriteAsync(userId.Value, id);
 
        if (success)
        {
            TempData["ToastMessage"] = "Đã bỏ khỏi danh sách yêu thích.";
            TempData["ToastType"] = "success";
        }
 
        return RedirectToPage();
    }
 
}