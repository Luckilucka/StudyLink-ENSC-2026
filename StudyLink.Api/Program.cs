using Microsoft.EntityFrameworkCore;
using StudyLink.Api.Data;
using StudyLink.Api.Repositories;
using StudyLink.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=studylink.db";

builder.Services.AddDbContext<StudyLinkContext>(options =>
    options.UseSqlite(connectionString));

// Injection de dépendances (Scoped : 1 instance par requête HTTP)
builder.Services.AddScoped<ICreneauRepository, CreneauRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<ReservationService>();

// Configuration CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontStudyLink", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// Exécution automatique des migrations EF Core au démarrage
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudyLinkContext>();
    db.Database.Migrate();
}

app.UseCors("FrontStudyLink");
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();