
using SmartExpenseAI.Domain.Entities;

namespace SmartExpenseAI.Application.Interface
{
    public interface ITransactionRepository
    {
        // Retrieve all transactions belonging to a user.
        Task<List<Transaction>> GetAllAsync(int userId);

        // Retrieve a specific transaction belonging to a user.
        Task<Transaction?> GetByIdAsync(int id, int userId);

        // Add a new transaction.
        Task<Transaction> AddAsync(Transaction transaction);

        // Update an existing transaction.
        Task UpdateAsync(Transaction transaction);

        // Delete an existing transaction.
        Task DeleteAsync(Transaction transaction);
    }
}
