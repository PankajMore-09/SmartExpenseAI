using System;
using System.Collections.Generic;
using System.Text;

using SmartExpenseAI.Domain.Common;
using SmartExpenseAI.Domain.Enum;

namespace SmartExpenseAI.Domain.Entities
{
    // Represents a spending limit for a user during a specific calendar month.
    public class Budget :BaseEntity
    {

        // Identifies the user whose spending is being limited.
        public int UserId { get; set; }

        // A category value creates a category-specific budget; null means the
        // limit applies to the user's overall monthly spending.
        public int? CategoryId { get; set; }

        // The maximum amount allowed for the selected month and scope.
        public decimal LimitAmount { get; set; }

        // Month and year together identify the budget period.
        public int Month { get; set; }

        public int Year { get; set; }

    }
}
