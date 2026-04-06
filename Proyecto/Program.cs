using Microsoft.EntityFrameworkCore;
using BiblioSmart.Data;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios MVC
builder.Services.AddControllersWithViews();

// Agregar DbContext
builder.Services.AddDbContext<BiblioContext>(options =>
{
    options.UseSqlServer("Server=localhost;Database=BiblioSmartDB;Trusted_Connection=True;TrustServerCertificate=True");
});

var app = builder.Build();

// Configuración del pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Ruta por defecto
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();