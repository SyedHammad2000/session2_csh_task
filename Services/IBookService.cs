public interface IBookService
{
    public Task<List<Book>> GetAllAsync();
    public Task<Book> GetByIdAsync(int id);
}