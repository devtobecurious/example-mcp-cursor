using game_sessions.Features.Sessions.Factories;
using game_sessions.Features.Sessions.Models;

namespace game_sessions.Features.Sessions.Services;

/// <summary>
/// Game session management service
/// SOLID Principles: 
/// - Single Responsibility Principle (SRP): only manages session business logic
/// - Dependency Inversion Principle (DIP): depends on abstractions (interfaces)
/// </summary>
public class SessionService : ISessionService
{
    private readonly IGameTypeRulesFactory _rulesFactory;
    private readonly IPlayerService _playerService;
    
    // In-memory storage (should be replaced with a real database in production)
    private static readonly List<Session> _sessions = new();
    private static readonly object _lock = new();

    public SessionService(IGameTypeRulesFactory rulesFactory, IPlayerService playerService)
    {
        _rulesFactory = rulesFactory ?? throw new ArgumentNullException(nameof(rulesFactory));
        _playerService = playerService ?? throw new ArgumentNullException(nameof(playerService));
    }

    public IEnumerable<Session> GetAllSessions()
    {
        lock (_lock)
        {
            return _sessions.ToList();
        }
    }

    public Session? GetSessionById(Guid id)
    {
        lock (_lock)
        {
            return _sessions.FirstOrDefault(s => s.Id == id);
        }
    }

    /// <summary>
    /// Creates a new game session
    /// </summary>
    /// <param name="gameType">The game type</param>
    /// <param name="playerIds">List of player identifiers</param>
    /// <returns>Creation result</returns>
    public SessionCreationResult CreateSession(GameType gameType, List<int> playerIds)
    {
        // Validation: check that the player list is not null or empty
        if (playerIds == null || !playerIds.Any())
        {
            return SessionCreationResult.Failure("The player list cannot be empty.");
        }

        // Get game rules
        var rules = _rulesFactory.CreateRules(gameType);

        // Validation: check player count
        if (!rules.IsValidPlayerCount(playerIds.Count))
        {
            return SessionCreationResult.Failure(
                $"Invalid player count for {rules.GameTypeName} format.",
                rules.GetRulesDescription()
            );
        }

        // Get players (simulation - in production, retrieve from database)
        var players = GetPlayersById(playerIds);
        
        if (players.Count != playerIds.Count)
        {
            return SessionCreationResult.Failure(
                "Some players were not found.",
                $"Received IDs: {string.Join(", ", playerIds)}"
            );
        }

        // Create session
        var session = new Session
        {
            GameType = gameType,
            Players = players,
            Status = SessionStatus.Created
        };

        // Save session
        lock (_lock)
        {
            _sessions.Add(session);
        }

        return SessionCreationResult.Success(session);
    }

    public bool StartSession(Guid sessionId)
    {
        lock (_lock)
        {
            var session = _sessions.FirstOrDefault(s => s.Id == sessionId);
            
            if (session == null || session.Status != SessionStatus.Created)
            {
                return false;
            }

            session.Status = SessionStatus.InProgress;
            return true;
        }
    }

    public bool CompleteSession(Guid sessionId, int winnerId)
    {
        lock (_lock)
        {
            var session = _sessions.FirstOrDefault(s => s.Id == sessionId);
            
            if (session == null || session.Status != SessionStatus.InProgress)
            {
                return false;
            }

            var winner = session.Players.FirstOrDefault(p => p.Id == winnerId);
            
            if (winner == null)
            {
                return false;
            }

            session.Winner = winner;
            session.Status = SessionStatus.Completed;
            session.CompletedAt = DateTime.UtcNow;
            return true;
        }
    }

    public bool CancelSession(Guid sessionId)
    {
        lock (_lock)
        {
            var session = _sessions.FirstOrDefault(s => s.Id == sessionId);
            
            if (session == null || session.Status == SessionStatus.Completed)
            {
                return false;
            }

            session.Status = SessionStatus.Cancelled;
            return true;
        }
    }

    /// <summary>
    /// Private method to retrieve players by their IDs
    /// In production, this should query a database
    /// </summary>
    private List<Player> GetPlayersById(List<int> playerIds)
    {
        // Simulation: uses existing player service
        // In production, implement a GetPlayersByIds method in IPlayerService
        var players = new List<Player>();
        
        foreach (var id in playerIds)
        {
            // For demo, create dummy players based on IDs
            players.Add(new Player
            {
                Id = id,
                Name = $"Player{id}",
                Email = $"player{id}@example.com"
            });
        }
        
        return players;
    }
}

