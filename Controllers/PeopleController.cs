using Daftar.Models;
using Daftar.Services;
using Daftar.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Daftar.Controllers;

public class PeopleController : Controller
{
    private readonly IPersonService      _personService;
    private readonly ITransactionService _transactionService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public PeopleController(IPersonService personService, ITransactionService transactionService, IStringLocalizer<SharedResource> localizer)
    {
        _personService      = personService;
        _transactionService = transactionService;
        _localizer          = localizer;
    }

    // GET /People
    public async Task<IActionResult> Index(string? search)
    {
        var summaries = await _personService.GetAllSummariesAsync(search);
        var vm = new PersonListViewModel { People = summaries, SearchTerm = search };
        return View(vm);
    }

    // GET /People/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var person = await _personService.GetByIdWithTransactionsAsync(id);
        if (person is null) return NotFound();

        var rows = _transactionService.BuildTransactionRows(person.Transactions);
        var vm = new PersonDetailViewModel
        {
            Person       = person,
            Balance      = _personService.CalculateBalance(person),
            Transactions = rows
        };
        return View(vm);
    }

    // GET /People/Create
    public IActionResult Create() => View(new PersonFormViewModel());

    // POST /People/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PersonFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var person = new Person
        {
            Name        = vm.Name,
            PhoneNumber = vm.PhoneNumber,
            Notes       = vm.Notes
        };
        await _personService.CreateAsync(person);
        TempData["Success"] = string.Format(_localizer["{0} added successfully."], person.Name);
        return RedirectToAction(nameof(Index));
    }

    // GET /People/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var person = await _personService.GetByIdAsync(id);
        if (person is null) return NotFound();

        var vm = new PersonFormViewModel
        {
            Id          = person.Id,
            Name        = person.Name,
            PhoneNumber = person.PhoneNumber,
            Notes       = person.Notes
        };
        return View(vm);
    }

    // POST /People/Edit/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PersonFormViewModel vm)
    {
        if (id != vm.Id) return BadRequest();
        if (!ModelState.IsValid) return View(vm);

        var person = new Person
        {
            Id          = vm.Id,
            Name        = vm.Name,
            PhoneNumber = vm.PhoneNumber,
            Notes       = vm.Notes
        };
        await _personService.UpdateAsync(person);
        TempData["Success"] = string.Format(_localizer["{0} updated successfully."], person.Name);
        return RedirectToAction(nameof(Details), new { id = person.Id });
    }

    // GET /People/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var person = await _personService.GetByIdWithTransactionsAsync(id);
        if (person is null) return NotFound();

        var summary = new PersonSummaryViewModel
        {
            Id          = person.Id,
            Name        = person.Name,
            PhoneNumber = person.PhoneNumber,
            Balance     = _personService.CalculateBalance(person)
        };
        return View(summary);
    }

    // POST /People/Delete/5
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var person = await _personService.GetByIdAsync(id);
        string name = person?.Name ?? "Person";
        await _personService.DeleteAsync(id);
        TempData["Success"] = string.Format(_localizer["{0} deleted."], name);
        return RedirectToAction(nameof(Index));
    }
}

