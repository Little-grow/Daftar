# Daftar – Personal Debt Tracker

A clean, local-only ASP.NET Core 8 MVC app to track who owes you money and who you owe.

---

## Prerequisites

| Requirement | Version | Check |
|---|---|---|
| .NET SDK | 8.0+ | `dotnet --version` |
| (Optional) EF Core CLI | 8.0+ | `dotnet ef --version` |

Install .NET 8 from https://dotnet.microsoft.com/download

---

## Quick Start (5 steps)

### 1. Navigate to the project folder

```bash
cd Daftar
```

### 2. Restore NuGet packages

```bash
dotnet restore
```

### 3. Run the application

```bash
dotnet run
```

That's it! On first run, the app:
- Creates `daftar.db` (SQLite file) automatically
- Applies the migration
- Seeds 4 sample people with transactions

### 4. Open your browser

```
https://localhost:5001
# or
http://localhost:5000
```

### 5. Start tracking!

---

## Running Migrations Manually (optional)

If you want to run EF Core migrations yourself:

```bash
# Install EF tools globally (one-time)
dotnet tool install --global dotnet-ef

# Create a new migration (after changing models)
dotnet ef migrations add InitialCreate

# Apply migrations to database
dotnet ef database update
```

> **Note:** The app calls `db.Database.Migrate()` in `Program.cs` automatically
> on startup, so manual migration is usually not needed.

---

## Project Structure

```
Daftar/
├── Controllers/
│   ├── HomeController.cs          # Dashboard
│   ├── PeopleController.cs        # CRUD for people
│   ├── TransactionsController.cs  # CRUD for transactions
│   └── ReportsController.cs       # Reports page
│
├── Data/
│   └── DaftarDbContext.cs         # EF Core DbContext + seed data
│
├── Migrations/
│   ├── 20240101000000_InitialCreate.cs
│   └── DaftarDbContextModelSnapshot.cs
│
├── Models/
│   ├── Person.cs
│   ├── Transaction.cs
│   └── TransactionType.cs         # Enum
│
├── Services/
│   ├── IPersonService.cs
│   ├── PersonService.cs           # Balance calculation lives here
│   ├── ITransactionService.cs
│   └── TransactionService.cs      # Running balance rows
│
├── ViewModels/
│   └── ViewModels.cs              # All view models in one file
│
├── Views/
│   ├── Home/Index.cshtml          # Dashboard
│   ├── People/
│   │   ├── Index.cshtml           # People list with search
│   │   ├── Details.cshtml         # Person + transaction history
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   ├── Transactions/
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   ├── Reports/Index.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       └── _ValidationScriptsPartial.cshtml
│
├── wwwroot/
│   ├── css/site.css
│   └── js/
│       ├── site.js
│       └── transaction-type-help.js
│
├── appsettings.json               # SQLite connection string
├── Daftar.csproj
└── Program.cs                     # DI, middleware, auto-migration
```

---

## Balance Logic

| Transaction Type | Effect on Balance |
|---|---|
| LoanGiven | **+Amount** (they owe me more) |
| LoanReceived | **−Amount** (I owe them more) |
| PaymentReceived | **−Amount** (they paid me back) |
| PaymentMade | **+Amount** (I paid them back, reducing what I owe) |

Positive balance → **"Owes Me"** (green)  
Negative balance → **"I Owe Them"** (red)  
Zero → **"Settled"** (grey)

---

## Seed Data (for testing)

| Person | Scenario | Balance |
|---|---|---|
| Ahmed Hassan | You lent 500, he paid back 200 | **+300** (Owes Me) |
| Sara Mohamed | She lent you 1000, you paid back 400 | **−600** (I Owe Her) |
| Khaled Ibrahim | You lent 250, he repaid in full | **0** (Settled) |
| Nour Ali | You lent 300 + 450 | **+750** (Owes Me) |

---

## Changing the Database Path

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=C:\\MyData\\daftar.db"
  }
}
```

---

## Tech Stack

- ASP.NET Core 8 MVC
- Entity Framework Core 8 + SQLite
- Bootstrap 5.3 (CDN)
- Bootstrap Icons (CDN)
- No paid dependencies
