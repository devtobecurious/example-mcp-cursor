using game_sessions.Features.Sessions.Models;

namespace game_sessions.Features.Sessions.Services;

/// <summary>
/// Interface for the session management service
/// SOLID Principles: 
/// - Interface Segregation Principle (ISP)
/// - Dependency Inversion Principle (DIP)
/// </summary>
public interface ISessionService
{
    /// <summary>
    /// Retrieves all sessions
    /// </summary>
    /// <returns>List of sessions</returns>
    IEnumerable<Session> GetAllSessions();
    
    /// <summary>
    /// Retrieves a session by its identifier
    /// </summary>
    /// <param name="id">The session identifier</param>
    /// <returns>The found session or null</returns>
    Session? GetSessionById(Guid id);
    
    /// <summary>
    /// Creates a new game session
    /// </summary>
    /// <param name="gameType">The game type</param>
    /// <param name="playerIds">List of player identifiers</param>
    /// <returns>Creation result with the session or errors</returns>
    SessionCreationResult CreateSession(GameType gameType, List<int> playerIds);
    
    /// <summary>
    /// Starts a session
    /// </summary>
    /// <param name="sessionId">The session identifier</param>
    /// <returns>True if started successfully</returns>
    bool StartSession(Guid sessionId);
    
    /// <summary>
    /// Completes a session with a winner
    /// </summary>
    /// <param name="sessionId">The session identifier</param>
    /// <param name="winnerId">The winning player's identifier</param>
    /// <returns>True if completed successfully</returns>
    bool CompleteSession(Guid sessionId, int winnerId);
    
    /// <summary>
    /// Cancels a session
    /// </summary>
    /// <param name="sessionId">The session identifier</param>
    /// <returns>True if cancelled successfully</returns>
    bool CancelSession(Guid sessionId);
}

/// <summary>
/// Result of a session creation operation
/// </summary>
public class SessionCreationResult
{
    public bool IsSuccess { get; set; }
    public Session? Session { get; set; }
    public List<string> Errors { get; set; } = new();
    
    public static SessionCreationResult Success(Session session)
    {
        return new SessionCreationResult
        {
            IsSuccess = true,
            Session = session
        };
    }
    
    public static SessionCreationResult Failure(params string[] errors)
    {
        return new SessionCreationResult
        {
            IsSuccess = false,
            Errors = errors.ToList()
        };
    }
}

