using System;
using System.Collections.Generic;
using System.Text;
using SmartExpenseAI.Domain.Common;
using SmartExpenseAI.Domain.Enum;

namespace SmartExpenseAI.Domain.Entities
{
    // Represents an account that owns financial data in the application.
    public class User : BaseEntity
    {

        // The name displayed in the application.
        public string FullName { get; set; } = string.Empty;

        // The unique contact and sign-in identifier for the account.
        public string Email { get; set; } = string.Empty;

        // Stores a one-way password hash rather than the user's raw password.
        public string PasswordHash { get; set; } = string.Empty;

        // Allows an account to be disabled without deleting its financial history.
        public bool IsActive { get; set; } = true;


    }
}
