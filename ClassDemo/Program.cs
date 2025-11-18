using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ClassDemo.Data;
using Microsoft.Data.SqlClient;
using static ClassDemo.Const;

namespace ClassDemo;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    //    string configConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    //?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        //var conStrBuilder = new SqlConnectionStringBuilder(configConnectionString);
        //conStrBuilder.Password = builder.Configuration["DbPassword"];
        //string connectionString = conStrBuilder.ConnectionString;

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(connectionString));
        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        builder.Services.AddAuthorization(options => {
            options.AddPolicy(Policy.AdminAndManager, policy =>
                policy.RequireRole(Role.Admin).RequireRole(Role.Manager) // AND
            );

            options.AddPolicy(Policy.AdminOrManager, policy =>
                policy.RequireRole(Role.Admin, Role.Manager) // OR
            );
        });

        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseMigrationsEndPoint();
        }
        else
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
        app.MapRazorPages();

        using (var scope = app.Services.CreateScope())
        {
            await SeedData.InitializeAsync(scope.ServiceProvider);
        }

        app.Run();
    }
}
