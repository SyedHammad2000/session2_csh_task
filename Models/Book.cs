
public class Book
{
    public int BookId { get; set; }
    public string Title { get; set; }=string.Empty;
    public int Year { get; set; }
    public string File {get;set; }=string.Empty;

    public int PageCount { get; set; }
     public string Isbn { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
}