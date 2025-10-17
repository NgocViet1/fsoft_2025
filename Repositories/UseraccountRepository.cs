using MyApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
 
public class UseraccountRepository : IUseraccountRepository
{
    private readonly Books2Context _context;
    public UseraccountRepository(Books2Context context)
    {
        _context = context;
    }
 
    public async Task<Useraccount?> GetByUsernameAsync(string username)
    {
        return await _context.Useraccounts.FirstOrDefaultAsync(u => u.Username == username);
    }
 
    public async Task<Useraccount?> GetByEmailAsync(string email)
    {
        return await _context.Useraccounts
                             .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
    }
 
    public async Task CreateAsync(Useraccount user)
    {
        await _context.Useraccounts.AddAsync(user);
        await _context.SaveChangesAsync();
    }
    public async Task<bool> UpdatePasswordAsync(string email, string hashedPassword)
    {
        var user = await _context.Useraccounts.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) return false;
        user.Password = hashedPassword;
        await _context.SaveChangesAsync();
        return true;
    }
 
    public async Task<Useraccount?> GetByUsernameAndPasswordAsync(string username, string password)
    {
        return await _context.Useraccounts
            .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);
    }
   
      public async Task<bool> ExistsByUsernameAsync(string username)
    {
        return await _context.Useraccounts.AnyAsync(u => u.Username == username);
    }
 
    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _context.Useraccounts.AnyAsync(u => u.Email == email);
    }
 
    public async Task<bool> AddAsync(Useraccount user)
    {
        _context.Useraccounts.Add(user);
        return await _context.SaveChangesAsync() > 0;
    }
 
     public async Task<List<Useraccount>> GetAllAsync()
    {
        return await _context.Useraccounts.ToListAsync();
    }
 
    public async Task<Useraccount?> GetByIdAsync(int id)
    {
        return await _context.Useraccounts.FindAsync(id);
    }
 
    public async Task<bool> DeleteAsync(int id)
    {
        var user = await GetByIdAsync(id);
        if (user == null) return false;
 
        _context.Useraccounts.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<bool> DisableUserAsync(int userId)
{
    var user = await _context.Useraccounts.FindAsync(userId);
    if (user == null) return false;
 
    user.Status = 0;
    _context.Useraccounts.Update(user);
    await _context.SaveChangesAsync();
    return true;
}
 
public async Task<bool> RestoreUserAsync(int userId)
{
    var user = await _context.Useraccounts.FindAsync(userId);
    if (user == null) return false;
 
    user.Status = 1;
    _context.Useraccounts.Update(user);
    await _context.SaveChangesAsync();
    return true;
}
 
}