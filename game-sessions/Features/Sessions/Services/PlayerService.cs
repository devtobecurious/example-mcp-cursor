using game_sessions.Features.Sessions.Models;

namespace game_sessions.Features.Sessions.Services;

/// <summary>
/// Player management service
/// SOLID Principle: Single Responsibility Principle (SRP)
/// In-memory implementation with sample data
/// </summary>
public class PlayerService : IPlayerService
{
    // Static list initialized once with sample players
    private static readonly List<Player> _players = new()
    {
        new Player { Id = 1, Name = "Alice", Email = "alice@example.com", PasswordHash = "hash1" },
        new Player { Id = 2, Name = "Bob", Email = "bob@example.com", PasswordHash = "hash2" },
        new Player { Id = 3, Name = "Charlie", Email = "charlie@example.com", PasswordHash = "hash3" },
        new Player { Id = 4, Name = "Diana", Email = "diana@example.com", PasswordHash = "hash4" },
        new Player { Id = 5, Name = "Eve", Email = "eve@example.com", PasswordHash = "hash5" },
        new Player { Id = 6, Name = "Frank", Email = "frank@example.com", PasswordHash = "hash6" },
        new Player { Id = 7, Name = "Grace", Email = "grace@example.com", PasswordHash = "hash7" },
        new Player { Id = 8, Name = "Henry", Email = "henry@example.com", PasswordHash = "hash8" },
        new Player { Id = 9, Name = "Ivy", Email = "ivy@example.com", PasswordHash = "hash9" },
        new Player { Id = 10, Name = "Jack", Email = "jack@example.com", PasswordHash = "hash10" }
    };

    // Shared thread-safe random instance
    private static readonly Random _random = Random.Shared;

    public Player? GetRandomPlayer()
    {
        if (_players.Count == 0) return null;
        
        var index = _random.Next(_players.Count);
        return _players[index];
    }

    /// <summary>
    /// Creates a new player
    /// </summary>
    /// <param name="player">The player to create</param>
    /// <returns>The created player</returns>
    public Player CreatePlayer(Player player)
    {
        // Creation logic to be implemented
        return player;
    }
}
