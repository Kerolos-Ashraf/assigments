using Demo_Session03_MVC_BLL.Services;
using Demo_Session03_MVC_DAL.Data.Contexets;
using Demo_Session03_MVC_DAL.Reposatory;
using Microsoft.EntityFrameworkCore;

namespace Demo_Session03_MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Configure services : Add Services To DI Container
            builder.Services.AddControllersWithViews();
            /*builder.Services.AddScoped<ApplicationDBContexts>();*/ //Register Service
            //Give CLR Permision to inject this service if needed

            builder.Services.AddDbContext<ApplicationDBContext>(options =>
            {
            //var conString = builder.Configuration["ConnectionString : DefaultConnection"];
            //var conString = builder.Configuration.GetSection("ConnectionString")["DefaultConnection"];
            var conString = builder.Configuration.GetConnectionString("DefaultConnection");
            options.UseSqlServer(conString);

            });

            builder.Services.AddScoped<IDepartmentReposatory, DepartmentReposatory>();
            builder.Services.AddScoped<IDepartmentService, DepartmentService>();
            #endregion


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
