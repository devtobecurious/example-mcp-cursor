namespace game_sessions.Features.Sessions.Services;

using game_sessions.Features.Sessions.Models;

/// <summary>
/// Interface for the creature management service
/// SOLID Principles: Interface Segregation Principle (ISP) & Dependency Inversion Principle (DIP)
/// </summary>
public interface ITotoCreatureService
{
    /// <summary>
    /// Retrieves all creatures
    /// </summary>
    /// <returns>List of all creatures</returns>
    Task<IEnumerable<TotoCreature>> GetAllCreaturesAsync();
    
    /// <summary>
    /// Retrieves a creature by its ID
    /// </summary>
    /// <param name="id">The creature identifier</param>
    /// <returns>The corresponding creature or null</returns>
    Task<TotoCreature?> GetCreatureByIdAsync(int id);
    
    /// <summary>
    /// Searches for creatures by name
    /// </summary>
    /// <param name="name">The name or partial name of the creature</param>
    /// <returns>List of matching creatures</returns>
    Task<IEnumerable<TotoCreature>> SearchCreaturesByNameAsync(string name);
    
    /// <summary>
    /// Filters creatures by color
    /// </summary>
    /// <param name="color">The mana color</param>
    /// <returns>List of creatures of the specified color</returns>
    Task<IEnumerable<TotoCreature>> GetCreaturesByColorAsync(ManaColor color);
    
    /// <summary>
    /// Filters creatures by type
    /// </summary>
    /// <param name="creatureType">The creature type (e.g., "Dragon", "Elf")</param>
    /// <returns>List of creatures of the specified type</returns>
    Task<IEnumerable<TotoCreature>> GetCreaturesByTypeAsync(string creatureType);
    
    /// <summary>
    /// Filters creatures by minimum power
    /// </summary>
    /// <param name="minPower">The minimum power</param>
    /// <returns>List of creatures with at least this power</returns>
    Task<IEnumerable<TotoCreature>> GetCreaturesByMinPowerAsync(int minPower);
    
    /// <summary>
    /// Filters creatures by minimum toughness
    /// </summary>
    /// <param name="minToughness">The minimum toughness</param>
    /// <returns>List of creatures with at least this toughness</returns>
    Task<IEnumerable<TotoCreature>> GetCreaturesByMinToughnessAsync(int minToughness);
    
    /// <summary>
    /// Filters legendary creatures
    /// </summary>
    /// <returns>List of legendary creatures</returns>
    Task<IEnumerable<TotoCreature>> GetLegendaryCreaturesAsync();
    
    /// <summary>
    /// Filters creatures by ability
    /// </summary>
    /// <param name="ability">The ability to search for</param>
    /// <returns>List of creatures with this ability</returns>
    Task<IEnumerable<TotoCreature>> GetCreaturesByAbilityAsync(CreatureAbility ability);
    
    /// <summary>
    /// Adds a new creature
    /// </summary>
    /// <param name="creature">The creature to add</param>
    /// <returns>The added creature with its ID</returns>
    Task<TotoCreature> AddCreatureAsync(TotoCreature creature);
    
    /// <summary>
    /// Updates an existing creature
    /// </summary>
    /// <param name="id">The creature identifier</param>
    /// <param name="creature">The updated data</param>
    /// <returns>True if the update succeeded, false otherwise</returns>
    Task<bool> UpdateCreatureAsync(int id, TotoCreature creature);
    
    /// <summary>
    /// Deletes a creature
    /// </summary>
    /// <param name="id">The creature identifier</param>
    /// <returns>True if the deletion succeeded, false otherwise</returns>
    Task<bool> DeleteCreatureAsync(int id);
    
    /// <summary>
    /// Calculates the total power of a set of creatures
    /// </summary>
    /// <param name="creatureIds">List of creature identifiers</param>
    /// <returns>Total power (sum of all powers)</returns>
    Task<int> CalculateTotalPowerAsync(IEnumerable<int> creatureIds);
}

