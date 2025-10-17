using System.ComponentModel.DataAnnotations;
 
public class CreateCategoryDto
{
    [Required(ErrorMessage = "Tên thể loại bắt buộc nhập.")]
    public string Categoryname { get; set; } = string.Empty;
}
 