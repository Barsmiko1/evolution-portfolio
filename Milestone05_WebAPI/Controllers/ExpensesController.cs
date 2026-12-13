using Microsoft.AspNetCore.Mvc;
using Milestone05_WebAPI.Dtos;
using Milestone05_WebAPI.Models;
using Milestone05_WebAPI.Services;

namespace Milestone05_WebAPI.Controllers
{
    // Endpoints for the main entity: expenses.
    // The userId is part of the address, so every expense request belongs to one user (owner-specific data).
    [Route("api/users/{userId}/expenses")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly ExpenseService expenseService;
        private readonly UserService userService;

        public ExpensesController(ExpenseService expenseService, UserService userService)
        {
            this.expenseService = expenseService;
            this.userService = userService;
        }

        // Checks that the user from the address exists.
        private bool UserExists(int userId)
        {
            return userService.FindById(userId) != null;
        }

        // Turns an Expense into the DTO that is sent back.
        private ExpenseResponse ToResponse(Expense expense)
        {
            ExpenseResponse response = new ExpenseResponse();
            response.Id = expense.Id;
            response.Title = expense.Title;
            response.Amount = expense.Amount;
            response.CategoryId = expense.CategoryId;
            response.CategoryName = expenseService.GetCategoryName(expense.CategoryId);
            response.Date = expense.Date;
            return response;
        }

        // GET api/users/1/expenses?search=coffee -> 200 OK with the list, or 404 if the user does not exist.
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<ExpenseResponse>> GetExpenses(int userId, string? search)
        {
            if (!UserExists(userId))
            {
                return NotFound("User " + userId + " does not exist.");
            }

            List<ExpenseResponse> result = new List<ExpenseResponse>();
            foreach (Expense expense in expenseService.GetExpenses(userId, search))
            {
                result.Add(ToResponse(expense));
            }
            return result;
        }

        // GET api/users/1/expenses/5 -> 200 OK, or 404 Not Found.
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ExpenseResponse> GetExpense(int userId, int id)
        {
            Expense? expense = expenseService.GetExpense(userId, id);
            if (expense == null)
            {
                return NotFound();
            }
            return ToResponse(expense);
        }

        // GET api/users/1/expenses/totals -> 200 OK with the totals per category.
        [HttpGet("totals")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<CategoryTotal>> GetTotals(int userId)
        {
            if (!UserExists(userId))
            {
                return NotFound("User " + userId + " does not exist.");
            }
            return expenseService.GetTotals(userId);
        }

        // POST api/users/1/expenses -> 201 Created with the new expense, 400 Bad Request or 404 Not Found.
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ExpenseResponse> CreateExpense(int userId, ExpenseRequest request)
        {
            if (!UserExists(userId))
            {
                return NotFound("User " + userId + " does not exist.");
            }

            // [Required] already checked that Date is not empty, so DateTime.Today is never really used.
            DateTime date = request.Date ?? DateTime.Today;
            try
            {
                Expense expense = expenseService.AddExpense(userId, request.Title, request.Amount, request.CategoryId, date);
                return CreatedAtAction(nameof(GetExpense), new { userId = userId, id = expense.Id }, ToResponse(expense));
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError("Expense", ex.Message);
                return ValidationProblem(ModelState);
            }
        }

        // PUT api/users/1/expenses/5 -> 200 OK with the changed expense, 400 Bad Request or 404 Not Found.
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ExpenseResponse> UpdateExpense(int userId, int id, ExpenseRequest request)
        {
            DateTime date = request.Date ?? DateTime.Today;
            try
            {
                Expense? expense = expenseService.UpdateExpense(userId, id, request.Title, request.Amount, request.CategoryId, date);
                if (expense == null)
                {
                    return NotFound();
                }
                return ToResponse(expense);
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError("Expense", ex.Message);
                return ValidationProblem(ModelState);
            }
        }

        // DELETE api/users/1/expenses/5 -> 204 No Content, or 404 Not Found.
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteExpense(int userId, int id)
        {
            if (!expenseService.DeleteExpense(userId, id))
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
