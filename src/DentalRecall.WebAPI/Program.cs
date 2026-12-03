using DentalRecall.Application.Interfaces;
using DentalRecall.Infrastructure.Persistence;
using DentalRecall.Infrastructure.Services;
using DentalRecall.Infrastructure.Jobs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Base de Datos
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Inyección de dependencias
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddHostedService<ReminderWorker>();

// 3. Configuración de JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = Encoding.ASCII.GetBytes(jwtSettings["Secret"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(secretKey),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// 4. OpenAPI nativo de .NET 10
builder.Services.AddOpenApi();

builder.Services.AddControllers();

// 5. Configuración de CORS para permitir solicitudes desde Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowAngular"); // Aplicar la política de CORS

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        dbContext.Database.Migrate();

    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "No se pudo aplicar la migración de la base de datos.");
    }
}

// 5. Configurar OpenAPI en Desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Genera el JSON de la API
}

app.UseHttpsRedirection();
app.UseAuthentication(); // Importante para el JWT
app.UseAuthorization();
app.MapControllers();
// Servir archivos estáticos (Angular)
app.UseDefaultFiles();
app.UseStaticFiles();
// Si no se encuentra un archivo, redirigir a index.html para que Angular maneje las rutas
app.MapFallbackToFile("index.html");

app.Run();