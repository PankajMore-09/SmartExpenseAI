
namespace SmartExpenseAI.Application.DTO.Budgets
{
    public class BudgetResponseDto
    {
        public int Id { get; set; }

        public int? CategoryId { get; set; }

        public decimal LimitAmount { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
