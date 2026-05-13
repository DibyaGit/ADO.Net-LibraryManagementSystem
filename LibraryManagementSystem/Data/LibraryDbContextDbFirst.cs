using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    /// <summary>
    /// Database First DbContext for the Library Management System.
    /// Maps to pre-existing Authors, Books, and Genres tables.
    /// No migrations are generated from this context.
    /// </summary>
    public class LibraryDbContextDbFirst : DbContext
    {
        /// <summary>
        /// Constructor accepting DbContextOptions for dependency injection.
        /// </summary>
        public LibraryDbContextDbFirst(DbContextOptions<LibraryDbContextDbFirst> options)
            : base(options)
        {
        }

        /// <summary>
        /// DbSet for Authors table (Database First).
        /// </summary>
        public DbSet<AuthorDbFirst> AuthorsDbFirst { get; set; } = null!;

        /// <summary>
        /// DbSet for Books table (Database First).
        /// </summary>
        public DbSet<BookDbFirst> BooksDbFirst { get; set; } = null!;

        /// <summary>
        /// DbSet for Genres table (Database First).
        /// </summary>
        public DbSet<GenreDbFirst> GenresDbFirst { get; set; } = null!;

        /// <summary>
        /// Configures the Database First context.
        /// Uses the same tables created by the Code First approach.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map AuthorDbFirst to the Authors table
            modelBuilder.Entity<AuthorDbFirst>(entity =>
            {
                entity.ToTable("Authors");
                entity.HasKey(a => a.AuthorID);
                entity.Property(a => a.AuthorID).HasColumnName("AuthorID");
                entity.Property(a => a.Name).HasColumnName("Name").IsRequired().HasMaxLength(100);
                entity.Property(a => a.Bio).HasColumnName("Bio").HasMaxLength(500);

                // Ignore the custom [NotMapped] properties
                entity.Ignore(a => a.Books);
                entity.Ignore(a => a.BookCount);
            });

            // Map BookDbFirst to the Books table
            modelBuilder.Entity<BookDbFirst>(entity =>
            {
                entity.ToTable("Books");
                entity.HasKey(b => b.BookID);
                entity.Property(b => b.BookID).HasColumnName("BookID");
                entity.Property(b => b.Title).HasColumnName("Title").IsRequired().HasMaxLength(200);
                entity.Property(b => b.AuthorID).HasColumnName("AuthorID");

                // Configure foreign key relationship
                entity.HasOne(b => b.Author)
                      .WithMany()
                      .HasForeignKey(b => b.AuthorID)
                      .OnDelete(DeleteBehavior.Cascade);

                // Ignore the custom [NotMapped] property
                entity.Ignore(b => b.AuthorNameDisplay);
            });

            // Map GenreDbFirst to the Genres table
            modelBuilder.Entity<GenreDbFirst>(entity =>
            {
                entity.ToTable("Genres");
                entity.HasKey(g => g.GenreID);
                entity.Property(g => g.GenreID).HasColumnName("GenreID");
                entity.Property(g => g.Name).HasColumnName("Name").IsRequired().HasMaxLength(100);

                // Ignore the custom [NotMapped] property
                entity.Ignore(g => g.DisplayLabel);
            });
        }
    }
}