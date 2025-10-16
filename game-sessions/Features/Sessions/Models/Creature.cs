namespace game_sessions.Features.Sessions.Models;

/// <summary>
/// Represents a creature card in Magic: The Gathering
/// SOLID Principle: Single Responsibility Principle (SRP)
/// A creature is a specific type of permanent card
/// </summary>
public class TotoCreature
{
    /// <summary>
    /// Gets or sets the unique identifier of the creature
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Gets or sets the name of the creature
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the mana cost of the creature (e.g., "2UU", "1RG")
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
    /// Gets or sets the colors of the creature
    /// </summary>
    public List<ManaColor> Colors { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the power of the creature
    /// </summary>
    public int Power { get; set; }
    
    /// <summary>
    /// Gets or sets the toughness of the creature
    /// </summary>
    public int Toughness { get; set; }
    
    /// <summary>
    /// Gets or sets the abilities of the creature (Flying, Trample, Haste, etc.)
    /// </summary>
    public List<CreatureAbility> Abilities { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the oracle text (effect of the creature)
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
    /// Gets or sets whether the creature is legendary
    /// </summary>
    public bool IsLegendary { get; set; }
    
    /// <summary>
    /// Gets or sets whether the creature has summoning sickness
    /// </summary>
    public bool HasSummingSickness { get; set; }
    
    /// <summary>
    /// Gets or sets the owner of the creature
    /// </summary>
    public int? OwnerId { get; set; }
}

/// <summary>
/// Creature ability enumeration
/// </summary>
public enum CreatureAbility
{
    /// <summary>This creature can only be blocked by creatures with flying or reach</summary>
    Flying,
    /// <summary>Excess damage dealt by this creature to a blocker is dealt to the defending player</summary>
    Trample,
    /// <summary>This creature can attack and tap the turn it enters the battlefield</summary>
    Haste,
    /// <summary>Attacking doesn't cause this creature to tap</summary>
    Vigilance,
    /// <summary>This creature deals combat damage before creatures without first strike</summary>
    FirstStrike,
    /// <summary>This creature deals both first-strike and regular combat damage</summary>
    DoubleStrike,
    /// <summary>Any amount of damage this creature deals to another creature is enough to destroy it</summary>
    Deathtouch,
    /// <summary>Damage dealt by this creature also causes you to gain that much life</summary>
    Lifelink,
    /// <summary>This creature can block creatures with flying</summary>
    Reach,
    /// <summary>This creature can't attack</summary>
    Defender,
    /// <summary>This creature can't be the target of spells or abilities your opponents control</summary>
    Hexproof,
    /// <summary>This creature can't be destroyed by damage or by effects that say "destroy"</summary>
    Indestructible,
    /// <summary>This creature can't be blocked except by two or more creatures</summary>
    Menace,
    /// <summary>This creature can be cast at instant speed</summary>
    Flash,
    /// <summary>This creature has protection from a specified quality</summary>
    Protection,
    /// <summary>This creature can regenerate when destroyed</summary>
    Regenerate,
    /// <summary>This creature can't be the target of spells or abilities</summary>
    Shroud,
    /// <summary>This creature can't be blocked except by artifact creatures and/or black creatures</summary>
    Fear,
    /// <summary>This creature can't be blocked except by artifact creatures and/or creatures that share a color with it</summary>
    Intimidate,
    /// <summary>Whenever you cast a noncreature spell, this creature gets +1/+1 until end of turn</summary>
    Prowess,
    /// <summary>Whenever this creature becomes the target of a spell or ability an opponent controls, counter it unless that player pays an amount of mana</summary>
    Ward
}

