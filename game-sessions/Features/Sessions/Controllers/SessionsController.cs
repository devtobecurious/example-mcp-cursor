using Microsoft.AspNetCore.Mvc;
using game_sessions.Features.Sessions.Models;
using game_sessions.Features.Sessions.Services;

namespace game_sessions.Features.Sessions.Controllers;

/// <summary>
/// Controller for managing game sessions
/// SOLID Principles: 
/// - Single Responsibility Principle (SRP): only handles HTTP requests
/// - Dependency Inversion Principle (DIP): depends on the ISessionService abstraction
/// </summary>
[ApiController]
[Route("api/sessions")]
public class SessionsController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionsController(ISessionService sessionService)
    {
        _sessionService = sessionService ?? throw new ArgumentNullException(nameof(sessionService));
    }

    /// <summary>
    /// Retrieves all sessions
    /// </summary>
    /// <returns>List of sessions</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Session>), StatusCodes.Status200OK)]
    public IActionResult GetSessions()
    {
        var sessions = _sessionService.GetAllSessions();
        return Ok(sessions);
    }

    /// <summary>
    /// Retrieves a session by its ID
    /// </summary>
    /// <param name="id">The session identifier</param>
    /// <returns>The found session</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Session), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetSessionById(Guid id)
    {
        var session = _sessionService.GetSessionById(id);
        
        if (session == null)
        {
            return NotFound(new { message = $"Session with ID {id} not found." });
        }

        return Ok(session);
    }

    /// <summary>
    /// Creates a new game session
    /// </summary>
    /// <param name="request">The session creation request</param>
    /// <returns>The created session</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Session), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public IActionResult CreateSession([FromBody] CreateSessionRequest request)
    {
        if (request == null)
        {
            return BadRequest(new ErrorResponse("La requête ne peut pas être nulle."));
        }

        var result = _sessionService.CreateSession(request.GameType, request.PlayerIds);

        if (!result.IsSuccess)
        {
            return BadRequest(new ErrorResponse(result.Errors));
        }

        return CreatedAtAction(
            nameof(GetSessionById), 
            new { id = result.Session!.Id }, 
            result.Session
        );
    }

    /// <summary>
    /// Starts a session
    /// </summary>
    /// <param name="id">The session identifier</param>
    /// <returns>Start confirmation</returns>
    [HttpPost("{id}/start")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult StartSession(Guid id)
    {
        var success = _sessionService.StartSession(id);

        if (!success)
        {
            return BadRequest(new ErrorResponse("Unable to start the session. Check that it exists and is in 'Created' status."));
        }

        return Ok(new { message = "Session started successfully." });
    }

    /// <summary>
    /// Completes a session with a winner
    /// </summary>
    /// <param name="id">The session identifier</param>
    /// <param name="request">Request with the winner's ID</param>
    /// <returns>Session completion confirmation</returns>
    [HttpPost("{id}/complete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult CompleteSession(Guid id, [FromBody] CompleteSessionRequest request)
    {
        if (request == null)
        {
            return BadRequest(new ErrorResponse("La requête ne peut pas être nulle."));
        }

        var success = _sessionService.CompleteSession(id, request.WinnerId);

        if (!success)
        {
            return BadRequest(new ErrorResponse("Unable to complete the session. Check that it exists, is in progress, and the winner is one of the players."));
        }

        return Ok(new { message = "Session completed successfully." });
    }

    /// <summary>
    /// Cancels a session
    /// </summary>
    /// <param name="id">The session identifier</param>
    /// <returns>Cancellation confirmation</returns>
    [HttpPost("{id}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult CancelSession(Guid id)
    {
        var success = _sessionService.CancelSession(id);

        if (!success)
        {
            return BadRequest(new ErrorResponse("Unable to cancel the session. Check that it exists and is not already completed."));
        }

        return Ok(new { message = "Session cancelled successfully." });
    }
}

/// <summary>
/// Session creation request
/// </summary>
public record CreateSessionRequest(GameType GameType, List<int> PlayerIds);

/// <summary>
/// Session completion request
/// </summary>
public record CompleteSessionRequest(int WinnerId);

/// <summary>
/// Standardized error response
/// </summary>
public record ErrorResponse
{
    public List<string> Errors { get; init; }

    public ErrorResponse(string error)
    {
        Errors = new List<string> { error };
    }

    public ErrorResponse(List<string> errors)
    {
        Errors = errors;
    }
}