using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers
{
    // Lists the categories. No login is needed, so the client can show them on the register page.
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryService categoryService;

        public CategoriesController(CategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        // GET api/categories -> 200 OK.
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<CategoryResponse>> GetAll()
        {
            return categoryService.GetAll();
        }

        // GET api/categories/3 -> 200 OK or 404 Not Found.
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CategoryResponse> GetById(int id)
        {
            return categoryService.GetById(id);
        }
    }
}
