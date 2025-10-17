using System.Collections.Generic;
using System.Threading.Tasks;
using MyApp.Models;
 
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    public CategoryService(ICategoryRepository repo)
    {
        _repo = repo;
    }
 
    public Task<IEnumerable<Category>> GetAllCategoryAsync() => _repo.GetAllAsync();
    public Task<Category?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
 public async Task<Category?> AddAsync(CreateCategoryDto  dto)
    {
        var existingCategory = await _repo.GetByNameAsync(dto.Categoryname);
 
        if (existingCategory != null)
        {
            return null;
        }
         var category = new Category
    {
        Categoryname = dto.Categoryname
    };
 
        return await _repo.AddAsync(category);
    }    public Task<bool> UpdateAsync(Category category) => _repo.UpdateAsync(category);
    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    public Task<IEnumerable<Category>> SearchAsync(string keyword) => _repo.SearchAsync(keyword);
}