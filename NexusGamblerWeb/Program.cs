// Modificado
using CDatos;
using CReglas;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped(_ => new Cconexion(
    builder.Configuration.GetConnectionString("BDCasino")!));
builder.Services.AddScoped<CDJugador>();
builder.Services.AddScoped<CDJuego>();
builder.Services.AddScoped<CDApuesta>();
builder.Services.AddScoped<CRegJugador>();
builder.Services.AddScoped<CRegJuego>();
builder.Services.AddScoped<CRegApuesta>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
