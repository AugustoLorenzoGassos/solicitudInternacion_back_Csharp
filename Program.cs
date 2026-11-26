using Microsoft.EntityFrameworkCore;
using SolicitudInternacion.Interfaces;
using SolicitudInternacion.Models;
using SolicitudInternacion.Servicios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SedarpaContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddCors(options => {
    options.AddPolicy("AngularDev", policy => {
        policy.WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<IUppService, UppService>();
builder.Services.AddScoped<ISolicitudInternacionService, SolicitudInternacionService>();
builder.Services.AddScoped<ISolicitudInternacionDocumentosService, SolicitudInternacionDocumentosService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AngularDev");

app.UseSession();

app.UseAuthorization();

app.MapControllers();

app.Run();
