public record BookResponseDto
{
    public int BookId {get;init;}
    public string Title { get; init; } = string.Empty;

    public int Year { get; init; }

    public string AuthorName { get; init; }=string.Empty;


}