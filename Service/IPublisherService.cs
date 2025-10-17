using System.Collections.Generic;
using System.Threading.Tasks;
using MyApp.Models;
 
public interface IPublisherService
{
    Task<IEnumerable<Publisher>> GetAllPublishersAsync();
    Task<Publisher?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(Publisher publisher);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Publisher>> SearchAsync(string keyword);
 
        Task<Publisher?> AddAsync(CreatePublisherDto  dto);
 
}