using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Hubs;
using Pharmacy.Infrastructure.Data;
using Pharmacy.Infrastructure.ExternalServices;
using Pharmacy.Infrastructure.Repositories;
using Pharmacy.Services;
using GenerativeAI.Microsoft;

var builder = WebApplication.CreateBuilder(args);

// ================= Logging =================

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// ================= Services =================

builder.Services.AddControllersWithViews();

builder.Services.AddSignalR();

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(7);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ================= Gemini =================

var apiKey = builder.Configuration["Gemini:ApiKey"];

if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new InvalidOperationException("Gemini API Key was not found in appsettings.json");
}

builder.Services.AddScoped<IChatClient>(_ =>
{
    return new GenerativeAIChatClient(apiKey);
});

// ================= Http Clients =================

builder.Services.AddHttpClient<RxNavMedicineService>(client =>
{
    client.BaseAddress = new Uri("https://rxnav.nlm.nih.gov/");
    client.Timeout = TimeSpan.FromSeconds(15);
});

// ================= Authentication =================

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Account/Login";
        options.LogoutPath = "/Admin/Account/Logout";
        options.AccessDeniedPath = "/Admin/Account/Login";
    });

// ================= Database =================

builder.Services.AddDbContext<PharmacyDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

// ================= Dependency Injection =================

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddScoped<IMedicineRepository, MedicineRepository>();
builder.Services.AddScoped<MedicineRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<ISuppliersRepository, SuppliersRepository>();

builder.Services.AddScoped<MedicineService>();
builder.Services.AddScoped<SalesService>();
builder.Services.AddScoped<CheckoutOrderService>();
builder.Services.AddScoped<PurchaseService>();
builder.Services.AddScoped<AiAgentServices>();
builder.Services.AddScoped(sp =>
    new StripePaymentService(builder.Configuration["Stripe:SecretKey"] ?? string.Empty));

builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped(sp => new EmailSettings
{
    Host = builder.Configuration["Email:Host"] ?? string.Empty,
    Port = int.TryParse(builder.Configuration["Email:Port"], out var port) ? port : 587,
    Username = builder.Configuration["Email:Username"] ?? string.Empty,
    Password = builder.Configuration["Email:Password"] ?? string.Empty,
    From = builder.Configuration["Email:From"] ?? string.Empty,
    UseSsl = builder.Configuration["Email:UseSsl"] != "false"
});
builder.Services.AddScoped<IEmailService, EmailService>();

// ================= Build =================

var app = builder.Build();

// ================= Database Seed =================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<PharmacyDbContext>();

    context.Database.Migrate();

    DbInitializer.Seed(context);
}

// ================= Localization =================

var supportedCultures = new[]
{
    new CultureInfo("ar-EG"),
    new CultureInfo("en-US")
};

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("ar-EG"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures,
    RequestCultureProviders =
    [
        new CookieRequestCultureProvider()
    ]
});

// ================= Middleware =================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Admin/Dashboard/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.MapStaticAssets();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// ================= Routes =================

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}",
    defaults: new { area = "Customer" })
    .WithStaticAssets();

// ================= SignalR =================

app.MapHub<PharmacyHub>("/pharmacyHub");

app.Run();