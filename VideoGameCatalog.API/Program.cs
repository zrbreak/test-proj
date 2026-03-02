using Microsoft.EntityFrameworkCore;
using VideoGameCatalog.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Get connection string from configuration
// Priority: appsettings.Development.json > appsettings.json > default LocalDB
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=(localdb)\\mssqllocaldb;Database=VideoGameCatalogDb;Trusted_Connection=true;MultipleActiveResultSets=true";

// Configure EF Core with SQL Server
builder.Services.AddDbContext<VideoGameContext>(options =>
    options.UseSqlServer(connectionString));

// Configure CORS to allow frontend client
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Disable HTTPS redirection in development for testing
// app.UseHttpsRedirection();

app.UseCors("AllowAngularApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
