using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CinemaMvc.ViewModels;

namespace CinemaMvc.Controllers;

public class CustomerController : Controller
{
    private readonly RentalDbContext _db;
    public CustomerController(RentalDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var query = _db.Customers.Include(c => c.MembershipType).AsNoTracking().OrderBy(c => c.Name);
        Console.WriteLine(query.ToQueryString());
        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> IndexProjection()
    {
        var query = _db.Customers.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerListItemViewModel
            {
                Name = c.Name,
                Email = c.Email,
                MembershipTypeName = c.MembershipType!.Name,
                DiscountPercent = c.MembershipType.DiscountPercent
            });

        Console.WriteLine(query.ToQueryString());
        return View(await query.ToListAsync());
    }
    [HttpGet]
    public IActionResult Create()
    {
        LoadMemberships();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer customer)
    {
        if (!await _db.MembershipTypes.AnyAsync(m => m.Id == customer.MembershipTypeId))
            ModelState.AddModelError(nameof(customer.MembershipTypeId), "Veuillez choisir un type d'abonnement valide.");
        if (ModelState.IsValid)
        {
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
        LoadMemberships(customer.MembershipTypeId);
        return View(customer);
    }

    private void LoadMemberships(int? selectedId = null) =>
        ViewBag.Memberships = new SelectList(_db.MembershipTypes.AsNoTracking().OrderBy(m => m.Name), "Id", "Name", selectedId);
}




