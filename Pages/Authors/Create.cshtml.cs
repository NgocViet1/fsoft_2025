using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp2.Models;
 
namespace MyApp.Pages.Authors
{
    public class CreateModel : PageModel
    {
        private readonly IAuthorService _authorService;
 
        public CreateModel(IAuthorService authorService)
        {
            _authorService = authorService;
        }
 
        [BindProperty]
        public CreateAuthorDto AuthorInput { get; set; } = new();
        public IActionResult OnGet()
        {
            return Page();
        }
 
    public async Task<IActionResult> OnPostAsync()
{
    if (!ModelState.IsValid)
    {
        TempData["ToastMessage"] = "Dữ liệu không hợp lệ!";
        TempData["ToastType"] = "error";
        return RedirectToPage();
    }
 
    var result = await _authorService.AddAsync(AuthorInput);
 
    if (result == null)
    {
        TempData["ToastMessage"] = "Tác giả đã tồn tại!";
        TempData["ToastType"] = "error";
        return RedirectToPage("/Authors/Create");
    }
 
    TempData["ToastMessage"] = "Thêm tác giả thành công!";
    TempData["ToastType"] = "success";
    return RedirectToPage("/Books/Create");
}
    }
}