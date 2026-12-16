using AsociacionPuestos.Hubs;
using AsociacionPuestos.Protos;
using AsociacionPuestos.Repositorios;
using AsociacionPuestos.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<ISocioRepositorio, SocioRepositorio>();
builder.Services.AddScoped<IPuestoRepositorio, PuestoRepositorio>();
builder.Services.AddScoped<IConceptoRepositorio, ConceptoRepositorio>();
builder.Services.AddScoped<IDeudaRepositorio, DeudaRepositorio>();
builder.Services.AddScoped<IPagoRepositorio, PagoRepositorio>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);

        // En la API se responde 401/403 en vez de mandar a la página de login
        options.Events.OnRedirectToLogin = contexto =>
        {
            if (contexto.Request.Path.StartsWithSegments("/api"))
                contexto.Response.StatusCode = 401;
            else
                contexto.Response.Redirect(contexto.RedirectUri);
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = contexto =>
        {
            if (contexto.Request.Path.StartsWithSegments("/api"))
                contexto.Response.StatusCode = 403;
            else
                contexto.Response.Redirect(contexto.RedirectUri);
            return Task.CompletedTask;
        };
    });

builder.Services.AddSignalR();
builder.Services.AddGrpc();
builder.Services.AddGrpcClient<ConsultaPuesto.ConsultaPuestoClient>(o =>
{
    o.Address = new Uri(builder.Configuration["GrpcUrl"]!);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapGrpcService<ConsultaPuestoService>();
app.MapHub<NotificacionHub>("/notificacionHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Deuda}/{action=Index}/{id?}");

app.Run();
