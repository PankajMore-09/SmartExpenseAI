
using System.ComponentModel.DataAnnotations;

namespace SmartExpenseAI.Application.DTO.Budgets
{
    public class CreateBudgetDto
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid category.")]
        public int? CategoryId { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "9999999999999999.99",
            ErrorMessage = "Budget limit must be greater than zero.")]
        public decimal LimitAmount { get; set; }

        [Required]
        [Range(1, 12,
            ErrorMessage = "Month must be between 1 and 12.")]
        public int Month { get; set; }

        [Required]
        [Range(2000, 9999,
            ErrorMessage = "Please enter a valid year.")]
        public int Year { get; set; }
    }
}
