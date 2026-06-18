using Daftar.Services;
using Daftar.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Http;

namespace Daftar.Controllers;

public class HomeController : Controller
{
    private readonly IPersonService _personService;

    public HomeController(IPersonService personService)
    {
        _personService = personService;
    }

    public async Task<IActionResult> Index()
    {
        var summaries = await _personService.GetAllSummariesAsync();

        var debtors   = summaries.Where(s => s.Balance > 0).OrderByDescending(s => s.Balance).ToList();
        var creditors = summaries.Where(s => s.Balance < 0).OrderBy(s => s.Balance).ToList();

        var vm = new DashboardViewModel
        {
            TotalPeople    = summaries.Count,
            TotalOwedToMe  = debtors.Sum(s => s.Balance),
            TotalIOwe      = creditors.Sum(s => Math.Abs(s.Balance)),
            TopDebtors     = debtors.Take(5).ToList(),
            TopCreditors   = creditors.Take(5).ToList()
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult SetLanguage(string culture, string returnUrl)
    {
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
        );

        if (Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }
        return RedirectToAction("Index", "Home");
    }
}

