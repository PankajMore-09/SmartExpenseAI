
using SmartExpenseAI.Application.DTO.Analytics;
using SmartExpenseAI.Application.DTO.Transactions;
using SmartExpenseAI.Domain.Entities;

namespace SmartExpenseAI.Application.Interface
{
    public interface ITransactionRepository
    {
        // Retrieve all transactions belonging to a user.
        Task<List<Transaction>> GetAllAsync(int userId);

        // Retrieve a specific transaction by its ID and the user's ID.
        Task<decimal> GetTotalExpensesAsync(
            int userId,
            int? categoryId,
            int month,
            int year);

        // Retrieve a specific transaction belonging to a user.
        Task<Transaction?> GetByIdAsync(int id, int userId);

        // Add a new transaction.
        Task<Transaction> AddAsync(Transaction transaction);

        // Update an existing transaction.
        Task UpdateAsync(Transaction transaction);

        // Delete an existing transaction.
        Task DeleteAsync(Transaction transaction);

        // Retrieve the total income for a specific user, month, and year.
        Task<decimal> GetTotalIncomeAsync(
    int userId,
    int month,
    int year);


        // Retrieve the total monthly expenses for a specific user, month, and year.
        Task<decimal> GetTotalMonthlyExpensesAsync(
            int userId,
            int month,
            int year);

        // Retrieve the category-wise expense breakdown for a specific user, month, and year.
        Task<List<CategoryExpenseDto>> GetCategoryExpenseBreakdownAsync(
            int userId,
            int month,
            int year);

        Task<PagedResponseDto<Transaction>> GetFilteredTransactionsAsync(
    int userId,
    TransactionQueryDto query);
    }
}
