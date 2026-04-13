using Microsoft.Data.SqlClient;
using MyWebSite.Bll.Repositories;
using MyWebSite.Bll.Services;
using DR = MyWebSite.Dal.Repositories;
using DS = MyWebSite.Dal.Services;
using System.Data;
using MyWebSite.Dal.Entities;

namespace MyWebSite
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            IConfiguration configuration = builder.Configuration;

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSingleton<IList<Student>>(sp => new List<Student>()
            {
                new Student() { Id = 1, LastName = "Doe", FirstName = "John", YearResult = 12, SectionId = 1010 },
                new Student() { Id = 2, LastName = "Doe", FirstName = "Jane", YearResult = 15, SectionId = 1020 },
            });

            builder.Services.AddScoped<IDbConnection>(sp => new SqlConnection(configuration.GetConnectionString("Default")));
            builder.Services.AddScoped<DR.IStudentRepository, DS.FakeStudentService>();
            builder.Services.AddScoped<IStudentRepository, StudentService>();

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
                pattern: "{controller=home}/{action=index}/{id?}")
                .WithStaticAssets();

            //app.MapControllerRoute(
            //    name: "Blog",
            //    pattern: "blog/{*article}",
            //    defaults: new { Controller="Blog", Action="Index" });

            app.Run();
        }
    }
}
