using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp2.Models;
 
public class DeleteModel : PageModel
{
    private readonly IBookService _bookService;
    public DeleteModel(IBookService bookService)
    {
        _bookService = bookService;
    }
 
    [BindProperty]
    public Book? Book { get; set; }
 
    public async Task<IActionResult> OnGetAsync(int id)
    {
        Book = await _bookService.GetBookByIdAsync(id);
        if (Book == null || Book.Status == 0)
        {
            return Page();
        }
        return Page();
    }
 
    // Xác nhận xóa
 public async Task<IActionResult> OnPostAsync()
    {
        if (Book == null)
        {
            return NotFound();
        }
 
        // Thực hiện hành động xóa sách
        bool result = await _bookService.DeleteBookAsync(Book.Bookid);
 
        if (result)
        {
            TempData["ToastMessage"] = $"Xóa sách '{Book.Title}' thành công!";
            TempData["ToastType"] = "success";
 
            return RedirectToPage("/Admin/AdminBooks");
        }
        else
        {
            TempData["ToastMessage"] = "Xóa sách thất bại! Vui lòng thử lại.";
            TempData["ToastType"] = "error";
 
            return Page();
        } }
}