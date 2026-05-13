using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    /// <summary>
    /// Controller for managing books using the Database First approach.
    /// Uses LibraryDbContextDbFirst with [Table]/[Column] decorated models.
    /// Provides full CRUD operations.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DbFirstBooksController : ControllerBase
    {
        private readonly LibraryDbContextDbFirst _context;
        private readonly ILogger<DbFirstBooksController> _logger;

        /// <summary>
        /// Initializes a new instance of the DbFirstBooksController.
        /// </summary>
        /// <param name="context">The Database First database context.</param>
        /// <param name="logger">Logger instance for this controller.</param>
        public DbFirstBooksController(LibraryDbContextDbFirst context, ILogger<DbFirstBooksController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all books using the Database First context.
        /// </summary>
        /// <returns>A list of all books with author information.</returns>
        /// <response code="200">Returns the list of books.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<BookDbFirst>>> GetBooks()
        {
            try
            {
                _logger.LogInformation("DB First: Getting all books with authors.");

                var books = await _context.BooksDbFirst
                    .Include(b => b.Author)
                    .ToListAsync();

                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DB First: Error occurred while getting all books.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Retrieves a single book by ID using the Database First context.
        /// </summary>
        /// <param name="id">The ID of the book to retrieve.</param>
        /// <returns>The requested book with author information.</returns>
        /// <response code="200">Returns the requested book.</response>
        /// <response code="404">If the book is not found.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BookDbFirst>> GetBook(int id)
        {
            try
            {
                _logger.LogInformation("DB First: Getting book with ID: {BookID}", id);

                var book = await _context.BooksDbFirst
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(b => b.BookID == id);

                if (book == null)
                {
                    _logger.LogWarning("DB First: Book with ID {BookID} was not found.", id);
                    return NotFound(new { message = "Book not found." });
                }

                return Ok(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DB First: Error occurred while getting book with ID: {BookID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Creates a new book using the Database First context.
        /// </summary>
        /// <param name="book">The book object to create.</param>
        /// <returns>The newly created book.</returns>
        /// <response code="201">Returns the newly created book.</response>
        /// <response code="400">If the book data is invalid.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BookDbFirst>> CreateBook([FromBody] BookDbFirst book)
        {
            try
            {
                if (book == null)
                {
                    _logger.LogWarning("DB First: CreateBook was called with null data.");
                    return BadRequest(new { message = "Book data is required." });
                }

                if (string.IsNullOrWhiteSpace(book.Title))
                {
                    _logger.LogWarning("DB First: CreateBook was called with an empty title.");
                    return BadRequest(new { message = "Book title is required." });
                }

                _logger.LogInformation("DB First: Creating a new book: {Title}", book.Title);

                _context.BooksDbFirst.Add(book);
                await _context.SaveChangesAsync();

                _logger.LogInformation("DB First: Book created successfully with ID: {BookID}", book.BookID);

                return CreatedAtAction(nameof(GetBook), new { id = book.BookID }, book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DB First: Error occurred while creating a new book.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Updates an existing book using the Database First context.
        /// </summary>
        /// <param name="id">The ID of the book to update.</param>
        /// <param name="book">The updated book data.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">If the update was successful.</response>
        /// <response code="400">If the ID does not match or data is invalid.</response>
        /// <response code="404">If the book is not found.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] BookDbFirst book)
        {
            try
            {
                if (book == null)
                {
                    _logger.LogWarning("DB First: UpdateBook was called with null data.");
                    return BadRequest(new { message = "Book data is required." });
                }

                if (id != book.BookID)
                {
                    _logger.LogWarning("DB First: UpdateBook: ID mismatch. Route ID: {RouteID}, Body ID: {BodyID}", id, book.BookID);
                    return BadRequest(new { message = "The ID in the URL does not match the ID in the request body." });
                }

                if (string.IsNullOrWhiteSpace(book.Title))
                {
                    _logger.LogWarning("DB First: UpdateBook was called with an empty title.");
                    return BadRequest(new { message = "Book title is required." });
                }

                _logger.LogInformation("DB First: Updating book with ID: {BookID}", id);

                var existingBook = await _context.BooksDbFirst.FindAsync(id);
                if (existingBook == null)
                {
                    _logger.LogWarning("DB First: Book with ID {BookID} was not found for update.", id);
                    return NotFound(new { message = "Book not found." });
                }

                // Update the properties
                existingBook.Title = book.Title;
                existingBook.AuthorID = book.AuthorID;

                await _context.SaveChangesAsync();

                _logger.LogInformation("DB First: Book with ID {BookID} updated successfully.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DB First: Error occurred while updating book with ID: {BookID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Deletes a book by ID using the Database First context.
        /// </summary>
        /// <param name="id">The ID of the book to delete.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">If the deletion was successful.</response>
        /// <response code="404">If the book is not found.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteBook(int id)
        {
            try
            {
                _logger.LogInformation("DB First: Deleting book with ID: {BookID}", id);

                var book = await _context.BooksDbFirst.FindAsync(id);
                if (book == null)
                {
                    _logger.LogWarning("DB First: Book with ID {BookID} was not found for deletion.", id);
                    return NotFound(new { message = "Book not found." });
                }

                _context.BooksDbFirst.Remove(book);
                await _context.SaveChangesAsync();

                _logger.LogInformation("DB First: Book with ID {BookID} deleted successfully.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DB First: Error occurred while deleting book with ID: {BookID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }
    }
}