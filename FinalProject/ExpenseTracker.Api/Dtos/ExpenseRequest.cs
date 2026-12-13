using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Api.Dtos
{
    // Body of POST and PUT /api/expenses. [ApiController] answers 400 automatically
    // when one of these attributes is broken.
    public class ExpenseRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Title { get; set; } = "";

        [Range(0.01, 1000000)]
        public decimal Amount { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        // nullable, so that [Required] can see when the date is missing
        [Required]
        public DateTime? Date { get; set; }

        [StringLength(500)]
        public string? Note { get; set; }
    }
}
