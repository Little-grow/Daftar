using Daftar.Models;
using Daftar.ViewModels;

namespace Daftar.Services;

public interface IPersonService
{
    Task<List<Person>> GetAllAsync(string? searchTerm = null);
    Task<Person?> GetByIdAsync(int id);
    Task<Person?> GetByIdWithTransactionsAsync(int id);
    Task<Person> CreateAsync(Person person);
    Task<Person> UpdateAsync(Person person);
    Task DeleteAsync(int id);
    decimal CalculateBalance(Person person);
    Task<List<PersonSummaryViewModel>> GetAllSummariesAsync(string? searchTerm = null);
    Task<PersonSummaryViewModel?> GetSummaryAsync(int id);
}
