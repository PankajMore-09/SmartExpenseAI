
using SmartExpenseAI.Domain.Entities;

namespace SmartExpenseAI.Application.Interface
{
    public interface IBudgetRepository
    {
        Task<List<Budget>> GetAllAsync(int userId);

        Task<Budget?> GetByIdAsync(int id, int userId);

        Task<Budget?> GetByPeriodAndCategoryAsync(
            int userId,
            int month,
            int year,
            int? categoryId);

        Task<Budget> AddAsync(Budget budget);

        Task UpdateAsync(Budget budget);

        Task DeleteAsync(Budget budget);
    }
}
