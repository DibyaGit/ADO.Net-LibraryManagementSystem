using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    /// <summary>
    /// Controller for managing authors using the Code First approach.
    /// Provides full CRUD operations for the Author entity.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        private readonly ILogger<AuthorsController> _logger;

        /// <summary>
        /// Initializes a new instance of the AuthorsController.
        /// </summary>
        /// <param name="context">The Code First database context.</param>
        /// <param name="logger">Logger instance for this controller.</param>
        public AuthorsController(LibraryDbContext context, ILogger<AuthorsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all authors with their associated books.
        /// </summary>
        /// <returns>A list of all authors with their books.</returns>
        /// <response code="200">Returns the list of authors.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Author>>> GetAuthors()
        {
            try
            {
                _logger.LogInformation("Getting all authors with their books.");

                var authors = await _context.Authors
                    .Include(a => a.Books)
                    .ToListAsync();

                return Ok(authors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all authors.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Retrieves a single author by ID, including their books.
        /// </summary>
        /// <param name="id">The ID of the author to retrieve.</param>
        /// <returns>The requested author with their books.</returns>
        /// <response code="200">Returns the requested author.</response>
        /// <response code="404">If the author is not found.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Author>> GetAuthor(int id)
        {
            try
            {
                _logger.LogInformation("Getting author with ID: {AuthorID}", id);

                var author = await _context.Authors
                    .Include(a => a.Books)
                    .FirstOrDefaultAsync(a => a.AuthorID == id);

                if (author == null)
                {
                    _logger.LogWarning("Author with ID {AuthorID} was not found.", id);
                    return NotFound(new { message = "Author not found." });
                }

                return Ok(author);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting author with ID: {AuthorID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Creates a new author.
        /// </summary>
        /// <param name="author">The author object to create.</param>
        /// <returns>The newly created author.</returns>
        /// <response code="201">Returns the newly created author.</response>
        /// <response code="400">If the author data is invalid.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Author>> CreateAuthor([FromBody] Author author)
        {
            try
            {
                if (author == null)
                {
                    _logger.LogWarning("CreateAuthor was called with null data.");
                    return BadRequest(new { message = "Author data is required." });
                }

                if (string.IsNullOrWhiteSpace(author.Name))
                {
                    _logger.LogWarning("CreateAuthor was called with an empty name.");
                    return BadRequest(new { message = "Author name is required." });
                }

                _logger.LogInformation("Creating a new author: {Name}", author.Name);

                _context.Authors.Add(author);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Author created successfully with ID: {AuthorID}", author.AuthorID);

                return CreatedAtAction(nameof(GetAuthor), new { id = author.AuthorID }, author);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating a new author.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Updates an existing author.
        /// </summary>
        /// <param name="id">The ID of the author to update.</param>
        /// <param name="author">The updated author data.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">If the update was successful.</response>
        /// <response code="400">If the ID does not match or data is invalid.</response>
        /// <response code="404">If the author is not found.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAuthor(int id, [FromBody] Author author)
        {
            try
            {
                if (author == null)
                {
                    _logger.LogWarning("UpdateAuthor was called with null data.");
                    return BadRequest(new { message = "Author data is required." });
                }

                if (id != author.AuthorID)
                {
                    _logger.LogWarning("UpdateAuthor: ID mismatch. Route ID: {RouteID}, Body ID: {BodyID}", id, author.AuthorID);
                    return BadRequest(new { message = "The ID in the URL does not match the ID in the request body." });
                }

                if (string.IsNullOrWhiteSpace(author.Name))
                {
                    _logger.LogWarning("UpdateAuthor was called with an empty name.");
                    return BadRequest(new { message = "Author name is required." });
                }

                _logger.LogInformation("Updating author with ID: {AuthorID}", id);

                var existingAuthor = await _context.Authors.FindAsync(id);
                if (existingAuthor == null)
                {
                    _logger.LogWarning("Author with ID {AuthorID} was not found for update.", id);
                    return NotFound(new { message = "Author not found." });
                }

                // Update the properties
                existingAuthor.Name = author.Name;
                existingAuthor.Bio = author.Bio;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Author with ID {AuthorID} updated successfully.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating author with ID: {AuthorID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Deletes an author by ID.
        /// </summary>
        /// <param name="id">The ID of the author to delete.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">If the deletion was successful.</response>
        /// <response code="404">If the author is not found.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            try
            {
                _logger.LogInformation("Deleting author with ID: {AuthorID}", id);

                var author = await _context.Authors.FindAsync(id);
                if (author == null)
                {
                    _logger.LogWarning("Author with ID {AuthorID} was not found for deletion.", id);
                    return NotFound(new { message = "Author not found." });
                }

                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Author with ID {AuthorID} deleted successfully.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting author with ID: {AuthorID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }
    }
}