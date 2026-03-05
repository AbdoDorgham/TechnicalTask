using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechnicalTask.BusinessLogic.Entities.General;
using TechnicalTask.BusinessLogic.Interfaces.IServices;
using TechnicalTask.BusinessLogic.Interfaces.IUnitOfWorks;
using TechnicalTask.BusinessLogic.MapperConfigration;
using TechnicalTask.BusinessLogic.Services;
using TechnicalTask.DataAccess.Data;
using TechnicalTask.DataAccess.UnitOfWorks;
using Dorgham_GYM.Services;

namespace Dorgham_GYM
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ============================================================
            // SECTION 1: MVC FRAMEWORK & VIEWS
            // ============================================================
            builder.Services.AddControllersWithViews();

            // Anti-Forgery configuration for AJAX requests
            builder.Services.AddAntiforgery(options =>
            {
                options.HeaderName = "RequestVerificationToken";
            });

            // ============================================================
            // SECTION 2: SESSION MANAGEMENT (MVC-Focused Authentication)
            // ============================================================
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(1);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            builder.Services.AddDistributedMemoryCache();

            // ============================================================
            // SECTION 3: DATABASE CONFIGURATION
            // ============================================================
            builder.Services.AddDbContext<ApplicationDBContext>(options => 
                options.UseSqlServer(builder.Configuration.GetConnectionString("TechTaskDB")));

            // ============================================================
            // SECTION 4: IDENTITY CONFIGURATION
            // ============================================================
            // Use AddIdentity to ensure SignInManager and cookie authentication are configured
            builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>(options =>
                {
                    // Password Requirements
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequiredLength = 8;

                    // Account Lockout Settings
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                    options.Lockout.AllowedForNewUsers = true;

                    // User Options
                    options.User.RequireUniqueEmail = true;
                })
                .AddRoles<IdentityRole<int>>()
                .AddEntityFrameworkStores<ApplicationDBContext>()
                .AddDefaultTokenProviders();

            // Configure application cookie to support Remember Me for 30 days
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = true;
                options.ExpireTimeSpan = TimeSpan.FromDays(30);
                options.SlidingExpiration = true;
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            // ============================================================
            // SECTION 5: AUTO MAPPER CONFIGURATION
            // ============================================================
            builder.Services.AddAutoMapper(typeof(MappingConfig));

            // ============================================================
            // SECTION 6: EMAIL SERVICE CONFIGURATION
            // ============================================================
            var emailSettings = builder.Configuration.GetSection("EmailSettings");
            builder.Services.AddScoped<IEmailService>(sp => new EmailService(
                emailSettings["SmtpHost"],
                int.Parse(emailSettings["SmtpPort"] ?? "587"),
                emailSettings["SenderEmail"],
                emailSettings["SenderPassword"]
            ));

            // ============================================================
            // SECTION 7: BUSINESS LOGIC SERVICES
            // ============================================================
            builder.Services.AddScoped<IAccountService, AccountService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ============================================================
            // SECTION 8: BACKGROUND SERVICES
            // ============================================================
            builder.Services.AddHostedService<TempFileCleanupService>();

            // ============================================================
            // BUILD APP
            // ============================================================
            var app = builder.Build();

            // ============================================================
            // SECTION 8: HTTP REQUEST PIPELINE CONFIGURATION
            // ============================================================

            // Error Handling
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // HTTPS & Security
            app.UseHttpsRedirection();

            // Routing
            app.UseRouting();

            // Session Middleware (MUST be before UseAuthorization)
            app.UseSession();

            // Authentication must be enabled so SignInManager has effect
            app.UseAuthentication();

            // Authorization
            app.UseAuthorization();

            // Static Files & MVC Routes
            app.UseStaticFiles();

            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // ============================================================
            // SEED ADMIN ROLE & USER
            // ============================================================
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                if (!await roleManager.RoleExistsAsync("Admin"))
                    await roleManager.CreateAsync(new IdentityRole<int>("Admin"));

                if (!await roleManager.RoleExistsAsync("Customer"))
                    await roleManager.CreateAsync(new IdentityRole<int>("Customer"));

                var adminEmail = "abdodorgham257@gmail.com";
                var adminUser = await userManager.FindByEmailAsync(adminEmail);
                if (adminUser == null)
                {
                    adminUser = new ApplicationUser
                    {
                        UserName = "AdminAbdo",
                        Email = adminEmail,
                        EmailConfirmed = true
                    };
                    await userManager.CreateAsync(adminUser, "Abdo257$");
                }

                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                    await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // ============================================================
            // START APPLICATION
            // ============================================================
            app.Run();
        }
    }
}
