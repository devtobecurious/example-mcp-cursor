namespace game_sessions.Features.Sessions.Models;

/// <summary>
/// Represents a player
/// SOLID Principle: Single Responsibility Principle (SRP)
/// </summary>
public class Player
{
    /// <summary>
    /// Gets or sets the unique identifier of the player
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Gets or sets the name of the player
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the email of the player
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the password hash
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;
}