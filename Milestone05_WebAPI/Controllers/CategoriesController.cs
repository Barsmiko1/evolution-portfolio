using Microsoft.AspNetCore.Mvc;
using Milestone05_WebAPI.Models;
using Milestone05_WebAPI.Services;

namespace Milestone05_WebAPI.Controllers
{
    // Endpoint that lists the categories, so the client knows which CategoryId to use.
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ExpenseService expenseService;

        public CategoriesController(ExpenseService expenseService)
        {
            this.expenseService = expenseService;
        }

        // GET api/categories -> 200 OK with all categories.
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<Category>> GetCategories()
        {
            return expenseService.GetCategories();
        }
    }
}
