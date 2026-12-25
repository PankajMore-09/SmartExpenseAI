
using Microsoft.EntityFrameworkCore;
using SmartExpenseAI.Infrastructure.Data;
using SmartExpenseAI.Application.Interface;
using SmartExpenseAI.Infrastructure.Repositories;

using Microsoft.AspNetCore.Identity;
using SmartExpenseAI.Domain.Entities;


// Create the application builder. It loads configuration, logging, and the
// dependency-injection container that will be used by the web application.
var builder = WebApplication.CreateBuilder(args);

// Add services to the dependency-injection container. These services are
builder.Services.AddControllers();
// Add services to the dependency-injection container. These services are
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


// Register the CategoryRepository implementation for the ICategoryRepository interface
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// Register the PasswordHasher service for hashing user passwords
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Register the TransactionRepository implementation for the ITransactionRepository interface
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();

// Register the BudgetRepository implementation for the IBudgetRepository interface
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();

// Register services needed to describe and test the HTTP API through Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Build the application from the configured services and middleware settings.
var app = builder.Build();

// Swagger is enabled only during development so that API documentation and
// its interactive UI are not exposed by default in production environments.
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var passwordHasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<User>>();

        await DevelopmentDataSeeder.SeedAsync(context, passwordHasher);
    }

    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirect HTTP requests to HTTPS before they reach the mapped endpoints.
app.UseHttpsRedirection();

// Map controllers
app.MapControllers();

// These values are used by the starter weather endpoint below. The endpoint
// is currently a template that can later be replaced with expense features.
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild",
    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

// Map a GET endpoint that creates five forecast records with generated dates,
// temperatures, and descriptions, then returns them as the HTTP response.
app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

// Start listening for incoming HTTP requests.
app.Run();

// The response record keeps the endpoint's data immutable and calculates the
// Fahrenheit value from the Celsius temperature when it is accessed.
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
