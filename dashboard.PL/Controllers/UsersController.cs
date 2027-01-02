using dashboard.DAL.Data.Contexts;
using dashboard.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace dashboard.PL.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    public class UsersController : Controller
    {
        private readonly DashboardDbContext _db;   
        public UsersController(DashboardDbContext db) => _db = db;

        public IActionResult Index() => View(_db.Set<AppUser>().OrderBy(u => u.Email).ToList());

        // لو الإيميل موجود بيغير الباسورد والصلاحية
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Save(string email, string password, string role)
        {
            email = (email ?? "").Trim().ToLower();
            if (email == "" || (password?.Length ?? 0) < 8 || !Roles.All.Contains(role))
            {
                TempData["Message"] = "اكتب إيميل، وباسورد 8 حروف على الأقل، واختار الصلاحية";
                return RedirectToAction(nameof(Index));
            }

            var user = _db.Set<AppUser>().FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                user = new AppUser { Email = email };
                _db.Add(user);
            }
            else if (user.Id.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier) && role != Roles.Admin)
            {
                TempData["Message"] = "مينفعش تشيل صلاحية Admin من نفسك";
                return RedirectToAction(nameof(Index));
            }

            user.Role = role;
            user.PasswordHash = new PasswordHasher<AppUser>().HashPassword(user, password!);
            _db.SaveChanges();
            TempData["Message"] = "تم الحفظ";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var user = _db.Set<AppUser>().Find(id);
            if (user != null && user.Id.ToString() != User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                _db.Remove(user);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
