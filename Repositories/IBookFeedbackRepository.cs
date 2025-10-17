using System.Collections.Generic;
using System.Threading.Tasks;
using MyApp.Models;
 
public interface IBookFeedbackRepository
{
    Task<IEnumerable<Bookfeedback>> GetAllAsync();
    Task<Bookfeedback?> GetByIdAsync(int id);
    Task<Bookfeedback> AddAsync(Bookfeedback feedback);
    Task<bool> UpdateAsync(Bookfeedback feedback);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Bookfeedback>> SearchAsync(string keyword);
        Task<List<Bookfeedback>> GetByBookIdAsync(int bookId);
   
}