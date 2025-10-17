using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp2.Models;
using rental_services.Server.Utils;
 
public class ForgotPasswordModel : PageModel
{
        private readonly IUseraccountService _userAccountService;
 
     public static Dictionary<string, (string Otp, DateTime Expiry)> _otpStore = new();
 
    [BindProperty]
    public ForgotPasswordRequest Input { get; set; }
    public string Message { get; set; }
 
    public ForgotPasswordModel(IUseraccountService useraccountService)
    {
     
        _userAccountService = useraccountService;
   
    }
 
    public void OnGet() {}
 
   public async Task<IActionResult> OnPostAsync()
{
    if (!ModelState.IsValid || string.IsNullOrWhiteSpace(Input.Email))
    {
        TempData["ToastMessage"] = "Vui lòng nhập email hợp lệ.";
        TempData["ToastType"] = "error";
        return Page();
    }
 
    var user = await _userAccountService.GetByEmailAsync(Input.Email);
    if (user == null)
    {
        TempData["ToastMessage"] = "Không tìm thấy email này.";
        TempData["ToastType"] = "error";
        return Page();
    }
 
    var otp = new Random().Next(100000, 999999).ToString();
    var expiry = DateTime.UtcNow.AddMinutes(10);
 
    _otpStore[user.Email] = (otp, expiry);
 
    try
    {
        var subject = "Mã OTP đặt lại mật khẩu";
        var content = $"Xin chào {user.Fullname},\n\nMã OTP của bạn là: {otp}\n\nCó hiệu lực trong 10 phút.";
        EmailService.SendEmail(user.Email, subject, content);
 
        TempData["ToastMessage"] = "Mã OTP đã được gửi tới email.";
        TempData["ToastType"] = "success";
        return RedirectToPage("/Account/VerifyOtp", new { email = Input.Email });
    }
    catch (Exception ex)
    {
        TempData["ToastMessage"] = "Gửi OTP thất bại: " + ex.Message;
        TempData["ToastType"] = "error";
    }
 
    return Page();
}
 
}