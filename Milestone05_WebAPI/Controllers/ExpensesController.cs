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
    }
}
