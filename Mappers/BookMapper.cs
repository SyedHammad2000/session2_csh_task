public static class BookMapper
{
    public static Book ToEntity(BookCreateDto dto)
    {
        return new Book
        {
            Title = dto.Title,
            Year = dto.Year,
            PageCount = dto.PageCount,
            File=dto.File,
            AuthorId = dto.AuthorId
        };
    }

    public static BookResponseDto ToResponse(Book book)
    {
        return new BookResponseDto
        {
            BookId = book.BookId,
            Title = book.Title,
            Year = book.Year,
          AuthorName = book.Author != null ? book.Author.Name : ""
        };
    }

    public static void ApplyUpdate(Book book, BookUpdateDTO dto)
    {
        book.Title = dto.Title;
        book.Year = dto.Year;
        book.PageCount = dto.PageCount;
        book.AuthorId = dto.AuthorId;
    }
}