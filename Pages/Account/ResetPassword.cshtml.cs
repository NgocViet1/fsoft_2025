using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp2.Models;
 
public class ResetPasswordModel : PageModel
{
public static Dictionary<string, (string Otp, DateTime Expiry)> _otpStore = new();
    IUseraccountService _useraccountService;
 
    [BindProperty]
    public ResetPasswordRequest Input { get; set; }
    public string Message { get; set; }
 
    public ResetPasswordModel(IUseraccountService useraccountService)
    {
     
        _useraccountService = useraccountService;
   
    }
public void OnGet(string email , string otp )
{
    Input = new ResetPasswordRequest();
    if (!string.IsNullOrEmpty(email)) Input.Email = email;
    if (!string.IsNullOrEmpty(otp)) Input.Otp = otp;
}
 public async Task<IActionResult> OnPostAsync()
{
    if (!ModelState.IsValid ||
        string.IsNullOrWhiteSpace(Input.Email) ||
        string.IsNullOrWhiteSpace(Input.Otp) ||
        string.IsNullOrWhiteSpace(Input.NewPassword))
    {
        TempData["ToastMessage"] = "Email, OTP và mật khẩu mới là bắt buộc.";
        TempData["ToastType"] = "error";
        return Page();
    }
    if (Input.NewPassword != Input.ConfirmPassword)
{
    TempData["ToastMessage"] = "Mật khẩu xác nhận không khớp.";
    TempData["ToastType"] = "error";
    return Page();
}
 
    if (!ForgotPasswordModel._otpStore.TryGetValue(Input.Email, out var otpData))
        {
            TempData["ToastMessage"] = "Không tìm thấy OTP cho email này.";
            TempData["ToastType"] = "error";
            return Page();
        }
 
    if (otpData.Expiry < DateTime.UtcNow)
    {
        _otpStore.Remove(Input.Email);
        TempData["ToastMessage"] = "OTP đã hết hạn.";
        TempData["ToastType"] = "error";
        return Page();
    }
 
    if (otpData.Otp != Input.Otp)
    {
        TempData["ToastMessage"] = "OTP không đúng.";
        TempData["ToastType"] = "error";
        return Page();
    }
 
    var success = await _useraccountService.ResetPasswordAsync(Input.Email, Input.NewPassword);
 
    if (!success)
    {
        TempData["ToastMessage"] = "Không tìm thấy email này hoặc lỗi khi đổi mật khẩu.";
        TempData["ToastType"] = "error";
        return Page();
    }
 
    _otpStore.Remove(Input.Email);
    TempData["ToastMessage"] = "Đổi mật khẩu thành công.";
    TempData["ToastType"] = "success";
    return RedirectToPage("/Account/Login");
}
 
}