namespace game_sessions.Features.Sessions.Rules;

/// <summary>
/// Specific rules for the Duel format
/// SOLID Principle: Single Responsibility Principle (SRP)
/// </summary>
public class DuelRules : IGameTypeRules
{
    /// <summary>
    /// Gets the minimum number of players (exactly 2 for Duel)
    /// </summary>
    public int MinPlayers => 2;
    
    /// <summary>
    /// Gets the maximum number of players (exactly 2 for Duel)
    /// </summary>
    public int MaxPlayers => 2;
    
    /// <summary>
    /// Gets the starting life points (20 for Duel)
    /// </summary>
    public int StartingLifePoints => 20;
    
    /// <summary>
    /// Gets the name of the game type
    /// </summary>
    public string GameTypeName => "Duel";

    /// <summary>
    /// Validates that exactly 2 players are present
    /// </summary>
    /// <param name="playerCount">The number of players</param>
    /// <returns>True if exactly 2 players, otherwise false</returns>
    public bool IsValidPlayerCount(int playerCount)
    {
        return playerCount == 2;
    }

    /// <summary>
    /// Gets a description of the Duel format rules
    /// </summary>
    /// <returns>Description message</returns>
    public string GetRulesDescription()
    {
        return $"The {GameTypeName} format requires exactly {MinPlayers} players with {StartingLifePoints} life points each.";
    }
}

