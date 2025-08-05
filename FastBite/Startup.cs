using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using FastBite.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Mvc;
using FastBite.Services;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Linq;
using FastBite.Models;

namespace FastBite
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Configure SQL Server DbContext
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("DefaultConnection")));

            // Identity configuration
            services.AddIdentity<IdentityUser, IdentityRole>()
                .AddDefaultTokenProviders()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            // MVC and Razor Pages configuration
            services.AddControllersWithViews();
            services.AddRazorPages()
                .AddRazorRuntimeCompilation();

            // Email sender service
            services.AddSingleton<IEmailSender, EmailSender>();

            // Cookie configuration
            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = $"/Identity/Account/Login";
                options.LogoutPath = $"/Identity/Account/Logout";
                options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
            });

            // MVC compatibility
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_3_0);

            // Session configuration
            services.AddSession(options =>
            {
                options.Cookie.IsEssential = true;
                options.IdleTimeout = TimeSpan.FromMinutes(15);
                options.Cookie.HttpOnly = true;
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseDatabaseErrorPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios
                app.UseHsts();
            }

            app.UseStaticFiles();
            app.UseSession();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}");
                endpoints.MapRazorPages();
            });

            // Seed the database
            SeedDatabase(app);
        }

        private async void SeedDatabase(IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                // Ensure database is created and migrated
                dbContext.Database.Migrate();

                // Seed roles
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                // Seed admin user
                var adminEmail = "admin@fastbite.com";
                var adminUser = await userManager.FindByEmailAsync(adminEmail);
                if (adminUser == null)
                {
                    var newAdmin = new IdentityUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };
                    await userManager.CreateAsync(newAdmin, "Admin123!");
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }

                // Seed categories if none exist
                if (!dbContext.Category.ToList().Any())
                {
                    dbContext.Category.AddRange(
                        new Category { Name = "Appetizer" },
                        new Category { Name = "Biryani" }
                    );
                    await dbContext.SaveChangesAsync();
                }

                // Seed subcategories if none exist
                if (!dbContext.SubCategory.ToList().Any())
                {
                    var appetizer = dbContext.Category.FirstOrDefault(c => c.Name == "Appetizer");
                    if (appetizer != null)
                    {
                        dbContext.SubCategory.AddRange(
                            new SubCategory { Name = "Beverage", CategoryId = appetizer.Id },
                            new SubCategory { Name = "Mocktail", CategoryId = appetizer.Id }
                        );
                        await dbContext.SaveChangesAsync();
                    }
                }
            }
        }
    }
}