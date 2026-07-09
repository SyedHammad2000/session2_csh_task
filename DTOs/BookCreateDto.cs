using System.ComponentModel.DataAnnotations;

public class BookCreateDto
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Range(1000, 3000)]
    public int Year { get; set; }

    [Range(1, 10000)]
    public int PageCount { get; set; }

    [Required]
    public string File { get; set; }=string.Empty;

    [Required]
    public int AuthorId { get; set; }


}