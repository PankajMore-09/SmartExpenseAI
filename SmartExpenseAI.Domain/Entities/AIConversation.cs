using System;
using System.Collections.Generic;
using System.Text;
using SmartExpenseAI.Domain.Common;

namespace SmartExpenseAI.Domain.Entities
{
    // Stores one user question and the AI response associated with it.
    // The inherited audit fields allow the conversation to be ordered by time.
    public class AIConversation :BaseEntity
    {
        // Identifies the user who initiated the conversation.
        public int UserId { get; set; }

        // The original natural-language message submitted by the user.
        public string UserMessage { get; set; } = string.Empty;

        // The response generated for the user's message.
        public string AIResponse { get; set; } = string.Empty;


    }
}
