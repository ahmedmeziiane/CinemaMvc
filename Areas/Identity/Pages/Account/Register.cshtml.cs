using System.ComponentModel.DataAnnotations;
using CinemaMvc.Models;
using CinemaMvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ICustomerService _customers;
    private readonly ILogger<RegisterModel> _logger;

    public RegisterModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ICustomerService customers,
        ILogger<RegisterModel> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _customers = customers;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public sealed class InputModel
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl;

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return Page();

        var user = new ApplicationUser
        {
            UserName = Input.Email,
            Email = Input.Email,
            City = Input.City
        };
        var createResult = await _userManager.CreateAsync(user, Input.Password);
        if (!createResult.Succeeded)
        {
            AddErrors(createResult);
            return Page();
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "Customer");
        if (!roleResult.Succeeded)
        {
            AddErrors(roleResult);
            await DeleteUserOrLogAsync(user);
            return Page();
        }

        int customerId;
        try
        {
            customerId = await _customers.CreateForAccountAsync(Input.Name, Input.Email);
        }
        catch (Exception exception) when (exception is DbUpdateException or InvalidOperationException)
        {
            _logger.LogError(exception, "Could not create the rental customer for a new account.");
            await DeleteUserOrLogAsync(user);
            ModelState.AddModelError(string.Empty, "Le compte client n'a pas pu être créé. Réessayez plus tard.");
            return Page();
        }

        user.CustomerId = customerId;
        IdentityResult updateResult;
        try
        {
            updateResult = await _userManager.UpdateAsync(user);
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not link the rental customer to a new account.");
            await RemoveCustomerOrLogAsync(customerId);
            await DeleteUserOrLogAsync(user);
            ModelState.AddModelError(string.Empty, "Le compte client n'a pas pu être finalisé. Réessayez plus tard.");
            return Page();
        }

        if (!updateResult.Succeeded)
        {
            AddErrors(updateResult);
            await RemoveCustomerOrLogAsync(customerId);
            await DeleteUserOrLogAsync(user);
            return Page();
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return LocalRedirect(ReturnUrl ?? Url.Content("~/"));
    }

    private void AddErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
    }

    private async Task DeleteUserOrLogAsync(ApplicationUser user)
    {
        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
            _logger.LogCritical("Could not roll back new identity user {UserId}: {Errors}", user.Id,
                string.Join("; ", result.Errors.Select(error => error.Description)));
    }

    private async Task RemoveCustomerOrLogAsync(int customerId)
    {
        try
        {
            if (!await _customers.DeleteAsync(customerId))
                _logger.LogCritical("Could not roll back customer {CustomerId} after identity update failure.", customerId);
        }
        catch (DbUpdateException exception)
        {
            _logger.LogCritical(exception, "Could not roll back customer {CustomerId} after identity update failure.", customerId);
        }
    }
}
