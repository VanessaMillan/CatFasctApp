using Microsoft.EntityFrameworkCore;
using CatFactsApp.Gif.Configuration;
using CatFactsApp.Fact.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Configurar CORS para permitir peticiones desde el frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddHttpClient(); // Necesario para llamar a APIs externas
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddGifConfiguration(builder.Configuration);
builder.Services.AddFactConfiguration();
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddUserSecrets<Program>() // 👈 Esto importa los secretos
    .AddEnvironmentVariables();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("PermitirFrontend");
app.UseAuthorization();
app.MapControllers();
app.Run();
