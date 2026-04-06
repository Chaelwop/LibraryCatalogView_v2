using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Enable static files from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// In-memory book catalog
var books = new List<Book>
{
    new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Genre = "Classic", Year = 1925 },
    new Book { Id = 2, Title = "1984", Author = "George Orwell", Genre = "Dystopian", Year = 1949 },
    new Book { Id = 3, Title = "To Kill a Mockingbird", Author = "Harper Lee", Genre = "Classic", Year = 1960 },
    new Book { Id = 4, Title = "The Catcher in the Rye", Author = "J.D. Salinger", Genre = "Classic", Year = 1951 }
};

// In-memory user list (initialized with default accounts)
var users = new List<User>
{
    new User { Username = "admin", Password = "admin123", Role = "Admin" },
    new User { Username = "student", Password = "student123", Role = "Student" }
};

// API Endpoints for Books
app.MapGet("/api/books", () => Results.Ok(books));

app.MapPost("/api/books", ([FromBody] Book book) => {
    book.Id = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;
    books.Add(book);
    return Results.Created($"/api/books/{book.Id}", book);
});

app.MapDelete("/api/books/{id}", (int id) => {
    var book = books.FirstOrDefault(b => b.Id == id);
    if (book == null) return Results.NotFound();
    books.Remove(book);
    return Results.NoContent();
});

// User Registration Endpoint
app.MapPost("/api/register", ([FromBody] RegisterRequest request) => {
    if (users.Any(u => u.Username.ToLower() == request.Username.ToLower())) {
        return Results.Conflict(new { Message = "Username already exists." });
    }

    var newUser = new User {
        Username = request.Username,
        Password = request.Password,
        Role = request.Role ?? "Student" // Default to Student role
    };
    
    users.Add(newUser);
    return Results.Ok(new { Message = "Registration successful!" });
});

// User Login Endpoint
app.MapPost("/api/login", ([FromBody] LoginRequest request) => {
    var user = users.FirstOrDefault(u => u.Username == request.Username && u.Password == request.Password);
    
    if (user != null) {
        return Results.Ok(new { Role = user.Role, Token = $"{user.Role.ToLower()}-token" });
    }
    
    return Results.Unauthorized();
});

app.Run();

// Data Models
public class Book {
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int Year { get; set; }
}

public class User {
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class LoginRequest {
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest {
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Role { get; set; } // "Admin" or "Student"
}
