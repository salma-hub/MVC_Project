using GYMManagmentBLL;
using GYMManagmentBLL.Services.Classes;
using GYMManagmentBLL.Services.Interfaces;
using GYMManagmentDAL.Data.contexts;
using GYMManagmentDAL.Data.DataSeed;
using GYMManagmentDAL.Data.Reporsitories.Classes;
using GYMManagmentDAL.Data.Reporsitories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GYMManagmentPLL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
           builder.Services.AddDbContext<GymDbContext>(options => {
              options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IUnitOfWorking, UnitOfWorkingReporistory>();
            builder.Services.AddScoped<ISessionReporsitory, SessionReporsitory>();
            builder.Services.AddScoped<IAnaylticsService, AnalyticsService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>(); 
            builder.Services.AddScoped<ISessionServices, SessionService>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddAutoMapper(x=>x.AddProfile(new MappingProfile()));

            var app = builder.Build();
            using var scoope = app.Services.CreateScope();
            var gymDbContext = scoope.ServiceProvider.GetRequiredService<GymDbContext>();
            GymDataSeeding.SeedData(gymDbContext);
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
