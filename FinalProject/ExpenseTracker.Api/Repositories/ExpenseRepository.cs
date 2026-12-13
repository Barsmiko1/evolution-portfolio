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

        // Returns one page of the user's expenses.
        // Every "if" adds one more WHERE condition to the SQL query.
        public ExpensePage GetPage(int userId, string? search, int? categoryId, DateTime? from, DateTime? to,
            string sortBy, bool descending, int page, int pageSize)
        {
            IQueryable<Expense> query = db.Expenses
                .Include(e => e.Category)
                .Where(e => e.UserId == userId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Title.Contains(search) || (e.Note != null && e.Note.Contains(search)));
            }
            if (categoryId != null)
            {
                query = query.Where(e => e.CategoryId == categoryId);
            }
            if (from != null)
            {
                query = query.Where(e => e.Date >= from);
            }
            if (to != null)
            {
                query = query.Where(e => e.Date <= to);
            }

            // sorting: Id is always the last sort, so the order is unique (EF Core paging docs)
            if (sortBy == "amount")
            {
                query = descending ? query.OrderByDescending(e => e.Amount).ThenByDescending(e => e.Id)
                                   : query.OrderBy(e => e.Amount).ThenBy(e => e.Id);
            }
            else if (sortBy == "title")
            {
                query = descending ? query.OrderByDescending(e => e.Title).ThenByDescending(e => e.Id)
                                   : query.OrderBy(e => e.Title).ThenBy(e => e.Id);
            }
            else
            {
                query = descending ? query.OrderByDescending(e => e.Date).ThenByDescending(e => e.Id)
                                   : query.OrderBy(e => e.Date).ThenBy(e => e.Id);
            }

            ExpensePage result = new ExpensePage();
            result.TotalCount = query.Count();
            result.Items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            return result;
        }

        // Totals per category for one user (aggregation: GROUP BY with COUNT and SUM).
        public List<CategoryTotal> GetCategoryTotals(int userId, DateTime? from, DateTime? to)
        {
            IQueryable<Expense> query = db.Expenses.Where(e => e.UserId == userId);
            if (from != null)
            {
                query = query.Where(e => e.Date >= from);
            }
            if (to != null)
            {
                query = query.Where(e => e.Date <= to);
            }

            return query
                .GroupBy(e => new { e.CategoryId, e.Category!.Name })
                .Select(g => new CategoryTotal
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.Name,
                    Count = g.Count(),
                    Total = g.Sum(e => e.Amount)
                })
                .OrderByDescending(t => t.Total)
                .ToList();
        }

        // Saves a new expense (INSERT).
        public void Add(Expense expense)
        {
            db.Expenses.Add(expense);
            db.SaveChanges();
        }

        // Saves the changes of an expense (UPDATE).
        public void Update(Expense expense)
        {
            db.Expenses.Update(expense);
            db.SaveChanges();
        }

        // Deletes an expense (DELETE).
        public void Delete(Expense expense)
        {
            db.Expenses.Remove(expense);
            db.SaveChanges();
        }
    }
}
