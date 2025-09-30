using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet("GetBooks")]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }

        [HttpGet("GetBookById")]
        public async Task<IActionResult> GetBook(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null) 
                return NotFound();
            return Ok(book);
        }

        [HttpPost("CreateBooks")]
        public async Task<IActionResult> CreateBooks([FromBody] List<Book> bookDtos)
        {
            var createdBooks = new List<BookDto>();
            foreach (var bookDto in bookDtos)
            {
                var created = await _bookService.AddBookAsync(bookDto);
                createdBooks.Add(created);
            }
            return Ok(createdBooks);
        }

        [HttpPut("UpdateBook")]
        public async Task<IActionResult> UpdateBook([FromBody] BookDto bookDto)
        {
            var success = await _bookService.UpdateBookAsync(bookDto);
            if (!success)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("DeleteBooks")]
        public async Task<IActionResult> DeleteBooks([FromBody] List<int> bookIds)
        {
            var failedDeletes = new List<int>();

            foreach (var id in bookIds)
            {
                var success = await _bookService.DeleteBookAsync(id);
                if (!success)
                {
                    failedDeletes.Add(id); 
                }
            }
            if (failedDeletes.Any())
                return NotFound();
            return NoContent(); 
        }

    }
}
