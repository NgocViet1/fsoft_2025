using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;
 
public class BookFeedbackRepository : IBookFeedbackRepository
{
    private readonly Books2Context _context;
    public BookFeedbackRepository(Books2Context context)
    {
        _context = context;
    }
 
    public async Task<IEnumerable<Bookfeedback>> GetAllAsync()
    {
        return await _context.Bookfeedbacks.ToListAsync();
    }
 
    public async Task<Bookfeedback?> GetByIdAsync(int id)
    {
        return await _context.Bookfeedbacks.FindAsync(id);
    }
 
    public async Task<Bookfeedback> AddAsync(Bookfeedback feedback)
    {
        _context.Bookfeedbacks.Add(feedback);
        await _context.SaveChangesAsync();
        return feedback;
    }
 
    public async Task<bool> UpdateAsync(Bookfeedback feedback)
    {
        _context.Bookfeedbacks.Update(feedback);
        return await _context.SaveChangesAsync() > 0;
    }
 
    public async Task<bool> DeleteAsync(int id)
    {
        var feedback = await _context.Bookfeedbacks.FindAsync(id);
        if (feedback == null) return false;
        _context.Bookfeedbacks.Remove(feedback);
        return await _context.SaveChangesAsync() > 0;
    }
 
    public async Task<IEnumerable<Bookfeedback>> SearchAsync(string keyword)
    {
        return await _context.Bookfeedbacks
            .Where(f => f.Comment.Contains(keyword))
            .ToListAsync();
    }
   
       public async Task<List<Bookfeedback>> GetByBookIdAsync(int bookId)
    {
        return await _context.Bookfeedbacks
            .Where(f => f.Bookid == bookId && f.Comment != null)
            .Include(f => f.User)
            .OrderByDescending(f => f.Createdat)
            .ToListAsync();
    }
 
   
}