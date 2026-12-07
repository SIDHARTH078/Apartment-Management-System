
using Apartment_Management_System.Models;
using Apartment_Management_System.Data.Service;
using Microsoft.AspNetCore.Mvc;
using Apartment_Management_System.Models.ViewModels;

namespace Apartment_Management_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        // Login - GET
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Residents");
            }

            return View(new LoginViewModel());
        }   

        // Login - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
               
            var result = await _accountService.LoginAsync(
                model.Email,
                model.Password,
                model.RememberMe);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Residents");
            }

            ModelState.AddModelError(
                string.Empty,
                "Invalid email or password.");

            return View(model);
        }

        // Signup - GET
        [HttpGet]
        public IActionResult Signup()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Residents");
            }

            return View(new SignupViewModel());
        }

        // Signup - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Signup(SignupViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new ApplicationUser
            {
                FullName = model.FullName.Trim(),
                UserName = model.Email.Trim(),
                Email = model.Email.Trim()
            };

            var result = await _accountService.RegisterAsync(
                user,
                model.Password);

            if (result.Succeeded)
            {
                await _accountService.LoginAsync(
                    model.Email,
                    model.Password,
                    false);

                return RedirectToAction("Index", "Residents");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutAsync();

            return RedirectToAction("Login");
        }
    }
}
