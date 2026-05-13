using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Represents a genre/category for books.
    /// </summary>
    public class Genre
    {
        /// <summary>
        /// Primary key for the Genre entity.
        /// </summary>
        public int GenreID { get; set; }

        /// <summary>
        /// Name of the genre (e.g., Fiction, Science, History).
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property: books associated with this genre (many-to-many).
        /// </summary>
        public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    }
}