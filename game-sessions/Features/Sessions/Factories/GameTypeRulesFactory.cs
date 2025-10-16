using game_sessions.Features.Sessions.Models;
using game_sessions.Features.Sessions.Rules;

namespace game_sessions.Features.Sessions.Factories;

/// <summary>
/// Factory to create the appropriate rules based on game type
/// SOLID Principles: 
/// - Open/Closed Principle (OCP): open for extension, closed for modification
/// - Dependency Inversion Principle (DIP): returns the IGameTypeRules abstraction
/// </summary>
public class GameTypeRulesFactory : IGameTypeRulesFactory
{
    private readonly Dictionary<GameType, IGameTypeRules> _rulesCache;

    /// <summary>
    /// Initializes a new instance of the GameTypeRulesFactory class
    /// </summary>
    public GameTypeRulesFactory()
    {
        // Initialize rules cache to avoid creating instances on each call
        _rulesCache = new Dictionary<GameType, IGameTypeRules>
        {
            { GameType.Duel, new DuelRules() },
            { GameType.Commander, new CommanderRules() }
        };
    }

    /// <summary>
    /// Creates the appropriate rules for a game type
    /// </summary>
    /// <param name="gameType">The game type</param>
    /// <returns>The game rules</returns>
    /// <exception cref="ArgumentException">Thrown when the game type is not supported</exception>
    public IGameTypeRules CreateRules(GameType gameType)
    {
        if (!_rulesCache.TryGetValue(gameType, out var rules))
        {
            throw new ArgumentException($"Unsupported game type: {gameType}", nameof(gameType));
        }

        return rules;
    }
}

