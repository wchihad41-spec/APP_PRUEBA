using APP_PRUEBA.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<DogWcfClientService>();
builder.Services.AddScoped<UsuarioService>();

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
   pattern: "{controller=Usuarios}/{action=Index}/{id?}");

app.Run();