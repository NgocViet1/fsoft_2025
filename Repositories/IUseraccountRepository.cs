using MyApp.Models;
using System.Threading.Tasks;
 
public interface IUseraccountRepository
{
    Task<Useraccount?> GetByUsernameAsync(string username);
    Task CreateAsync(Useraccount user);
 
    Task<Useraccount?> GetByEmailAsync(string email);
 
    Task<bool> UpdatePasswordAsync(string email, string hashedPassword);
 
    Task<Useraccount?> GetByUsernameAndPasswordAsync(string username, string password);
   
    Task<bool> ExistsByUsernameAsync(string username);
    Task<bool> ExistsByEmailAsync(string email);
    Task<bool> AddAsync(Useraccount user);
    Task<List<Useraccount>> GetAllAsync();
    Task<Useraccount?> GetByIdAsync(int id);
    Task<bool> DeleteAsync(int id);
    Task<bool> DisableUserAsync(int userId);
Task<bool> RestoreUserAsync(int userId);
 
   
}