using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
 
public class EditModel : PageModel
{
    private readonly IBookService _bookService;
    private readonly IAuthorService _authorService;
    private readonly IPublisherService _publisherService;
    private readonly ICategoryService _categoryService;
 
    public EditModel(ICategoryService categoryService, IPublisherService publisherService, IBookService bookService, IAuthorService authorService)
    {
        _bookService = bookService;
        _authorService = authorService;
        _publisherService = publisherService;
        _categoryService = categoryService;
    }
 
    [BindProperty]
    public UpdateBookDto BookInput { get; set; } = new();
 
    [BindProperty]
    public string? ImageOption { get; set; }
    [BindProperty]
    public string? ImageLink { get; set; }
    [BindProperty]
    public IFormFile? ImageFile { get; set; }
 
    public SelectList? AuthorOptions { get; set; }
    public SelectList? CategoryOptions { get; set; }
    public SelectList? PublisherOptions { get; set; }
 
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);
        if (book == null) return NotFound();
 
        BookInput = new UpdateBookDto
        {
            Bookid = book.Bookid,
            Title = book.Title,
            Publishyear = book.Publishyear,
            Pages = book.Pages,
            Description = book.Description,
            Imagepath = book.Imagepath,
            Authorid = (int)book.Authorid,
            Categoryid = (int)book.Categoryid,
            Publisherid = (int)book.Publisherid,
            ISBN = book.Isbn,
            Language= book.Language
        };
 
        await LoadDropdownsAsync();
        return Page();
    }
 
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return Page();
        }
 
        // Xử lý ảnh
        if (ImageOption == "file" && ImageFile != null && ImageFile.Length > 0)
        {
            var folderPath = Path.Combine("wwwroot", "images", "books");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            var fileName = Path.GetFileName(ImageFile.FileName);
            var filePath = Path.Combine(folderPath, fileName);
 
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
     
 
        var result = await _bookService.UpdateBookAsync(BookInput);
 
        if (result)
        {
            TempData["ToastMessage"] = $"Cập nhật sách '{BookInput.Title}' thành công!";
            TempData["ToastType"] = "success";
            return RedirectToPage("/Admin/AdminBooks");
        }
 
        TempData["ToastMessage"] = "Cập nhật sách thất bại! Đã có lỗi xảy ra.";
        TempData["ToastType"] = "error";
        await LoadDropdownsAsync();
        return Page();
    }
 
    private async Task LoadDropdownsAsync()
    {
        AuthorOptions = new SelectList(await _authorService.GetAllAuthorsAsync(), "Authorid", "Authorname");
        CategoryOptions = new SelectList(await _categoryService.GetAllCategoryAsync(), "Categoryid", "Categoryname");
        PublisherOptions = new SelectList(await _publisherService.GetAllPublishersAsync(), "Publisherid", "Publishername");
    }
}