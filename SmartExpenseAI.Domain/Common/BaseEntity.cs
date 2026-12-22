using System;
using System.Collections.Generic;
using System.Text;

namespace SmartExpenseAI.Domain.Common
{
    // Every persisted domain object inherits these common fields so records
    // have a consistent identifier and audit timestamps.
    public abstract class BaseEntity
    {
        // The database-generated identity used to distinguish this record.
        public int Id { get; set; }

        // Set when the object is created. UTC keeps timestamps consistent
        // regardless of the user's local time zone.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Remains null until an existing record is changed.
        public DateTime? UpdatedAt { get; set; }
    }
}
