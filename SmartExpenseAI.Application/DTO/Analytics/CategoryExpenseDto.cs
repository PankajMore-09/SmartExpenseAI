namespace SmartExpenseAI.Application.DTO.Analytics
{
    public class CategoryExpenseDto
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }

        public decimal Percentage { get; set; }
    }
}