using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    /// <summary>
    /// Controller for managing genres using the Code First approach.
    /// Provides full CRUD operations for the Genre entity.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class GenresController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        private readonly ILogger<GenresController> _logger;

        /// <summary>
        /// Initializes a new instance of the GenresController.
        /// </summary>
        /// <param name="context">The Code First database context.</param>
        /// <param name="logger">Logger instance for this controller.</param>
        public GenresController(LibraryDbContext context, ILogger<GenresController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all genres.
        /// </summary>
        /// <returns>A list of all genres.</returns>
        /// <response code="200">Returns the list of genres.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Genre>>> GetGenres()
        {
            try
            {
                _logger.LogInformation("Getting all genres.");

                var genres = await _context.Genres.ToListAsync();

                return Ok(genres);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all genres.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Retrieves a single genre by ID, including its associated books.
        /// </summary>
        /// <param name="id">The ID of the genre to retrieve.</param>
        /// <returns>The requested genre with its books.</returns>
        /// <response code="200">Returns the requested genre.</response>
        /// <response code="404">If the genre is not found.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Genre>> GetGenre(int id)
        {
            try
            {
                _logger.LogInformation("Getting genre with ID: {GenreID}", id);

                var genre = await _context.Genres
                    .Include(g => g.BookGenres)
                        .ThenInclude(bg => bg.Book)
                    .FirstOrDefaultAsync(g => g.GenreID == id);

                if (genre == null)
                {
                    _logger.LogWarning("Genre with ID {GenreID} was not found.", id);
                    return NotFound(new { message = "Genre not found." });
                }

                return Ok(genre);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting genre with ID: {GenreID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Creates a new genre.
        /// </summary>
        /// <param name="genre">The genre object to create.</param>
        /// <returns>The newly created genre.</returns>
        /// <response code="201">Returns the newly created genre.</response>
        /// <response code="400">If the genre data is invalid.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Genre>> CreateGenre([FromBody] Genre genre)
        {
            try
            {
                if (genre == null)
                {
                    _logger.LogWarning("CreateGenre was called with null data.");
                    return BadRequest(new { message = "Genre data is required." });
                }

                if (string.IsNullOrWhiteSpace(genre.Name))
                {
                    _logger.LogWarning("CreateGenre was called with an empty name.");
                    return BadRequest(new { message = "Genre name is required." });
                }

                _logger.LogInformation("Creating a new genre: {Name}", genre.Name);

                _context.Genres.Add(genre);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Genre created successfully with ID: {GenreID}", genre.GenreID);

                return CreatedAtAction(nameof(GetGenre), new { id = genre.GenreID }, genre);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating a new genre.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Updates an existing genre.
        /// </summary>
        /// <param name="id">The ID of the genre to update.</param>
        /// <param name="genre">The updated genre data.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">If the update was successful.</response>
        /// <response code="400">If the ID does not match or data is invalid.</response>
        /// <response code="404">If the genre is not found.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateGenre(int id, [FromBody] Genre genre)
        {
            try
            {
                if (genre == null)
                {
                    _logger.LogWarning("UpdateGenre was called with null data.");
                    return BadRequest(new { message = "Genre data is required." });
                }

                if (id != genre.GenreID)
                {
                    _logger.LogWarning("UpdateGenre: ID mismatch. Route ID: {RouteID}, Body ID: {BodyID}", id, genre.GenreID);
                    return BadRequest(new { message = "The ID in the URL does not match the ID in the request body." });
                }

                if (string.IsNullOrWhiteSpace(genre.Name))
                {
                    _logger.LogWarning("UpdateGenre was called with an empty name.");
                    return BadRequest(new { message = "Genre name is required." });
                }

                _logger.LogInformation("Updating genre with ID: {GenreID}", id);

                var existingGenre = await _context.Genres.FindAsync(id);
                if (existingGenre == null)
                {
                    _logger.LogWarning("Genre with ID {GenreID} was not found for update.", id);
                    return NotFound(new { message = "Genre not found." });
                }

                // Update the properties
                existingGenre.Name = genre.Name;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Genre with ID {GenreID} updated successfully.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating genre with ID: {GenreID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        /// <summary>
        /// Deletes a genre by ID.
        /// </summary>
        /// <param name="id">The ID of the genre to delete.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">If the deletion was successful.</response>
        /// <response code="404">If the genre is not found.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteGenre(int id)
        {
            try
            {
                _logger.LogInformation("Deleting genre with ID: {GenreID}", id);

                var genre = await _context.Genres.FindAsync(id);
                if (genre == null)
                {
                    _logger.LogWarning("Genre with ID {GenreID} was not found for deletion.", id);
                    return NotFound(new { message = "Genre not found." });
                }

                _context.Genres.Remove(genre);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Genre with ID {GenreID} deleted successfully.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting genre with ID: {GenreID}", id);
                return StatusCode(500, "An internal server error occurred.");
            }
        }
    }
}