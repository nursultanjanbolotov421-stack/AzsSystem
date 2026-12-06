using System.Globalization;
using System.Security.Claims;
using AzsSystem.Data;
using AzsSystem.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var culture = new CultureInfo("ru-RU");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

builder.Services.AddControllersWithViews();

// Подключаем базу данных SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Хэширование паролей
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();

// Вход через cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "AzsAuth";
        options.Cookie.HttpOnly = true;

        // На каждый запрос проверяем: пользователь существует, активен и роль не изменилась
        options.Events.OnValidatePrincipal = async context =>
        {
            var idText = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var roleInCookie = context.Principal?.FindFirst(ClaimTypes.Role)?.Value;

            var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            AppUser? user = null;
            if (int.TryParse(idText, out var id))
                user = await db.AppUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

            if (user == null || !user.IsActive || user.Role != roleInCookie)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

// Все страницы закрыты, пока пользователь не вошёл
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// При запуске применяем миграции и создаём пользователей по умолчанию
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.AppUsers.Any())
    {
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>();

        var admin = new AppUser { UserName = "admin", FullName = "Администратор", Role = Roles.Administrator };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

        var oper = new AppUser { UserName = "operator", FullName = "Оператор АЗС", Role = Roles.Operator };
        oper.PasswordHash = hasher.HashPassword(oper, "Operator123!");

        db.AppUsers.AddRange(admin, oper);
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Красивая страница для 404 и других кодов ошибок
app.UseStatusCodePagesWithReExecute("/Home/Status", "?code={0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Стили и скрипты должны быть доступны и на странице входа
app.MapStaticAssets().AllowAnonymous();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();