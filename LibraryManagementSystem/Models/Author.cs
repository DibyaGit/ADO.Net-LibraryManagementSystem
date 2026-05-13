using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Represents an author in the library system.
    /// </summary>
    public class Author
    {
        /// <summary>
        /// Primary key for the Author entity.
        /// </summary>
        public int AuthorID { get; set; }

        /// <summary>
        /// Full name of the author.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Short biography of the author.
        /// </summary>
        [MaxLength(500)]
        public string Bio { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property: books written by this author.
        /// </summary>
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}