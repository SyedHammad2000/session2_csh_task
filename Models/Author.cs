public class Author
{
    public int AuthorId{ get; set; }
    public string Name{ get; set; }

    ICollection<Book> books{ get; set; } =  new List<Book>();
}