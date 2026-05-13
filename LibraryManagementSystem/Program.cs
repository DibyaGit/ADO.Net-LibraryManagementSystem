using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------- Add services to the container ----------

// Register controllers
builder.Services.AddControllers();

// Register Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Library Management System API",
        Version = "v1",
        Description = "A complete ASP.NET Core Web API for a Library Management System."
    });

    // Include XML comments for Swagger documentation
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = System.IO.Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

// Register Code First DbContext with SQL Server
builder.Services.AddDbContext<LibraryDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(connectionString);
});

// Register Database First DbContext with SQL Server (same database, different context)
builder.Services.AddDbContext<LibraryDbContextDbFirst>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(connectionString);
});

var app = builder.Build();

// ---------- Seed the database on startup ----------
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var context = services.GetRequiredService<LibraryDbContext>();
        var logger = services.GetRequiredService<ILogger<Program>>();

        // Ensure the database is created and migrations are applied
        context.Database.Migrate();

        // Seed data if the database is empty
        if (!context.Authors.Any())
        {
            logger.LogInformation("Seeding the database with initial data...");

            // Seed 3 Authors
            var author1 = new Author
            {
                Name = "J.K. Rowling",
                Bio = "British author best known for the Harry Potter series."
            };
            var author2 = new Author
            {
                Name = "George R.R. Martin",
                Bio = "American novelist and short story writer, author of A Song of Ice and Fire."
            };
            var author3 = new Author
            {
                Name = "J.R.R. Tolkien",
                Bio = "English writer, poet, and professor, author of The Lord of the Rings."
            };

            context.Authors.AddRange(author1, author2, author3);
            context.SaveChanges();

            // Seed 3 Genres
            var genre1 = new Genre { Name = "Fantasy" };
            var genre2 = new Genre { Name = "Adventure" };
            var genre3 = new Genre { Name = "Science Fiction" };

            context.Genres.AddRange(genre1, genre2, genre3);
            context.SaveChanges();

            // Seed 5 Books
            var book1 = new Book
            {
                Title = "Harry Potter and the Philosopher's Stone",
                AuthorID = author1.AuthorID
            };
            var book2 = new Book
            {
                Title = "Harry Potter and the Chamber of Secrets",
                AuthorID = author1.AuthorID
            };
            var book3 = new Book
            {
                Title = "A Game of Thrones",
                AuthorID = author2.AuthorID
            };
            var book4 = new Book
            {
                Title = "The Fellowship of the Ring",
                AuthorID = author3.AuthorID
            };
            var book5 = new Book
            {
                Title = "The Hobbit",
                AuthorID = author3.AuthorID
            };

            context.Books.AddRange(book1, book2, book3, book4, book5);
            context.SaveChanges();

            // Seed BookGenre relationships (many-to-many)
            var bookGenre1 = new BookGenre { BookID = book1.BookID, GenreID = genre1.GenreID };
            var bookGenre2 = new BookGenre { BookID = book1.BookID, GenreID = genre2.GenreID };
            var bookGenre3 = new BookGenre { BookID = book2.BookID, GenreID = genre1.GenreID };
            var bookGenre4 = new BookGenre { BookID = book3.BookID, GenreID = genre1.GenreID };
            var bookGenre5 = new BookGenre { BookID = book4.BookID, GenreID = genre1.GenreID };
            var bookGenre6 = new BookGenre { BookID = book4.BookID, GenreID = genre2.GenreID };
            var bookGenre7 = new BookGenre { BookID = book5.BookID, GenreID = genre1.GenreID };
            var bookGenre8 = new BookGenre { BookID = book5.BookID, GenreID = genre2.GenreID };

            context.BookGenres.AddRange(bookGenre1, bookGenre2, bookGenre3, bookGenre4,
                                         bookGenre5, bookGenre6, bookGenre7, bookGenre8);
            context.SaveChanges();

            logger.LogInformation("Database seeding completed successfully.");
        }
        else
        {
            logger.LogInformation("Database already contains data. Skipping seed.");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// ---------- Configure the HTTP request pipeline ----------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Library Management System API V1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root (http://localhost:5242/)
    });
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
