namespace game_sessions.Features.Sessions.Rules;

/// <summary>
/// Interface defining the rules for a game type
/// SOLID Principle: Interface Segregation Principle (ISP)
/// </summary>
public interface IGameTypeRules
{
    /// <summary>
    /// Gets the minimum number of required players
    /// </summary>
    int MinPlayers { get; }
    
    /// <summary>
    /// Gets the maximum number of allowed players
    /// </summary>
    int MaxPlayers { get; }
    
    /// <summary>
    /// Gets the starting life points
    /// </summary>
    int StartingLifePoints { get; }
    
    /// <summary>
    /// Gets the name of the game type
    /// </summary>
    string GameTypeName { get; }
    
    /// <summary>
    /// Validates whether the player count conforms to the rules
    /// </summary>
    /// <param name="playerCount">The number of players</param>
    /// <returns>True if valid, otherwise false</returns>
    bool IsValidPlayerCount(int playerCount);
    
    /// <summary>
    /// Gets a description of the game rules
    /// </summary>
    /// <returns>Message describing the rules</returns>
    string GetRulesDescription();
}

