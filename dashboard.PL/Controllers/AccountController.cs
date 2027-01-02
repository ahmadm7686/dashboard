// Controllers/AccountController.cs
using dashboard.DAL.Data.Contexts;
using dashboard.DAL.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

public class AccountController : Controller
{
    private readonly DashboardDbContext _db;
    private readonly PasswordHasher<AppUser> _hasher = new();

    public AccountController(DashboardDbContext db) => _db = db;

    // أي حد يفتح صفحة الدخول بيتعمله logout، وبعدين الصفحة تتفتح من جديد
    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> Login(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        return View();
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl)
    {
        email = (email ?? "").Trim().ToLower();
        var user = _db.Set<AppUser>().FirstOrDefault(u => u.Email == email);

        if (user == null || _hasher.VerifyHashedPassword(user, user.PasswordHash, password ?? "")
                == PasswordVerificationResult.Failed)
        {
            ViewData["Error"] = "الإيميل أو الباسورد غلط";
            return View();
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

        return Url.IsLocalUrl(returnUrl) && returnUrl != "/"
            ? LocalRedirect(returnUrl!)
            : RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => Content("ليس لديك صلاحية لفتح هذه الصفحة", "text/plain; charset=utf-8");
}