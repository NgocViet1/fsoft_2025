using System.ComponentModel.DataAnnotations;
 
public class RegisterInputDto
{
    [Required(ErrorMessage = "Họ và tên không được để trống.")]
    public string FullName { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "Tên đăng nhập không được để trống.")]
    [StringLength(30, MinimumLength = 4, ErrorMessage = "Tên đăng nhập phải từ 4 đến 30 ký tự.")]
    public string Username { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "Email không được để trống.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string Email { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "Mật khẩu không được để trống.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu phải từ 8 ký tự trở lên.")]
    public string Password { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "Xác nhận mật khẩu không được để trống.")]
    [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}