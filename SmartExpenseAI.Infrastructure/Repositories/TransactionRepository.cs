
using Microsoft.EntityFrameworkCore;
using SmartExpenseAI.Application.Interface;
using SmartExpenseAI.Domain.Entities;
using SmartExpenseAI.Infrastructure.Data;

namespace SmartExpenseAI.Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationDbContext _context;

        // Constructor to initialize the repository with the database context.
        public TransactionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all transactions for a specific user.
        public async Task<List<Transaction>> GetAllAsync(int userId)
        {
            return await _context.Transactions
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.TransactionDate)
                .ToListAsync();
        }

        // Get a transaction by ID and user ID.
        public async Task<Transaction?> GetByIdAsync(int id, int userId)
        {
            return await _context.Transactions
                .FirstOrDefaultAsync(x =>
                    x.Id == id && x.UserId == userId);
        }

        // Insert a new transaction.
        public async Task<Transaction> AddAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();

            return transaction;
        }

        // Update an existing transaction.
        public async Task UpdateAsync(Transaction transaction)
        {
            _context.Transactions.Update(transaction);
            await _context.SaveChangesAsync();
        }

        // Delete an existing transaction.
        public async Task DeleteAsync(Transaction transaction)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
        }
    }
}
