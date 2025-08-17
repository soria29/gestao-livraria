using gestao_livraria.Entities;
using gestao_livraria.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace gestao_livraria.Controllers;
[Route("api/[controller]")]
[ApiController]
public class BookController : ControllerBase
{
    private readonly Library _library;

    public BookController(Library dataStore)
    {
        _library = dataStore;
    }

    [HttpPost]
    [ProducesResponseType(typeof(List<Book>), StatusCodes.Status201Created)]
    public IActionResult CreateBook([FromBody] Book book)
    {
        _library.Books.Add(book);
        return Created(string.Empty, _library.Books);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Book>), StatusCodes.Status200OK)]
    public IActionResult GetBooks()
    {
        return Ok(_library.Books);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult UpdateBook(int id, [FromBody] Book book)
    {
        var existingBook = _library.Books.FirstOrDefault(b => b.Id == id);
        if (existingBook == null)
        {
            return NotFound();
        }
        existingBook.Title = book.Title;
        existingBook.Author = book.Author;
        existingBook.Category = book.Category;
        existingBook.Price = book.Price;
        existingBook.Stock = book.Stock;
        return NoContent();
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult DeleteBook(int id)
    {
        var existingBook = _library.Books.FirstOrDefault(b => b.Id == id);
        if (existingBook == null)
        {
            return NotFound();
        }
        _library.Books.Remove(existingBook);
        return NoContent();
    }


}
