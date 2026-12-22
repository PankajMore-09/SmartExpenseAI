
using Microsoft.EntityFrameworkCore;
using SmartExpenseAI.Application.Interface;
using SmartExpenseAI.Domain.Entities;
using SmartExpenseAI.Infrastructure.Data;

namespace SmartExpenseAI.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get categories belonging to a specific user.
        public async Task<List<Category>> GetAllAsync(int userId)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

        // Get a category only if it belongs to the specified user.
        public async Task<Category?> GetByIdAsync(int id, int userId)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(x =>
                    x.Id == id && x.UserId == userId);
        }

        // Create a category.
        public async Task<Category> AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            return category;
        }

        // Update an existing category.
        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        // Delete an existing category.
        public async Task DeleteAsync(Category category)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}
