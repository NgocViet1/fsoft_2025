// using Microsoft.AspNetCore.Mvc.RazorPages;
// using Microsoft.AspNetCore.Mvc.Rendering;
// using Microsoft.EntityFrameworkCore;
// using MyApp.Models;
 
// public class HomeModel : PageModel
// {
//     private readonly BooksContext _context;
 
//     public HomeModel(BooksContext context)
//     {
//         _context = context;
//     }
 
//     public List<Book> Books { get; set; } = new();
//     public string Title { get; set; } = string.Empty;
//     public string Publishername { get; set; } = string.Empty;
//     public int? Publishyear { get; set; }
 
//         public string Authorname { get; set; } = string.Empty;
 
//     public List<SelectListItem> PublisherOptions { get; set; } = new();
//     public void OnGet(string title, string publishername, int? publishyear,string authorname)
//     {
//         Title = title;
//         Publishername = publishername;
//         Publishyear = publishyear;
//         Authorname = authorname;
 
//         PublisherOptions = _context.Publishers
//             .Select(p => new SelectListItem
//             {
//                 Value = p.Publishername,
//                 Text = p.Publishername
//             })
//             .ToList();
 
 
//         var query = _context.Books
//      .Include(b => b.Author)
//      .Include(b => b.Publisher)
//      .AsQueryable();
//         if (!string.IsNullOrEmpty(title))
//             query = query.Where(b => b.Title.ToLower().Contains(title.ToLower()));
 
 
//         if (!string.IsNullOrEmpty(publishername))
//             query = query.Where(b => b.Publisher.Publishername.ToLower().Contains(publishername.ToLower()));
 
//         if (publishyear.HasValue)
//             query = query.Where(b => b.Publishyear == publishyear.Value);
//             if (!string.IsNullOrEmpty(authorname))
//             query = query.Where(b => b.Author.Authorname.ToLower().Contains(authorname.ToLower()));
 
//         Books = query.ToList();
 
 
 
//     }
 
// }
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyApp2.Models;
using System.Text.Json;
public class HomeModel : PageModel
{
 
private readonly IBookService _bookService;
private readonly IFavoriteService _favoriteService;
private readonly ICategoryService _categoryService;
 
public HomeModel(IBookService bookService, IFavoriteService favoriteService,ICategoryService categoryService)
{
    _bookService = bookService;
        _favoriteService = favoriteService;
        _categoryService = categoryService;
}
 
    public PaginatedList<Book> Books { get; set; }
    [BindProperty(SupportsGet = true)]
    public string Title { get; set; } = string.Empty;
 
    [BindProperty(SupportsGet = true)]
    public string Authorname { get; set; } = string.Empty;
 
    [BindProperty(SupportsGet = true)]
    public string Publishername { get; set; } = string.Empty;
 
    [BindProperty(SupportsGet = true)]
    public int? Publishyear { get; set; }
    public SelectList PublisherOptions { get; set; }
 
    public SelectList CategoryOptions { get; set; }
 
[BindProperty(SupportsGet = true)]
public List<string> CategoryList { get; set; } = new();
 
    public List<int> FavoriteBookIds { get; set; } = new();
 
 [BindProperty(SupportsGet = true)]
    public string SortOrder { get; set; }
    public async Task OnGetAsync(int pageIndex = 1)
    {
 
        var userId = HttpContext.Session.GetInt32("UserID");
        if (userId != null)
        {
            var favorites = await _favoriteService.GetFavoriteBooksAsync(userId.Value);
            FavoriteBookIds = favorites.Select(f => f.Bookid).ToList();
        }
 
        PublisherOptions = new SelectList(await _bookService.GetAllPublishersAsync(), "Publishername", "Publishername");
        CategoryOptions = new SelectList(await _categoryService.GetAllCategoryAsync(), "Categoryname", "Categoryname");
        int pageSize = 8;
        Books = await _bookService.FilterPublicBooksAsync(
                   Title,
                   Publishername,
                   Publishyear,
                   Authorname,
                  CategoryList,
                SortOrder,
                   pageIndex,
                   pageSize
 
               );
 
 
 
    }
 
 
       public async Task<IActionResult> OnPostFavoriteAsync(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserID");
        if (userId == null)
        {
            TempData["ToastMessage"] = "Bạn cần đăng nhập để yêu thích sách.";
            TempData["ToastType"] = "error";
            return RedirectToPage("/Account/Login");
        }
 
        var success = await _favoriteService.AddFavoriteAsync(userId.Value, id);
 
        TempData["ToastMessage"] = success
            ? "Đã thêm vào danh sách yêu thích."
            : "Sách đã có trong danh sách yêu thích.";
        TempData["ToastType"] = "success";
 
        return RedirectToPage();
    }
 
// public async Task<JsonResult> OnPostFavoriteAsync()
// {
//     using var reader = new StreamReader(Request.Body);
//     var body = await reader.ReadToEndAsync();
 
//     var options = new JsonSerializerOptions
//     {
//         PropertyNameCaseInsensitive = true
//     };
 
//     var request = JsonSerializer.Deserialize<FavoriteRequest>(body, options);
 
//     if (request == null)
//     {
//         return new JsonResult(new
//         {
//             success = false,
//             message = "Dữ liệu gửi lên không hợp lệ.",
//             toastType = "error"
//         });
//     }
 
//     var userId = HttpContext.Session.GetInt32("UserID");
//     if (userId == null)
//     {
//         return new JsonResult(new
//         {
//             success = false,
//             message = "Bạn cần đăng nhập để yêu thích sách.",
//             toastType = "error"
//         });
//     }
 
//     bool isNowFavorited;
 
//     if (request.IsFavorited)
//     {
//         await _favoriteService.RemoveFavoriteAsync(userId.Value, request.BookId);
//         isNowFavorited = false;
//     }
//     else
//     {
//         await _favoriteService.AddFavoriteAsync(userId.Value, request.BookId);
//         isNowFavorited = true;
//     }
 
//     return new JsonResult(new
//     {
//         success = true,
//         isFavorited = isNowFavorited,
//         message = isNowFavorited ? "Đã thêm vào yêu thích." : "Đã bỏ khỏi yêu thích.",
//         toastType = "success"
//     });
// }
 
 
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