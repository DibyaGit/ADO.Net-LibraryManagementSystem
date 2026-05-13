using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    /// <summary>
    /// Controller for managing books using the Code First approach.
    /// Provides full CRUD operations for the Book entity.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        private readonly ILogger<BooksController> _logger;

        /// <summary>
        /// Initializes a new instance of the BooksController.
        /// </summary>
        /// <param name="context">The Code First database context.</param>
        /// <param name="logger">Logger instance for this controller.</param>
        public BooksController(LibraryDbContext context, ILogger<BooksController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all books with their associated authors.
        /// </summary>
        /// <returns>A list of all books with author information.</returns>
        /// <response code="200">Returns the list of books.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        {
            try
            {
                _logger.LogInformation("Getting all books with authors.");

                var books = await _context.Books
                    .Include(b => b.Author)
                    .ToListAsync();

                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all books.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Retrieves a single book by its ID, including author and genres.
        /// </summary>
        /// <param name="id">The ID of the book to retrieve.</param>
        /// <returns>The requested book with author and genre details.</returns>
        /// <response code="200">Returns the requested book.</response>
        /// <response code="404">If the book is not found.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            try
            {
                _logger.LogInformation("Getting book with ID: {BookID}", id);

                var book = await _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.BookGenres)
                        .ThenInclude(bg => bg.Genre)
                    .FirstOrDefaultAsync(b => b.BookID == id);

                if (book == null)
                {
                    _logger.LogWarning("Book with ID {BookID} was not found.", id);
                    return NotFound(new { message = "Book not found." });
                }

                return Ok(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting book with ID: {BookID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Creates a new book.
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
        public async Task<ActionResult<Book>> CreateBook([FromBody] Book book)
        {
            try
            {
                if (book == null)
                {
                    _logger.LogWarning("CreateBook was called with null data.");
                    return BadRequest(new { message = "Book data is required." });
                }

                if (string.IsNullOrWhiteSpace(book.Title))
                {
                    _logger.LogWarning("CreateBook was called with an empty title.");
                    return BadRequest(new { message = "Book title is required." });
                }

                _logger.LogInformation("Creating a new book: {Title}", book.Title);

                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Book created successfully with ID: {BookID}", book.BookID);

                return CreatedAtAction(nameof(GetBook), new { id = book.BookID }, book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating a new book.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Updates an existing book.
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
        public async Task<IActionResult> UpdateBook(int id, [FromBody] Book book)
        {
            try
            {
                if (book == null)
                {
                    _logger.LogWarning("UpdateBook was called with null data.");
                    return BadRequest(new { message = "Book data is required." });
                }

                if (id != book.BookID)
                {
                    _logger.LogWarning("UpdateBook: ID mismatch. Route ID: {RouteID}, Body ID: {BodyID}", id, book.BookID);
                    return BadRequest(new { message = "The ID in the URL does not match the ID in the request body." });
                }

                if (string.IsNullOrWhiteSpace(book.Title))
                {
                    _logger.LogWarning("UpdateBook was called with an empty title.");
                    return BadRequest(new { message = "Book title is required." });
                }

                _logger.LogInformation("Updating book with ID: {BookID}", id);

                var existingBook = await _context.Books.FindAsync(id);
                if (existingBook == null)
                {
                    _logger.LogWarning("Book with ID {BookID} was not found for update.", id);
                    return NotFound(new { message = "Book not found." });
                }

                // Update the properties
                existingBook.Title = book.Title;
                existingBook.AuthorID = book.AuthorID;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Book with ID {BookID} updated successfully.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating book with ID: {BookID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Deletes a book by its ID.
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
                _logger.LogInformation("Deleting book with ID: {BookID}", id);

                var book = await _context.Books.FindAsync(id);
                if (book == null)
                {
                    _logger.LogWarning("Book with ID {BookID} was not found for deletion.", id);
                    return NotFound(new { message = "Book not found." });
                }

                _context.Books.Remove(book);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Book with ID {BookID} deleted successfully.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting book with ID: {BookID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Retrieves all books with full details including authors and genres using Include/ThenInclude.
        /// </summary>
        /// <returns>A list of books with complete author and genre information.</returns>
        /// <response code="200">Returns the detailed list of books.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpGet("withdetails")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooksWithDetails()
        {
            try
            {
                _logger.LogInformation("Getting all books with full details (authors and genres).");

                var books = await _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.BookGenres)
                        .ThenInclude(bg => bg.Genre)
                    .ToListAsync();

                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting books with details.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Retrieves books efficiently using Select projection with pagination.
        /// </summary>
        /// <param name="skip">Number of records to skip (default: 0).</param>
        /// <param name="take">Number of records to take (default: 10).</param>
        /// <returns>A paginated list of books with selected fields.</returns>
        /// <response code="200">Returns the paginated book list.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpGet("efficient")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> GetBooksEfficient([FromQuery] int skip = 0, [FromQuery] int take = 10)
        {
            try
            {
                _logger.LogInformation("Getting books efficiently with skip: {Skip}, take: {Take}", skip, take);

                // Use Select projection for efficient querying - only fetch needed columns
                var books = await _context.Books
                    .OrderBy(b => b.BookID)
                    .Select(b => new
                    {
                        b.BookID,
                        b.Title,
                        AuthorName = b.Author.Name,
                        GenreNames = b.BookGenres.Select(bg => bg.Genre.Name).ToList()
                    })
                    .Skip(skip)
                    .Take(take)
                    .ToListAsync();

                var totalCount = await _context.Books.CountAsync();

                var result = new
                {
                    TotalCount = totalCount,
                    Skip = skip,
                    Take = take,
                    Books = books
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting books efficiently.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }
    }
}