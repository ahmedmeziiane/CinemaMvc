using CinemaMvc.Models;
using CinemaMvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaMvc.Controllers;

[Authorize]
public class CustomerController : Controller
{
    private readonly ICustomerService _customers;
    public CustomerController(ICustomerService customers) => _customers = customers;

    public async Task<IActionResult> Index() => View(await _customers.GetAllAsync());
    public async Task<IActionResult> IndexProjection() => View(await _customers.GetProjectionAsync());

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadMemberships();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer customer)
    {
        if (!await _customers.MembershipExistsAsync(customer.MembershipTypeId))
            ModelState.AddModelError(nameof(customer.MembershipTypeId), "Veuillez choisir un type d'abonnement valide.");
        if (ModelState.IsValid)
        {
            await _customers.CreateAsync(customer);
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
        await LoadMemberships(customer.MembershipTypeId);
        return View(customer);
    }

    private async Task LoadMemberships(int? selectedId = null) =>
        ViewBag.Memberships = new SelectList(await _customers.GetMembershipsAsync(), "Id", "Name", selectedId);
}
