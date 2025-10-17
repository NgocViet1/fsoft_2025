using MyApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
 
public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<Book> AddAsync(Book book);
    Task<bool> UpdateAsync(Book book);
    Task<bool> DeleteAsync(int id);
    IQueryable<Book> QueryBooks();
    Task<List<Publisher>> GetAllPublishersAsync();
    public IQueryable<Book> QueryPublicBooks();
    public IQueryable<Book> QueryAllBooks();
 
   
}