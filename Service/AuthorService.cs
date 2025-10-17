using System.Collections.Generic;
using MyApp.Models;
 
public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _repo;
 
    public AuthorService(IAuthorRepository repo)
    {
        _repo = repo;
    }
 
    public Task<IEnumerable<Author>> GetAllAuthorsAsync()
    {
 
        return _repo.GetAllAsync();
 
    }
 
    public async Task<Author?> AddAsync(CreateAuthorDto dto)
    {
        var existingAuthor = await _repo.GetByNameAsync(dto.Authorname);
        if (existingAuthor != null)
        {
            return null;
        }
        var author = new Author
    {
        Authorname = dto.Authorname,
        Nationality = dto.Nationality
    };
        return await _repo.AddAsync(author);
    }
}