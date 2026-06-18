using Daftar.Models;
using Daftar.Services;
using Daftar.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Daftar.Controllers;

public class TransactionsController : Controller
{
    private readonly IPersonService      _personService;
    private readonly ITransactionService _transactionService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public TransactionsController(IPersonService personService, ITransactionService transactionService, IStringLocalizer<SharedResource> localizer)
    {
        _personService      = personService;
        _transactionService = transactionService;
        _localizer          = localizer;
    }

    private async Task<TransactionFormViewModel> BuildFormVm(int? personId = null)
    {
        var people = await _personService.GetAllAsync();
        return new TransactionFormViewModel
        {
            PersonId = personId ?? 0,
            Date     = DateTime.Today,
            People   = people
        };
    }

    // GET /Transactions/Create?personId=5
    public async Task<IActionResult> Create(int? personId)
    {
        var vm = await BuildFormVm(personId);
        return View(vm);
    }

    // POST /Transactions/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionFormViewModel vm)
    {
        if (!vm.PersonId.HasValue && string.IsNullOrWhiteSpace(vm.NewPersonName))
        {
            ModelState.AddModelError(nameof(vm.PersonId), _localizer["Please select a person or enter a new name."].Value);
        }

        if (!ModelState.IsValid)
        {
            vm.People = await _personService.GetAllAsync();
            return View(vm);
        }

        int personId = vm.PersonId ?? 0;
        if (personId == 0 && !string.IsNullOrWhiteSpace(vm.NewPersonName))
        {
            var person = new Person { Name = vm.NewPersonName.Trim() };
            await _personService.CreateAsync(person);
            personId = person.Id;
        }

        var tx = new Transaction
        {
            PersonId    = personId,
            Date        = vm.Date,
            Type        = vm.Type,
            Amount      = vm.Amount,
            Description = vm.Description
        };
        await _transactionService.CreateAsync(tx);
        TempData["Success"] = _localizer["Transaction added successfully."].Value;
        return RedirectToAction("Details", "People", new { id = personId });
    }

    // GET /Transactions/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var tx = await _transactionService.GetByIdAsync(id);
        if (tx is null) return NotFound();

        var people = await _personService.GetAllAsync();
        var vm = new TransactionFormViewModel
        {
            Id          = tx.Id,
            PersonId    = tx.PersonId,
            Date        = tx.Date,
            Type        = tx.Type,
            Amount      = tx.Amount,
            Description = tx.Description,
            People      = people
        };
        return View(vm);
    }

    // POST /Transactions/Edit/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TransactionFormViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        if (!vm.PersonId.HasValue)
        {
            ModelState.AddModelError(nameof(vm.PersonId), _localizer["Please select a person."].Value);
        }

        if (!ModelState.IsValid)
        {
            vm.People = await _personService.GetAllAsync();
            return View(vm);
        }

        var tx = new Transaction
        {
            Id          = vm.Id,
            PersonId    = vm.PersonId!.Value,
            Date        = vm.Date,
            Type        = vm.Type,
            Amount      = vm.Amount,
            Description = vm.Description
        };
        await _transactionService.UpdateAsync(tx);
        TempData["Success"] = _localizer["Transaction updated."].Value;
        return RedirectToAction("Details", "People", new { id = vm.PersonId });
    }

    // GET /Transactions/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var tx = await _transactionService.GetByIdAsync(id);
        if (tx is null) return NotFound();
        return View(tx);
    }

    // POST /Transactions/Delete/5
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var tx = await _transactionService.GetByIdAsync(id);
        int personId = tx?.PersonId ?? 0;
        await _transactionService.DeleteAsync(id);
        TempData["Success"] = _localizer["Transaction deleted."].Value;
        return personId > 0
            ? RedirectToAction("Details", "People", new { id = personId })
            : RedirectToAction("Index",   "People");
    }
}

