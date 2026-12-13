using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Security;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers
{
    // CRUD for the main entity. [Authorize] protects every endpoint here:
    // without a valid token the answer is 401 Unauthorized.
    // The user comes from the token, so a user can only work with their own expenses.
    [Authorize]
    [Route("api/expenses")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly ExpenseService expenseService;

        public ExpensesController(ExpenseService expenseService)
        {
            this.expenseService = expenseService;
        }

        // GET api/expenses?search=&categoryId=&from=&to=&sortBy=&sortDirection=&page=&pageSize=
        // -> 200 OK with one page, 400 Bad Request for wrong query values, 401 Unauthorized.
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<PagedExpensesResponse> GetExpenses([FromQuery] ExpenseQuery query)
        {
            return expenseService.GetExpenses(CurrentUser.GetId(User), query);
        }

        // GET api/expenses/summary?from=&to= -> 200 OK with totals per category.
        [HttpGet("summary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<SummaryResponse> GetSummary(DateTime? from, DateTime? to)
        {
            return expenseService.GetSummary(CurrentUser.GetId(User), from, to);
        }

        // GET api/expenses/5 -> 200 OK, 401, 403 Forbidden (not your expense) or 404 Not Found.
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ExpenseResponse> GetExpense(int id)
        {
            return expenseService.GetExpense(CurrentUser.GetId(User), id);
        }

        // POST api/expenses -> 201 Created with a Location header, 400 Bad Request or 401.
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<ExpenseResponse> CreateExpense(ExpenseRequest request)
        {
            ExpenseResponse expense = expenseService.CreateExpense(CurrentUser.GetId(User), request);
            return CreatedAtAction(nameof(GetExpense), new { id = expense.Id }, expense);
        }

        // PUT api/expenses/5 -> 200 OK, 400, 401, 403 or 404.
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ExpenseResponse> UpdateExpense(int id, ExpenseRequest request)
        {
            return expenseService.UpdateExpense(CurrentUser.GetId(User), id, request);
        }

        // DELETE api/expenses/5 -> 204 No Content, 401, 403 or 404.
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteExpense(int id)
        {
            expenseService.DeleteExpense(CurrentUser.GetId(User), id);
            return NoContent();
        }
    }
}
