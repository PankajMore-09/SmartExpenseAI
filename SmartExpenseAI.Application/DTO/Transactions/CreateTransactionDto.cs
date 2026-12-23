
using SmartExpenseAI.Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace SmartExpenseAI.Application.DTO.Transactions
{
    public class CreateTransactionDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category.")]
        public int CategoryId { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "9999999999999999",
            ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [Required]
        [EnumDataType(typeof(TransactionType))]
        public TransactionType Type { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }
    }
}
