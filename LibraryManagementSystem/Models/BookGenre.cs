namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Join entity for the many-to-many relationship between Book and Genre.
    /// </summary>
    public class BookGenre
    {
        /// <summary>
        /// Foreign key referencing the Book entity (part of composite primary key).
        /// </summary>
        public int BookID { get; set; }

        /// <summary>
        /// Foreign key referencing the Genre entity (part of composite primary key).
        /// </summary>
        public int GenreID { get; set; }

        /// <summary>
        /// Navigation property: the book in this relationship.
        /// </summary>
        public Book Book { get; set; } = null!;

        /// <summary>
        /// Navigation property: the genre in this relationship.
        /// </summary>
        public Genre Genre { get; set; } = null!;
    }
}