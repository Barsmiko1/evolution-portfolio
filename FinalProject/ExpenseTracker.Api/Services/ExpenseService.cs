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
    }
}
