using GrapeCity.ActiveReports;
using GrapeCity.ActiveReports.Export.Pdf.Page;
using GrapeCity.ActiveReports.Rendering.IO;
using GrapeCity.ActiveReports.PageReportModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using System.IO;
using GrapeCity.ActiveReports.Document;
 
using GrapeCity.ActiveReports.Chart;
using MyApp2.Models;
// [Authorize(Roles = "Admin")]
public class AdminBooksModel : PageModel
{
    private readonly IBookService _bookService;
    public AdminBooksModel(IBookService bookService)
    {
        _bookService = bookService;
    }
 
    [BindProperty(SupportsGet = true)]
    public string SortOrder { get; set; }
        public PaginatedList<Book>? Books { get; set; }
    [BindProperty(SupportsGet = true)]
    public string Title { get; set; } = string.Empty;
 
    [BindProperty(SupportsGet = true)]
    public string Authorname { get; set; } = string.Empty;
 
    [BindProperty(SupportsGet = true)]
    public string Publishername { get; set; } = string.Empty;
 
    [BindProperty(SupportsGet = true)]
    public int? Publishyear { get; set; }
    public List<SelectListItem> PublisherOptions { get; set; } = new();
 
 
 
    public async Task OnGetAsync(int pageIndex = 1)
    {
 
 
 
        PublisherOptions = await _bookService.GetPublisherOptionsAsync();
 
        int pageSize = 5;
        Books = await _bookService.FilterAllBooksForAdminAsync(
                    Title,
                    Publishername,
                    Publishyear,
                    Authorname,
                    SortOrder,
                    pageIndex,
                    pageSize
                );
    }
 
 
 
   public async Task<IActionResult> OnPostRestoreAsync(int id)
{
    var isSuccess = await _bookService.RestoreBookAsync(id);
 
    if (isSuccess)
    {
        TempData["ToastMessage"] = "Khôi phục sách thành công!";
        TempData["ToastType"] = "success";
    }
    else
    {
        TempData["ToastMessage"] = "Khôi phục sách thất bại. Sách có thể không tồn tại hoặc đã có lỗi xảy ra.";
        TempData["ToastType"] = "error";
    }
 
    return RedirectToPage();
}}
 
   
 
   