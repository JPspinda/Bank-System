using BankingSystem.Models;
using BankingSystem.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;

namespace BankingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AccountController(
            UserManager<User> userManager,
            SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Login(string returnUrl)
        {
            return View(new LoginViewModel
            {
                ReturnUrl = returnUrl
            });
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginVM)
        {
            if(loginVM.Email == null)
            {
                ModelState.AddModelError("Registro", "Please enter with your email");

                return View(loginVM);
            }

            var user = await _userManager.FindByEmailAsync(loginVM.Email);

            if (user == null)
            {
                ModelState.AddModelError("Registro", "User not found");
                return View(loginVM);
            }

            var result = await _signInManager.PasswordSignInAsync(user, loginVM.Password, false, false); 
            if (result.Succeeded)
            {
                if (string.IsNullOrEmpty(loginVM.ReturnUrl))
                {
                    return RedirectToAction("AllAccounts", "Dashboard");
                }
                return Redirect(loginVM.ReturnUrl);
            }

            ModelState.AddModelError("Registro", "Wrong password, please try again");

            return View(loginVM);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(LoginViewModel registroVM)
        {
            var primeiro = registroVM.Name?.Trim();
            var sobrenome = registroVM.Surname?.Trim();

            string username = "";

            if (!string.IsNullOrEmpty(primeiro) && !string.IsNullOrEmpty(sobrenome))
            {
                username = (primeiro[0] + sobrenome.Replace(" ", "")).ToLower();
            }
            else
            {
                ModelState.AddModelError("Registro", "Name and surname are require for the username");
                return View(registroVM);
            }

            var user = new User
            {
                UserName = username,
                Name = registroVM.Name,
                Surname = registroVM.Surname,
                Email = registroVM.Email,
                PhoneNumber = registroVM.PhoneNumber
            };
            var result = await _userManager.CreateAsync(user, registroVM.Password);

            if (result.Succeeded)
            {
                return RedirectToAction("Login", "Account");
            }
            else
            {
                ModelState.AddModelError("Registro", "Cannot register user");
            }


            return View(registroVM);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            HttpContext.User = null; 
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
