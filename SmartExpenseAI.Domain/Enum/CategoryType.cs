using System;
using System.Collections.Generic;
using System.Text;

namespace SmartExpenseAI.Domain.Enum
{
    // Classifies a category according to the kind of money it organizes.
    public enum CategoryType
    {
        // Categories for money received by the user.
        Income = 1,

        // Categories for money spent by the user.
        Expense = 2

    }
}
