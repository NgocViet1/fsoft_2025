using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;
 
public class AuthorRepository : IAuthorRepository
{
 
    private readonly Books2Context _context;
    public AuthorRepository(Books2Context context)
    {
        _context = context;
    }
 
    public async Task<IEnumerable<Author>> GetAllAsync()
    {
        return await _context.Authors.ToListAsync();
    }
   
        public async Task<Author> AddAsync(Author author)
    {
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return author;
    }
 
    public async Task<Author?> GetByNameAsync(string name)
    {
        var normalizedName = name.Trim().ToLower();
        return await _context.Authors
            .FirstOrDefaultAsync(a => a.Authorname.ToLower() == normalizedName);
    }
}