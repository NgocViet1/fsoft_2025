using System.ComponentModel.DataAnnotations;
 
public class ResetPasswordRequest
{
    [Required]
    public string Email { get; set; }
    [Required]
    public string Otp { get; set; }
    [Required]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; }
    [Required]
    [DataType(DataType.Password)]
    // [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    public string ConfirmPassword { get; set; }}