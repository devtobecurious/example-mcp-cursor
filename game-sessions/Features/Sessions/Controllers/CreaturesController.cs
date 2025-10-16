namespace game_sessions.Features.Sessions.Controllers;

using Microsoft.AspNetCore.Mvc;
using game_sessions.Features.Sessions.Models;
using game_sessions.Features.Sessions.Services;

/// <summary>
/// Controller for managing creatures
/// SOLID Principle: Single Responsibility Principle (SRP)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TotoCreaturesController : ControllerBase
{
    private readonly ITotoCreatureService _creatureService;

    public TotoCreaturesController(ITotoCreatureService creatureService)
    {
        _creatureService = creatureService;
    }

    /// <summary>
    /// Retrieves all creatures
    /// </summary>
    /// <returns>List of all creatures</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TotoCreature>>> GetAllCreatures()
    {
        var creatures = await _creatureService.GetAllCreaturesAsync();
        return Ok(creatures);
    }

    /// <summary>
    /// Retrieves a creature by its ID
    /// </summary>
    /// <param name="id">The creature identifier</param>
    /// <returns>The corresponding creature</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TotoCreature>> GetCreatureById(int id)
    {
        var creature = await _creatureService.GetCreatureByIdAsync(id);
        if (creature == null)
        {
            return NotFound($"Creature with ID {id} not found.");
        }
        return Ok(creature);
    }

    /// <summary>
    /// Searches for creatures by name
    /// </summary>
    /// <param name="name">The name or partial name of the creature</param>
    /// <returns>List of matching creatures</returns>
    [HttpGet("search/{name}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TotoCreature>>> SearchCreaturesByName(string name)
    {
        var creatures = await _creatureService.SearchCreaturesByNameAsync(name);
        return Ok(creatures);
    }

    /// <summary>
    /// Filters creatures by color
    /// </summary>
    /// <param name="color">The mana color</param>
    /// <returns>List of creatures of the specified color</returns>
    [HttpGet("color/{color}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TotoCreature>>> GetCreaturesByColor(ManaColor color)
    {
        var creatures = await _creatureService.GetCreaturesByColorAsync(color);
        return Ok(creatures);
    }

    /// <summary>
    /// Filters creatures by type
    /// </summary>
    /// <param name="type">The creature type (e.g., "Dragon", "Elf")</param>
    /// <returns>List of creatures of the specified type</returns>
    [HttpGet("type/{type}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TotoCreature>>> GetCreaturesByType(string type)
    {
        var creatures = await _creatureService.GetCreaturesByTypeAsync(type);
        return Ok(creatures);
    }

    /// <summary>
    /// Filters creatures by minimum power
    /// </summary>
    /// <param name="minPower">The minimum power</param>
    /// <returns>List of creatures with at least this power</returns>
    [HttpGet("power/{minPower}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TotoCreature>>> GetCreaturesByMinPower(int minPower)
    {
        var creatures = await _creatureService.GetCreaturesByMinPowerAsync(minPower);
        return Ok(creatures);
    }

    /// <summary>
    /// Filters creatures by minimum toughness
    /// </summary>
    /// <param name="minToughness">The minimum toughness</param>
    /// <returns>List of creatures with at least this toughness</returns>
    [HttpGet("toughness/{minToughness}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TotoCreature>>> GetCreaturesByMinToughness(int minToughness)
    {
        var creatures = await _creatureService.GetCreaturesByMinToughnessAsync(minToughness);
        return Ok(creatures);
    }

    /// <summary>
    /// Retrieves all legendary creatures
    /// </summary>
    /// <returns>List of legendary creatures</returns>
    [HttpGet("legendary")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TotoCreature>>> GetLegendaryCreatures()
    {
        var creatures = await _creatureService.GetLegendaryCreaturesAsync();
        return Ok(creatures);
    }

    /// <summary>
    /// Filters creatures by ability
    /// </summary>
    /// <param name="ability">The ability to search for</param>
    /// <returns>List of creatures with this ability</returns>
    [HttpGet("ability/{ability}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TotoCreature>>> GetCreaturesByAbility(CreatureAbility ability)
    {
        var creatures = await _creatureService.GetCreaturesByAbilityAsync(ability);
        return Ok(creatures);
    }

    /// <summary>
    /// Adds a new creature
    /// </summary>
    /// <param name="creature">The creature to add</param>
    /// <returns>The added creature with its ID</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TotoCreature>> AddCreature([FromBody] TotoCreature creature)
    {
        if (string.IsNullOrWhiteSpace(creature.Name))
        {
            return BadRequest("The creature name is required.");
        }

        var addedCreature = await _creatureService.AddCreatureAsync(creature);
        return CreatedAtAction(nameof(GetCreatureById), new { id = addedCreature.Id }, addedCreature);
    }

    /// <summary>
    /// Updates an existing creature
    /// </summary>
    /// <param name="id">The creature identifier</param>
    /// <param name="creature">The updated data</param>
    /// <returns>The result of the operation</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCreature(int id, [FromBody] TotoCreature creature)
    {
        var success = await _creatureService.UpdateCreatureAsync(id, creature);
        if (!success)
        {
            return NotFound($"Creature with ID {id} not found.");
        }
        return NoContent();
    }

    /// <summary>
    /// Deletes a creature
    /// </summary>
    /// <param name="id">The creature identifier</param>
    /// <returns>The result of the operation</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCreature(int id)
    {
        var success = await _creatureService.DeleteCreatureAsync(id);
        if (!success)
        {
            return NotFound($"Creature with ID {id} not found.");
        }
        return NoContent();
    }

    /// <summary>
    /// Calculates the total power of a set of creatures
    /// </summary>
    /// <param name="creatureIds">List of creature identifiers</param>
    /// <returns>Total power (sum of all powers)</returns>
    [HttpPost("total-power")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<int>> CalculateTotalPower([FromBody] IEnumerable<int> creatureIds)
    {
        var totalPower = await _creatureService.CalculateTotalPowerAsync(creatureIds);
        return Ok(new { TotalPower = totalPower });
    }
}

