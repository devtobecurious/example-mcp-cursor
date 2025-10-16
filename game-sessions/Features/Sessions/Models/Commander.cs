namespace game_sessions.Features.Sessions.Models;

/// <summary>
/// Represents a Commander card in Magic: The Gathering
/// SOLID Principle: Single Responsibility Principle (SRP)
/// A Commander is a legendary creature that serves as the commander of a deck
/// </summary>
public class TotoCommander
{
    /// <summary>
    /// Gets or sets the unique identifier of the commander
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Gets or sets the name of the commander
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the mana cost of the commander (e.g., "2UU", "1RG")
    /// </summary>
    public string ManaCost { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the converted mana cost (CMC)
    /// </summary>
    public int ConvertedManaCost { get; set; }
    
    /// <summary>
    /// Gets or sets the creature types (e.g., "Human Wizard", "Dragon", "Elf Warrior")
    /// </summary>
    public List<string> CreatureTypes { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the color identity of the commander (determines deck building restrictions)
    /// </summary>
    public List<ManaColor> ColorIdentity { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the actual colors of the commander
    /// </summary>
    public List<ManaColor> Colors { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the power of the commander
    /// </summary>
    public int Power { get; set; }
    
    /// <summary>
    /// Gets or sets the toughness of the commander
    /// </summary>
    public int Toughness { get; set; }
    
    /// <summary>
    /// Gets or sets the abilities of the commander (Flying, Trample, Haste, etc.)
    /// </summary>
    public List<CreatureAbility> Abilities { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the oracle text (effect of the commander)
    /// </summary>
    public string OracleText { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the flavor text (lore)
    /// </summary>
    public string? FlavorText { get; set; }
    
    /// <summary>
    /// Gets or sets the artist name
    /// </summary>
    public string? Artist { get; set; }
    
    /// <summary>
    /// Gets or sets the rarity of the card
    /// </summary>
    public CardRarity Rarity { get; set; }
    
    /// <summary>
    /// Gets or sets the set code (expansion origin)
    /// </summary>
    public string? SetCode { get; set; }
    
    /// <summary>
    /// Gets or sets whether the commander is a partner (can have two commanders)
    /// </summary>
    public bool IsPartner { get; set; }
    
    /// <summary>
    /// Gets or sets whether the commander has "Partner with" (specific partner)
    /// </summary>
    public string? PartnerWith { get; set; }
    
    /// <summary>
    /// Gets or sets the number of times this commander has been cast from command zone
    /// </summary>
    public int CommanderTaxCount { get; set; }
    
    /// <summary>
    /// Gets or sets the total commander damage dealt to each opponent (player ID -> damage)
    /// </summary>
    public Dictionary<int, int> CommanderDamage { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the current zone where the commander is (CommandZone, Battlefield, Graveyard, etc.)
    /// </summary>
    public CommanderZone CurrentZone { get; set; } = CommanderZone.CommandZone;
    
    /// <summary>
    /// Gets or sets the owner of the commander
    /// </summary>
    public int? OwnerId { get; set; }
}

/// <summary>
/// Zone enumeration specific to commanders
/// </summary>
public enum CommanderZone
{
    /// <summary>The command zone (default position)</summary>
    CommandZone,
    /// <summary>On the battlefield</summary>
    Battlefield,
    /// <summary>In the graveyard</summary>
    Graveyard,
    /// <summary>In exile</summary>
    Exile,
    /// <summary>In the library (deck)</summary>
    Library,
    /// <summary>In hand</summary>
    Hand
}


