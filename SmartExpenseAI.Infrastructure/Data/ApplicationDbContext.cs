using System;
using System.Collections.Generic;
using System.Text;


using Microsoft.EntityFrameworkCore;
using SmartExpenseAI.Domain.Entities;

namespace SmartExpenseAI.Infrastructure.Data
{
    // The EF Core context is the application's gateway to persisted domain
    // data and contains the database model configuration in one place.
    public class ApplicationDbContext : DbContext
    {
        // DbContextOptions supplies the provider, connection string, and other
        // settings configured by the host application.
        public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        // Each DbSet represents a queryable collection/table for a domain type.
        public DbSet<User> Users => Set<User>();

        public DbSet<Category> Categories => Set<Category>();

        public DbSet<Transaction> Transactions => Set<Transaction>();

        public DbSet<Budget> Budgets => Set<Budget>();

        public DbSet<AIConversation> AIConversations => Set<AIConversation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Preserve any conventions or configuration defined by the base
            // DbContext before applying application-specific rules.
            base.OnModelCreating(modelBuilder);

            // User configuration: required identity fields and a unique email
            // prevent duplicate accounts and incomplete user records.
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.FullName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.Email)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.HasIndex(x => x.Email)
                    .IsUnique();

                entity.Property(x => x.PasswordHash)
                    .IsRequired();
            });

            // Category configuration: names are required and descriptions are
            // bounded so values remain suitable for storage and display.
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.Description)
                    .HasMaxLength(250);
            });

            // Transaction configuration: monetary values use two decimal
            // places, while descriptions have a practical storage limit.
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Amount)
                    .HasPrecision(18, 2);

                entity.Property(x => x.Description)
                    .HasMaxLength(500);
            });

            // Budget configuration: monetary limits use the same precision as
            // transactions to keep comparisons and calculations consistent.
            modelBuilder.Entity<Budget>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.LimitAmount)
                    .HasPrecision(18, 2);
            });

            // AI conversation configuration: both sides of the exchange are
            // required so an incomplete conversation cannot be persisted.
            modelBuilder.Entity<AIConversation>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.UserMessage)
                    .IsRequired();

                entity.Property(x => x.AIResponse)
                    .IsRequired();
            });

            // Relationships connect each record to its owning user or category.
            // Restricting deletes protects financial history from being removed
            // implicitly when a related record is deleted.
            modelBuilder.Entity<Transaction>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaction>()
                .HasOne<Category>()
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Budget>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Budget>()
                .HasOne<Category>()
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AIConversation>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
