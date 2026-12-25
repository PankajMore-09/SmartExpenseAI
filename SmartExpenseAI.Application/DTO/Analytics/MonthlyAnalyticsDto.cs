namespace SmartExpenseAI.Application.DTO.Analytics
{
    public class MonthlyAnalyticsDto
    {
        public decimal TotalIncome { get; set; }

        public decimal TotalExpenses { get; set; }

        public decimal NetSavings { get; set; }

        public string? HighestSpendingCategory { get; set; }

        public List<CategoryExpenseDto> CategoryBreakdown { get; set; }
            = new();
    }
}