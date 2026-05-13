using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Database First model for the Genres table.
    /// Uses [Table] and [Column] attributes to map to an existing database.
    /// </summary>
    [Table("Genres")]
    public class GenreDbFirst
    {
        /// <summary>
        /// Primary key mapped to GenreID column.
        /// </summary>
        [Key]
        [Column("GenreID")]
        public int GenreID { get; set; }

        /// <summary>
        /// Genre name mapped to Name column.
        /// </summary>
        [Required]
        [Column("Name")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Custom property added to demonstrate model modification
        /// in the Database First approach. Shows a display-friendly label.
        /// </summary>
        [NotMapped]
        public string DisplayLabel
        {
            get
            {
                return "Genre: " + Name;
            }
        }
    }
}