using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Database First model for the Books table.
    /// Uses [Table] and [Column] attributes to map to an existing database.
    /// </summary>
    [Table("Books")]
    public class BookDbFirst
    {
        /// <summary>
        /// Primary key mapped to BookID column.
        /// </summary>
        [Key]
        [Column("BookID")]
        public int BookID { get; set; }

        /// <summary>
        /// Book title mapped to Title column.
        /// </summary>
        [Required]
        [Column("Title")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Foreign key mapped to AuthorID column.
        /// </summary>
        [Column("AuthorID")]
        public int AuthorID { get; set; }

        /// <summary>
        /// Navigation property: the author of this book.
        /// </summary>
        [ForeignKey("AuthorID")]
        public AuthorDbFirst Author { get; set; } = null!;

        /// <summary>
        /// Custom property added to demonstrate model modification
        /// in the Database First approach. Shows the author's name.
        /// </summary>
        [NotMapped]
        public string AuthorNameDisplay
        {
            get
            {
                if (Author != null)
                {
                    return Author.Name;
                }
                else
                {
                    return "Unknown Author";
                }
            }
        }
    }
}