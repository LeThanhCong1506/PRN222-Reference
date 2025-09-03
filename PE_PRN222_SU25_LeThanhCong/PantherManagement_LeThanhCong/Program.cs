using Microsoft.AspNetCore.Authentication.Cookies;
using Repository;
using Services;

namespace PantherManagement_LeThanhCong
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();
            //add database context
            builder.Services.AddDbContext<Su25pantherDbContext>();
            builder.Services.AddScoped<IAccountRepository, AccountRepository>();
            builder.Services.AddScoped<IAccountService, AccountService>();
            builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
            builder.Services.AddScoped<IProfileService, ProfileService>();
            // Add SignalR service
            builder.Services.AddSignalR();

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
            {
                options.LoginPath = "/Index";  // Redirect to login page if not authenticated
                options.LogoutPath = "/Index"; // Redirect to login page after logout
                options.AccessDeniedPath = "/Index"; // Redirect to login page if access is denied
            }
            );


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            // Map SignalR hub
            app.MapHub<Hubs.PantherHub>("/pantherHub");

            app.MapRazorPages();

            app.Run();
        }
    }
}
