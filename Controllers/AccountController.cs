using HospitalManagement.Data;
using HospitalManagement.Helpers;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HospitalManagement.Controllers
{
    public class AccountController : Controller
    {

        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }
        [httpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {

            if (!ModelState.IsValid)
                return View(model);

            var hash = PasswordHelper.HashPassword(model.Password);

            var user = _context.HospitalUsers
                .FirstOrDefault(x => x.UserName == model.UserName && x.Password == hash);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid Username or Password");
                return View(model);
            }

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.Email, user.EmailId)
    };

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyCookieAuth", principal);

            return RedirectToAction("Index", "Dashboard");
        }

        [httpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(HospitalUser model)
        {
            if (ModelState.IsValid)
            {
                model.Password = PasswordHelper.HashPassword(model.Password);
                model.ConfirmPassword = model.Password;

                _context.HospitalUsers.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction("Login");
            }
            return View(model);
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Login");
        }

        //.....delete account...//
        

[Authorize]
    [HttpPost]
    public async Task<IActionResult> DeleteAccount()
    {
        // 🔍 Logged-in user ka email
        var email = User.FindFirst(ClaimTypes.Email)?.Value;

        if (email == null)
            return RedirectToAction("Login");

        var user = _context.HospitalUsers
            .FirstOrDefault(x => x.EmailId == email);

        if (user != null)
        {
            _context.HospitalUsers.Remove(user);
            await _context.SaveChangesAsync();
        }

        // 🔐 Logout after delete
        await HttpContext.SignOutAsync("MyCookieAuth");

        return RedirectToAction("Login", "Account");
    }

    }
}
