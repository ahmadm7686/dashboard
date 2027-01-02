using dashboard.BLL.Interfaces;
using dashboard.BLL.Rebositories;
using dashboard.DAL.Data.Contexts;
using dashboard.DAL.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace dashboard.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            builder.Services.AddScoped<ICourseRebository, CourseRebository>();
            builder.Services.AddScoped<IStudentCourseRepository, StudentCourserepository>();
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<IRequestCoursesRepository, RequestCoursesRepository>();

            builder.Services.AddDbContext<DashboardDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.Configure<FormOptions>(o =>
            {
                o.ValueCountLimit = 20000;   // الافتراضي 1024 وده قليل على 411 طالب
            });

            // تسجيل الدخول بالـ Cookies
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(o =>
                {
                    o.LoginPath = "/Account/Login";
                    o.AccessDeniedPath = "/Account/AccessDenied";
                    o.ExpireTimeSpan = TimeSpan.FromHours(8);

                    // لو المستخدم اتمسح أو صلاحيته اتغيرت، يتعمله logout
                    o.Events.OnValidatePrincipal = async ctx =>
                    {
                        var db = ctx.HttpContext.RequestServices.GetRequiredService<DashboardDbContext>();
                        int.TryParse(ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id);
                        var user = db.Set<AppUser>().Find(id);

                        if (user == null || !ctx.Principal!.IsInRole(user.Role))
                        {
                            ctx.RejectPrincipal();
                            await ctx.HttpContext.SignOutAsync();
                        }
                    };
                });

            // كل الصفحات محتاجة تسجيل دخول
            builder.Services.AddAuthorization(o =>
                o.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build());

            var app = builder.Build();

            // إنشاء أول Admin لو الجدول فاضي
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DashboardDbContext>();
                var email = app.Configuration["FirstAdmin:Email"]?.Trim().ToLower();
                var password = app.Configuration["FirstAdmin:Password"];

                if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password) && !db.Set<AppUser>().Any())
                {
                    var admin = new AppUser { Email = email, Role = Roles.Admin };
                    admin.PasswordHash = new PasswordHasher<AppUser>().HashPassword(admin, password);
                    db.Add(admin);
                    db.SaveChanges();
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets().AllowAnonymous();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}