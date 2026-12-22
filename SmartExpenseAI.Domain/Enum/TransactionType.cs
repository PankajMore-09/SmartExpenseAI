using System;
using System.Collections.Generic;
using System.Text;

namespace SmartExpenseAI.Domain.Enum
{
    // Identifies how a transaction affects the user's financial balance.
    public enum TransactionType
    {
        // Adds money to the user's income.
        Income = 1,

        // Records money leaving the user's account.
        Expense = 2
    }
}
