public class BookDetailDto
{
    public int Bookid { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? Publishyear { get; set; }
    public int? Pages { get; set; }
    public int? Status { get; set; }
    public string? Imagepath { get; set; }
 
    public string? Authorname { get; set; }
    public string? Categoryname { get; set; }
    public string? Publishername { get; set; }
 
    public string? ISBN { get; set; }
    public string? Language { get; set; }
}