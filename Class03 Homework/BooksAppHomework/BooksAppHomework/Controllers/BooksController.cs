using BooksAppHomework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BooksAppHomework.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<Book>> GetAll()
        {
            try
            {
                var books = StaticDb.Books;
                if (books == null || !books.Any())
                {
                    return NotFound("No books found.");
                }
                return Ok(books);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database");
            }
        }
        //Add GET method that returns one book by sending index in the query string
        [HttpGet("{index}")]
        public ActionResult<Book> GetByIndex(int index)
        {
            try
            {
                if (index < 0 || index >= StaticDb.Books.Count)
                {
                    return NotFound($"Book with index {index} not found.");
                }
                var book = StaticDb.Books[index];
                return Ok(book);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database");
            }
        }
        //Add GET method that returns one book by filtering by author and title (use query string parameters)
        [HttpGet("filter")]  //example http://localhost:5070/api/Books/filter?title=1984
        public ActionResult<List<Book>> GetByFilter(string? author, string? title)
        {
            try
            {
                var filteredBooks = StaticDb.Books.Where(x => 
                    (string.IsNullOrEmpty(author) || x.Author.Contains(author, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(title) || x.Title.Contains(title, StringComparison.OrdinalIgnoreCase))).ToList();
                if (!filteredBooks.Any())
                {
                    return NotFound("No books found matching the filter criteria.");
                }
                return Ok(filteredBooks);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database");
            }
        }
        //Add POST method that adds a new book to the list
        [HttpPost] 
        public ActionResult<Book> AddBook([FromBody] Book newBook) 
        {
            try
            {
                if (newBook == null || string.IsNullOrEmpty(newBook.Author) || string.IsNullOrEmpty(newBook.Title))
                {
                    return BadRequest("Invalid book data.");
                }
                StaticDb.Books.Add(newBook);
                return CreatedAtAction(nameof(GetByIndex), new { index = StaticDb.Books.Count - 1 }, newBook);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error adding the book to the database");
            }
        }

        //extra methods
        //Add POST method that accepts list of books from the body of the request and returns their titles as a list of strings.
        [HttpPost("titles")]
        public ActionResult<List<string>> AddBooksAndReturnTitles([FromBody] List<Book> newBooks)
        {
            try
            {
                if (newBooks == null || !newBooks.Any())
                {
                    return BadRequest("Invalid book data.");
                }
                foreach (var book in newBooks)
                {
                    if (string.IsNullOrEmpty(book.Author) || string.IsNullOrEmpty(book.Title))
                    {
                        return BadRequest("Invalid book data.");
                    }
                    StaticDb.Books.Add(book);
                }
                var titles = newBooks.Select(x => x.Title).ToList();
                return Ok(titles);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error adding the books to the database");
            }
        }
    }
}
