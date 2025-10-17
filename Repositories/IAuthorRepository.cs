using System.Collections.Generic;
using MyApp.Models;
 
public interface IAuthorRepository
{
    Task<IEnumerable<Author>> GetAllAsync();
        Task<Author> AddAsync(Author author);
    Task<Author?> GetByNameAsync(string name);
 
}