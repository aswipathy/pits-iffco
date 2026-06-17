using System;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TestApplication.Model;
using TestApplication.Repository;

namespace TestApplication
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; private set; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));

            // ── Dashboard repository (scoped per request) ──────────────────
            services.AddScoped<IEngineerDashboardRepository, EngineerDashboardRepository>();

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseOracle(Configuration.GetConnectionString("OracleConnection")));

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.LogoutPath = "/Account/Logout";
                    options.AccessDeniedPath = "/Account/Forbidden";
                    options.Cookie.Name = "PITS.IFFCO.Auth";
                    options.Cookie.HttpOnly = true;
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;
                });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("ReporterOrAdmin", policy => policy.RequireRole(RoleNames.Reporter, RoleNames.Admin));
                options.AddPolicy("EngineerOrAdmin", policy => policy.RequireRole(RoleNames.Assignee, RoleNames.Engineer, RoleNames.Admin));
                options.AddPolicy("AdminOnly", policy => policy.RequireRole(RoleNames.Admin));
            });

            services.AddMvc()
                .SetCompatibilityVersion(CompatibilityVersion.Version_2_1)
                .AddRazorOptions(options =>
                {
                    options.ViewLocationFormats.Clear();
                    options.ViewLocationFormats.Add("/View/{1}/{0}" + RazorViewEngine.ViewExtension);
                    options.ViewLocationFormats.Add("/View/Shared/{0}" + RazorViewEngine.ViewExtension);
                });
        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ApplicationDbContext dbContext)
        {
            dbContext.Database.EnsureCreated();

            // ── Auto-seed / Reset test users on Startup ─────────────────────────
            try
            {
                var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();

                // Admin (Password: Admin@123)
                var admin = System.Linq.Queryable.FirstOrDefault(dbContext.Users, u => u.Username == "admin");
                if (admin == null)
                {
                    admin = new User
                    {
                        Username = "admin",
                        Role = RoleNames.Admin,
                        Email = "admin@iffco.local",
                        FullName = "Plant Manager",
                        Department = "Operations",
                        IsActive = true,
                        CreatedAt = new DateTime(2026, 6, 1)
                    };
                    admin.Password = hasher.HashPassword(admin, "Admin@123");
                    dbContext.Users.Add(admin);
                }
                else
                {
                    admin.Password = hasher.HashPassword(admin, "Admin@123");
                    admin.IsActive = true;
                    admin.Role = RoleNames.Admin;
                    dbContext.Users.Update(admin);
                }

                // Reporter (Password: Reporter@123)
                var reporter = System.Linq.Queryable.FirstOrDefault(dbContext.Users, u => u.Username == "reporter");
                if (reporter == null)
                {
                    reporter = new User
                    {
                        Username = "reporter",
                        Role = RoleNames.Reporter,
                        Email = "reporter@iffco.local",
                        FullName = "Plant Reporter",
                        Department = "Production",
                        IsActive = true,
                        CreatedAt = new DateTime(2026, 6, 1)
                    };
                    reporter.Password = hasher.HashPassword(reporter, "Reporter@123");
                    dbContext.Users.Add(reporter);
                }
                else
                {
                    reporter.Password = hasher.HashPassword(reporter, "Reporter@123");
                    reporter.IsActive = true;
                    reporter.Role = RoleNames.Reporter;
                    dbContext.Users.Update(reporter);
                }

                // Engineer (Password: Engineer@123)
                var engineer = System.Linq.Queryable.FirstOrDefault(dbContext.Users, u => u.Username == "engineer");
                if (engineer == null)
                {
                    engineer = new User
                    {
                        Username = "engineer",
                        Role = RoleNames.Engineer,
                        Email = "engineer@iffco.local",
                        FullName = "Maintenance Engineer",
                        Department = "Mechanical",
                        IsActive = true,
                        CreatedAt = new DateTime(2026, 6, 1)
                    };
                    engineer.Password = hasher.HashPassword(engineer, "Engineer@123");
                    dbContext.Users.Add(engineer);
                }
                else
                {
                    engineer.Password = hasher.HashPassword(engineer, "Engineer@123");
                    engineer.IsActive = true;
                    engineer.Role = RoleNames.Engineer;
                    dbContext.Users.Update(engineer);
                }

                dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error seeding users: " + ex.Message);
            }

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Account/Forbidden");
                app.UseHsts();
            }

            app.UseStaticFiles();
            app.UseAuthentication();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Issue}/{action=Index}/{id?}");
            });
        }
    }
}
