using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;



[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    // GET ALL (?author&page)
    [HttpGet]
    public async Task<IActionResult> GetAll(
        string? author,
        int page = 1,
        int pageSize = 10)
    {
        var result = await _bookService.GetAllAsync(author, page, pageSize);
        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _bookService.GetByIdAsync(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    // POST 
    [HttpPost]
    public async Task<IActionResult> Create(BookCreateDto dto)
    {
        var result = await _bookService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.BookId },
            result);
    }

    // PUT
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, BookUpdateDTO dto)
    {
        await _bookService.UpdateAsync(id, dto);
        return NoContent();
    }

    // DELETE 
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _bookService.DeleteAsync(id);
        return NoContent();
    }
}