using SecureLoginApp.Helpers;
using Microsoft.AspNetCore.Mvc;
using SecureLoginApp.Models;
using SecureLoginApp.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace SecureLoginApp.Controllers;

public class AccountController : Controller
{
    private readonly AuthService _authService;

    public AccountController(AuthService authService)
    {
        _authService = authService;
    }
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

 [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        bool success =
            _authService.LoginUser(
                model.Username,
                model.Password);

        if (!success)
        {
            ViewBag.ErrorMessage = "Invalid username or password";
            return View(model);
        }

        ViewBag.Message =
            "Login successful";

        // return View(model);

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.Name,
                model.Username)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal =
            new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return RedirectToAction(
            "Index",
            "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

   [HttpPost]
    public IActionResult Register(
        RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        RegistrationResult result =
            _authService.RegisterUser(
                model.Username,
                model.Email,
                model.Password);

        if (result == RegistrationResult.InvalidInput)
        {
            ViewBag.ErrorMessage =
                "Data is invalid. Passwords must be at least 4 characters and may contain letters, digits, and !@#$%^&*?.";

            return View(model);
        }

        ViewBag.SuccessMessage =
            "If the registration details can be accepted, the account will be created.";

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction(
            "Login",
            "Account");
    }
}