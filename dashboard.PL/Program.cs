using Microsoft.EntityFrameworkCore;
using dashboard.DAL.Data.Contexts;
using dashboard.BLL.Interfaces;
using dashboard.BLL.Rebositories;
using Microsoft.AspNetCore.Http.Features;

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
            builder.Services.AddScoped < ICourseRebository, CourseRebository >();
            builder.Services.AddScoped < IStudentCourseRepository, StudentCourserepository >();
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<IRequestCoursesRepository, RequestCoursesRepository>();


            builder.Services.AddDbContext<DashboardDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.Configure<FormOptions>(o =>
            {
                o.ValueCountLimit = 20000;   // الافتراضي 1024 وده قليل على 411 طالب
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
