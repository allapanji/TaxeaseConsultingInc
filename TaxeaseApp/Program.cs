using Microsoft.EntityFrameworkCore;
using TaxeaseApp.Data; 

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configure database context with the connection string
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));


var app = builder.Build();

app.Run();


