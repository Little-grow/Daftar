using Daftar.Services;
using Daftar.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Daftar.Controllers;

public class ReportsController : Controller
{
    private readonly IPersonService _personService;

    public ReportsController(IPersonService personService)
    {
        _personService = personService;
    }

    public async Task<IActionResult> Index()
    {
        var summaries = await _personService.GetAllSummariesAsync();

        var debtors   = summaries.Where(s => s.Balance > 0).OrderByDescending(s => s.Balance).ToList();
        var creditors = summaries.Where(s => s.Balance < 0).OrderBy(s => s.Balance).ToList();

        var vm = new ReportsViewModel
        {
            Debtors             = debtors,
            Creditors           = creditors,
            TotalDebtorsAmount  = debtors.Sum(s => s.Balance),
            TotalCreditorsAmount = creditors.Sum(s => Math.Abs(s.Balance))
        };

        return View(vm);
    }
}
