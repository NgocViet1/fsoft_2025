using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp2.Models;
 
namespace MyApp.Pages.Categories
{
    public class CreateModel : PageModel
    {
        private readonly ICategoryService _categoryService;
 
        public CreateModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
 
        [BindProperty]
public CreateCategoryDto CategoryInput { get; set; } = new();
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
 
    var result = await _categoryService.AddAsync(CategoryInput);
 
    if (result == null)
    {
        TempData["ToastMessage"] = "Thêm chuyên mục thất bại! Đã tồn tại chuyên mục trùng tên.";
        TempData["ToastType"] = "error";
        return RedirectToPage();
    }
 
    TempData["ToastMessage"] = "Thêm chuyên mục thành công!";
    TempData["ToastType"] = "success";
    return RedirectToPage("/Books/Create");
}
    }
}