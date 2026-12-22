using System;
using System.Collections.Generic;
using System.Text;
using SmartExpenseAI.Domain.Common;
using SmartExpenseAI.Domain.Enum;

namespace SmartExpenseAI.Domain.Entities
{
    // A user-defined or system-provided label used to organize transactions.
    public class Category :BaseEntity
    {
        // Identifies the owner of a custom category. Default categories may
        // still be associated with a user when they are seeded for that user.
        public int UserId { get; set; }

        // The display name shown when categorizing or reviewing transactions.
        public string Name { get; set; } = string.Empty;

        // The type of transaction the category is intended for (income or expense).
        public CategoryType Type { get; set; }

        // Optional explanatory text describing how the category should be used.
        public string? Description { get; set; }

        // Distinguishes a built-in category from one created by the user.
        public bool IsDefault { get; set; }

        // Soft-deactivation keeps historical transactions valid without
        // allowing the category to be selected for new transactions.
        public bool IsActive { get; set; } = true;
    }
}
