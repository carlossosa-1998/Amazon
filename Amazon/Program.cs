using Amazon.Repositories; // Se asegura que esta línea exista para reconocer los repositorios

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. REGISTRAR SERVICIO DE SESIÓN
builder.Services.AddSession(options =>
{
    // Configuración opcional para el tiempo de expiración
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    // IMPORTANTE: Se marca la cookie como esencial para que funcione
    options.Cookie.IsEssential = true;
});

// Registro de los repositorios
builder.Services.AddScoped<ITblPedidosRepository, TblPedidosRepository>();
builder.Services.AddScoped<ITblClientesRepository, TblClientesRepository>();
builder.Services.AddScoped<ITblProductosRepository, TblProductosRepository>();
builder.Services.AddScoped<ITblAdminRepository, TblAdminRepository>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 2. AGREGAR MIDDLEWARE DE SESIÓN (ESTE ERA EL PASO FALTANTE)
app.UseSession();

app.MapControllerRoute(
    name: "default",
    // Se establece la ruta por defecto a Productos/Index
    pattern: "{controller=Productos}/{action=Index}/{id?}");

app.Run();