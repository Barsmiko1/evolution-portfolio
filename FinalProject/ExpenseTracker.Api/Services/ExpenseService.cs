using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Repositories;

namespace ExpenseTracker.Api.Services
{
    // Business logic for expenses: validation rules and ownership rules.
    // The userId always comes from the login token, never from the client.
    public class ExpenseService
    {
        private readonly IExpenseRepository expenseRepository;
        private readonly ICategoryRepository categoryRepository;

        public ExpenseService(IExpenseRepository expenseRepository, ICategoryRepository categoryRepository)
        {
            this.expenseRepository = expenseRepository;
            this.categoryRepository = categoryRepository;
        }

        // Turns an Expense entity into the ExpenseResponse DTO.
        private static ExpenseResponse ToResponse(Expense expense)
        {
            ExpenseResponse response = new ExpenseResponse();
            response.Id = expense.Id;
            response.Title = expense.Title;
            response.Amount = expense.Amount;
            response.Date = expense.Date;
            response.Note = expense.Note;
            response.CategoryId = expense.CategoryId;
            response.CategoryName = expense.Category != null ? expense.Category.Name : "";
            response.CreatedAt = expense.CreatedAt;
            return response;
        }

        // Rules that the DTO attributes can not check.
        private void Validate(ExpenseRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new ValidationException("Title can not be empty.");
            }
            if (request.Date == null)
            {
                throw new ValidationException("Date is required.");
            }
            if (request.Date.Value.Date > DateTime.Today)
            {
                throw new ValidationException("Date can not be in the future.");
            }
            if (request.Date.Value.Year < 2000)
            {
                throw new ValidationException("Date must be in the year 2000 or later.");
            }
            if (categoryRepository.GetById(request.CategoryId) == null)
            {
                throw new ValidationException("Category " + request.CategoryId + " does not exist.");
            }
        }

        // Finds an expense and checks that it belongs to the user.
        // Not found -> 404, belongs to somebody else -> 403.
        private Expense GetOwnedExpense(int userId, int id)
        {
            Expense? expense = expenseRepository.GetById(id);
            if (expense == null)
            {
                throw new NotFoundException("Expense " + id + " does not exist.");
            }
            if (expense.UserId != userId)
            {
                throw new ForbiddenException("Expense " + id + " belongs to another user.");
            }
            return expense;
        }

        // Returns one page of the user's expenses.
        public PagedExpensesResponse GetExpenses(int userId, ExpenseQuery query)
        {
            string sortBy = query.SortBy.Trim().ToLower();
            if (sortBy != "date" && sortBy != "amount" && sortBy != "title")
            {
                throw new ValidationException("sortBy must be date, amount or title.");
            }
            string direction = query.SortDirection.Trim().ToLower();
            if (direction != "asc" && direction != "desc")
            {
                throw new ValidationException("sortDirection must be asc or desc.");
            }
            if (query.From != null && query.To != null && query.From > query.To)
            {
                throw new ValidationException("from must be before to.");
            }

            ExpensePage page = expenseRepository.GetPage(userId, query.Search, query.CategoryId, query.From, query.To,
                sortBy, direction == "desc", query.Page, query.PageSize);

            PagedExpensesResponse response = new PagedExpensesResponse();
            response.Page = query.Page;
            response.PageSize = query.PageSize;
            response.TotalCount = page.TotalCount;
            response.TotalPages = (page.TotalCount + query.PageSize - 1) / query.PageSize;
            foreach (Expense expense in page.Items)
            {
                response.Items.Add(ToResponse(expense));
            }
            return response;
        }

        // Returns one expense of the user.
        public ExpenseResponse GetExpense(int userId, int id)
        {
            return ToResponse(GetOwnedExpense(userId, id));
        }

        // Creates a new expense for the user.
        public ExpenseResponse CreateExpense(int userId, ExpenseRequest request)
        {
            Validate(request);

            Expense expense = new Expense();
            expense.UserId = userId;
            expense.Title = request.Title.Trim();
            expense.Amount = request.Amount;
            expense.CategoryId = request.CategoryId;
            expense.Date = request.Date!.Value.Date;
            expense.Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
            expense.CreatedAt = DateTime.UtcNow;
            expenseRepository.Add(expense);

            // read it again, so the category name is filled
            return ToResponse(expenseRepository.GetById(expense.Id)!);
        }

        // Changes an expense of the user.
        public ExpenseResponse UpdateExpense(int userId, int id, ExpenseRequest request)
        {
            Expense expense = GetOwnedExpense(userId, id);
            Validate(request);

            expense.Title = request.Title.Trim();
            expense.Amount = request.Amount;
            expense.CategoryId = request.CategoryId;
            expense.Date = request.Date!.Value.Date;
            expense.Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
            expenseRepository.Update(expense);

            return ToResponse(expenseRepository.GetById(expense.Id)!);
        }

        // Deletes an expense of the user.
        public void DeleteExpense(int userId, int id)
        {
            Expense expense = GetOwnedExpense(userId, id);
            expenseRepository.Delete(expense);
        }

        // Totals per category and all together (from the GROUP BY query).
        public SummaryResponse GetSummary(int userId, DateTime? from, DateTime? to)
        {
            if (from != null && to != null && from > to)
            {
                throw new ValidationException("from must be before to.");
            }

            SummaryResponse response = new SummaryResponse();
            response.From = from;
            response.To = to;
            response.Categories = expenseRepository.GetCategoryTotals(userId, from, to);
            foreach (CategoryTotal line in response.Categories)
            {
                response.ExpenseCount = response.ExpenseCount + line.Count;
                response.TotalAmount = response.TotalAmount + line.Total;
            }
            return response;
        }
    }
}
