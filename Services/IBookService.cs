public interface IBookService
{
    Task<BookResponseDto> CreateAsync(BookCreateDto dto);

    Task<BookResponseDto?> GetByIdAsync(int id);

    Task<List<BookResponseDto>> GetAllAsync(
        string? author,
        int page,
        int pageSize);

    Task UpdateAsync(int id, BookUpdateDTO dto);

    Task DeleteAsync(int id);

    Task DelAsyc(string abcd);
}