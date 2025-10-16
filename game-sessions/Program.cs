using game_sessions.Features.Sessions.Factories;
using game_sessions.Features.Sessions.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuration des services OpenAPI et contrôleurs
builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Enregistrement des services avec injection de dépendances
// Principe SOLID : Dependency Inversion Principle (DIP)
builder.Services.AddSingleton<IPlayerService, PlayerService>();
builder.Services.AddSingleton<IGameTypeRulesFactory, GameTypeRulesFactory>();
builder.Services.AddSingleton<ISessionService, SessionService>();
builder.Services.AddSingleton<ITotoCreatureService, TotoCreatureService>();
builder.Services.AddSingleton<ITotoLandService, TotoLandService>();
builder.Services.AddSingleton<ITotoCommanderService, TotoCommanderService>();

var app = builder.Build();

// Configuration du pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
