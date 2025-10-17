using MyApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
 
public class BookRepository : IBookRepository
{
    private readonly Books2Context _context;
    public BookRepository(Books2Context context)
    {
        _context = context;
    }
 
    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await _context.Books.ToListAsync();
    }
 
    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _context.Books  .Include(b => b.Bookfeedbacks)
 
        .Include(b => b.Author)
        .Include(b => b.Category)
        .Include(b => b.Publisher)
        .FirstOrDefaultAsync(b => b.Bookid == id);;
    }
 
   public async Task<Book?> AddAsync(Book book)
{
    try
    {
        await _context.Books.AddAsync(book);
       
        await _context.SaveChangesAsync();
       
       
        return book;
    }
    catch (Exception ex)
    {
       
        Console.WriteLine(ex.Message);
       
        return null;
    }
}
 
   public async Task<bool> UpdateAsync(Book book)
{
    try
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
        return true;
    }
    catch
    {
        return false;
    }
}
 
       public async Task<bool> DeleteAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            if (book.Status == 0) return true;
 
            book.Status = 0;
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }
 public IQueryable<Book> QueryPublicBooks()
    {
        return _context.Books
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b=>b.Category)
            .Where(b => b.Status == 1);
    }
 
    public IQueryable<Book> QueryAllBooks()
    {
        return _context.Books
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include (b=>b.Category);
    }
 
    public async Task<List<Publisher>> GetAllPublishersAsync()
    {
        return await _context.Publishers.ToListAsync();
    }
 
    public IQueryable<Book> QueryBooks()
    {
        throw new NotImplementedException();
    }
 
   
}