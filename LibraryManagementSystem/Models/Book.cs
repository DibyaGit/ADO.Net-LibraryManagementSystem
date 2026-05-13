using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Represents a book in the library system.
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Primary key for the Book entity.
        /// </summary>
        public int BookID { get; set; }

        /// <summary>
        /// Title of the book.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Foreign key referencing the Author entity.
        /// </summary>
        public int AuthorID { get; set; }

        /// <summary>
        /// Navigation property: the author of this book.
        /// </summary>
        public Author Author { get; set; } = null!;

        /// <summary>
        /// Navigation property: genres associated with this book (many-to-many).
        /// </summary>
        public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    }
}