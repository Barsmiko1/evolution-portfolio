using System.ComponentModel.DataAnnotations;

namespace Milestone05_WebAPI.Dtos
{
    // The JSON body to create (POST) or change (PUT) an expense.
    public class ExpenseRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Title { get; set; } = "";

        [Range(0.01, 1000000)]
        public decimal Amount { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        // DateTime? (nullable) so that [Required] can see when the date is missing.
        [Required]
        public DateTime? Date { get; set; }
    }
}
