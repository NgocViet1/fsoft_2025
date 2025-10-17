using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
 
public class BookService : IBookService
{
    private readonly IBookRepository _bookRepo;
    public BookService(IBookRepository bookRepo)
    {
        _bookRepo = bookRepo;
    }
 
    public Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        return _bookRepo.GetAllAsync();
    }
 
    public Task<Book?> GetBookByIdAsync(int id)
    {
        return _bookRepo.GetByIdAsync(id);
    }
 
  public Task<Book> AddBookAsync(CreateBookDto dto)
{
     var book = new Book
    {
        Title = dto.Title,
        Authorid = dto.Authorid,
        Categoryid = dto.Categoryid,
        Publisherid = dto.Publisherid,
        Publishyear = dto.Publishyear,
        Pages = dto.Pages,
        Imagepath = dto.Imagepath,
        Description = dto.Description,
        ISBN =dto.ISBN,
        Language = dto.Language,
        Status = 1
    };
    return _bookRepo.AddAsync(book);
}
     public async Task<bool> UpdateBookAsync(UpdateBookDto  dto)
    {
        var book =  await  _bookRepo.GetByIdAsync(dto.Bookid);
        if (book == null) return false;
 
                book.Title = dto.Title;
                book.Publishyear = dto.Publishyear;
                book.Pages = dto.Pages;
                book.Description = dto.Description;
                book.Imagepath = dto.Imagepath;
                book.Authorid = dto.Authorid;
                book.Categoryid = dto.Categoryid;
             book.Publisherid = dto.Publisherid;
        book.ISBN = dto.ISBN;
        book.Language = dto.Language;
        return await _bookRepo.UpdateAsync(book);
    }
 
    public Task<bool> DeleteBookAsync(int id)
    {
        return _bookRepo.DeleteAsync(id);
    }
 
    public async Task<List<Publisher>> GetAllPublishersAsync()
    {
        return await _bookRepo.GetAllPublishersAsync();
    }
 
    //admin
    public async Task<PaginatedList<Book>> FilterAllBooksForAdminAsync(string title, string publishername, int? publishyear, string authorname,string sortOrder, int pageIndex, int pageSize)
    {
        var query = _bookRepo.QueryAllBooks();
 
        if (!string.IsNullOrEmpty(title))
            query = query.Where(b => b.Title.ToLower().Contains(title.ToLower()));
 
        if (!string.IsNullOrEmpty(publishername))
            query = query.Where(b => b.Publisher.Publishername.ToLower().Contains(publishername.ToLower()));
 
        if (publishyear.HasValue)
            query = query.Where(b => b.Publishyear == publishyear.Value);
 
        if (!string.IsNullOrEmpty(authorname))
            query = query.Where(b => b.Author.Authorname.ToLower().Contains(authorname.ToLower()));
        IOrderedQueryable<Book> orderedQuery;
 
    switch (sortOrder)
    {
        case "title_asc":
        orderedQuery = query.OrderByDescending(b => b.Status).ThenBy(b => b.Title);
        break;
    case "title_desc":
        orderedQuery = query.OrderByDescending(b => b.Status).ThenByDescending(b => b.Title);
        break;
    case "year_desc":
        orderedQuery = query.OrderByDescending(b => b.Status).ThenByDescending(b => b.Publishyear);
        break;
    case "year_asc":
        orderedQuery = query.OrderByDescending(b => b.Status).ThenBy(b => b.Publishyear);
        break;
    case "date_added_asc":
        orderedQuery = query.OrderByDescending(b => b.Status).ThenBy(b => b.Bookid);
        break;
    default:
        orderedQuery = query.OrderByDescending(b => b.Status).ThenByDescending(b => b.Bookid);
        break;
    }
        return await PaginatedList<Book>.CreateAsync(orderedQuery, pageIndex, pageSize);
    }
 
    // user
    public async Task<PaginatedList<Book>> FilterPublicBooksAsync(string title, string publishername, int? publishyear, string authorname,    List<string> categoryList, string sortOrder,int pageIndex, int pageSize)
    {
        var query = _bookRepo.QueryPublicBooks();
 
        if (!string.IsNullOrEmpty(title))
            query = query.Where(b => b.Title.ToLower().Contains(title.ToLower()));
 
        if (!string.IsNullOrEmpty(publishername))
            query = query.Where(b => b.Publisher.Publishername.ToLower().Contains(publishername.ToLower()));
 
        if (publishyear.HasValue)
            query = query.Where(b => b.Publishyear == publishyear.Value);
 
        if (!string.IsNullOrEmpty(authorname))
            query = query.Where(b => b.Author.Authorname.ToLower().Contains(authorname.ToLower()));
 
        if (categoryList != null && categoryList.Any())
            query = query.Where(b => categoryList.Contains(b.Category.Categoryname));
       
         switch (sortOrder)
        {
            case "title_asc":
                query = query.OrderBy(b => b.Title);
                break;
            case "title_desc":
                query = query.OrderByDescending(b => b.Title);
                break;
            case "year_desc":
                query = query.OrderByDescending(b => b.Publishyear);
                break;
            case "year_asc":
                query = query.OrderBy(b => b.Publishyear);
                break;
            case "date_added_asc":
                query = query.OrderBy(b => b.Bookid);
                break;
            default:
                query = query.OrderByDescending(b => b.Bookid);
                break;
        }
        return await PaginatedList<Book>.CreateAsync(query, pageIndex, pageSize);
    }
 
    public async Task<List<SelectListItem>> GetPublisherOptionsAsync()
    {
        var publishers = await _bookRepo.GetAllPublishersAsync();
        return publishers
            .Select(p => new SelectListItem
            {
                Value = p.Publishername,
                Text = p.Publishername
            })
            .ToList();
    }
 
    public async Task<List<Book>> GetFilteredBooksAsync(string title, string authorname, string publishername, int? publishyear)
    {
        var query = _bookRepo.QueryPublicBooks();
 
        if (!string.IsNullOrEmpty(title))
            query = query.Where(b => b.Title.ToLower().Contains(title.ToLower()));
 
        if (!string.IsNullOrEmpty(authorname))
            query = query.Where(b => b.Author.Authorname.ToLower().Contains(authorname.ToLower()));
 
        if (!string.IsNullOrEmpty(publishername))
            query = query.Where(b => b.Publisher.Publishername.ToLower().Contains(publishername.ToLower()));
 
        if (publishyear.HasValue)
            query = query.Where(b => b.Publishyear == publishyear.Value);
 
        return await query.ToListAsync(); // Trả về danh sách đã lọc
    }
 
    public Task<PaginatedList<Book>> FilterBooksAsync(string title, string publishername, int? publishyear, string authorname, int pageIndex, int pageSize)
    {
        throw new NotImplementedException();
    }
   
 
public async Task<bool> RestoreBookAsync(int id)
{
    try
    {
        var book = await _bookRepo.GetByIdAsync(id);
 
        if (book == null)
        {
            return false;
        }
 
        book.Status = 1;
 
        await _bookRepo.UpdateAsync(book);
 
        return true;
    }
    catch (Exception ex)
    {
       
        Console.WriteLine($"Lỗi khi khôi phục sách ID {id}: {ex.Message}");
       
        return false;
    }
}
}