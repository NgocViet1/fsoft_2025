using MyApp.Models;
using System.Threading.Tasks;
 
public interface IUseraccountService
{
    // Task<Useraccount?> ValidateLoginAsync(string username, string password);
    Task<Useraccount?> ValidateLoginAsync(LoginInputDto dto);
    // Task<ServiceResult> RegisterUserAsync(RegisterInputDto model);
    Task<Useraccount?> GetByEmailAsync(string email);
    Task<bool> ResetPasswordAsync(string email, string newPassword);
    Task<(bool Succeeded, string? ErrorMessage)> RegisterUserAsync(RegisterInputDto dto);
 
Task<List<Useraccount>> GetAllUsersAsync();
    Task<Useraccount?> GetUserByIdAsync(int id);
    // Task<bool> DeleteUserAsync(int id);
    Task<bool> DisableUserAsync(int userId);
Task<bool> RestoreUserAsync(int userId);
 
}