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
            var user = await _userManager.FindByEmailAsync(loginVM.Email);

            if (user != null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, loginVM.Password, false, false); //os parâmetros 
                if (result.Succeeded)
                {
                    if (string.IsNullOrEmpty(loginVM.ReturnUrl))
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    return Redirect(loginVM.ReturnUrl);
                }
            }

            ModelState.AddModelError("Registro", "Falha ao realizar o login");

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
            if (ModelState.IsValid)
            {
                // Gera username: primeira letra do nome + sobrenome
                var primeiro = registroVM.Name?.Trim();
                var sobrenome = registroVM.Surname?.Trim();

                string username = "";

                if (!string.IsNullOrEmpty(primeiro) && !string.IsNullOrEmpty(sobrenome))
                {
                    username = (primeiro[0] + sobrenome.Replace(" ", "")).ToLower();
                }
                else
                {
                    ModelState.AddModelError("Registro", "Nome e sobrenome são obrigatórios para gerar o nome de usuário.");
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
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("Registro", "Falha ao registrar usuário");
                }
            }

            return View(registroVM);
        }
    }
}
