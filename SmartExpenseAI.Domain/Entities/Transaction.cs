using SmartExpenseAI.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

using SmartExpenseAI.Domain.Common;

namespace SmartExpenseAI.Domain.Entities
{
    // Records one income or expense event in a user's financial history.
    public class Transaction : BaseEntity
    {
        // Identifies this transaction in the database.
        public int Id { get; set; }

        // Identifies the user whose account contains this transaction.
        public int UserId { get; set; }

        // Connects the transaction to the category used for reporting and
        // budget calculations.
        public int CategoryId { get; set; }

        // Decimal is used to preserve exact monetary precision.
        public decimal Amount { get; set; }

        // Indicates whether the amount increases income or represents an expense.
        public TransactionType Type { get; set; }

        // Optional note supplied by the user to provide additional context.
        public string? Description { get; set; }

        // The date on which the financial activity occurred.
        public DateTime TransactionDate { get; set; }


    }
}
