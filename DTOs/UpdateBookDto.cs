using System.ComponentModel.DataAnnotations;
 
public class UpdateBookDto
{
    [Required] public int Bookid { get; set; }
    [Required] public string Title { get; set; } = string.Empty;
    public int? Publishyear { get; set; }
    public int? Pages { get; set; }
    public string? Description { get; set; }
    public string? Imagepath { get; set; }
 public string? ISBN { get; set; }
    public string? Language { get; set; }
    [Required] public int Authorid { get; set; }
    [Required] public int Categoryid { get; set; }
    [Required] public int Publisherid { get; set; }
}