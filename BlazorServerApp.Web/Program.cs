using BlazorServerApp.Application.Abstractions.Persistence;
using BlazorServerApp.Application.Extensions;
using BlazorServerApp.Infrastructure.Persistence;
using BlazorServerApp.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using BlazorServerApp.Web;
using BlazorServerApp.Web.models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Warning()
   .WriteTo.MSSqlServer(
    connectionString: builder.Configuration.GetConnectionString("Default"),
    tableName: "ActivityLog",
    autoCreateSqlTable: false
)
 .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();
builder.Host.UseSerilog();


// EF Core
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Infra helpers
builder.Services.AddScoped<SpExecutor>();
builder.Services.AddHttpClient();
//Repos
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddAutoMapper(typeof(BlazorServerApp.Infrastructure.Repositories.ProductRepository).Assembly);
// Security/Auth
//builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
//builder.Services.AddScoped<IAuthService, AuthService>();


// FluentValidation (DI doc) [3](https://docs.fluentvalidation.net/en/latest/di.html)
//builder.Services.AddValidatorsFromAssemblyContaining<BlazorServerApp.Application.Validators.ProductUpsertValidator>();
builder.Services.AddApplication();
// AutoMapper (DI doc) [4](https://docs.automapper.io/en/stable/Dependency-injection.html)
builder.Services.AddAutoMapper(typeof(BlazorServerApp.Application.Mapping.ProductProfile).Assembly);

// AuthN/AuthZ
//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//    .AddCookie(opt =>
//    {
//        opt.LoginPath = "/login";
//        opt.LogoutPath = "/logout";
//        opt.AccessDeniedPath = "/denied";
//        opt.SlidingExpiration = true;
//    });

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "/Resources";
});

// Require auth by default (everything locked down unless [AllowAnonymous])
builder.Services.AddHttpContextAccessor();


// ELMAH (ElmahCore) with permission check so only authenticated can view /elmah [5](https://github.com/ElmahCore/ElmahCore)
//builder.Services.AddElmah<SqlErrorLog>(o =>
//{
//    o.ConnectionString = builder.Configuration.GetConnectionString("Default");
//    o.Path = "/elmah";
//    o.OnPermissionCheck = ctx => ctx.User.Identity?.IsAuthenticated == true;
//});

//## Login 
//1.
builder.Services.AddRazorPages();
builder.Services.AddAntiforgery();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Blazorlogin";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/denied";
    options.Cookie.HttpOnly = true; // Prevents JS access to the cookie, mitigating XSS risks
    options.Cookie.SameSite = SameSiteMode.Lax; // Prevents the cookie from being sent with cross-site requests, mitigating CSRF risks
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Requires HTTPS
    options.Cookie.Name = ".BlazorServerApp.Aut";  // Custom cookie name
    options.SlidingExpiration = true; // Resets the expiration time if the user is active, improving UX while maintaining security
    options.ExpireTimeSpan = TimeSpan.FromMinutes(15); // Short expiration time to reduce the window of opportunity for attackers if the cookie is compromised

});
builder.Services.AddAuthorization();

builder.Services.AddCascadingAuthenticationState();
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();
// 2. Configure the HTTP request pipeline.
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();
var supportedCultures = new[]
{
    new CultureInfo("en-US"),
    new CultureInfo("ar-SA")
};

app.UseRequestLocalization(options =>
{
    options.DefaultRequestCulture = new RequestCulture("en-US");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();


app.MapRazorPages(); // for /login, /denied, etc. (non-Blazor endpoints)
///app.MapBlazorHub(); // Blazor Server SignalR hub
// IMPORTANT order: after auth middleware[5](https://github.com/ElmahCore/ElmahCore)
//app.UseElmah();

// Minimal logout endpoint
app.MapGet("/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/login");
});



app.MapPost("/auth/login", async (HttpContext ctx, SecureLoginInputModel input) =>
{
    // TODO: replace with DB/SP validation
    if (input.UserName == "admin" && input.Password == "password")
    {
        var claims = new[] { new Claim(ClaimTypes.Name, input.UserName) };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await ctx.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(15)
            });

        return Results.Ok();
    }

    return Results.Unauthorized();
})
.AllowAnonymous();


app.MapRazorComponents<BlazorServerApp.Web.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
