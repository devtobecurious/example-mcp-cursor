namespace game_sessions.Features.Sessions.Models;

/// <summary>
/// Represents a Magic game session
/// SOLID Principle: Single Responsibility Principle (SRP)
/// </summary>
public class Session
{
    /// <summary>
    /// Gets or sets the unique identifier of the session
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Gets or sets the game type (Duel or Commander)
    /// </summary>
    public GameType GameType { get; set; }
    
    /// <summary>
    /// Gets or sets the list of players participating in the session
    /// </summary>
    public List<Player> Players { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the winner of the game (null if the game is not finished)
    /// </summary>
    public Player? Winner { get; set; }
    
    /// <summary>
    /// Gets or sets the creation date of the session
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Gets or sets the completion date of the session (null if the game is in progress)
    /// </summary>
    public DateTime? CompletedAt { get; set; }
    
    /// <summary>
    /// Gets or sets the status of the session
    /// </summary>
    public SessionStatus Status { get; set; }

    public Session()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Status = SessionStatus.Created;
    }
}

/// <summary>
/// Enumeration of possible session statuses
/// </summary>
public enum SessionStatus
{
    /// <summary>Session has been created but not started yet</summary>
    Created,
    /// <summary>Session is currently in progress</summary>
    InProgress,
    /// <summary>Session has been completed with a winner</summary>
    Completed,
    /// <summary>Session has been cancelled</summary>
    Cancelled
}