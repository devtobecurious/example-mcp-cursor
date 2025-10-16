namespace game_sessions.Features.Sessions.Models;

/// <summary>
/// Represents a spell card in Magic: The Gathering
/// SOLID Principle: Single Responsibility Principle (SRP)
/// </summary>
public class Spell
{
    /// <summary>
    /// Gets or sets the unique identifier of the spell
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Gets or sets the name of the spell
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the mana cost of the spell (e.g., "2UU", "1RG")
    /// </summary>
    public string ManaCost { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the converted mana cost (CMC)
    /// </summary>
    public int ConvertedManaCost { get; set; }
    
    /// <summary>
    /// Gets or sets the type of the spell (Instant, Sorcery, Enchantment, etc.)
    /// </summary>
    public SpellType Type { get; set; }
    
    /// <summary>
    /// Gets or sets the colors of the spell
    /// </summary>
    public List<ManaColor> Colors { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the oracle text (effect of the spell)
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
}

/// <summary>
/// Enumeration of spell types
/// </summary>
public enum SpellType
{
    /// <summary>Can be cast at any time you have priority</summary>
    Instant,
    /// <summary>Can only be cast during your main phase when the stack is empty</summary>
    Sorcery,
    /// <summary>Permanent that provides ongoing effects</summary>
    Enchantment,
    /// <summary>Permanent representing an item or device</summary>
    Artifact,
    /// <summary>Permanent representing a powerful ally</summary>
    Planeswalker,
    /// <summary>Permanent representing a creature</summary>
    Creature,
    /// <summary>Permanent that generates mana</summary>
    Land,
    /// <summary>Card with creature types that isn't a creature</summary>
    Tribal
}

/// <summary>
/// Enumeration of mana colors
/// </summary>
public enum ManaColor
{
    /// <summary>White mana (W)</summary>
    White,
    /// <summary>Blue mana (U)</summary>
    Blue,
    /// <summary>Black mana (B)</summary>
    Black,
    /// <summary>Red mana (R)</summary>
    Red,
    /// <summary>Green mana (G)</summary>
    Green,
    /// <summary>Colorless mana (C)</summary>
    Colorless
}

/// <summary>
/// Enumeration of card rarities
/// </summary>
public enum CardRarity
{
    /// <summary>Common rarity</summary>
    Common,
    /// <summary>Uncommon rarity</summary>
    Uncommon,
    /// <summary>Rare rarity</summary>
    Rare,
    /// <summary>Mythic rare rarity</summary>
    MythicRare,
    /// <summary>Special rarity (promotional, masterpiece, etc.)</summary>
    Special
}

