
using Microsoft.EntityFrameworkCore;
using SmartExpenseAI.Application.Interface;
using SmartExpenseAI.Domain.Entities;
using SmartExpenseAI.Infrastructure.Data;

namespace SmartExpenseAI.Infrastructure.Repositories
{
    public class BudgetRepository : IBudgetRepository
    {
        private readonly ApplicationDbContext _context;

        public BudgetRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Budget>> GetAllAsync(int userId)
        {
            return await _context.Budgets
                .AsNoTracking()
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.Year)
                .ThenByDescending(b => b.Month)
                .ToListAsync();
        }

        public async Task<Budget?> GetByIdAsync(int id, int userId)
        {
            return await _context.Budgets
                .FirstOrDefaultAsync(b =>
                    b.Id == id && b.UserId == userId);
        }

        public async Task<Budget?> GetByPeriodAndCategoryAsync(
            int userId,
            int month,
            int year,
            int? categoryId)
        {
            return await _context.Budgets
                .FirstOrDefaultAsync(b =>
                    b.UserId == userId &&
                    b.Month == month &&
                    b.Year == year &&
                    b.CategoryId == categoryId);
        }

        public async Task<Budget> AddAsync(Budget budget)
        {
            await _context.Budgets.AddAsync(budget);
            await _context.SaveChangesAsync();

            return budget;
        }

        public async Task UpdateAsync(Budget budget)
        {
            _context.Budgets.Update(budget);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Budget budget)
        {
            _context.Budgets.Remove(budget);
            await _context.SaveChangesAsync();
        }
    }
}
