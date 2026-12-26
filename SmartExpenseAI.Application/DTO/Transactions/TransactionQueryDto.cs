using SmartExpenseAI.Domain.Enum;

namespace SmartExpenseAI.Application.DTO.Transactions
{
    public class TransactionQueryDto
    {
        public int? Month { get; set; }

        public int? Year { get; set; }

        public int? CategoryId { get; set; }

        public TransactionType? Type { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string SortBy { get; set; } = "date";

        public string SortOrder { get; set; } = "desc";
    }
}