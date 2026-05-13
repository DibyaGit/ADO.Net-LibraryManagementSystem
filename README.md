# ADO.Net-LibraryManagementSystem

A full-featured **ASP.NET Core Web API** for a Library Management System built with **.NET 10** and **Entity Framework Core**, demonstrating both **Code First** and **Database First** development workflows with **SQL Server LocalDB**.

---

## 🚀 Tech Stack

| Layer | Technology |
|-------|-----------|
| Runtime | .NET 10 |
| Framework | ASP.NET Core Web API |
| ORM | Entity Framework Core 10.0 |
| Database | SQL Server LocalDB |
| API Docs | Swagger / Swashbuckle 6.7.3 |
| Logging | `ILogger<T>` structured logging |

---

## 📁 Project Structure

```
LibraryManagementSystem/
├── Models/
│   ├── Author.cs                  # Code First: Author entity
│   ├── Book.cs                    # Code First: Book entity
│   ├── Genre.cs                   # Code First: Genre entity
│   ├── BookGenre.cs               # Code First: Many-to-many join entity
│   ├── AuthorDbFirst.cs           # DB First: [Table]/[Column] decorated
│   ├── BookDbFirst.cs             # DB First: [Table]/[Column] decorated
│   └── GenreDbFirst.cs            # DB First: [Table]/[Column] decorated
├── Data/
│   ├── LibraryDbContext.cs        # Code First context (Fluent API)
│   └── LibraryDbContextDbFirst.cs # DB First context (same tables)
├── Controllers/
│   ├── BooksController.cs         # CRUD + Include/ThenInclude + Select pagination
│   ├── AuthorsController.cs       # Full CRUD with eager-loaded books
│   ├── GenresController.cs        # Full CRUD with eager-loaded books
│   ├── DbFirstBooksController.cs  # CRUD via DB First context
│   └── DbFirstAuthorsController.cs# CRUD via DB First context
├── Migrations/
│   ├── InitialCreate              # Authors + Books tables
│   └── AddGenresAndBookGenre      # Genres + BookGenres join table
├── Program.cs                     # DI, Swagger, seed data
└── appsettings.json               # LocalDB connection string
```

---

## 🔄 Two Development Approaches

### Code First
- Entities defined as C# classes with data annotations
- Relationships configured via **Fluent API** in [`LibraryDbContext`](LibraryManagementSystem/Data/LibraryDbContext.cs)
- Migrations auto-generate the database schema
- Full control over the model from code

### Database First
- Entities decorated with [`[Table]`](LibraryManagementSystem/Models/AuthorDbFirst.cs:10) and [`[Column]`](LibraryManagementSystem/Models/AuthorDbFirst.cs:17) attributes
- Custom [`[NotMapped]`](LibraryManagementSystem/Models/AuthorDbFirst.cs:38) properties: `BookCount`, `AuthorNameDisplay`, `DisplayLabel`
- Maps to the same physical tables created by Code First
- Demonstrates working with pre-existing databases

---

## 🗄️ Database Schema

```
Authors          Books              Genres           BookGenres
┌──────────┐    ┌──────────┐       ┌──────────┐     ┌──────────────┐
│ AuthorID │◄───│ AuthorID │       │ GenreID  │◄────│ GenreID      │
│ Name     │    │ BookID   │──┐    │ Name     │     │ BookID       │
│ Bio      │    │ Title    │  │    └──────────┘     └──────────────┘
└──────────┘    └──────────┘  │                          │
                              └──────────────────────────┘
                                   Many-to-Many via
                                   BookGenres join table
```

---

## 🔌 API Endpoints

### Code First Controllers

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/books` | All books with authors |
| `GET` | `/api/books/{id}` | Single book with author + genres |
| `POST` | `/api/books` | Create a book |
| `PUT` | `/api/books/{id}` | Update a book |
| `DELETE` | `/api/books/{id}` | Delete a book |
| `GET` | `/api/books/withdetails` | Books with `Include`/`ThenInclude` eager loading |
| `GET` | `/api/books/efficient?skip=0&take=10` | Paginated `Select` projection |
| `GET` | `/api/authors` | All authors with books |
| `GET` | `/api/authors/{id}` | Single author with books |
| `POST` | `/api/authors` | Create an author |
| `PUT` | `/api/authors/{id}` | Update an author |
| `DELETE` | `/api/authors/{id}` | Delete an author |
| `GET` | `/api/genres` | All genres |
| `GET` | `/api/genres/{id}` | Single genre with books |
| `POST` | `/api/genres` | Create a genre |
| `PUT` | `/api/genres/{id}` | Update a genre |
| `DELETE` | `/api/genres/{id}` | Delete a genre |

### Database First Controllers

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/dbFirstBooks` | All books (DB First context) |
| `GET` | `/api/dbFirstBooks/{id}` | Single book (DB First context) |
| `POST` | `/api/dbFirstBooks` | Create a book (DB First context) |
| `PUT` | `/api/dbFirstBooks/{id}` | Update a book (DB First context) |
| `DELETE` | `/api/dbFirstBooks/{id}` | Delete a book (DB First context) |
| `GET` | `/api/dbFirstAuthors` | All authors (DB First context) |
| `GET` | `/api/dbFirstAuthors/{id}` | Single author (DB First context) |
| `POST` | `/api/dbFirstAuthors` | Create an author (DB First context) |
| `PUT` | `/api/dbFirstAuthors/{id}` | Update an author (DB First context) |
| `DELETE` | `/api/dbFirstAuthors/{id}` | Delete an author (DB First context) |

---

## 🌱 Seed Data

On startup, the database is automatically seeded with:

- **3 Authors**: J.K. Rowling, George R.R. Martin, J.R.R. Tolkien
- **3 Genres**: Fantasy, Adventure, Science Fiction
- **5 Books**: Harry Potter (×2), A Game of Thrones, The Fellowship of the Ring, The Hobbit
- **8 Book-Genre relationships** (many-to-many)

---

## 🛠️ Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) (included with Visual Studio)

### Run Locally

```bash
# Clone the repository
git clone https://github.com/DibyaGit/ADO.Net-LibraryManagementSystem.git
cd ADO.Net-LibraryManagementSystem/LibraryManagementSystem

# Restore packages
dotnet restore

# Run the application (auto-migrates + seeds the database)
dotnet run
```

The API starts at `https://localhost:5242` and Swagger UI is served at the root URL.

---

## 📋 Key Features

- ✅ **Try-catch** error handling in every controller action
- ✅ **`ILogger<T>`** structured logging with contextual messages
- ✅ **XML documentation** on all public members for Swagger
- ✅ Proper **HTTP status codes** (200, 201, 204, 400, 404, 500)
- ✅ **Eager loading** with `Include`/`ThenInclude`
- ✅ **Efficient queries** with `Select` projection and `Skip`/`Take` pagination
- ✅ **Cascade deletes** configured via Fluent API
- ✅ **Composite primary key** on the BookGenre join table
- ✅ **Auto-migration** on startup via `context.Database.Migrate()`

---

## 📄 License

This project is created for educational purposes as part of an ASP.NET / ADO.NET practice assignment.