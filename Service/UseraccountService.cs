using MyApp.Models;
using System.Threading.Tasks;
 
public class UseraccountService : IUseraccountService
{
    private readonly IUseraccountRepository _repo;
    public UseraccountService(IUseraccountRepository repo)
    {
        _repo = repo;
    }
 
    // public async Task<Useraccount?> ValidateLoginAsync(string username, string password)
    // {
    //     var user = await _repo.GetByUsernameAsync(username);
    //     if (user == null) return null;
    //     if (BCrypt.Net.BCrypt.Verify(password, user.Password))
    //         return user;
    //     return null;
    // }
 
    // public async Task<ServiceResult> RegisterUserAsync(RegisterInputModel model)
    // {
 
    //     if (await _repo.GetByUsernameAsync(model.Username) != null)
    //     {
    //         return new ServiceResult { Succeeded = false, ErrorMessage = "Tên đăng nhập này đã được sử dụng." };
    //     }
 
    //     if (await _repo.GetByEmailAsync(model.Email) != null)
    //     {
    //         return new ServiceResult { Succeeded = false, ErrorMessage = "Email này đã được đăng ký cho một tài khoản khác." };
    //     }
 
    //     var hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);
 
    //     var newUser = new Useraccount
    //     {
    //         Fullname = model.FullName,
    //         Username = model.Username,
    //         Email = model.Email,
    //         Password = hashedPassword,
    //         Role = "EndUser",
    //     };
 
    //     await _repo.CreateAsync(newUser);
 
    //     return new ServiceResult { Succeeded = true };
 
    // }
    public async Task<Useraccount?> GetByEmailAsync(string email)
    {
        // Có thể xử lý thêm logic ở đây nếu cần
        return await _repo.GetByEmailAsync(email);
    }
    public async Task<bool> ResetPasswordAsync(string email, string newPassword)
    {
        var hashed = BCrypt.Net.BCrypt.HashPassword(newPassword);
        return await _repo.UpdatePasswordAsync(email, hashed);
    }
 
 
    public async Task<Useraccount?> ValidateLoginAsync(LoginInputDto dto)
    {
        var user = await _repo.GetByUsernameAsync(dto.Username);
 
            if (user == null) return null;
       if (BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            return user;
        return null;
    }
 private bool IsStrongPassword(string password)
    {
        return password.Length >= 8 &&
               password.Any(char.IsUpper) &&
               password.Any(char.IsLower) &&
               password.Any(char.IsDigit) &&
               password.Any(ch => "!@#$%^&*()_+-=[]{}|;:',.<>?".Contains(ch));
    }
 
    public async Task<(bool Succeeded, string? ErrorMessage)> RegisterUserAsync(RegisterInputDto dto)
    {
        if (await _repo.ExistsByUsernameAsync(dto.Username))
            return (false, "Tên đăng nhập đã tồn tại.");
 
        if (await _repo.ExistsByEmailAsync(dto.Email))
            return (false, "Email đã được sử dụng.");
 
        if (!IsStrongPassword(dto.Password))
            return (false, "Mật khẩu phải từ 8 ký tự, có chữ hoa, chữ thường, số và ký tự đặc biệt.");
 
        var user = new Useraccount
        {
            Fullname = dto.FullName,
            Username = dto.Username,
            Email = dto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "EndUser",
            Createdat = DateTime.Now,
            Status = 1
        };
 
        var success = await _repo.AddAsync(user);
        return (success, success ? null : "Lỗi khi lưu dữ liệu.");
    }
 
     public async Task<Useraccount?> GetUserByIdAsync(int id)
    {
        return await _repo.GetByIdAsync(id);
    }
 
   
    public async Task<List<Useraccount>> GetAllUsersAsync()
    {
        return await _repo.GetAllAsync();
    }
   
    public async Task<bool> DisableUserAsync(int userId)
{
    return await _repo.DisableUserAsync(userId);
}
 
public async Task<bool> RestoreUserAsync(int userId)
{
    return await _repo.RestoreUserAsync(userId);
}
 
}