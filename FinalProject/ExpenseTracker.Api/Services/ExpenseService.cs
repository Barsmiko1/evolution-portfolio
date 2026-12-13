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
    }
}
