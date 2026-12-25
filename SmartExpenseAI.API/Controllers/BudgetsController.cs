
using Microsoft.AspNetCore.Mvc;
using SmartExpenseAI.Application.DTO.Budgets;
using SmartExpenseAI.Application.Interface;
using SmartExpenseAI.Domain.Entities;
using SmartExpenseAI.Infrastructure.Repositories;

namespace SmartExpenseAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BudgetsController : ControllerBase
    {
        private readonly IBudgetRepository _budgetRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ITransactionRepository _transactionRepository;

        private const int UserId = 1; // Temporary development user

        public BudgetsController(
            IBudgetRepository budgetRepository,
            ICategoryRepository categoryRepository,
            ITransactionRepository transactionRepository)
        {
            _budgetRepository = budgetRepository;
            _categoryRepository = categoryRepository;
            _transactionRepository = transactionRepository;

        }

        // GET: api/Budgets
        [HttpGet]
        public async Task<IActionResult> GetAllBudgets()
        {
            var budgets = await _budgetRepository.GetAllAsync(UserId);

            var response = budgets.Select(MapToResponse);

            return Ok(response);
        }

        // GET: api/Budgets/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBudgetById(int id)
        {
            var budget = await _budgetRepository.GetByIdAsync(id, UserId);

            if (budget == null)
                return NotFound("Budget not found.");

            return Ok(MapToResponse(budget));
        }

        // POST: api/Budgets
        [HttpPost]
        public async Task<IActionResult> CreateBudget(
            CreateBudgetDto dto)
        {
            // Validate category ownership and status.
            if (dto.CategoryId.HasValue)
            {
                var category = await _categoryRepository.GetByIdAsync(
                    dto.CategoryId.Value, UserId);

                if (category == null || !category.IsActive)
                    return BadRequest("Invalid or inactive category.");
            }

            // Prevent duplicate budgets for the same period and scope.
            var existingBudget =
                await _budgetRepository.GetByPeriodAndCategoryAsync(
                    UserId,
                    dto.Month,
                    dto.Year,
                    dto.CategoryId);

            if (existingBudget != null)
                return Conflict("A budget already exists for this month and category.");

            var budget = new Budget
            {
                UserId = UserId,
                CategoryId = dto.CategoryId,
                LimitAmount = dto.LimitAmount,
                Month = dto.Month,
                Year = dto.Year
            };

            await _budgetRepository.AddAsync(budget);

            var response = MapToResponse(budget);

            return CreatedAtAction(
                nameof(GetBudgetById),
                new { id = budget.Id },
                response);
        }

        // PUT: api/Budgets/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBudget(
            int id,
            CreateBudgetDto dto)
        {
            var budget = await _budgetRepository.GetByIdAsync(id, UserId);

            if (budget == null)
                return NotFound("Budget not found.");

            // Validate category ownership and status.
            if (dto.CategoryId.HasValue)
            {
                var category = await _categoryRepository.GetByIdAsync(
                    dto.CategoryId.Value, UserId);

                if (category == null || !category.IsActive)
                    return BadRequest("Invalid or inactive category.");
            }

            // Check whether another budget already uses this period and scope.
            var existingBudget =
                await _budgetRepository.GetByPeriodAndCategoryAsync(
                    UserId,
                    dto.Month,
                    dto.Year,
                    dto.CategoryId);

            if (existingBudget != null && existingBudget.Id != id)
                return Conflict("A budget already exists for this month and category.");

            budget.CategoryId = dto.CategoryId;
            budget.LimitAmount = dto.LimitAmount;
            budget.Month = dto.Month;
            budget.Year = dto.Year;
            budget.UpdatedAt = DateTime.UtcNow;

            await _budgetRepository.UpdateAsync(budget);

            return NoContent();
        }

        // DELETE: api/Budgets/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBudget(int id)
        {
            var budget = await _budgetRepository.GetByIdAsync(id, UserId);

            if (budget == null)
                return NotFound("Budget not found.");

            await _budgetRepository.DeleteAsync(budget);

            return Ok(new
            {
                message = "Budget deleted successfully."
            });
        }

        // Helper method to map Budget entity to BudgetResponseDto

        private static BudgetResponseDto MapToResponse(Budget budget)
        {
            return new BudgetResponseDto
            {
                Id = budget.Id,
                CategoryId = budget.CategoryId,
                LimitAmount = budget.LimitAmount,
                Month = budget.Month,
                Year = budget.Year,
                CreatedAt = budget.CreatedAt,
                UpdatedAt = budget.UpdatedAt
            };
        }

        // Additional methods for filtering budgets by month, year, or category can be added here.

        [HttpGet("{id}/summary")]
        public async Task<IActionResult> GetBudgetSummary(int id)
        {
            var budget = await _budgetRepository.GetByIdAsync(id, UserId);

            if (budget == null)
                return NotFound("Budget not found.");

            var totalSpent = await _transactionRepository.GetTotalExpensesAsync(
                UserId,
                budget.CategoryId,
                budget.Month,
                budget.Year);

            var remainingAmount = budget.LimitAmount - totalSpent;

            var utilizationPercentage =
                budget.LimitAmount > 0
                    ? (totalSpent / budget.LimitAmount) * 100
                    : 0;

            var response = new BudgetSummaryDto
            {
                BudgetId = budget.Id,
                CategoryId = budget.CategoryId,
                LimitAmount = budget.LimitAmount,
                TotalSpent = totalSpent,
                RemainingAmount = remainingAmount,
                UtilizationPercentage = Math.Round(utilizationPercentage, 2),
                Month = budget.Month,
                Year = budget.Year,
                IsExceeded = totalSpent > budget.LimitAmount
            };

            return Ok(response);
        }
    }
}
