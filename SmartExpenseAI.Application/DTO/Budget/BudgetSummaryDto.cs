namespace SmartExpenseAI.Application.DTO.Budgets
{
    public class BudgetSummaryDto
    {
        public int BudgetId { get; set; }

        public int? CategoryId { get; set; }

        public decimal LimitAmount { get; set; }

        public decimal TotalSpent { get; set; }

        public decimal RemainingAmount { get; set; }

        public decimal UtilizationPercentage { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public bool IsExceeded { get; set; }
    }
}