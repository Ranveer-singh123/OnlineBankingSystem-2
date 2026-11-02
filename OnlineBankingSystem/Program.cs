using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using OnlineBankingSystem.Data;
using OnlineBankingSystem.Exceptions;
using OnlineBankingSystem.Models;
using OnlineBankingSystem.Repositories;
using OnlineBankingSystem.Services;

using System.Text;

var builder = WebApplication.CreateBuilder(args);

// =========================================================
// SERVICES
// =========================================================
// Add MVC Controllers
builder.Services.AddControllersWithViews();

// =========================================================
// HTTP CLIENT
// MVC Dashboard se Web API ko call karne ke liye.
// =========================================================
builder.Services.AddHttpClient();

// =========================================================
// SESSION
// JWT token aur user information temporarily store karne ke liye
// =========================================================

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// =========================================================
// SWAGGER
// =========================================================
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // JWT Bearer Authentication
    options.AddSecurityDefinition("Bearer",
        new Microsoft.OpenApi.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.SecuritySchemeType.Http,
            Scheme = "bearer",BearerFormat = "JWT",
            In = Microsoft.OpenApi.ParameterLocation.Header,
            Description = "Enter your JWT token."
        }
    );

    // Swagger Authorization Requirement
    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
          [ new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document)] = []
        }
    );
});

// =========================================================
// GLOBAL EXCEPTION HANDLING
// =========================================================
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

// =========================================================
// PASSWORD HASHING
// =========================================================
builder.Services.AddScoped< IPasswordHasher<ApplicationUser>,
    PasswordHasher<ApplicationUser>>();

// =========================================================
// DATABASE CONFIGURATION
// =========================================================
builder.Services.AddDbContext<BankingDbContext>(options =>
    options.UseSqlServer( builder.Configuration.GetConnectionString
    ( "BankingDbConnection" )));

// =========================================================
// APPLICATION SERVICES
// =========================================================
// Customer Service
builder.Services.AddScoped<CustomerService>();

// Authentication Service
builder.Services.AddScoped<AuthService>();

// BANK ACCOUNT SERVICE
builder.Services.AddScoped<BankAccountService>();

// =========================================================
// REPOSITORY
// =========================================================
  builder.Services.AddScoped<ICustomerRepository,CustomerRepository>();

// =========================================================
// JWT AUTHENTICATION CONFIGURATION
// =========================================================

var jwtSettings = builder.Configuration.GetSection("JwtSettings");

var secretKey =jwtSettings["SecretKey"]??
    throw new InvalidOperationException( "JWT SecretKey is missing.");

var issuer = jwtSettings["Issuer"]??
    throw new InvalidOperationException("JWT Issuer is missing.");

var audience =jwtSettings["Audience"]??
    throw new InvalidOperationException("JWT Audience is missing.");


// =========================================================
// AUTHENTICATION: MVC COOKIE + WEB API JWT
// =========================================================

     builder.Services.AddAuthentication(options =>
     {
        // Request ke mutabiq Cookie ya JWT select hoga
        options.DefaultScheme = "Smart";
        options.DefaultChallengeScheme = "Smart";
    })
    .AddPolicyScheme("Smart", "Cookie or JWT", options =>
    {
        options.ForwardDefaultSelector = context =>
        {
            var authorization = context.Request.Headers.Authorization.ToString();

            // Bearer token wali request JWT se authenticate hogi
            if (authorization.StartsWith("Bearer ",
                StringComparison.OrdinalIgnoreCase))
            {
                return JwtBearerDefaults.AuthenticationScheme;
            }

            // API requests JWT authentication use karengi
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                return JwtBearerDefaults.AuthenticationScheme;
            }

            // Browser ke MVC pages Cookie authentication use karenge
            return CookieAuthenticationDefaults.AuthenticationScheme;
        };
    })
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    })
    .AddJwtBearer(options =>
    {
        // Existing JWT settings
        var jwtSettings = builder.Configuration.GetSection("JwtSettings");

        var secretKey = jwtSettings["SecretKey"]?? 
           throw new InvalidOperationException("JWT SecretKey is missing.");

        var issuer = jwtSettings["Issuer"]??
           throw new InvalidOperationException("JWT Issuer is missing.");

        var audience = jwtSettings["Audience"]?? 
            throw new InvalidOperationException("JWT Audience is missing.");

        options.TokenValidationParameters =
            new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = issuer,
                ValidAudience = audience,

                IssuerSigningKey =
                    new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(secretKey)),

                ClockSkew = TimeSpan.Zero
            };
    });

// =========================================================
// AUTHORIZATION
// =========================================================
builder.Services.AddAuthorization();

// =========================================================
// BUILD APPLICATION
// =========================================================
var app = builder.Build();

// =========================================================
// GLOBAL EXCEPTION HANDLER
// =========================================================
app.UseExceptionHandler();

// =========================================================
// SWAGGER
// =========================================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// =========================================================
// HTTPS
// =========================================================
app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();

// =========================================================
// DEFAULT MVC ROUTE
// =========================================================
app.MapControllerRoute(name: "default", pattern:
    "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

// =========================================================
// RUN APPLICATION
// =========================================================
app.Run();