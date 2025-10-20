using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Console Logging Middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {context.Request.Method} {context.Request.Path}");
    await next.Invoke();
    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Response: {context.Response.StatusCode}");
});

// In-memory user storage (for simplicity)
var users = new List<User>();
var nextId = 1;

// GET all users
app.MapGet("/users", () =>
{
    Console.WriteLine("Getting all users");
    return Results.Ok(users);
});

// GET user by ID
app.MapGet("/users/{id}", (int id) =>
{
    Console.WriteLine($"Getting user with ID: {id}");
    var user = users.FirstOrDefault(u => u.Id == id);
    
    if (user == null)
    {
        Console.WriteLine($"User with ID {id} not found");
        return Results.NotFound($"User with ID {id} not found");
    }
    
    return Results.Ok(user);
});

// POST create new user
app.MapPost("/users", (UserCreateRequest request) =>
{
    Console.WriteLine($"Creating new user: {request.Name}");
    
    // Validation
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        Console.WriteLine("Validation failed: Name is required");
        return Results.BadRequest("Name is required");
    }
    
    if (string.IsNullOrWhiteSpace(request.Email))
    {
        Console.WriteLine("Validation failed: Email is required");
        return Results.BadRequest("Email is required");
    }
    
    if (!IsValidEmail(request.Email))
    {
        Console.WriteLine("Validation failed: Invalid email format");
        return Results.BadRequest("Invalid email format");
    }
    
    // Check if email already exists
    if (users.Any(u => u.Email.ToLower() == request.Email.ToLower()))
    {
        Console.WriteLine("Validation failed: Email already exists");
        return Results.BadRequest("Email already exists");
    }
    
    var user = new User
    {
        Id = nextId++,
        Name = request.Name,
        Email = request.Email,
        Age = request.Age
    };
    
    users.Add(user);
    Console.WriteLine($"User created successfully with ID: {user.Id}");
    
    return Results.Created($"/users/{user.Id}", user);
});

// PUT update user
app.MapPut("/users/{id}", (int id, UserUpdateRequest request) =>
{
    Console.WriteLine($"Updating user with ID: {id}");
    
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null)
    {
        Console.WriteLine($"User with ID {id} not found");
        return Results.NotFound($"User with ID {id} not found");
    }
    
    // Validation
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        Console.WriteLine("Validation failed: Name is required");
        return Results.BadRequest("Name is required");
    }
    
    if (string.IsNullOrWhiteSpace(request.Email))
    {
        Console.WriteLine("Validation failed: Email is required");
        return Results.BadRequest("Email is required");
    }
    
    if (!IsValidEmail(request.Email))
    {
        Console.WriteLine("Validation failed: Invalid email format");
        return Results.BadRequest("Invalid email format");
    }
    
    // Check if email already exists for other users
    if (users.Any(u => u.Id != id && u.Email.ToLower() == request.Email.ToLower()))
    {
        Console.WriteLine("Validation failed: Email already exists");
        return Results.BadRequest("Email already exists");
    }
    
    user.Name = request.Name;
    user.Email = request.Email;
    user.Age = request.Age;
    
    Console.WriteLine($"User with ID {id} updated successfully");
    return Results.Ok(user);
});

// DELETE user
app.MapDelete("/users/{id}", (int id) =>
{
    Console.WriteLine($"Deleting user with ID: {id}");
    
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null)
    {
        Console.WriteLine($"User with ID {id} not found");
        return Results.NotFound($"User with ID {id} not found");
    }
    
    users.Remove(user);
    Console.WriteLine($"User with ID {id} deleted successfully");
    
    return Results.NoContent();
});

// Simple email validation helper
static bool IsValidEmail(string email)
{
    try
    {
        var addr = new System.Net.Mail.MailAddress(email);
        return addr.Address == email;
    }
    catch
    {
        return false;
    }
}

Console.WriteLine("User Management API is running...");
await app.RunAsync();

// Simple User class
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
}

// Request models for validation
public class UserCreateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
}

public class UserUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
}

