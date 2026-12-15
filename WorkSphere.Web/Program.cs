
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkSphere.Infrastructure.Identity;
using WorkSphere.Web.Data;
using WorkSphere.Web.Interfaces;
using WorkSphere.Web.Models;
using WorkSphere.Web.Repositories;
using WorkSphere.Web.Services;
using WorkSphere.Web.Stores.Identity;


var builder = WebApplication.CreateBuilder(args);

// =====================================================
// 1. MVC CONFIGURATION
// =====================================================

builder.Services.AddControllersWithViews(options =>
{
    // Apply anti-forgery validation to unsafe HTTP methods.
    options.Filters.Add(
        new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddScoped<DapperContext>();
// =====================================================
// 2. ASP.NET CORE IDENTITY CONFIGURATION
// =====================================================

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        // Password security
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        // Account lockout
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);

        options.Lockout.AllowedForNewUsers = true;

        // User configuration
        options.User.RequireUniqueEmail = true;
    })

    // Dapper-backed Identity persistence
    .AddUserStore<DapperUserStore>()
    .AddRoleStore<DapperRoleStore>()

    // Identity token providers
    .AddDefaultTokenProviders();


// =====================================================
// 3. AUTHENTICATION COOKIE CONFIGURATION
// =====================================================

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "WorkSphere.Auth";
    options.Cookie.HttpOnly = true;

    options.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    options.Cookie.SameSite = SameSiteMode.Lax;

    options.ExpireTimeSpan =
        TimeSpan.FromMinutes(30);

    options.SlidingExpiration = true;

    options.LoginPath = "/Account/Login";

    options.AccessDeniedPath =
        "/Account/AccessDenied";
});


// =====================================================
// 4. DAPPER DATABASE CONFIGURATION
// =====================================================

// Dapper repository for ASP.NET Core Identity
builder.Services.AddScoped<IdentityDbRepository>();

// Existing business database connection factory
builder.Services.AddScoped<DbConnectionFactory>();

// Existing business repositories
builder.Services.AddScoped<IPersonRepository, PersonRepository>();


// =====================================================
// 5. APPLICATION SERVICES
// =====================================================

builder.Services.AddScoped<AuditLogService>();


// =====================================================
// 6. BUILD APPLICATION
// =====================================================

var app = builder.Build();


// =====================================================
// 7. ERROR HANDLING AND HTTPS
// =====================================================

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();


// =====================================================
// 8. SECURITY RESPONSE HEADERS
// =====================================================

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] =
        "nosniff";

    context.Response.Headers["X-Frame-Options"] =
        "DENY";

    context.Response.Headers["Referrer-Policy"] =
        "strict-origin-when-cross-origin";

    context.Response.Headers["Permissions-Policy"] =
        "camera=(), microphone=(), geolocation=()";

    await next();
});


// =====================================================
// 9. STATIC FILES AND ROUTING
// =====================================================

app.UseStaticFiles();

app.UseRouting();


// =====================================================
// 10. AUTHENTICATION AND AUTHORIZATION
// =====================================================

// Authentication must run before authorization.
app.UseAuthentication();

app.UseAuthorization();


// =====================================================
// 11. INITIAL IDENTITY SEEDING
// =====================================================

await IdentitySeeder.SeedAsync(
    app.Services,
    app.Configuration);


// =====================================================
// 12. DEFAULT MVC ROUTE
// =====================================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


// =====================================================
// 13. RUN APPLICATION
// =====================================================

app.Run();
