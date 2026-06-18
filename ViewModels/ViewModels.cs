using Daftar.Models;

namespace Daftar.ViewModels;

// ─── Dashboard ───────────────────────────────────────────────────────────────

public class DashboardViewModel
{
    public int TotalPeople { get; set; }
    public decimal TotalOwedToMe { get; set; }
    public decimal TotalIOwe { get; set; }
    public decimal NetBalance => TotalOwedToMe - TotalIOwe;

    public List<PersonSummaryViewModel> TopDebtors { get; set; } = new();
    public List<PersonSummaryViewModel> TopCreditors { get; set; } = new();
}

// ─── Person ───────────────────────────────────────────────────────────────────

public class PersonSummaryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public decimal Balance { get; set; }

    public string Status => Balance > 0 ? "Owes Me"
                          : Balance < 0 ? "I Owe Them"
                          : "Settled";

    public string BadgeClass => Balance > 0 ? "bg-success"
                              : Balance < 0 ? "bg-danger"
                              : "bg-secondary";

    public decimal AbsoluteBalance => Math.Abs(Balance);
}

public class PersonListViewModel
{
    public List<PersonSummaryViewModel> People { get; set; } = new();
    public string? SearchTerm { get; set; }
}

public class PersonDetailViewModel
{
    public Person Person { get; set; } = null!;
    public decimal Balance { get; set; }

    public string Status => Balance > 0 ? "Owes Me"
                          : Balance < 0 ? "I Owe Them"
                          : "Settled";

    public string BadgeClass => Balance > 0 ? "bg-success"
                              : Balance < 0 ? "bg-danger"
                              : "bg-secondary";

    public List<TransactionRowViewModel> Transactions { get; set; } = new();
}

public class PersonFormViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Notes { get; set; }
    public bool IsEdit => Id != 0;
}

// ─── Transaction ─────────────────────────────────────────────────────────────

public class TransactionRowViewModel
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public decimal RunningBalance { get; set; }

    public string TypeLabel => Type switch
    {
        TransactionType.Give => "Give",
        TransactionType.Take => "Take",
        _ => Type.ToString()
    };

    public string TypeBadge => Type switch
    {
        TransactionType.Give => "bg-success",
        TransactionType.Take => "bg-danger",
        _ => "bg-secondary"
    };

    public string AmountSign => Type switch
    {
        TransactionType.Give => "+",
        TransactionType.Take => "−",
        _ => ""
    };
}

public class TransactionFormViewModel
{
    public int Id { get; set; }
    public int? PersonId { get; set; }
    public string? NewPersonName { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }

    // For dropdowns
    public List<Person> People { get; set; } = new();
    public bool IsEdit => Id != 0;
}

// ─── Reports ─────────────────────────────────────────────────────────────────

public class ReportsViewModel
{
    public List<PersonSummaryViewModel> Debtors { get; set; } = new();   // positive balance
    public List<PersonSummaryViewModel> Creditors { get; set; } = new(); // negative balance
    public decimal TotalDebtorsAmount { get; set; }
    public decimal TotalCreditorsAmount { get; set; }
}
