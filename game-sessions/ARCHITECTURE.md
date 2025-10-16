# Architecture SOLID - Game Sessions API

## 📐 Vue d'ensemble

Cette application suit rigoureusement les 5 principes SOLID pour créer une architecture maintenable, testable et extensible.

## 🎯 Principes SOLID appliqués

### 1. Single Responsibility Principle (SRP)
> Une classe ne devrait avoir qu'une seule raison de changer

#### Application dans le projet :

**Models** - Chaque modèle a une responsabilité unique :
- `Player.cs` : Représente uniquement les données d'un joueur
- `Session.cs` : Représente uniquement les données d'une session
- `GameType.cs` : Énumère uniquement les types de jeux
- `SessionStatus.cs` : Énumère uniquement les statuts de session

**Rules** - Chaque classe de règles gère un seul format :
- `DuelRules.cs` : Règles spécifiques au format Duel
- `CommanderRules.cs` : Règles spécifiques au format Commander

**Services** - Chaque service a une responsabilité métier unique :
- `PlayerService.cs` : Gestion des joueurs uniquement
- `SessionService.cs` : Gestion des sessions uniquement

**Controllers** - Chaque contrôleur gère un domaine unique :
- `PlayersController.cs` : Points d'entrée HTTP pour les joueurs
- `SessionsController.cs` : Points d'entrée HTTP pour les sessions

---

### 2. Open/Closed Principle (OCP)
> Les entités logicielles doivent être ouvertes à l'extension, mais fermées à la modification

#### Application dans le projet :

**Pattern Strategy pour les règles de jeu** :
```csharp
// Interface fermée à la modification
public interface IGameTypeRules
{
    int MinPlayers { get; }
    int MaxPlayers { get; }
    bool IsValidPlayerCount(int playerCount);
}

// Ouvert à l'extension : ajout d'un nouveau format sans modifier l'existant
public class BrawlRules : IGameTypeRules 
{
    // Nouveau format sans toucher DuelRules ou CommanderRules
}
```

**Ajout d'un nouveau format** :
1. Ajouter l'enum : `GameType.Brawl`
2. Créer la classe : `BrawlRules : IGameTypeRules`
3. Enregistrer dans la factory : `{ GameType.Brawl, new BrawlRules() }`

✅ Aucune modification du code existant nécessaire !

**Factory Pattern** :
```csharp
public class GameTypeRulesFactory : IGameTypeRulesFactory
{
    // Extension par ajout dans le dictionnaire
    // Pas de modification des méthodes existantes
}
```

---

### 3. Liskov Substitution Principle (LSP)
> Les objets d'une classe dérivée doivent pouvoir remplacer les objets de la classe de base

#### Application dans le projet :

**Substitution des implémentations de IGameTypeRules** :
```csharp
// Ces deux implémentations sont parfaitement substituables
IGameTypeRules rules;

rules = new DuelRules();    // Peut être utilisé partout
rules = new CommanderRules(); // Peut remplacer DuelRules sans problème

// Le code client fonctionne avec n'importe quelle implémentation
bool isValid = rules.IsValidPlayerCount(4);
```

**Dans SessionService** :
```csharp
// Fonctionne avec n'importe quelle implémentation de IGameTypeRules
var rules = _rulesFactory.CreateRules(gameType);
if (!rules.IsValidPlayerCount(playerIds.Count))
{
    // La logique est identique quelle que soit l'implémentation
}
```

---

### 4. Interface Segregation Principle (ISP)
> Les clients ne devraient pas dépendre d'interfaces qu'ils n'utilisent pas

#### Application dans le projet :

**Interfaces ciblées et spécifiques** :

```csharp
// Interface minimale pour les règles de jeu
public interface IGameTypeRules
{
    int MinPlayers { get; }
    int MaxPlayers { get; }
    int StartingLifePoints { get; }
    string GameTypeName { get; }
    bool IsValidPlayerCount(int playerCount);
    string GetRulesDescription();
}

// Interface minimale pour la factory
public interface IGameTypeRulesFactory
{
    IGameTypeRules CreateRules(GameType gameType);
}

// Interface minimale pour les joueurs
public interface IPlayerService
{
    Player? GetRandomPlayer();
    Player CreatePlayer(Player player);
}

// Interface minimale pour les sessions
public interface ISessionService
{
    IEnumerable<Session> GetAllSessions();
    Session? GetSessionById(Guid id);
    SessionCreationResult CreateSession(GameType gameType, List<int> playerIds);
    bool StartSession(Guid sessionId);
    bool CompleteSession(Guid sessionId, int winnerId);
    bool CancelSession(Guid sessionId);
}
```

Chaque interface contient uniquement les méthodes nécessaires à son domaine, sans polluer avec des méthodes non pertinentes.

---

### 5. Dependency Inversion Principle (DIP)
> Dépendre des abstractions, pas des implémentations concrètes

#### Application dans le projet :

**Injection de dépendances partout** :

```csharp
// ❌ MAUVAIS : Dépendance directe à l'implémentation
public class SessionService
{
    private GameTypeRulesFactory _factory = new GameTypeRulesFactory();
}

// ✅ BON : Dépendance à l'abstraction
public class SessionService : ISessionService
{
    private readonly IGameTypeRulesFactory _rulesFactory;
    private readonly IPlayerService _playerService;

    public SessionService(IGameTypeRulesFactory rulesFactory, IPlayerService playerService)
    {
        _rulesFactory = rulesFactory;
        _playerService = playerService;
    }
}
```

**Dans les contrôleurs** :
```csharp
public class SessionsController : ControllerBase
{
    private readonly ISessionService _sessionService; // Abstraction, pas implémentation

    public SessionsController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }
}
```

**Configuration de l'injection de dépendances** :
```csharp
// Program.cs
builder.Services.AddSingleton<IPlayerService, PlayerService>();
builder.Services.AddSingleton<IGameTypeRulesFactory, GameTypeRulesFactory>();
builder.Services.AddSingleton<ISessionService, SessionService>();
```

---

## 🏗️ Patterns de conception utilisés

### 1. Strategy Pattern
**Problème** : Besoin d'algorithmes interchangeables pour les règles de jeu  
**Solution** : Interface `IGameTypeRules` avec implémentations `DuelRules` et `CommanderRules`

```
┌─────────────────────┐
│  IGameTypeRules     │
└──────────┬──────────┘
           │
    ┌──────┴──────┐
    │             │
┌───▼────┐  ┌────▼─────┐
│ Duel   │  │Commander │
│ Rules  │  │  Rules   │
└────────┘  └──────────┘
```

### 2. Factory Pattern
**Problème** : Création d'objets complexes  
**Solution** : `GameTypeRulesFactory` crée les bonnes règles selon le type

```
┌──────────────────────┐
│ GameTypeRulesFactory │
└──────────┬───────────┘
           │ creates
           ▼
    IGameTypeRules
```

### 3. Repository Pattern
**Problème** : Accès aux données  
**Solution** : Services qui encapsulent la logique d'accès aux données

### 4. Dependency Injection Pattern
**Problème** : Couplage fort entre classes  
**Solution** : Injection des dépendances via constructeur

### 5. Result Pattern
**Problème** : Gestion des erreurs métier  
**Solution** : `SessionCreationResult` qui encapsule succès/échec avec messages

```csharp
public class SessionCreationResult
{
    public bool IsSuccess { get; set; }
    public Session? Session { get; set; }
    public List<string> Errors { get; set; }
}
```

---

## 📊 Diagramme de dépendances

```
┌──────────────────────────────────────────────────┐
│                  Controllers                      │
│  ┌────────────────┐      ┌──────────────────┐   │
│  │ SessionsCtrl   │      │  PlayersCtrl     │   │
│  └───────┬────────┘      └────────┬─────────┘   │
└──────────┼──────────────────────────┼────────────┘
           │                          │
           ▼ depends on               ▼ depends on
┌──────────────────────────────────────────────────┐
│                   Services                        │
│  ┌────────────────┐      ┌──────────────────┐   │
│  │ ISessionService│      │ IPlayerService   │   │
│  └───────┬────────┘      └──────────────────┘   │
└──────────┼───────────────────────────────────────┘
           │ depends on
           ▼
┌──────────────────────────┐
│        Factories          │
│  ┌────────────────────┐  │
│  │IGameTypeRulesFactory│  │
│  └───────┬────────────┘  │
└──────────┼────────────────┘
           │ creates
           ▼
┌──────────────────────────┐
│         Rules             │
│  ┌───────────────┐       │
│  │ IGameTypeRules│       │
│  └───────┬───────┘       │
│      ┌───┴───┐           │
│  ┌───▼────┐ ┌▼────────┐ │
│  │ Duel   │ │Commander│ │
│  │ Rules  │ │  Rules  │ │
│  └────────┘ └─────────┘ │
└──────────────────────────┘
```

---

## ✨ Avantages de cette architecture

### 1. Testabilité
- Toutes les dépendances sont injectées
- Facile de mocker les interfaces pour les tests unitaires
- Chaque classe a une responsabilité unique, donc tests ciblés

### 2. Maintenabilité
- Code organisé et structuré
- Facile à comprendre grâce à la séparation des responsabilités
- Documentation intégrée avec XML comments

### 3. Extensibilité
- Ajout de nouveaux formats de jeu sans modifier le code existant
- Ajout de nouvelles fonctionnalités par extension
- Pas de risque de régression

### 4. Réutilisabilité
- Les règles de jeu peuvent être utilisées indépendamment
- Les services sont découplés et réutilisables
- Les interfaces permettent des implémentations alternatives

### 5. Découplage
- Les modules sont indépendants
- Changement d'implémentation sans impact sur les autres modules
- Dépendances gérées par l'IoC container

---

## 🧪 Tests possibles

### Tests unitaires
```csharp
[Fact]
public void DuelRules_Should_Require_Exactly_Two_Players()
{
    // Arrange
    var rules = new DuelRules();
    
    // Act
    var result = rules.IsValidPlayerCount(2);
    
    // Assert
    Assert.True(result);
}

[Fact]
public void SessionService_Should_Reject_Invalid_Player_Count()
{
    // Arrange
    var factory = new GameTypeRulesFactory();
    var playerService = new Mock<IPlayerService>();
    var service = new SessionService(factory, playerService.Object);
    
    // Act
    var result = service.CreateSession(GameType.Duel, new List<int> { 1, 2, 3 });
    
    // Assert
    Assert.False(result.IsSuccess);
}
```

---

## 🚀 Évolutions futures

### Ajout facile de nouvelles fonctionnalités

**Nouveau format : Brawl** (1v1 avec deck Commander)
1. Ajouter `GameType.Brawl`
2. Créer `BrawlRules : IGameTypeRules`
3. Enregistrer dans `GameTypeRulesFactory`

**Système de tournois**
1. Créer `ITournamentService`
2. Implémenter `TournamentService`
3. Créer `TournamentController`
4. Réutiliser `ISessionService` existant

**Persistance en base de données**
1. Créer `ISessionRepository`
2. Implémenter `SessionRepository`
3. Injecter dans `SessionService`
4. Aucun changement dans les contrôleurs !

---

## 📝 Conclusion

Cette architecture SOLID garantit :
- ✅ Code propre et maintenable
- ✅ Facilité de test
- ✅ Extensibilité sans modification
- ✅ Découplage des composants
- ✅ Réutilisabilité maximale

Chaque principe SOLID est appliqué de manière pragmatique pour créer une base solide et évolutive.

