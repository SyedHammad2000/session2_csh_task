using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;
    public BookController (IBookService bookService)
    {
        _bookService=bookService;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var books=await _bookService.GetAllAsync();
        return Ok(books);
    }

   [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
         var book = await _bookService.GetByIdAsync(id);

         if (book == null)
        {
            throw new BookNotFoundException(id);
        }
         return Ok(book);
    }
}