using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;
 
public class BookFeedbackService : IBookFeedbackService
{
    private readonly IBookFeedbackRepository _repo;
    Books2Context _context = new Books2Context();
    public BookFeedbackService(IBookFeedbackRepository repo)
    {
        _repo = repo;
    }
 
    public Task<IEnumerable<Bookfeedback>> GetAllAsync() => _repo.GetAllAsync();
    public Task<Bookfeedback?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    public Task<Bookfeedback> AddAsync(Bookfeedback feedback) => _repo.AddAsync(feedback);
    public Task<bool> UpdateAsync(Bookfeedback feedback) => _repo.UpdateAsync(feedback);
    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    public Task<IEnumerable<Bookfeedback>> SearchAsync(string keyword) => _repo.SearchAsync(keyword);
 
    public async Task AddFeedbackAsync(Bookfeedback feedback)
    {
        _context.Bookfeedbacks.Add(feedback);
        await _context.SaveChangesAsync();
    }
     public async Task<List<BookFeedbackDto>> GetFeedbacksByBookIdAsync(int bookId)
    {
        var feedbacks = await _repo.GetByBookIdAsync(bookId);
 
        return feedbacks.Select(f => new BookFeedbackDto
        {
            Feedbackid = f.Feedbackid,
            Bookid = f.Bookid ?? 0,
            Userid = f.Userid ?? 0,
            Fullname = f.User?.Fullname ?? "Ẩn danh",
            Comment = f.Comment,
            Rating = f.Rating,
            Createdat = f.Createdat
        }).ToList();
    }
}