using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi; // Swagger névtér hozzáadva
using Projectmunka.Data;
using Projectmunka.Models;

var builder = WebApplication.CreateBuilder(args);

// Adatbázis (LocalDB-t használunk fejlesztéshez)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// SWAGGER SZOLGÁLTATÁSOK REGISZTRÁLÁSA
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Andika Vegyesboltja API",
        Version = "v1",
        Description = "Termék- és rendeléskezelõ felület adminisztrátoroknak."
    });
});

builder.Services.AddControllersWithViews();

// ... (builder rész változatlan) ...

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

// Uploads mappa elérése
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "Uploads")),
    RequestPath = "/Uploads"
});

app.UseRouting();

// 1. ELÕSZÖR: Bejelentkezés érvényesítése
app.UseAuthentication();
app.UseAuthorization();

// 2. MÁSODSZOR: A Swagger UI-t CSAK akkor regisztráljuk, ha a felhasználó te vagy
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/swagger"))
    {
        // Ha nem vagy belépve, vagy nem te vagy az admin, dobd ki
        if (!context.User.Identity.IsAuthenticated || context.User.Identity.Name != "czikoramate307@gmail.com")
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsync("Tiltott hozzaferes. Kerlek jelentkezz be adminfiokoddal.");
            return;
        }
    }
    await next();
});

// 3. HARMADSZOR: Csak most jöhet a Swagger kezelõje
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Andika Vegyesboltja API v1");
    });
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();