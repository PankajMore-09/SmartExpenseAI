
using SmartExpenseAI.Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace SmartExpenseAI.Application.DTO.Caategories
{
    public class CreateCategoryDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public CategoryType Type { get; set; }
    }
}
