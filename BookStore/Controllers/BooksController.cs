using BookStore.Communication.Requests;
using BookStore.Communication.Responses;
using BookStore.Entities;
using BookStore.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers;

public class BooksController : BookStoreBaseController
{
    [HttpGet("genres")]
    [ProducesResponseType(typeof(List<ResponseGenresJson>), StatusCodes.Status200OK)]
    public IActionResult GetGenres()
    {
        return Ok(BookService.GetGenres());
    }

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult GetBookById(Guid id)
    {
        var book = BookService.GetBookById(id);

        if(book is null)
        {
            return NotFound("Book not found");
        }

        return Ok(book);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Book>), StatusCodes.Status200OK)]
    public IActionResult GetAllBooks()
    {
        return Ok(BookService.GetAllBooks());
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult CreateBook(RequestBookJson book)
    {
        return Created(string.Empty, BookService.CreateBook(book));
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult UpdateBook(Guid id, RequestBookJson book)
    {
        var updated = BookService.UpdateBook(id, book);

        if (updated)
        {
            return NoContent();
        }

        return NotFound("Book not found");
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult DeleteBook(Guid id)
    {
        var deleted = BookService.DeleteBook(id);

        if (deleted)
        {
            return NoContent();
        }

        return NotFound("Book not found");
    }
}
