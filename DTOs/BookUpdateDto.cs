using System.ComponentModel.DataAnnotations;

public class BookUpdateDTO
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Range(1000, 3000)]
    public int Year { get; set; }

    [Range(1, 10000)]
    public int PageCount { get; set; }

    [Required]
    public int AuthorId { get; set; }
}