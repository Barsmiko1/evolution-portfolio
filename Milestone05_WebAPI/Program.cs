using Milestone05_WebAPI.Database;
using Milestone05_WebAPI.Repositories;
using Milestone05_WebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// The database file name comes from appsettings.json.
string databaseFile = builder.Configuration["DatabaseFile"] ?? "expenses.db";
DbConnectionFactory factory = new DbConnectionFactory(databaseFile);
DatabaseInitializer.Initialize(factory);

// Dependency injection: ASP.NET Core creates these objects and gives them to the controllers.
builder.Services.AddSingleton(factory);
builder.Services.AddScoped<IUserRepository, SqliteUserRepository>();
builder.Services.AddScoped<ICategoryRepository, SqliteCategoryRepository>();
builder.Services.AddScoped<IExpenseRepository, SqliteExpenseRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ExpenseService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Swagger UI shows the OpenAPI document at /swagger (only in development).
// Setup copied from the Microsoft docs "Use the generated OpenAPI documents".
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
