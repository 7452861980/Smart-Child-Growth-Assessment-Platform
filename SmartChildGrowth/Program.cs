using Microsoft.AspNetCore.Authentication.Cookies;
using SmartChildGrowth.Data;
using SmartChildGrowth.Services;

var builder = WebApplication.CreateBuilder(args);

// Built-in Cookie Authentication (no database required)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

builder.Services.AddAuthorization();

// Domain Services & Singleton In-Memory Data Store
builder.Services.AddSingleton<WhoGrowthService>();
builder.Services.AddSingleton<NutritionAdvisorService>();
builder.Services.AddSingleton<InMemoryDataStore>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
