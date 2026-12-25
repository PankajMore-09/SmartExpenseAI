
using SmartExpenseAI.Domain.Common;

namespace SmartExpenseAI.Domain.Entities
{
    // Represents a spending limit for a user during a specific calendar month.
    public class Budget : BaseEntity
    {
        // Identifies the user whose spending is being limited.
        public int UserId { get; set; }

        // Null means an overall monthly budget.
        public int? CategoryId { get; set; }

        // Maximum spending limit.
        public decimal LimitAmount { get; set; }

        // Budget period.
        public int Month { get; set; }

        public int Year { get; set; }
    }
}
