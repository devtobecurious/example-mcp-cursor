namespace game_sessions.Features.Sessions.Rules;

/// <summary>
/// Specific rules for the Commander format
/// SOLID Principle: Single Responsibility Principle (SRP)
/// </summary>
public class CommanderRules : IGameTypeRules
{
    /// <summary>
    /// Gets the minimum number of players (2 for Commander)
    /// </summary>
    public int MinPlayers => 2;
    
    /// <summary>
    /// Gets the maximum number of players (6 for Commander)
    /// </summary>
    public int MaxPlayers => 6;
    
    /// <summary>
    /// Gets the starting life points (40 for Commander)
    /// </summary>
    public int StartingLifePoints => 40;
    
    /// <summary>
    /// Gets the name of the game type
    /// </summary>
    public string GameTypeName => "Commander";

    /// <summary>
    /// Validates that the player count is between 2 and 6
    /// </summary>
    /// <param name="playerCount">The number of players</param>
    /// <returns>True if between 2 and 6 players, otherwise false</returns>
    public bool IsValidPlayerCount(int playerCount)
    {
        return playerCount >= MinPlayers && playerCount <= MaxPlayers;
    }

    /// <summary>
    /// Gets a description of the Commander format rules
    /// </summary>
    /// <returns>Description message</returns>
    public string GetRulesDescription()
    {
        return $"The {GameTypeName} format requires between {MinPlayers} and {MaxPlayers} players with {StartingLifePoints} life points each.";
    }
}

