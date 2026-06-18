using Daftar.Data;
using Daftar.Models;
using Daftar.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Daftar.Services;

public class TransactionService : ITransactionService
{
    private readonly DaftarDbContext _db;

    public TransactionService(DaftarDbContext db)
    {
        _db = db;
    }

    public async Task<Transaction?> GetByIdAsync(int id)
    {
        return await _db.Transactions.Include(t => t.Person).FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        transaction.CreatedAt = DateTime.UtcNow;
        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();
        return transaction;
    }

    public async Task<Transaction> UpdateAsync(Transaction transaction)
    {
        var existing = await _db.Transactions.FindAsync(transaction.Id)
            ?? throw new InvalidOperationException($"Transaction {transaction.Id} not found.");

        existing.PersonId   = transaction.PersonId;
        existing.Date       = transaction.Date;
        existing.Amount     = transaction.Amount;
        existing.Type       = transaction.Type;
        existing.Description = transaction.Description;

        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var tx = await _db.Transactions.FindAsync(id);
        if (tx != null)
        {
            _db.Transactions.Remove(tx);
            await _db.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Builds display rows with running balance, ordered oldest → newest so
    /// the running balance accumulates correctly, then reversed for display.
    /// </summary>
    public List<TransactionRowViewModel> BuildTransactionRows(IEnumerable<Transaction> transactions)
    {
        var ordered = transactions.OrderBy(t => t.Date).ThenBy(t => t.CreatedAt).ToList();

        decimal running = 0;
        var rows = new List<TransactionRowViewModel>();

        foreach (var t in ordered)
        {
            decimal effect = t.Type switch
            {
                TransactionType.Give =>  t.Amount,
                TransactionType.Take => -t.Amount,
                _ => 0
            };
            running += effect;

            rows.Add(new TransactionRowViewModel
            {
                Id             = t.Id,
                Date           = t.Date,
                Type           = t.Type,
                Amount         = t.Amount,
                Description    = t.Description,
                RunningBalance = running
            });
        }

        rows.Reverse(); // newest first for display
        return rows;
    }
}
