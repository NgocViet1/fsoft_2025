using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp2.Models;
 
public class DetailModel : PageModel
{
    private readonly IBookService _bookService;
    private readonly IBookFeedbackService _bookFeedbackService;
 
    public DetailModel(IBookService bookService, IBookFeedbackService bookFeedbackService)
    {
        _bookService = bookService;
        _bookFeedbackService = bookFeedbackService;
    }
 
    public BookDetailDto? Book { get; set; }
 
    public List<BookFeedbackDto> Feedbacks { get; set; } = new();
 
    [BindProperty]
    public int Rating { get; set; }
 
    [BindProperty]
    public string Comment { get; set; }
 
    public async Task<IActionResult> OnGet(int id)
    {
        var bookEntity = await _bookService.GetBookByIdAsync(id);
        if (bookEntity == null)
            return NotFound();
 
        Book = new BookDetailDto
        {
            Bookid = bookEntity.Bookid,
            Title = bookEntity.Title,
            Description = bookEntity.Description,
            Publishyear = bookEntity.Publishyear,
            Pages = bookEntity.Pages,
            Status = bookEntity.Status,
            Imagepath = bookEntity.Imagepath,
            Authorname = bookEntity.Author?.Authorname,
            Categoryname = bookEntity.Category?.Categoryname,
            Publishername = bookEntity.Publisher?.Publishername,
            ISBN = bookEntity.Isbn,
            Language = bookEntity.Language
        };
        Feedbacks = await _bookFeedbackService.GetFeedbacksByBookIdAsync(id);
 
        return Page();
    }
   
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserID");
 
        await _bookFeedbackService.AddFeedbackAsync(new Bookfeedback
        {
            Bookid = id,
            Userid = userId,
            Rating = Rating,
            Comment = Comment,
            Createdat = DateTime.Now
        });
 
        return RedirectToPage(new { id });
    }
}