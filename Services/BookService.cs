class BookService : IBookService
{
    public Task<List<Book>> GetAllAsync()
    {
        return Task.FromResult(InMemoryStore.Books);
    }
    public Task<Book> GetByIdAsync(int id)
    {
        var book=InMemoryStore.Books.FirstOrDefault(a=>a.BookId == id);
        return Task.FromResult(book);
    }

}