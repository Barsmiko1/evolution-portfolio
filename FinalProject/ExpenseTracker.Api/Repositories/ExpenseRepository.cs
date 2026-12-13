using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Repositories
{
    // Reads and saves expenses with Entity Framework Core.
    // All LINQ here is translated by EF Core into SQL for SQL Server.
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly AppDbContext db;

        public ExpenseRepository(AppDbContext db)
        {
            this.db = db;
        }

        // Finds an expense by id together with its category (Include makes a JOIN).
        public Expense? GetById(int id)
        {
            return db.Expenses
                .Include(e => e.Category)
                .FirstOrDefault(e => e.Id == id);
        }
    }
}
