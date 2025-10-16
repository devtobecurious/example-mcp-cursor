using game_sessions.Features.Sessions.Models;
using game_sessions.Features.Sessions.Rules;

namespace game_sessions.Features.Sessions.Factories;

/// <summary>
/// Interface for the game type rules factory
/// SOLID Principle: Dependency Inversion Principle (DIP)
/// </summary>
public interface IGameTypeRulesFactory
{
    /// <summary>
    /// Creates the appropriate rules for a game type
    /// </summary>
    /// <param name="gameType">The game type</param>
    /// <returns>The game rules</returns>
    IGameTypeRules CreateRules(GameType gameType);
}

