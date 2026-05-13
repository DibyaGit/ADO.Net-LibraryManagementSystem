using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    /// <summary>
    /// Code First DbContext for the Library Management System.
    /// Uses Fluent API to configure entity relationships.
    /// </summary>
    public class LibraryDbContext : DbContext
    {
        /// <summary>
        /// Constructor accepting DbContextOptions for dependency injection.
        /// </summary>
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// DbSet for Authors table.
        /// </summary>
        public DbSet<Author> Authors { get; set; } = null!;

        /// <summary>
        /// DbSet for Books table.
        /// </summary>
        public DbSet<Book> Books { get; set; } = null!;

        /// <summary>
        /// DbSet for Genres table.
        /// </summary>
        public DbSet<Genre> Genres { get; set; } = null!;

        /// <summary>
        /// DbSet for the BookGenre join table.
        /// </summary>
        public DbSet<BookGenre> BookGenres { get; set; } = null!;

        /// <summary>
        /// Configures entity relationships using Fluent API.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Author Configuration ----------
            modelBuilder.Entity<Author>(entity =>
            {
                // Set the primary key
                entity.HasKey(a => a.AuthorID);

                // Configure Name as required with max length
                entity.Property(a => a.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                // Configure Bio with max length
                entity.Property(a => a.Bio)
                      .HasMaxLength(500);

                // One-to-Many: Author has many Books
                entity.HasMany(a => a.Books)
                      .WithOne(b => b.Author)
                      .HasForeignKey(b => b.AuthorID)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- Book Configuration ----------
            modelBuilder.Entity<Book>(entity =>
            {
                // Set the primary key
                entity.HasKey(b => b.BookID);

                // Configure Title as required with max length
                entity.Property(b => b.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                // Configure the foreign key relationship with Author
                entity.HasOne(b => b.Author)
                      .WithMany(a => a.Books)
                      .HasForeignKey(b => b.AuthorID)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- Genre Configuration ----------
            modelBuilder.Entity<Genre>(entity =>
            {
                // Set the primary key
                entity.HasKey(g => g.GenreID);

                // Configure Name as required with max length
                entity.Property(g => g.Name)
                      .IsRequired()
                      .HasMaxLength(100);
            });

            // ---------- BookGenre (Join Table) Configuration ----------
            modelBuilder.Entity<BookGenre>(entity =>
            {
                // Composite primary key using both foreign keys
                entity.HasKey(bg => new { bg.BookID, bg.GenreID });

                // Configure relationship with Book
                entity.HasOne(bg => bg.Book)
                      .WithMany(b => b.BookGenres)
                      .HasForeignKey(bg => bg.BookID)
                      .OnDelete(DeleteBehavior.Cascade);

                // Configure relationship with Genre
                entity.HasOne(bg => bg.Genre)
                      .WithMany(g => g.BookGenres)
                      .HasForeignKey(bg => bg.GenreID)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}