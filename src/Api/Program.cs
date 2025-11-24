using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using ProgressCalendar.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog – logování do konzole
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Connection string z konfigurace (appsettings)
var cs = builder.Configuration.GetConnectionString("Default")
         ?? "Host=localhost;Port=5432;Username=app;Password=app;Database=progress_calendar";

// Registrace AppDbContextu do DI + PostgreSQL provider
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(cs));

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Sestavení aplikace
var app = builder.Build();

// Swagger jen v development režimu
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

// Jednoduchý health-check endpoint
app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.Run();
