using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
 
public class VerifyOtpModel : PageModel
{
// private static Dictionary<string, (string Otp, DateTime Expiry)> _otpStore = ForgotPasswordModel._otpStore;
 
    [BindProperty]
    public required VerifyOtpRequest Input { get; set; }
    // public string Message { get; set; }
 
        public void OnGet(string email)
    {
        Input = new VerifyOtpRequest
        {
            Email = email,
            Otp = string.Empty
        };
    }
 
public IActionResult OnPost()
{
    if (!ModelState.IsValid || string.IsNullOrWhiteSpace(Input.Email) || string.IsNullOrWhiteSpace(Input.Otp))
    {
        TempData["ToastMessage"] = "Email và OTP là bắt buộc.";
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
        ForgotPasswordModel._otpStore.Remove(Input.Email);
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
 
    TempData["ToastMessage"] = "Xác thực OTP thành công.";
    TempData["ToastType"] = "success";
    return RedirectToPage("/Account/ResetPassword", new { email = Input.Email, otp = Input.Otp });
}
 
}
 
 