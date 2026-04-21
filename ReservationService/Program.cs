using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ReservationService.Data;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------------------
// 1. Services
// -------------------------------------------------------------------
builder.Services.AddControllers();

builder.Services.AddDbContext<ReservationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null)
    ));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Reservation Service API",
        Version = "v1",
        Description = "Service de gestion des réservations - TP2 INF27523"
    });
});

var app = builder.Build();

// -------------------------------------------------------------------
// 2. Pipeline HTTP
// -------------------------------------------------------------------
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Service V1");
});

app.UseAuthorization();
app.MapControllers();

// -------------------------------------------------------------------
// 3. Création auto de la base
// -------------------------------------------------------------------
// Création auto de la base au démarrage (avec retry pour Azure SQL serverless)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ReservationDbContext>();  // ⚠️ adapter selon le service
    try
    {
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await db.Database.EnsureCreatedAsync();
        });
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Erreur lors de la création de la base au démarrage");
    }
}

app.Run();