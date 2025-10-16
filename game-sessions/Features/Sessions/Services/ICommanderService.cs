namespace game_sessions.Features.Sessions.Services;

using game_sessions.Features.Sessions.Models;

/// <summary>
/// Interface for the commander management service
/// SOLID Principles: Interface Segregation Principle (ISP) & Dependency Inversion Principle (DIP)
/// </summary>
public interface ITotoCommanderService
{
    /// <summary>
    /// Retrieves all commanders
    /// </summary>
    /// <returns>List of all commanders</returns>
    Task<IEnumerable<TotoCommander>> GetAllCommandersAsync();
    
    /// <summary>
    /// Retrieves a commander by its ID
    /// </summary>
    /// <param name="id">The commander identifier</param>
    /// <returns>The corresponding commander or null</returns>
    Task<TotoCommander?> GetCommanderByIdAsync(int id);
    
    /// <summary>
    /// Searches for commanders by name
    /// </summary>
    /// <param name="name">The name or partial name of the commander</param>
    /// <returns>List of matching commanders</returns>
    Task<IEnumerable<TotoCommander>> SearchCommandersByNameAsync(string name);
    
    /// <summary>
    /// Filters commanders by color identity
    /// </summary>
    /// <param name="colors">The color identity (can be multiple colors)</param>
    /// <returns>List of commanders with matching color identity</returns>
    Task<IEnumerable<TotoCommander>> GetCommandersByColorIdentityAsync(List<ManaColor> colors);
    
    /// <summary>
    /// Filters commanders by single color
    /// </summary>
    /// <param name="color">The mana color</param>
    /// <returns>List of commanders containing this color in their identity</returns>
    Task<IEnumerable<TotoCommander>> GetCommandersByColorAsync(ManaColor color);
    
    /// <summary>
    /// Filters commanders by type
    /// </summary>
    /// <param name="creatureType">The creature type (e.g., "Dragon", "Elf")</param>
    /// <returns>List of commanders of the specified type</returns>
    Task<IEnumerable<TotoCommander>> GetCommandersByTypeAsync(string creatureType);
    
    /// <summary>
    /// Filters commanders by minimum power
    /// </summary>
    /// <param name="minPower">The minimum power</param>
    /// <returns>List of commanders with at least this power</returns>
    Task<IEnumerable<TotoCommander>> GetCommandersByMinPowerAsync(int minPower);
    
    /// <summary>
    /// Filters commanders by minimum toughness
    /// </summary>
    /// <param name="minToughness">The minimum toughness</param>
    /// <returns>List of commanders with at least this toughness</returns>
    Task<IEnumerable<TotoCommander>> GetCommandersByMinToughnessAsync(int minToughness);
    
    /// <summary>
    /// Filters commanders with partner ability
    /// </summary>
    /// <returns>List of commanders with partner</returns>
    Task<IEnumerable<TotoCommander>> GetPartnerCommandersAsync();
    
    /// <summary>
    /// Filters commanders by ability
    /// </summary>
    /// <param name="ability">The ability to search for</param>
    /// <returns>List of commanders with this ability</returns>
    Task<IEnumerable<TotoCommander>> GetCommandersByAbilityAsync(CreatureAbility ability);
    
    /// <summary>
    /// Adds a new commander
    /// </summary>
    /// <param name="commander">The commander to add</param>
    /// <returns>The added commander with its ID</returns>
    Task<TotoCommander> AddCommanderAsync(TotoCommander commander);
    
    /// <summary>
    /// Updates an existing commander
    /// </summary>
    /// <param name="id">The commander identifier</param>
    /// <param name="commander">The updated data</param>
    /// <returns>True if the update succeeded, false otherwise</returns>
    Task<bool> UpdateCommanderAsync(int id, TotoCommander commander);
    
    /// <summary>
    /// Deletes a commander
    /// </summary>
    /// <param name="id">The commander identifier</param>
    /// <returns>True if the deletion succeeded, false otherwise</returns>
    Task<bool> DeleteCommanderAsync(int id);
    
    /// <summary>
    /// Calculates the total commander tax for a commander
    /// </summary>
    /// <param name="id">The commander identifier</param>
    /// <returns>The additional mana cost (2 per previous cast)</returns>
    Task<int> CalculateCommanderTaxAsync(int id);
    
    /// <summary>
    /// Records commander damage dealt to a player
    /// </summary>
    /// <param name="commanderId">The commander identifier</param>
    /// <param name="playerId">The target player identifier</param>
    /// <param name="damage">The amount of damage dealt</param>
    /// <returns>True if recorded successfully</returns>
    Task<bool> RecordCommanderDamageAsync(int commanderId, int playerId, int damage);
    
    /// <summary>
    /// Gets total commander damage dealt to a specific player
    /// </summary>
    /// <param name="commanderId">The commander identifier</param>
    /// <param name="playerId">The target player identifier</param>
    /// <returns>Total damage dealt</returns>
    Task<int> GetCommanderDamageToPlayerAsync(int commanderId, int playerId);
    
    /// <summary>
    /// Moves a commander to a different zone
    /// </summary>
    /// <param name="commanderId">The commander identifier</param>
    /// <param name="newZone">The destination zone</param>
    /// <returns>True if moved successfully</returns>
    Task<bool> MoveCommanderToZoneAsync(int commanderId, CommanderZone newZone);
}


