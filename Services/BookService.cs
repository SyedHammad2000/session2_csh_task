// public class BookService : IBookService
// {
//     public Task<List<BookResponseDto>> GetAllAsync(
//         string? author,
//         int page,
//         int pageSize)
//     {
//         var query = InMemoryStore.Books.AsQueryable();

//         if (!string.IsNullOrWhiteSpace(author))
//         {
//             query = query.Where(b =>
//                 InMemoryStore.Authors
//                     .Any(a =>
//                         a.AuthorId == b.AuthorId &&
//                         a.Name.Contains(author, StringComparison.OrdinalIgnoreCase)));
//         }

//         var result = query
//             .Skip((page - 1) * pageSize)
//             .Take(pageSize)
//             .Select(BookMapper.ToResponse)
//             .ToList();

//         return Task.FromResult(result);
//     }

//     public Task<BookResponseDto?> GetByIdAsync(int id)
//     {
//         var book = InMemoryStore.Books.FirstOrDefault(x => x.BookId == id);

//         if (book == null)
//             return Task.FromResult<BookResponseDto?>(null);

//         return Task.FromResult(BookMapper.ToResponse(book));
//     }

//     public Task<BookResponseDto> CreateAsync(BookCreateDto dto)
//     {
//         var book = BookMapper.ToEntity(dto);

//         book.BookId = InMemoryStore.Books.Count + 1;

//         InMemoryStore.Books.Add(book);

//         return Task.FromResult(BookMapper.ToResponse(book));
//     }

//     public Task UpdateAsync(int id, BookUpdateDTO dto)
//     {
//         var book = InMemoryStore.Books.FirstOrDefault(x => x.BookId == id);

//         if (book == null)
//             return Task.CompletedTask;

//         BookMapper.ApplyUpdate(book, dto);

//         return Task.CompletedTask;
//     }

//     public Task DeleteAsync(int id)
//     {
//         var book = InMemoryStore.Books.FirstOrDefault(x => x.BookId == id);

//         if (book != null)
//             InMemoryStore.Books.Remove(book);

//         return Task.CompletedTask;
//     }
// }
using Microsoft.EntityFrameworkCore;

public class BookService : IBookService
{
    private readonly AppDbContext _db;

    public BookService(AppDbContext db)
    {
        _db = db;
    }

  public async Task<List<BookResponseDto>> GetAllAsync(
    string? author,
    int page,
    int pageSize)
{
    var query = _db.Books
        .Include(b => b.Author)
        .AsNoTracking()
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(author))
    {
        query = query.Where(b => b.Author.Name.Contains(author));
    }

    var books = await query
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .ToListAsync();

return books.Select(BookMapper.ToResponse).ToList();
}
    public Task<BookResponseDto?> GetByIdAsync(int id)
    {
        var book = _db.Books
            .Include(b => b.Author)
            .AsNoTracking()
            .FirstOrDefault(x => x.BookId == id);

        if (book == null)
            return Task.FromResult<BookResponseDto?>(null);

        return Task.FromResult(BookMapper.ToResponse(book));
    }

    public async Task<BookResponseDto> CreateAsync(BookCreateDto dto)
    {
        var book = BookMapper.ToEntity(dto);

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        return BookMapper.ToResponse(book);
    }

    public async Task UpdateAsync(int id, BookUpdateDTO dto)
    {
        var book = await _db.Books.FirstOrDefaultAsync(x => x.BookId == id);

        if (book == null) return;

        BookMapper.ApplyUpdate(book, dto);

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var book = await _db.Books.FirstOrDefaultAsync(x => x.BookId == id);

        if (book == null) return;

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
    }


}