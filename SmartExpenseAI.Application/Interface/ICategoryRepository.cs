
using SmartExpenseAI.Domain.Entities;

namespace SmartExpenseAI.Application.Interface
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync(int userId);

        Task<Category?> GetByIdAsync(int id, int userId);

        Task<Category> AddAsync(Category category);

        Task UpdateAsync(Category category);

        Task DeleteAsync(Category category);
    }
}
