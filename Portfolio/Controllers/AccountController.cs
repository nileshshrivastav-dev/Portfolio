using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Helpers;
using Portfolio.Models.Entities;
using Portfolio.ViewModels.Account;

namespace Portfolio.Controllers;

/// <summary>
/// Sign-in for the admin panel. There is no public registration — the owner account
/// is created by the seeder, which is the only account the site ever needs.
/// </summary>
[Route("account")]
public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ILogger<AccountController> logger)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet("login")]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (_signInManager.IsSignedIn(User))
        {
            return RedirectToAdmin();
        }

        ViewData["Title"] = "Sign in";
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        ViewData["Title"] = "Sign in";

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // lockoutOnFailure guards the single admin account against password guessing.
        var result = await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            _logger.LogWarning("Sign-in blocked: {Email} is locked out.", model.Email);
            ModelState.AddModelError(
                string.Empty, "This account is temporarily locked. Please try again in 15 minutes.");
            return View(model);
        }

        if (!result.Succeeded)
        {
            // Deliberately vague: distinguishing "no such user" from "wrong password"
            // would confirm which addresses have accounts.
            _logger.LogWarning("Failed sign-in attempt for {Email}.", model.Email);
            ModelState.AddModelError(string.Empty, "Invalid email address or password.");
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is not null)
        {
            user.LastLoginAtUtc = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
        }

        _logger.LogInformation("{Email} signed in.", model.Email);

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAdmin();
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var email = User.Identity?.Name;
        await _signInManager.SignOutAsync();

        _logger.LogInformation("{Email} signed out.", email);

        return RedirectToAction(nameof(HomeController.Index), "Home");
    }

    [HttpGet("access-denied")]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        ViewData["Title"] = "Access denied";
        return View();
    }

    [HttpGet("change-password")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    public IActionResult ChangePassword()
    {
        ViewData["Title"] = "Change password";
        return View(new ChangePasswordViewModel());
    }

    [HttpPost("change-password")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        ViewData["Title"] = "Change password";

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var result = await _userManager.ChangePasswordAsync(
            user, model.CurrentPassword, model.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // Refresh the cookie so the current session survives the credential change.
        await _signInManager.RefreshSignInAsync(user);

        _logger.LogInformation("{Email} changed their password.", user.Email);

        TempData["Success"] = "Your password has been changed.";
        return RedirectToAdmin();
    }

    private IActionResult RedirectToAdmin() =>
        RedirectToAction("Index", "Dashboard", new { area = "Admin" });
}
