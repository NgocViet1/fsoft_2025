using System.Collections.Generic;
using System.Threading.Tasks;
using MyApp.Models;
 
public class PublisherService : IPublisherService
{
    private readonly IPublisherRepository _repo;
    public PublisherService(IPublisherRepository repo)
    {
        _repo = repo;
    }
 
    public Task<IEnumerable<Publisher>> GetAllPublishersAsync() => _repo.GetAllAsync();
    public Task<Publisher?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    public Task<bool> UpdateAsync(Publisher publisher) => _repo.UpdateAsync(publisher);
    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    public Task<IEnumerable<Publisher>> SearchAsync(string keyword) => _repo.SearchAsync(keyword);
 
   public async Task<Publisher?> AddAsync(CreatePublisherDto  dto)
    {
        var existingPublisher = await _repo.GetByNameAsync(dto.Publishername);
        if (existingPublisher != null)
        {
            return null;
        }
          var publisher = new Publisher
    {
        Publishername = dto.Publishername,
        Address = dto.Address
    };
        return await _repo.AddAsync(publisher);
    }
}