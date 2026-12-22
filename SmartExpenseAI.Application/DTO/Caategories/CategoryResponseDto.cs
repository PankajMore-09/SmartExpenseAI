using SmartExpenseAI.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartExpenseAI.Application.DTO.Caategories
{
    public class CategoryResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public CategoryType Type { get; set; }

        public bool IsDefault { get; set; }

        public bool IsActive { get; set; }
    }
}
