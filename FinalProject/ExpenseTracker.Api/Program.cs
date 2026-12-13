using System.Text;
using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Api.OpenApi;
using ExpenseTracker.Api.Repositories;
using ExpenseTracker.Api.Security;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Database: Entity Framework Core with SQL Server.
// UseSeeding adds the sample data after the migrations (EF Core data seeding docs).
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString)
           .UseSeeding((context, _) => DataSeeder.Seed((AppDbContext)context)));

// Dependency Injection: ASP.NET Core creates these objects for every request
// and gives them to the constructors that need them.
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ExpenseService>();
