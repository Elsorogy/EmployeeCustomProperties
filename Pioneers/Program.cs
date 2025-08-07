using Microsoft.EntityFrameworkCore;
using Pioneers.Core.Entities;
using Pioneers.Core.IRepositories;
using Pioneers.Core.IServices;
using Pioneers.Core.Services;
using Pioneers.Data;
using Pioneers.Data.Repositories;

namespace Pioneers
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<EmployeeContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("cs")));

            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepo>();
           


           builder.Services.AddScoped<IEmployeeService, EmployeeService>();
           builder.Services.AddScoped<IEmployeePropertyService,EmployeePropertyService>();
       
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
                pattern: "{controller=Employee}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
