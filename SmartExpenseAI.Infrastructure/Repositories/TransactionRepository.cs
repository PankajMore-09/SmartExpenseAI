
using Microsoft.EntityFrameworkCore;
using SmartExpenseAI.Application.DTO.Analytics;
using SmartExpenseAI.Application.DTO.Transactions;
using SmartExpenseAI.Application.Interface;
using SmartExpenseAI.Domain.Entities;
using SmartExpenseAI.Domain.Enum;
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

        // Get the total expenses for a specific user, optionally filtered by category, month, and year.
        public async Task<decimal> GetTotalExpensesAsync(
        int userId,
        int? categoryId,
        int month,
        int year)
        {
            var query = _context.Transactions
                .Where(t =>
                    t.UserId == userId &&
                    t.Type == TransactionType.Expense &&
                    t.TransactionDate.Month == month &&
                    t.TransactionDate.Year == year);

            if (categoryId.HasValue)
            {
                query = query.Where(t => t.CategoryId == categoryId.Value);
            }

            return await query.SumAsync(t => (decimal?)t.Amount) ?? 0;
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

        // Retrieve the total income for a specific user, month, and year.
        public async Task<decimal> GetTotalIncomeAsync(
            int userId,
            int month,
            int year)
        {
            return await _context.Transactions
                .Where(t =>
                    t.UserId == userId &&
                    t.Type == TransactionType.Income &&
                    t.TransactionDate.Month == month &&
                    t.TransactionDate.Year == year)
                .SumAsync(t => (decimal?)t.Amount) ?? 0;
        }

        // Retrieve the total expenses for a specific user, month, and year.
        public async Task<decimal> GetTotalMonthlyExpensesAsync(
            int userId,
            int month,
            int year)
        {
            return await _context.Transactions
                .Where(t =>
                    t.UserId == userId &&
                    t.Type == TransactionType.Expense &&
                    t.TransactionDate.Month == month &&
                    t.TransactionDate.Year == year)
                .SumAsync(t => (decimal?)t.Amount) ?? 0;
        }

        // Retrieve the category-wise expense breakdown for a specific user, month, and year.
        public async Task<List<CategoryExpenseDto>> GetCategoryExpenseBreakdownAsync(
    int userId,
    int month,
    int year)
        {
            var categoryTotals = await (
                from transaction in _context.Transactions
                join category in _context.Categories
                    on transaction.CategoryId equals category.Id
                where transaction.UserId == userId
                    && transaction.Type == TransactionType.Expense
                    && transaction.TransactionDate.Month == month
                    && transaction.TransactionDate.Year == year
                group transaction by new
                {
                    category.Id,
                    category.Name
                }
                into grouped
                select new
                {
                    CategoryId = grouped.Key.Id,
                    CategoryName = grouped.Key.Name,
                    TotalAmount = grouped.Sum(t => t.Amount)
                }
            ).ToListAsync();

            var totalExpenses = categoryTotals.Sum(c => c.TotalAmount);

            return categoryTotals
                .Select(c => new CategoryExpenseDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    TotalAmount = c.TotalAmount,
                    Percentage = totalExpenses > 0
                        ? Math.Round((c.TotalAmount / totalExpenses) * 100, 2)
                        : 0
                })
                .OrderByDescending(c => c.TotalAmount)
                .ToList();
        }
        public async Task<PagedResponseDto<Transaction>> GetFilteredTransactionsAsync(
            int userId,
            TransactionQueryDto query)
        {
            // 1. Start with transactions belonging to the current user
            var filteredQuery = _context.Transactions
                .AsNoTracking()
                .Where(t => t.UserId == userId);

            // 2. Apply optional month filter
            if (query.Month.HasValue)
            {
                filteredQuery = filteredQuery.Where(
                    t => t.TransactionDate.Month == query.Month.Value);
            }

            // 3. Apply optional year filter
            if (query.Year.HasValue)
            {
                filteredQuery = filteredQuery.Where(
                    t => t.TransactionDate.Year == query.Year.Value);
            }

            // 4. Apply optional category filter
            if (query.CategoryId.HasValue)
            {
                filteredQuery = filteredQuery.Where(
                    t => t.CategoryId == query.CategoryId.Value);
            }

            // 5. Apply optional transaction type filter
            if (query.Type.HasValue)
            {
                filteredQuery = filteredQuery.Where(
                    t => t.Type == query.Type.Value);
            }

            // 6. Get total records before pagination
            int totalRecords = await filteredQuery.CountAsync();

            // 7. Apply sorting
            bool ascending = string.Equals(
                query.SortOrder,
                "asc",
                StringComparison.OrdinalIgnoreCase);

            string sortBy = query.SortBy?.Trim().ToLowerInvariant() ?? "date";

            IOrderedQueryable<Transaction> orderedQuery = sortBy switch
            {
                "amount" => ascending
                    ? filteredQuery.OrderBy(t => t.Amount).ThenBy(t => t.Id)
                    : filteredQuery.OrderByDescending(t => t.Amount).ThenByDescending(t => t.Id),

                _ => ascending
                    ? filteredQuery.OrderBy(t => t.TransactionDate).ThenBy(t => t.Id)
                    : filteredQuery.OrderByDescending(t => t.TransactionDate).ThenByDescending(t => t.Id)
            };

            // 8. Apply pagination
            var transactions = await orderedQuery
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            // 9. Calculate total pages
            int totalPages = (int)Math.Ceiling(
                totalRecords / (double)query.PageSize);

            // 10. Return paginated response
            return new PagedResponseDto<Transaction>
            {
                Items = transactions,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages
            };
        }

    }
}
