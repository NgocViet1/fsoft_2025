using System.Collections.Generic;
using System.Threading.Tasks;
using MyApp.Models;
 
public interface ICategoryService
{
    Task<IEnumerable<Category>> GetAllCategoryAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category?> AddAsync(CreateCategoryDto  dto);
    Task<bool> UpdateAsync(Category category);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Category>> SearchAsync(string keyword);
 
 
}