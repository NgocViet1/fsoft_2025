using Microsoft.AspNetCore.Mvc.Rendering;
using MyApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
 
public interface IBookService
{
    Task<IEnumerable<Book>> GetAllBooksAsync();
    Task<Book?> GetBookByIdAsync(int id);
    Task<Book> AddBookAsync(CreateBookDto dto);
    Task<bool> UpdateBookAsync(UpdateBookDto  dto);
    Task<bool> DeleteBookAsync(int id);
    Task<List<SelectListItem>> GetPublisherOptionsAsync();
    Task<PaginatedList<Book>> FilterBooksAsync(string title, string publishername, int? publishyear, string authorname, int pageIndex, int pageSize);
    Task<List<Publisher>> GetAllPublishersAsync();
    Task<PaginatedList<Book>> FilterPublicBooksAsync(string title, string publishername, int? publishyear, string authorname,     List<string> categoryList,string sortOrder,int pageIndex, int pageSize);
 
        Task<List<Book>> GetFilteredBooksAsync(string title, string authorname, string publishername, int? publishyear);
    Task<PaginatedList<Book>> FilterAllBooksForAdminAsync(string title, string publishername, int? publishyear, string authorname,    string sortOrder,int pageIndex, int pageSize);
 
   
    Task<bool> RestoreBookAsync(int id);
}