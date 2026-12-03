// Arquitectura en capas: Vista solo conoce CReglas y CEntidades
using CReglas;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddSingleton(_ => new ReglasContext(
    builder.Configuration.GetConnectionString("BDCasino")!));
builder.Services.AddScoped(sp => sp.GetRequiredService<ReglasContext>().CrearRegJugador());
builder.Services.AddScoped(sp => sp.GetRequiredService<ReglasContext>().CrearRegJuego());
builder.Services.AddScoped(sp => sp.GetRequiredService<ReglasContext>().CrearRegApuesta());
builder.Services.AddScoped(sp => sp.GetRequiredService<ReglasContext>().CrearRegArcade());

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
