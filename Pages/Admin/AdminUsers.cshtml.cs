using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp2.Models;
 
public class AdminUsersModel : PageModel
{
    private readonly IUseraccountService _userService;
    private readonly OnlineUserTracker _onlineTracker;
 
    public int TotalUsers { get; set; }
    public int TotalOnlineUsers { get; set; }
 
    public List<Useraccount> Users { get; set; } = new();
    public List<Useraccount> OnlineUsers { get; set; } = new();
 
    [BindProperty(SupportsGet = true)]
    public string Keyword { get; set; } = string.Empty;
 
    public AdminUsersModel(OnlineUserTracker onlineTracker, IUseraccountService userService)
    {
        _onlineTracker = onlineTracker;
        _userService = userService;
    }
 
    public async Task OnGetAsync()
    {
        var allUsers = await _userService.GetAllUsersAsync();
        TotalUsers = allUsers.Count;
 
        var onlineIds = _onlineTracker.GetOnlineUserIds();
        OnlineUsers = allUsers.Where(u => onlineIds.Contains(u.Userid) && u.Role != "Admin").ToList();
        TotalOnlineUsers = OnlineUsers.Count;
 
        if (!string.IsNullOrEmpty(Keyword))
        {
            Users = allUsers.Where(u =>
                (u.Fullname?.Contains(Keyword, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (u.Email?.Contains(Keyword, StringComparison.OrdinalIgnoreCase) ?? false) ||
                u.Username.Contains(Keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        else
        {
            Users = allUsers;
        }
    }
 
    public async Task<IActionResult> OnPostDisableAsync(int id)
    {
        var success = await _userService.DisableUserAsync(id);
        if (!success) return NotFound();
 
        TempData["ToastMessage"] = "Đã vô hiệu hóa người dùng.";
        TempData["ToastType"] = "success";
 
        return RedirectToPage();
    }
 
    public async Task<IActionResult> OnPostRestoreAsync(int id)
    {
        var success = await _userService.RestoreUserAsync(id);
        if (!success) return NotFound();
 
        TempData["ToastMessage"] = "Đã khôi phục người dùng.";
        TempData["ToastType"] = "success";
 
        return RedirectToPage();
    }
}
 