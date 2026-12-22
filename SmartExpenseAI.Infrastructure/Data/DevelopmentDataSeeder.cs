using SmartExpenseAI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace SmartExpenseAI.Infrastructure.Data
{
    public class DevelopmentDataSeeder
    {
        public static async Task SeedAsync(
            ApplicationDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            if (await context.Users.AnyAsync())
            {
                return;
            }

            var user = new User
            {
                FullName = "Development User",
                Email = "dev@smartexpenseai.com",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                "Dev@12345"
            );

            context.Users.Add(user);

            await context.SaveChangesAsync();
        }
    }
}
