
using Microsoft.AspNetCore.Mvc;
using SmartExpenseAI.Application.DTO.Transactions;
using SmartExpenseAI.Application.Interface;
using SmartExpenseAI.Domain.Entities;

namespace SmartExpenseAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly ICategoryRepository _categoryRepository;

        // Temporary development user.
        // Later, this will come from JWT authentication.
        private const int UserId = 1;

        public TransactionsController(
            ITransactionRepository transactionRepository,
            ICategoryRepository categoryRepository)
        {
            _transactionRepository = transactionRepository;
            _categoryRepository = categoryRepository;
        }

        // GET: api/Transactions
        [HttpGet]
        public async Task<IActionResult> GetAllTransactions()
        {
            var transactions =
                await _transactionRepository.GetAllAsync(UserId);

            var response = transactions.Select(MapToResponse);

            return Ok(response);
        }

        // GET: api/Transactions/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransactionById(int id)
        {
            var transaction =
                await _transactionRepository.GetByIdAsync(id, UserId);

            if (transaction == null)
            {
                return NotFound(new
                {
                    message = "Transaction not found."
                });
            }

            return Ok(MapToResponse(transaction));
        }

        // POST: api/Transactions
        [HttpPost]
        public async Task<IActionResult> CreateTransaction(
            [FromBody] CreateTransactionDto dto)
        {
            if (dto.TransactionDate == default)
            {
                return BadRequest(new
                {
                    message = "Please provide a valid transaction date."
                });
            }

            var category =
                await _categoryRepository.GetByIdAsync(dto.CategoryId, UserId);

            if (category == null || !category.IsActive)
            {
                return BadRequest(new
                {
                    message = "Invalid or inactive category."
                });
            }

            var transaction = new Transaction
            {
                UserId = UserId,
                CategoryId = dto.CategoryId,
                Amount = dto.Amount,
                Type = dto.Type,
                Description = dto.Description,
                TransactionDate = dto.TransactionDate
            };

            var createdTransaction =
                await _transactionRepository.AddAsync(transaction);

            var response = MapToResponse(createdTransaction);

            return CreatedAtAction(
                nameof(GetTransactionById),
                new { id = createdTransaction.Id },
                response);
        }

        // PUT: api/Transactions/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(
            int id,
            [FromBody] CreateTransactionDto dto)
        {
            if (dto.TransactionDate == default)
            {
                return BadRequest(new
                {
                    message = "Please provide a valid transaction date."
                });
            }

            var transaction =
                await _transactionRepository.GetByIdAsync(id, UserId);

            if (transaction == null)
            {
                return NotFound(new
                {
                    message = "Transaction not found."
                });
            }

            var category =
                await _categoryRepository.GetByIdAsync(dto.CategoryId, UserId);

            if (category == null || !category.IsActive)
            {
                return BadRequest(new
                {
                    message = "Invalid or inactive category."
                });
            }

            transaction.CategoryId = dto.CategoryId;
            transaction.Amount = dto.Amount;
            transaction.Type = dto.Type;
            transaction.Description = dto.Description;
            transaction.TransactionDate = dto.TransactionDate;
            transaction.UpdatedAt = DateTime.UtcNow;

            await _transactionRepository.UpdateAsync(transaction);

            return NoContent();
        }

        // DELETE: api/Transactions/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var transaction =
                await _transactionRepository.GetByIdAsync(id, UserId);

            if (transaction == null)
            {
                return NotFound(new
                {
                    message = "Transaction not found."
                });
            }

            await _transactionRepository.DeleteAsync(transaction);

            return Ok(new
            {
                message = "Transaction deleted successfully."
            });
        }

        // Convert Entity into Response DTO.
        private static TransactionResponseDto MapToResponse(
            Transaction transaction)
        {
            return new TransactionResponseDto
            {
                Id = transaction.Id,
                CategoryId = transaction.CategoryId,
                Amount = transaction.Amount,
                Type = transaction.Type,
                Description = transaction.Description,
                TransactionDate = transaction.TransactionDate,
                CreatedAt = transaction.CreatedAt
            };
        }
    }
}
