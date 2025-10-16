namespace game_sessions.Features.Sessions.Services;

using game_sessions.Features.Sessions.Models;

/// <summary>
/// Creature management service
/// SOLID Principle: Single Responsibility Principle (SRP)
/// In-memory implementation for demonstration purposes
/// </summary>
public class TotoCreatureService : ITotoCreatureService
{
    private readonly List<TotoCreature> _creatures;
    private int _nextId;

    public TotoCreatureService()
    {
        _creatures = new List<TotoCreature>();
        _nextId = 1;
        
        // Initialize with sample creatures
        InitializeSampleCreatures();
    }

    public Task<IEnumerable<TotoCreature>> GetAllCreaturesAsync()
    {
        return Task.FromResult<IEnumerable<TotoCreature>>(_creatures);
    }

    public Task<TotoCreature?> GetCreatureByIdAsync(int id)
    {
        var creature = _creatures.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(creature);
    }

    public Task<IEnumerable<TotoCreature>> SearchCreaturesByNameAsync(string name)
    {
        var results = _creatures
            .Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return Task.FromResult<IEnumerable<TotoCreature>>(results);
    }

    public Task<IEnumerable<TotoCreature>> GetCreaturesByColorAsync(ManaColor color)
    {
        var results = _creatures
            .Where(c => c.Colors.Contains(color))
            .ToList();
        return Task.FromResult<IEnumerable<TotoCreature>>(results);
    }

    public Task<IEnumerable<TotoCreature>> GetCreaturesByTypeAsync(string creatureType)
    {
        var results = _creatures
            .Where(c => c.CreatureTypes.Any(t => 
                t.Equals(creatureType, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        return Task.FromResult<IEnumerable<TotoCreature>>(results);
    }

    public Task<IEnumerable<TotoCreature>> GetCreaturesByMinPowerAsync(int minPower)
    {
        var results = _creatures
            .Where(c => c.Power >= minPower)
            .ToList();
        return Task.FromResult<IEnumerable<TotoCreature>>(results);
    }

    public Task<IEnumerable<TotoCreature>> GetCreaturesByMinToughnessAsync(int minToughness)
    {
        var results = _creatures
            .Where(c => c.Toughness >= minToughness)
            .ToList();
        return Task.FromResult<IEnumerable<TotoCreature>>(results);
    }

    public Task<IEnumerable<TotoCreature>> GetLegendaryCreaturesAsync()
    {
        var results = _creatures
            .Where(c => c.IsLegendary)
            .ToList();
        return Task.FromResult<IEnumerable<TotoCreature>>(results);
    }

    public Task<IEnumerable<TotoCreature>> GetCreaturesByAbilityAsync(CreatureAbility ability)
    {
        var results = _creatures
            .Where(c => c.Abilities.Contains(ability))
            .ToList();
        return Task.FromResult<IEnumerable<TotoCreature>>(results);
    }

    public Task<TotoCreature> AddCreatureAsync(TotoCreature creature)
    {
        creature.Id = _nextId++;
        _creatures.Add(creature);
        return Task.FromResult(creature);
    }

    public Task<bool> UpdateCreatureAsync(int id, TotoCreature creature)
    {
        var existingCreature = _creatures.FirstOrDefault(c => c.Id == id);
        if (existingCreature == null)
        {
            return Task.FromResult(false);
        }

        existingCreature.Name = creature.Name;
        existingCreature.ManaCost = creature.ManaCost;
        existingCreature.ConvertedManaCost = creature.ConvertedManaCost;
        existingCreature.CreatureTypes = creature.CreatureTypes;
        existingCreature.Colors = creature.Colors;
        existingCreature.Power = creature.Power;
        existingCreature.Toughness = creature.Toughness;
        existingCreature.Abilities = creature.Abilities;
        existingCreature.OracleText = creature.OracleText;
        existingCreature.FlavorText = creature.FlavorText;
        existingCreature.Artist = creature.Artist;
        existingCreature.Rarity = creature.Rarity;
        existingCreature.SetCode = creature.SetCode;
        existingCreature.IsLegendary = creature.IsLegendary;
        existingCreature.HasSummingSickness = creature.HasSummingSickness;
        existingCreature.OwnerId = creature.OwnerId;

        return Task.FromResult(true);
    }

    public Task<bool> DeleteCreatureAsync(int id)
    {
        var creature = _creatures.FirstOrDefault(c => c.Id == id);
        if (creature == null)
        {
            return Task.FromResult(false);
        }

        _creatures.Remove(creature);
        return Task.FromResult(true);
    }

    public async Task<int> CalculateTotalPowerAsync(IEnumerable<int> creatureIds)
    {
        var totalPower = 0;
        foreach (var id in creatureIds)
        {
            var creature = await GetCreatureByIdAsync(id);
            if (creature != null)
            {
                totalPower += creature.Power;
            }
        }
        return totalPower;
    }

    /// <summary>
    /// Initializes sample creatures for demonstration
    /// </summary>
    private void InitializeSampleCreatures()
    {
        // Lightning Bolt Dragon
        _creatures.Add(new TotoCreature
        {
            Id = _nextId++,
            Name = "Shivan Dragon",
            ManaCost = "4RR",
            ConvertedManaCost = 6,
            CreatureTypes = new List<string> { "Dragon" },
            Colors = new List<ManaColor> { ManaColor.Red },
            Power = 5,
            Toughness = 5,
            Abilities = new List<CreatureAbility> { CreatureAbility.Flying },
            OracleText = "Flying. {R}: Shivan Dragon gets +1/+0 until end of turn.",
            FlavorText = "The undisputed master of the mountains of Shiv.",
            Rarity = CardRarity.Rare,
            SetCode = "M21",
            IsLegendary = false,
            HasSummingSickness = true
        });

        // Serra Angel
        _creatures.Add(new TotoCreature
        {
            Id = _nextId++,
            Name = "Serra Angel",
            ManaCost = "3WW",
            ConvertedManaCost = 5,
            CreatureTypes = new List<string> { "Angel" },
            Colors = new List<ManaColor> { ManaColor.White },
            Power = 4,
            Toughness = 4,
            Abilities = new List<CreatureAbility> { CreatureAbility.Flying, CreatureAbility.Vigilance },
            OracleText = "Flying, vigilance",
            FlavorText = "Born with wings of light and a sword of faith, this heavenly incarnation embodies both fury and purity.",
            Rarity = CardRarity.Uncommon,
            SetCode = "M21",
            IsLegendary = false,
            HasSummingSickness = true
        });

        // Llanowar Elves
        _creatures.Add(new TotoCreature
        {
            Id = _nextId++,
            Name = "Llanowar Elves",
            ManaCost = "G",
            ConvertedManaCost = 1,
            CreatureTypes = new List<string> { "Elf", "Druid" },
            Colors = new List<ManaColor> { ManaColor.Green },
            Power = 1,
            Toughness = 1,
            Abilities = new List<CreatureAbility>(),
            OracleText = "{T}: Add {G}.",
            FlavorText = "One bone broken for every twig snapped underfoot.",
            Rarity = CardRarity.Common,
            SetCode = "M21",
            IsLegendary = false,
            HasSummingSickness = true
        });

        // Nicol Bolas
        _creatures.Add(new TotoCreature
        {
            Id = _nextId++,
            Name = "Nicol Bolas, the Ravager",
            ManaCost = "1UBR",
            ConvertedManaCost = 4,
            CreatureTypes = new List<string> { "Elder", "Dragon" },
            Colors = new List<ManaColor> { ManaColor.Blue, ManaColor.Black, ManaColor.Red },
            Power = 4,
            Toughness = 4,
            Abilities = new List<CreatureAbility> { CreatureAbility.Flying },
            OracleText = "Flying. When Nicol Bolas, the Ravager enters the battlefield, each opponent discards a card.",
            Rarity = CardRarity.MythicRare,
            SetCode = "M19",
            IsLegendary = true,
            HasSummingSickness = true
        });

        // Tarmogoyf
        _creatures.Add(new TotoCreature
        {
            Id = _nextId++,
            Name = "Tarmogoyf",
            ManaCost = "1G",
            ConvertedManaCost = 2,
            CreatureTypes = new List<string> { "Lhurgoyf" },
            Colors = new List<ManaColor> { ManaColor.Green },
            Power = 0,
            Toughness = 1,
            Abilities = new List<CreatureAbility>(),
            OracleText = "Tarmogoyf's power is equal to the number of card types among cards in all graveyards and its toughness is equal to that number plus 1.",
            Rarity = CardRarity.MythicRare,
            SetCode = "MM3",
            IsLegendary = false,
            HasSummingSickness = true
        });
    }
}

