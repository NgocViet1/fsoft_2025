using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyApp2.Models;
 
 
public class CreateModel : PageModel
{
    private readonly IBookService _service;
    private readonly IAuthorService _Authorservice;
    // private readonly BooksContext _context;
    private readonly IPublisherService _publisherService;
    private readonly ICategoryService _categoryService;
    public CreateModel(ICategoryService categoryService, IPublisherService publisherService, IBookService service, IAuthorService authorservice)
    {
        _service = service;
        _Authorservice = authorservice;
        // _context = context;
        _publisherService = publisherService;
        _categoryService = categoryService;
    }
    [BindProperty]
public CreateBookDto BookInput { get; set; } = new CreateBookDto();
 
    public SelectList? AuthorOptions { get; set; }
    public SelectList? CategoryOptions { get; set; }
    public SelectList? PublisherOptions { get; set; }
    // [Required(ErrorMessage = "Tiêu đề sách bắt buộc nhập.")]
    // public string ? Title { get; set; }
 
    // [Required(ErrorMessage = "Tác giả bắt buộc chọn.")]
    // public int Authorid { get; set; }
 
    // [Required(ErrorMessage = "Thể loại bắt buộc chọn.")]
    // public int Categoryid { get; set; }
 
    // [Required(ErrorMessage = "Nhà xuất bản bắt buộc chọn.")]
    // public int Publisherid { get; set; }
 
    [BindProperty]
public string? ImageOption { get; set; }   // "link" hoặc "file"
[BindProperty]
public string? ImageLink { get; set; }     // Link ảnh
[BindProperty]
public IFormFile? ImageFile { get; set; }  // File ảnh
    public async Task OnGetAsync()
    {
        await LoadDropdowns();
    }
 
  public async Task<IActionResult> OnPostAsync()
{
    if (!ModelState.IsValid)
    {
        await LoadDropdowns();
        return Page();
    }
 
    // Xử lý ảnh
    if (ImageOption == "file" && ImageFile != null && ImageFile.Length > 0)
    {
        var fileName = Path.GetFileName(ImageFile.FileName);
        var filePath = Path.Combine("wwwroot/images/books", fileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await ImageFile.CopyToAsync(stream);
        }
        BookInput.Imagepath = "/images/books/" + fileName;
    }
    else if (ImageOption == "link" && !string.IsNullOrWhiteSpace(ImageLink))
    {
        BookInput.Imagepath = ImageLink;
    }
    else
    {
        BookInput.Imagepath = null;
    }
 
    var createdBook = await _service.AddBookAsync(BookInput);
 
    if (createdBook != null)
    {
        TempData["ToastMessage"] = "Thêm sách thành công!";
        TempData["ToastType"] = "success";
        return RedirectToPage("/Admin/AdminBooks");
    }
 
    TempData["ToastMessage"] = "Có lỗi xảy ra trong quá trình thêm sách!";
    TempData["ToastType"] = "error";
    await LoadDropdowns();
    return Page();
}
 
 
    private async Task LoadDropdowns()
    {
        AuthorOptions = new SelectList(await _Authorservice.GetAllAuthorsAsync(), "Authorid", "Authorname");
        CategoryOptions = new SelectList(await _categoryService.GetAllCategoryAsync(), "Categoryid", "Categoryname");
        PublisherOptions = new SelectList(await _publisherService.GetAllPublishersAsync(), "Publisherid", "Publishername");
    }
}