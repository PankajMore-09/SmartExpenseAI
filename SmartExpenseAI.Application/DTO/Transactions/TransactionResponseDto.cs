
using SmartExpenseAI.Domain.Enum;

// Represents the data returned to the client after a transaction is created or retrieved.
namespace SmartExpenseAI.Application.DTO.Transactions
{
    public class TransactionResponseDto
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }

        public decimal Amount { get; set; }

        public TransactionType Type { get; set; }

        public string? Description { get; set; }

        public DateTime TransactionDate { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
