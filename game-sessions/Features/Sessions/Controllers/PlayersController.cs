using Microsoft.AspNetCore.Mvc;
using game_sessions.Features.Sessions.Models;
using game_sessions.Features.Sessions.Services;

namespace game_sessions.Features.Sessions.Controllers;

/// <summary>
/// Controller for managing players
/// SOLID Principles: 
/// - Single Responsibility Principle (SRP): only handles HTTP requests for players
/// - Dependency Inversion Principle (DIP): depends on the IPlayerService abstraction
/// </summary>
[ApiController]
[Route("api/players")]
public class PlayersController : ControllerBase
{
    private readonly IPlayerService _playerService;

    public PlayersController(IPlayerService playerService)
    {
        _playerService = playerService ?? throw new ArgumentNullException(nameof(playerService));
    }

    /// <summary>
    /// Retrieves a random player
    /// </summary>
    /// <returns>Random player</returns>
    [HttpGet("random")]
    [ProducesResponseType(typeof(Player), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetRandomPlayer()
    {
        var player = _playerService.GetRandomPlayer();
        
        if (player == null)
        {
            return NotFound(new { message = "No player available." });
        }

        return Ok(player);
    }

    /// <summary>
    /// Creates a new player
    /// </summary>
    /// <param name="player">The player data</param>
    /// <returns>The created player</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Player), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult CreatePlayer([FromBody] Player player)
    {
        if (player == null)
        {
            return BadRequest(new { message = "Player data cannot be null." });
        }

        var createdPlayer = _playerService.CreatePlayer(player);
        return CreatedAtAction(nameof(GetRandomPlayer), new { id = createdPlayer.Id }, createdPlayer);
    }
}
