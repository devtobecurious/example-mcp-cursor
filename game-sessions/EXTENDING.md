# Guide d'extension - Ajout de nouveaux formats de jeu

Ce guide explique comment ajouter facilement un nouveau format de jeu Magic grâce à l'architecture SOLID mise en place.

## 🎯 Exemple : Ajouter le format "Brawl"

Le format **Brawl** est un format 1v1 avec des règles similaires au Commander mais avec seulement 2 joueurs et 25 points de vie.

### Étape 1 : Ajouter le type de jeu dans l'énumération

**Fichier** : `Features/Sessions/Models/GameType.cs`

```csharp
namespace game_sessions.Features.Sessions.Models;

/// <summary>
/// Énumération des types de jeux Magic possibles
/// </summary>
public enum GameType
{
    /// <summary>
    /// Duel : 2 joueurs, 20 points de vie
    /// </summary>
    Duel,
    
    /// <summary>
    /// Commander : 2-6 joueurs, 40 points de vie
    /// </summary>
    Commander,
    
    /// <summary>
    /// Brawl : 2 joueurs, 25 points de vie
    /// </summary>
    Brawl  // ← AJOUT ICI
}
```

### Étape 2 : Créer la classe de règles

**Nouveau fichier** : `Features/Sessions/Rules/BrawlRules.cs`

```csharp
namespace game_sessions.Features.Sessions.Rules;

/// <summary>
/// Règles spécifiques au format Brawl
/// Principe SOLID : Single Responsibility Principle (SRP)
/// </summary>
public class BrawlRules : IGameTypeRules
{
    public int MinPlayers => 2;
    public int MaxPlayers => 2;
    public int StartingLifePoints => 25;
    public string GameTypeName => "Brawl";

    public bool IsValidPlayerCount(int playerCount)
    {
        return playerCount == 2;
    }

    public string GetRulesDescription()
    {
        return $"Le format {GameTypeName} nécessite exactement {MinPlayers} joueurs avec {StartingLifePoints} points de vie chacun.";
    }
}
```

### Étape 3 : Enregistrer dans la factory

**Fichier** : `Features/Sessions/Factories/GameTypeRulesFactory.cs`

```csharp
public GameTypeRulesFactory()
{
    // Initialisation du cache des règles pour éviter de créer des instances à chaque appel
    _rulesCache = new Dictionary<GameType, IGameTypeRules>
    {
        { GameType.Duel, new DuelRules() },
        { GameType.Commander, new CommanderRules() },
        { GameType.Brawl, new BrawlRules() }  // ← AJOUT ICI
    };
}
```

### ✅ C'est tout !

Pas besoin de modifier :
- ❌ Les contrôleurs
- ❌ Les services
- ❌ Les modèles
- ❌ La configuration

### 🧪 Test du nouveau format

**Fichier** : `game-sessions-v2.http`

```http
### Créer une session Brawl (VALIDE - 2 joueurs)
POST {{baseUrl}}/api/sessions
Content-Type: application/json

{
  "gameType": 2,  // 2 = Brawl
  "playerIds": [1, 2]
}

### Créer une session Brawl (INVALIDE - 4 joueurs)
POST {{baseUrl}}/api/sessions
Content-Type: application/json

{
  "gameType": 2,
  "playerIds": [1, 2, 3, 4]
}
```

**Résultat attendu** :
- ✅ 2 joueurs → Session créée avec succès
- ❌ 4 joueurs → Erreur : "Le format Brawl nécessite exactement 2 joueurs avec 25 points de vie chacun."

---

## 🎮 Exemple 2 : Format "Two-Headed Giant"

Format multijoueur en équipes de 2 contre 2 (4 joueurs), 30 points de vie par équipe.

### Étape 1 : Ajouter dans GameType.cs

```csharp
/// <summary>
/// Two-Headed Giant : 4 joueurs (2v2), 30 points de vie par équipe
/// </summary>
TwoHeadedGiant
```

### Étape 2 : Créer TwoHeadedGiantRules.cs

```csharp
namespace game_sessions.Features.Sessions.Rules;

/// <summary>
/// Règles spécifiques au format Two-Headed Giant
/// </summary>
public class TwoHeadedGiantRules : IGameTypeRules
{
    public int MinPlayers => 4;
    public int MaxPlayers => 4;
    public int StartingLifePoints => 30;
    public string GameTypeName => "Two-Headed Giant";

    public bool IsValidPlayerCount(int playerCount)
    {
        return playerCount == 4;
    }

    public string GetRulesDescription()
    {
        return $"Le format {GameTypeName} nécessite exactement {MinPlayers} joueurs (2 équipes de 2) avec {StartingLifePoints} points de vie par équipe.";
    }
}
```

### Étape 3 : Enregistrer dans la factory

```csharp
{ GameType.TwoHeadedGiant, new TwoHeadedGiantRules() }
```

---

## 🏗️ Extension avancée : Règles personnalisées

Si vous avez besoin de règles plus complexes, vous pouvez enrichir l'interface.

### Exemple : Règles avec restrictions de deck

#### 1. Étendre l'interface (optionnel)

```csharp
public interface IGameTypeRules
{
    int MinPlayers { get; }
    int MaxPlayers { get; }
    int StartingLifePoints { get; }
    string GameTypeName { get; }
    
    // Nouvelles propriétés
    int MinDeckSize { get; }
    int MaxDeckSize { get; }
    bool RequiresCommander { get; }
    
    bool IsValidPlayerCount(int playerCount);
    string GetRulesDescription();
    
    // Nouvelle méthode
    bool IsValidDeckSize(int deckSize);
}
```

#### 2. Implémenter dans les règles existantes

```csharp
public class CommanderRules : IGameTypeRules
{
    public int MinPlayers => 2;
    public int MaxPlayers => 6;
    public int StartingLifePoints => 40;
    public string GameTypeName => "Commander";
    
    // Nouvelles propriétés
    public int MinDeckSize => 100;
    public int MaxDeckSize => 100;
    public bool RequiresCommander => true;

    public bool IsValidPlayerCount(int playerCount)
    {
        return playerCount >= MinPlayers && playerCount <= MaxPlayers;
    }
    
    public bool IsValidDeckSize(int deckSize)
    {
        return deckSize == 100;
    }

    public string GetRulesDescription()
    {
        return $"Le format {GameTypeName} nécessite entre {MinPlayers} et {MaxPlayers} joueurs avec {StartingLifePoints} points de vie chacun. Deck de {MinDeckSize} cartes avec un commandant.";
    }
}
```

#### 3. Utiliser dans le service

```csharp
public SessionCreationResult CreateSession(GameType gameType, List<int> playerIds, int deckSize)
{
    var rules = _rulesFactory.CreateRules(gameType);
    
    // Validation du nombre de joueurs
    if (!rules.IsValidPlayerCount(playerIds.Count))
    {
        return SessionCreationResult.Failure(rules.GetRulesDescription());
    }
    
    // Validation de la taille du deck
    if (!rules.IsValidDeckSize(deckSize))
    {
        return SessionCreationResult.Failure(
            $"Taille de deck invalide. Le format {rules.GameTypeName} nécessite exactement {rules.MinDeckSize} cartes."
        );
    }
    
    // ...
}
```

---

## 🧩 Extension avec de nouvelles fonctionnalités

### Exemple : Support des variantes

Si vous voulez ajouter des variantes comme "Emperor" ou "Planechase", vous pouvez :

#### 1. Créer une nouvelle abstraction

```csharp
public interface IGameVariant
{
    string Name { get; }
    string Description { get; }
    bool IsCompatibleWith(GameType gameType);
    void ApplyVariantRules(Session session);
}
```

#### 2. Implémenter les variantes

```csharp
public class PlaneChaseVariant : IGameVariant
{
    public string Name => "Planechase";
    public string Description => "Ajoute des cartes de plan au jeu";
    
    public bool IsCompatibleWith(GameType gameType)
    {
        // Compatible avec tous les formats
        return true;
    }
    
    public void ApplyVariantRules(Session session)
    {
        // Logique spécifique à la variante
    }
}
```

#### 3. Ajouter au modèle Session

```csharp
public class Session
{
    // ... propriétés existantes
    
    public IGameVariant? Variant { get; set; }
}
```

---

## 📊 Tableau récapitulatif des formats

| Format | Joueurs | Points de vie | Fichiers à créer/modifier |
|--------|---------|---------------|---------------------------|
| Duel | 2 | 20 | ✅ Déjà implémenté |
| Commander | 2-6 | 40 | ✅ Déjà implémenté |
| Brawl | 2 | 25 | GameType.cs, BrawlRules.cs, Factory |
| Two-Headed Giant | 4 | 30 | GameType.cs, TwoHeadedGiantRules.cs, Factory |
| Emperor | 6 | 20 | GameType.cs, EmperorRules.cs, Factory |
| Archenemy | 4+ | Variable | GameType.cs, ArchenemyRules.cs, Factory |

---

## ✨ Avantages de cette approche

### 1. Principe Open/Closed (OCP)
- ✅ Ouvert à l'extension : ajout facile de nouveaux formats
- ✅ Fermé à la modification : pas besoin de toucher au code existant

### 2. Pas de régression
- ✅ Les formats existants ne sont pas impactés
- ✅ Tests existants continuent de fonctionner

### 3. Maintenabilité
- ✅ Chaque format est isolé dans sa propre classe
- ✅ Facile à comprendre et à déboguer

### 4. Testabilité
- ✅ Chaque règle peut être testée indépendamment
- ✅ Facile de mocker les dépendances

---

## 🚀 Checklist pour ajouter un nouveau format

- [ ] Ajouter l'enum dans `GameType.cs`
- [ ] Créer la classe de règles implémentant `IGameTypeRules`
- [ ] Enregistrer dans `GameTypeRulesFactory`
- [ ] Ajouter des tests dans le fichier `.http`
- [ ] Mettre à jour la documentation (`README.md`)
- [ ] Tester les scénarios valides et invalides
- [ ] Vérifier la compilation : `dotnet build`
- [ ] (Optionnel) Ajouter des tests unitaires

---

## 🎓 Conclusion

Grâce à l'architecture SOLID mise en place, l'ajout d'un nouveau format de jeu se fait en **3 étapes simples** :

1. ➕ Ajouter dans l'enum
2. ➕ Créer la classe de règles
3. ➕ Enregistrer dans la factory

**Aucune modification du code existant nécessaire !** 🎉

C'est la puissance du **Open/Closed Principle** en action.

