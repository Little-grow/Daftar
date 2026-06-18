using Daftar.Models;
using Microsoft.EntityFrameworkCore;

namespace Daftar.Data;

public class DaftarDbContext : DbContext
{
    public DaftarDbContext(DbContextOptions<DaftarDbContext> options) : base(options) { }

    public DbSet<Person> People { get; set; }
    public DbSet<Transaction> Transactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
            entity.Property(p => p.PhoneNumber).HasMaxLength(30);
            entity.Property(p => p.Notes).HasMaxLength(500);
            entity.HasMany(p => p.Transactions)
                  .WithOne(t => t.Person)
                  .HasForeignKey(t => t.PersonId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Amount).HasColumnType("decimal(18,2)");
            entity.Property(t => t.Description).HasMaxLength(300);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var baseDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Person>().HasData(
            new Person { Id = 1, Name = "Ahmed Hassan", PhoneNumber = "01012345678", Notes = "Colleague at work", CreatedAt = baseDate },
            new Person { Id = 2, Name = "Sara Mohamed", PhoneNumber = "01098765432", Notes = "Neighbour", CreatedAt = baseDate },
            new Person { Id = 3, Name = "Khaled Ibrahim", PhoneNumber = "01155544433", Notes = "Old friend", CreatedAt = baseDate },
            new Person { Id = 4, Name = "Nour Ali", PhoneNumber = null, Notes = "Family member", CreatedAt = baseDate }
        );

        modelBuilder.Entity<Transaction>().HasData(
            // Ahmed: I gave him 500, he paid back 200 → owes me 300
            new Transaction { Id = 1,  PersonId = 1, Date = new DateTime(2024, 1, 5, 0, 0, 0, DateTimeKind.Utc),  Amount = 500,  Type = TransactionType.Give,       Description = "Lent for rent",          CreatedAt = baseDate },
            new Transaction { Id = 2,  PersonId = 1, Date = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc),  Amount = 200,  Type = TransactionType.Take,  Description = "Partial repayment",      CreatedAt = baseDate },

            // Sara: She gave me 1000, I paid back 400 → I owe her 600
            new Transaction { Id = 3,  PersonId = 2, Date = new DateTime(2024, 1, 10, 0, 0, 0, DateTimeKind.Utc), Amount = 1000, Type = TransactionType.Take,    Description = "Emergency loan",         CreatedAt = baseDate },
            new Transaction { Id = 4,  PersonId = 2, Date = new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc),  Amount = 400,  Type = TransactionType.Give,      Description = "Partial payback",        CreatedAt = baseDate },

            // Khaled: I gave him 250, he paid it all back → settled
            new Transaction { Id = 5,  PersonId = 3, Date = new DateTime(2024, 2, 14, 0, 0, 0, DateTimeKind.Utc), Amount = 250,  Type = TransactionType.Give,       Description = "Lunch money",            CreatedAt = baseDate },
            new Transaction { Id = 6,  PersonId = 3, Date = new DateTime(2024, 2, 20, 0, 0, 0, DateTimeKind.Utc), Amount = 250,  Type = TransactionType.Take,  Description = "Settled in full",        CreatedAt = baseDate },

            // Nour: Owes me 750
            new Transaction { Id = 7,  PersonId = 4, Date = new DateTime(2024, 3, 5, 0, 0, 0, DateTimeKind.Utc),  Amount = 300,  Type = TransactionType.Give,       Description = "Transport expenses",     CreatedAt = baseDate },
            new Transaction { Id = 8,  PersonId = 4, Date = new DateTime(2024, 3, 10, 0, 0, 0, DateTimeKind.Utc), Amount = 450,  Type = TransactionType.Give,       Description = "Groceries covered",      CreatedAt = baseDate }
        );
    }
}
