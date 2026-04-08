using SV22T1020724.BusinessLayers;
using Microsoft.AspNetCore.Authentication.Cookies;
using SV22T1020724.Shop.AppCodes;

var builder = WebApplication.CreateBuilder(args);

Configuration.Initialize(
    builder.Configuration.GetConnectionString("DefaultConnection")
);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// Session & Cache
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Authentication
builder.Services.AddAuthentication("CustomerCookie")
    .AddCookie("CustomerCookie", options =>
    {
        options.Cookie.Name = "CustomerCookie";
        options.LoginPath = "/User/Login";
        options.AccessDeniedPath = "/User/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.ReturnUrlParameter = "returnUrl";
    });

var app = builder.Build();

SV22T1020724.Shop.AppCodes.ApplicationContext.Configure(
    app.Services.GetRequiredService<IHttpContextAccessor>(),
    app.Environment,
    builder.Configuration
);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Dashboard/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}"
);

app.Run();