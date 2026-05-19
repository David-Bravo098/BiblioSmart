using Microsoft.EntityFrameworkCore;
using BiblioSmart.Data;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios MVC
builder.Services.AddControllersWithViews();

// Configurar sesiones
builder.Services.AddSession();

// Conexión a SQL Server
builder.Services.AddDbContext<BiblioContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("conexion")));

var app = builder.Build();

// Mostrar errores detallados
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// Activar sesiones
app.UseSession();

app.UseAuthorization();

// Ruta por defecto
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();