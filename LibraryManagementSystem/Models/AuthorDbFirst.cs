using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Database First model for the Authors table.
    /// Uses [Table] and [Column] attributes to map to an existing database.
    /// </summary>
    [Table("Authors")]
    public class AuthorDbFirst
    {
        /// <summary>
        /// Primary key mapped to AuthorID column.
        /// </summary>
        [Key]
        [Column("AuthorID")]
        public int AuthorID { get; set; }

        /// <summary>
        /// Author name mapped to Name column.
        /// </summary>
        [Required]
        [Column("Name")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Author biography mapped to Bio column.
        /// </summary>
        [Column("Bio")]
        [MaxLength(500)]
        public string Bio { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property: books written by this author.
        /// </summary>
        [NotMapped]
        public ICollection<BookDbFirst> Books { get; set; } = new List<BookDbFirst>();

        /// <summary>
        /// Custom property added to demonstrate model modification
        /// in the Database First approach. Returns the number of books.
        /// </summary>
        [NotMapped]
        public int BookCount
        {
            get
            {
                if (Books != null)
                {
                    return Books.Count;
                }
                else
                {
                    return 0;
                }
            }
        }
    }
}