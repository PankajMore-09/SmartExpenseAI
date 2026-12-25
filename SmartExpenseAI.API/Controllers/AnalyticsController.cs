using Microsoft.AspNetCore.Mvc;
using SmartExpenseAI.Application.DTO.Analytics;
using SmartExpenseAI.Application.Interface;

namespace SmartExpenseAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly ITransactionRepository _transactionRepository;

        private const int UserId = 1; // Temporary development user

        public AnalyticsController(
            ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        [HttpGet("monthly")]
        public async Task<IActionResult> GetMonthlyAnalytics(
            [FromQuery] int month,
            [FromQuery] int year)
        {
            if (month < 1 || month > 12)
                return BadRequest("Month must be between 1 and 12.");

            if (year < 2000 || year > 9999)
                return BadRequest("Please enter a valid year.");

            var totalIncome =
                await _transactionRepository.GetTotalIncomeAsync(
                    UserId, month, year);

            var totalExpenses =
                await _transactionRepository.GetTotalMonthlyExpensesAsync(
                    UserId, month, year);

            var categoryBreakdown =
                await _transactionRepository.GetCategoryExpenseBreakdownAsync(
                    UserId, month, year);

            var response = new MonthlyAnalyticsDto
            {
                TotalIncome = totalIncome,
                TotalExpenses = totalExpenses,
                NetSavings = totalIncome - totalExpenses,

                HighestSpendingCategory = categoryBreakdown
                    .FirstOrDefault()?.CategoryName,

                CategoryBreakdown = categoryBreakdown
            };

            return Ok(response);
        }
    }
}