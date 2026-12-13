using ExpenseTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Data
{
    // The Entity Framework Core database context. Every DbSet is one table.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Expense> Expenses { get; set; }

        // Here we describe the columns, keys and relationships with the Fluent API.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Users: the username must be unique.
            modelBuilder.Entity<User>(user =>
            {
                user.Property(u => u.Username).HasMaxLength(20).IsRequired();
                user.HasIndex(u => u.Username).IsUnique();
                user.Property(u => u.PasswordHash).HasMaxLength(100).IsRequired();
                user.Property(u => u.PasswordSalt).HasMaxLength(100).IsRequired();
            });

            // Categories: the name must be unique.
            modelBuilder.Entity<Category>(category =>
            {
                category.Property(c => c.Name).HasMaxLength(50).IsRequired();
                category.HasIndex(c => c.Name).IsUnique();
            });

            // Expenses: money needs an exact type, decimal(18,2).
            modelBuilder.Entity<Expense>(expense =>
            {
                expense.Property(e => e.Title).HasMaxLength(100).IsRequired();
                expense.Property(e => e.Amount).HasPrecision(18, 2);
                expense.Property(e => e.Date).HasColumnType("date");
                expense.Property(e => e.Note).HasMaxLength(500);
            });

            // One user has many expenses. Deleting a user deletes the user's expenses.
            modelBuilder.Entity<User>()
                .HasMany(u => u.Expenses)
                .WithOne(e => e.User)
                .HasForeignKey(e => e.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            // One category has many expenses. A category that is still used can not be deleted.
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Expenses)
                .WithOne(e => e.Category)
                .HasForeignKey(e => e.CategoryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // The categories never change, so they are part of the migration (HasData).
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Food" },
                new Category { Id = 2, Name = "Transport" },
                new Category { Id = 3, Name = "Bills" },
                new Category { Id = 4, Name = "Fun" },
                new Category { Id = 5, Name = "Health" },
                new Category { Id = 6, Name = "Other" });
        }
    }
}
