using BlazorServerApp.Application.Abstractions.Auth;
using BlazorServerApp.Application.Abstractions.Persistence;
using BlazorServerApp.Application.Extensions;
using BlazorServerApp.Application.Services;
using BlazorServerApp.Infrastructure.Persistence;
using BlazorServerApp.Infrastructure.Repositories;
using BlazorServerApp.Web.Components;
using ElmahCore;
using ElmahCore.Sql;
using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Sinks.MSSqlServer;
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

// Repos
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Security/Auth
//builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
//builder.Services.AddScoped<IAuthService, AuthService>();


// FluentValidation (DI doc) [3](https://docs.fluentvalidation.net/en/latest/di.html)
//builder.Services.AddValidatorsFromAssemblyContaining<BlazorServerApp.Application.Validators.ProductUpsertValidator>();
builder.Services.AddApplication();
// AutoMapper (DI doc) [4](https://docs.automapper.io/en/stable/Dependency-injection.html)
builder.Services.AddAutoMapper(typeof(BlazorServerApp.Application.Mapping.ProductProfile).Assembly);

// AuthN/AuthZ
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opt =>
    {
        opt.LoginPath = "/login";
        opt.LogoutPath = "/logout";
        opt.AccessDeniedPath = "/denied";
        opt.SlidingExpiration = true;
    });



// Require auth by default (everything locked down unless [AllowAnonymous])
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
builder.Services.AddHttpContextAccessor();


// ELMAH (ElmahCore) with permission check so only authenticated can view /elmah [5](https://github.com/ElmahCore/ElmahCore)
//builder.Services.AddElmah<SqlErrorLog>(o =>
//{
//    o.ConnectionString = builder.Configuration.GetConnectionString("Default");
//    o.Path = "/elmah";
//    o.OnPermissionCheck = ctx => ctx.User.Identity?.IsAuthenticated == true;
//});


// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

// IMPORTANT order: after auth middleware[5](https://github.com/ElmahCore/ElmahCore)
//app.UseElmah();

// Minimal logout endpoint
app.MapGet("/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/login");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
