public class BookFeedbackDto
{
    public int Feedbackid { get; set; }
    public int Bookid { get; set; }
    public int Userid { get; set; }
 
    public string Fullname { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public int? Rating { get; set; }
    public DateTime? Createdat { get; set; }
}