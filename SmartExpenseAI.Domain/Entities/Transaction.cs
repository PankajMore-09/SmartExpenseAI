
using SmartExpenseAI.Domain.Common;
using SmartExpenseAI.Domain.Enum;

namespace SmartExpenseAI.Domain.Entities
{
    // Represents one income or expense record.
    public class Transaction : BaseEntity
    {
        // User who owns this transaction.
        public int UserId { get; set; }

        // Category associated with the transaction.
        public int CategoryId { get; set; }

        // Transaction amount.
        public decimal Amount { get; set; }

        // Income or Expense.
        public TransactionType Type { get; set; }

        // Optional transaction description.
        public string? Description { get; set; }

        // Actual date of the financial activity.
        public DateTime TransactionDate { get; set; }
    }
}
