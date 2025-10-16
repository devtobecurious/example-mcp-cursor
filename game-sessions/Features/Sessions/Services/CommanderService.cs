namespace game_sessions.Features.Sessions.Services;

using game_sessions.Features.Sessions.Models;

/// <summary>
/// Commander management service
/// SOLID Principle: Single Responsibility Principle (SRP)
/// In-memory implementation for demonstration purposes
/// </summary>
public class TotoCommanderService : ITotoCommanderService
{
    private readonly List<TotoCommander> _commanders;
    private int _nextId;

    public TotoCommanderService()
    {
        _commanders = new List<TotoCommander>();
        _nextId = 1;
        
        // Initialize with sample commanders
        InitializeSampleCommanders();
    }

    public Task<IEnumerable<TotoCommander>> GetAllCommandersAsync()
    {
        return Task.FromResult<IEnumerable<TotoCommander>>(_commanders);
    }

    public Task<TotoCommander?> GetCommanderByIdAsync(int id)
    {
        var commander = _commanders.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(commander);
    }

    public Task<IEnumerable<TotoCommander>> SearchCommandersByNameAsync(string name)
    {
        var results = _commanders
            .Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return Task.FromResult<IEnumerable<TotoCommander>>(results);
    }

    public Task<IEnumerable<TotoCommander>> GetCommandersByColorIdentityAsync(List<ManaColor> colors)
    {
        var results = _commanders
            .Where(c => c.ColorIdentity.OrderBy(x => x).SequenceEqual(colors.OrderBy(x => x)))
            .ToList();
        return Task.FromResult<IEnumerable<TotoCommander>>(results);
    }

    public Task<IEnumerable<TotoCommander>> GetCommandersByColorAsync(ManaColor color)
    {
        var results = _commanders
            .Where(c => c.ColorIdentity.Contains(color))
            .ToList();
        return Task.FromResult<IEnumerable<TotoCommander>>(results);
    }

    public Task<IEnumerable<TotoCommander>> GetCommandersByTypeAsync(string creatureType)
    {
        var results = _commanders
            .Where(c => c.CreatureTypes.Any(t => 
                t.Equals(creatureType, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        return Task.FromResult<IEnumerable<TotoCommander>>(results);
    }

    public Task<IEnumerable<TotoCommander>> GetCommandersByMinPowerAsync(int minPower)
    {
        var results = _commanders
            .Where(c => c.Power >= minPower)
            .ToList();
        return Task.FromResult<IEnumerable<TotoCommander>>(results);
    }

    public Task<IEnumerable<TotoCommander>> GetCommandersByMinToughnessAsync(int minToughness)
    {
        var results = _commanders
            .Where(c => c.Toughness >= minToughness)
            .ToList();
        return Task.FromResult<IEnumerable<TotoCommander>>(results);
    }

    public Task<IEnumerable<TotoCommander>> GetPartnerCommandersAsync()
    {
        var results = _commanders
            .Where(c => c.IsPartner || !string.IsNullOrEmpty(c.PartnerWith))
            .ToList();
        return Task.FromResult<IEnumerable<TotoCommander>>(results);
    }

    public Task<IEnumerable<TotoCommander>> GetCommandersByAbilityAsync(CreatureAbility ability)
    {
        var results = _commanders
            .Where(c => c.Abilities.Contains(ability))
            .ToList();
        return Task.FromResult<IEnumerable<TotoCommander>>(results);
    }

    public Task<TotoCommander> AddCommanderAsync(TotoCommander commander)
    {
        commander.Id = _nextId++;
        _commanders.Add(commander);
        return Task.FromResult(commander);
    }

    public Task<bool> UpdateCommanderAsync(int id, TotoCommander commander)
    {
        var existingCommander = _commanders.FirstOrDefault(c => c.Id == id);
        if (existingCommander == null)
        {
            return Task.FromResult(false);
        }

        existingCommander.Name = commander.Name;
        existingCommander.ManaCost = commander.ManaCost;
        existingCommander.ConvertedManaCost = commander.ConvertedManaCost;
        existingCommander.CreatureTypes = commander.CreatureTypes;
        existingCommander.ColorIdentity = commander.ColorIdentity;
        existingCommander.Colors = commander.Colors;
        existingCommander.Power = commander.Power;
        existingCommander.Toughness = commander.Toughness;
        existingCommander.Abilities = commander.Abilities;
        existingCommander.OracleText = commander.OracleText;
        existingCommander.FlavorText = commander.FlavorText;
        existingCommander.Artist = commander.Artist;
        existingCommander.Rarity = commander.Rarity;
        existingCommander.SetCode = commander.SetCode;
        existingCommander.IsPartner = commander.IsPartner;
        existingCommander.PartnerWith = commander.PartnerWith;
        existingCommander.CommanderTaxCount = commander.CommanderTaxCount;
        existingCommander.CommanderDamage = commander.CommanderDamage;
        existingCommander.CurrentZone = commander.CurrentZone;
        existingCommander.OwnerId = commander.OwnerId;

        return Task.FromResult(true);
    }

    public Task<bool> DeleteCommanderAsync(int id)
    {
        var commander = _commanders.FirstOrDefault(c => c.Id == id);
        if (commander == null)
        {
            return Task.FromResult(false);
        }

        _commanders.Remove(commander);
        return Task.FromResult(true);
    }

    public async Task<int> CalculateCommanderTaxAsync(int id)
    {
        var commander = await GetCommanderByIdAsync(id);
        if (commander == null)
        {
            return 0;
        }

        // Commander tax is 2 additional mana for each time it was cast from command zone
        return commander.CommanderTaxCount * 2;
    }

    public async Task<bool> RecordCommanderDamageAsync(int commanderId, int playerId, int damage)
    {
        var commander = await GetCommanderByIdAsync(commanderId);
        if (commander == null)
        {
            return false;
        }

        if (commander.CommanderDamage.ContainsKey(playerId))
        {
            commander.CommanderDamage[playerId] += damage;
        }
        else
        {
            commander.CommanderDamage[playerId] = damage;
        }

        return true;
    }

    public async Task<int> GetCommanderDamageToPlayerAsync(int commanderId, int playerId)
    {
        var commander = await GetCommanderByIdAsync(commanderId);
        if (commander == null)
        {
            return 0;
        }

        return commander.CommanderDamage.GetValueOrDefault(playerId, 0);
    }

    public async Task<bool> MoveCommanderToZoneAsync(int commanderId, CommanderZone newZone)
    {
        var commander = await GetCommanderByIdAsync(commanderId);
        if (commander == null)
        {
            return false;
        }

        var oldZone = commander.CurrentZone;
        commander.CurrentZone = newZone;

        // If commander is being cast from command zone, increment tax counter
        if (oldZone == CommanderZone.CommandZone && newZone == CommanderZone.Battlefield)
        {
            commander.CommanderTaxCount++;
        }

        return true;
    }

    /// <summary>
    /// Initializes sample commanders for demonstration
    /// </summary>
    private void InitializeSampleCommanders()
    {
        // Atraxa, Praetors' Voice
        _commanders.Add(new TotoCommander
        {
            Id = _nextId++,
            Name = "Atraxa, Praetors' Voice",
            ManaCost = "GWUB",
            ConvertedManaCost = 4,
            CreatureTypes = new List<string> { "Phyrexian", "Angel", "Horror" },
            ColorIdentity = new List<ManaColor> { ManaColor.White, ManaColor.Blue, ManaColor.Black, ManaColor.Green },
            Colors = new List<ManaColor> { ManaColor.White, ManaColor.Blue, ManaColor.Black, ManaColor.Green },
            Power = 4,
            Toughness = 4,
            Abilities = new List<CreatureAbility> { CreatureAbility.Flying, CreatureAbility.Vigilance, CreatureAbility.Deathtouch, CreatureAbility.Lifelink },
            OracleText = "Flying, vigilance, deathtouch, lifelink. At the beginning of your end step, proliferate.",
            Rarity = CardRarity.MythicRare,
            SetCode = "C16",
            IsPartner = false,
            CommanderTaxCount = 0,
            CurrentZone = CommanderZone.CommandZone
        });

        // Muldrotha, the Gravetide
        _commanders.Add(new TotoCommander
        {
            Id = _nextId++,
            Name = "Muldrotha, the Gravetide",
            ManaCost = "3BUG",
            ConvertedManaCost = 6,
            CreatureTypes = new List<string> { "Elemental", "Avatar" },
            ColorIdentity = new List<ManaColor> { ManaColor.Blue, ManaColor.Black, ManaColor.Green },
            Colors = new List<ManaColor> { ManaColor.Blue, ManaColor.Black, ManaColor.Green },
            Power = 6,
            Toughness = 6,
            Abilities = new List<CreatureAbility>(),
            OracleText = "During each of your turns, you may play up to one permanent card of each permanent type from your graveyard.",
            Rarity = CardRarity.MythicRare,
            SetCode = "DOM",
            IsPartner = false,
            CommanderTaxCount = 0,
            CurrentZone = CommanderZone.CommandZone
        });

        // Thrasios, Triton Hero (Partner)
        _commanders.Add(new TotoCommander
        {
            Id = _nextId++,
            Name = "Thrasios, Triton Hero",
            ManaCost = "GU",
            ConvertedManaCost = 2,
            CreatureTypes = new List<string> { "Merfolk", "Wizard" },
            ColorIdentity = new List<ManaColor> { ManaColor.Green, ManaColor.Blue },
            Colors = new List<ManaColor> { ManaColor.Green, ManaColor.Blue },
            Power = 1,
            Toughness = 3,
            Abilities = new List<CreatureAbility>(),
            OracleText = "{4}: Scry 1, then reveal the top card of your library. If it's a land card, put it onto the battlefield tapped. Otherwise, draw a card. Partner",
            Rarity = CardRarity.Rare,
            SetCode = "C16",
            IsPartner = true,
            CommanderTaxCount = 0,
            CurrentZone = CommanderZone.CommandZone
        });

        // Edgar Markov
        _commanders.Add(new TotoCommander
        {
            Id = _nextId++,
            Name = "Edgar Markov",
            ManaCost = "3RWB",
            ConvertedManaCost = 6,
            CreatureTypes = new List<string> { "Vampire", "Knight" },
            ColorIdentity = new List<ManaColor> { ManaColor.Red, ManaColor.White, ManaColor.Black },
            Colors = new List<ManaColor> { ManaColor.Red, ManaColor.White, ManaColor.Black },
            Power = 4,
            Toughness = 4,
            Abilities = new List<CreatureAbility> { CreatureAbility.Haste },
            OracleText = "Eminence — Whenever you cast another Vampire spell, if Edgar Markov is in the command zone or on the battlefield, create a 1/1 black Vampire creature token. First strike. Whenever Edgar Markov attacks, put a +1/+1 counter on each Vampire you control.",
            Rarity = CardRarity.MythicRare,
            SetCode = "C17",
            IsPartner = false,
            CommanderTaxCount = 0,
            CurrentZone = CommanderZone.CommandZone
        });

        // Kenrith, the Returned King
        _commanders.Add(new TotoCommander
        {
            Id = _nextId++,
            Name = "Kenrith, the Returned King",
            ManaCost = "4W",
            ConvertedManaCost = 5,
            CreatureTypes = new List<string> { "Human", "Noble" },
            ColorIdentity = new List<ManaColor> { ManaColor.White, ManaColor.Blue, ManaColor.Black, ManaColor.Red, ManaColor.Green },
            Colors = new List<ManaColor> { ManaColor.White },
            Power = 5,
            Toughness = 5,
            Abilities = new List<CreatureAbility>(),
            OracleText = "{R}: All creatures gain trample and haste until end of turn. {1}{G}: Put a +1/+1 counter on target creature. {2}{W}: Target player gains 5 life. {3}{U}: Target player draws a card. {4}{B}: Put target creature card from a graveyard onto the battlefield under its owner's control.",
            Rarity = CardRarity.MythicRare,
            SetCode = "ELD",
            IsPartner = false,
            CommanderTaxCount = 0,
            CurrentZone = CommanderZone.CommandZone
        });

        // Tymna the Weaver (Partner)
        _commanders.Add(new TotoCommander
        {
            Id = _nextId++,
            Name = "Tymna the Weaver",
            ManaCost = "1WB",
            ConvertedManaCost = 3,
            CreatureTypes = new List<string> { "Human", "Cleric" },
            ColorIdentity = new List<ManaColor> { ManaColor.White, ManaColor.Black },
            Colors = new List<ManaColor> { ManaColor.White, ManaColor.Black },
            Power = 2,
            Toughness = 2,
            Abilities = new List<CreatureAbility> { CreatureAbility.Lifelink },
            OracleText = "Lifelink. At the beginning of your postcombat main phase, you may pay X life, where X is the number of opponents that were dealt combat damage this turn. If you do, draw X cards. Partner",
            Rarity = CardRarity.Rare,
            SetCode = "C16",
            IsPartner = true,
            CommanderTaxCount = 0,
            CurrentZone = CommanderZone.CommandZone
        });
    }
}


