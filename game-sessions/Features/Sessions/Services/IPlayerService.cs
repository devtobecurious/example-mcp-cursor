using game_sessions.Features.Sessions.Models;

namespace game_sessions.Features.Sessions.Services;

/// <summary>
/// Interface for the player management service
/// SOLID Principles: Interface Segregation Principle (ISP) & Dependency Inversion Principle (DIP)
/// </summary>
public interface IPlayerService
{
    /// <summary>
    /// Retrieves a random player from the available players
    /// </summary>
    /// <returns>A random player or null if no players are available</returns>
    Player? GetRandomPlayer();
    
    /// <summary>
    /// Creates a new player
    /// </summary>
    /// <param name="player">The player data to create</param>
    /// <returns>The created player</returns>
    Player CreatePlayer(Player player);
}
