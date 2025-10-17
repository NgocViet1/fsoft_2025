using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp2.Models;
 
namespace MyApp.Pages.Publishers
{
    public class CreateModel : PageModel
    {
        private readonly IPublisherService _publisherService;
 
        public CreateModel(IPublisherService publisherService)
        {
            _publisherService = publisherService;
        }
 
        [BindProperty]
public CreatePublisherDto PublisherInput { get; set; } = new();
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
 
    var result = await _publisherService.AddAsync(PublisherInput);
 
    if (result == null)
    {
        TempData["ToastMessage"] = "Thêm NXB thất bại! Đã tồn tại NXB trùng tên.";
        TempData["ToastType"] = "error";
        return RedirectToPage();
    }
 
    TempData["ToastMessage"] = "Thêm NXB thành công!";
    TempData["ToastType"] = "success";
    return RedirectToPage("/Books/Create");
}
    }
}