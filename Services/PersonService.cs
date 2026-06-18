using Daftar.Data;
using Daftar.Models;
using Daftar.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Daftar.Services;

public class PersonService : IPersonService
{
    private readonly DaftarDbContext _db;

    public PersonService(DaftarDbContext db)
    {
        _db = db;
    }

    public async Task<List<Person>> GetAllAsync(string? searchTerm = null)
    {
        var query = _db.People.Include(p => p.Transactions).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(p => p.Name.ToLower().Contains(searchTerm.ToLower()));

        return await query.OrderBy(p => p.Name).ToListAsync();
    }

    public async Task<Person?> GetByIdAsync(int id)
    {
        return await _db.People.FindAsync(id);
    }

    public async Task<Person?> GetByIdWithTransactionsAsync(int id)
    {
        return await _db.People
            .Include(p => p.Transactions)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Person> CreateAsync(Person person)
    {
        person.CreatedAt = DateTime.UtcNow;
        _db.People.Add(person);
        await _db.SaveChangesAsync();
        return person;
    }

    public async Task<Person> UpdateAsync(Person person)
    {
        var existing = await _db.People.FindAsync(person.Id)
            ?? throw new InvalidOperationException($"Person {person.Id} not found.");

        existing.Name        = person.Name;
        existing.PhoneNumber = person.PhoneNumber;
        existing.Notes       = person.Notes;

        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var person = await _db.People.FindAsync(id);
        if (person != null)
        {
            _db.People.Remove(person);
            await _db.SaveChangesAsync();
        }
    }

    /// Core balance calculation.
    /// Give => +Amount (person owes me)
    /// Take => -Amount (I owe person)
    /// </summary>
    public decimal CalculateBalance(Person person)
    {
        decimal balance = 0;
        foreach (var t in person.Transactions)
        {
            balance += t.Type switch
            {
                TransactionType.Give =>  t.Amount,
                TransactionType.Take => -t.Amount,
                _ => 0
            };
        }
        return balance;
    }

    public async Task<List<PersonSummaryViewModel>> GetAllSummariesAsync(string? searchTerm = null)
    {
        var people = await GetAllAsync(searchTerm);
        return people.Select(ToSummary).ToList();
    }

    public async Task<PersonSummaryViewModel?> GetSummaryAsync(int id)
    {
        var person = await GetByIdWithTransactionsAsync(id);
        return person is null ? null : ToSummary(person);
    }

    private PersonSummaryViewModel ToSummary(Person person)
    {
        var balance = CalculateBalance(person);
        return new PersonSummaryViewModel
        {
            Id          = person.Id,
            Name        = person.Name,
            PhoneNumber = person.PhoneNumber,
            Balance     = balance
        };
    }
}
