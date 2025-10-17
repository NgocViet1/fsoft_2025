using System.ComponentModel.DataAnnotations;
 
public class CreatePublisherDto
{
    [Required(ErrorMessage = "Tên nhà xuất bản bắt buộc nhập.")]
    public string Publishername { get; set; } = string.Empty;
 
    public string? Address { get; set; }
}
 