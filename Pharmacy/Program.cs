using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Pharmacy.Infrastructure.Data;
using Pharmacy.Domain.Interfaces;

using Pharmacy.Application.Services;
using Pharmacy.Infrastructure.Repositories;
using Pharmacy.Infrastructure.ExternalServices;
using Pharmacy.Services;
using Pharmacy.Hubs;
using GenerativeAI.Microsoft;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// ================= Services =================

builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();
builder.Services.AddLocalization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(7);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Gemini API Key
var apiKey = builder.Configuration["Gemini:ApiKey"];
// model name : 
var modelName = builder.Configuration["Gemini:ModelName"] ?? "Gemma 4 26B";

if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new Exception("Gemini API Key was not found in appsettings.json");
}

// Register Gemini Chat Client
builder.Services.AddScoped<IChatClient>(_ =>
{
    return new GenerativeAIChatClient(apiKey);
});

// RxNav
builder.Services.AddHttpClient<RxNavMedicineService>(client =>
{
    client.BaseAddress = new Uri("https://rxnav.nlm.nih.gov/");
    client.Timeout = TimeSpan.FromSeconds(15);
});

// Authentication
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Account/Login";
        options.LogoutPath = "/Admin/Account/Logout";
        options.AccessDeniedPath = "/Admin/Account/Login";
    });

// Database
builder.Services.AddDbContext<PharmacyDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection
builder.Services.AddScoped<IMedicineRepository, MedicineRepository>();
builder.Services.AddScoped<MedicineRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<ISuppliersRepository, SuppliersRepository>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<MedicineService>();
builder.Services.AddScoped<SalesService>();
builder.Services.AddScoped<PurchaseService>();
builder.Services.AddScoped<AiAgentServices>();
builder.Services.AddScoped<INotificationService, Pharmacy.Services.NotificationService>();

var app = builder.Build();

// ================= Seed =================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<PharmacyDbContext>();

    context.Database.Migrate();
    DbInitializer.Seed(context);
}

// ================= Localization =================

var supportedCultures = new[] { new CultureInfo("ar-EG"), new CultureInfo("en-US") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("ar-EG"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures,
    RequestCultureProviders = new[] { new CookieRequestCultureProvider() }
});

// ================= Middleware =================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Admin/Dashboard/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Areas
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

// Customer
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}",
    defaults: new { area = "Customer" })
    .WithStaticAssets();

// SignalR
app.MapHub<PharmacyHub>("/pharmacyHub");

app.Run();
