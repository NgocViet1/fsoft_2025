using System.Collections.Generic;
using MyApp.Models;
 
public interface IAuthorService
{
    Task<IEnumerable<Author>> GetAllAuthorsAsync();
    Task<Author?> AddAsync(CreateAuthorDto dto);
 
 
 
}