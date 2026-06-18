using Daftar.Models;
using Daftar.ViewModels;

namespace Daftar.Services;

public interface ITransactionService
{
    Task<Transaction?> GetByIdAsync(int id);
    Task<Transaction> CreateAsync(Transaction transaction);
    Task<Transaction> UpdateAsync(Transaction transaction);
    Task DeleteAsync(int id);
    List<TransactionRowViewModel> BuildTransactionRows(IEnumerable<Transaction> transactions);
}
