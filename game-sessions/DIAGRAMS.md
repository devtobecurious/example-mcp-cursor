# 📐 Diagrammes d'architecture

Ce document présente des diagrammes visuels pour comprendre l'architecture du projet.

---

## 🏗️ Architecture globale (Layers)

```
┌─────────────────────────────────────────────────────────────┐
│                      PRESENTATION LAYER                      │
│  ┌────────────────────────────────────────────────────────┐ │
│  │              HTTP/REST Controllers                      │ │
│  │  • SessionsController                                   │ │
│  │  • PlayersController                                    │ │
│  └──────────────────────┬─────────────────────────────────┘ │
└─────────────────────────┼───────────────────────────────────┘
                          │ depends on (DIP)
┌─────────────────────────▼───────────────────────────────────┐
│                      BUSINESS LOGIC LAYER                    │
│  ┌────────────────────────────────────────────────────────┐ │
│  │                 Service Interfaces                      │ │
│  │  • ISessionService                                      │ │
│  │  • IPlayerService                                       │ │
│  │  • IGameTypeRulesFactory                                │ │
│  └──────────────────────┬─────────────────────────────────┘ │
│                         │                                    │
│  ┌──────────────────────▼─────────────────────────────────┐ │
│  │              Service Implementations                    │ │
│  │  • SessionService (validation métier)                   │ │
│  │  • PlayerService                                        │ │
│  │  • GameTypeRulesFactory                                 │ │
│  └──────────────────────┬─────────────────────────────────┘ │
└─────────────────────────┼───────────────────────────────────┘
                          │ uses
┌─────────────────────────▼───────────────────────────────────┐
│                      DOMAIN LOGIC LAYER                      │
│  ┌────────────────────────────────────────────────────────┐ │
│  │                  Rules (Strategy)                       │ │
│  │  • IGameTypeRules                                       │ │
│  │  • DuelRules                                            │ │
│  │  • CommanderRules                                       │ │
│  └────────────────────────────────────────────────────────┘ │
│  ┌────────────────────────────────────────────────────────┐ │
│  │                     Models                              │ │
│  │  • Session                                              │ │
│  │  • Player                                               │ │
│  │  • GameType                                             │ │
│  └────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

---

## 🔄 Flux de création d'une session

```
┌────────┐      POST /api/sessions       ┌───────────────────┐
│        │  ─────────────────────────────> │                   │
│ Client │   { gameType: 0,               │ SessionsController│
│        │     playerIds: [1,2] }         │                   │
└────────┘                                └──────────┬────────┘
    ▲                                                │
    │                                                │
    │                                         CreateSession()
    │                                                │
    │                                                ▼
    │                                     ┌─────────────────────┐
    │                                     │                     │
    │                                     │  ISessionService    │
    │                                     │                     │
    │                                     └──────────┬──────────┘
    │                                                │
    │                                      CreateSession(gameType, playerIds)
    │                                                │
    │                                                ▼
    │                                     ┌─────────────────────┐
    │              ┌──────────────────────┤  SessionService     │
    │              │                      └──────────┬──────────┘
    │              │                                 │
    │              │                        1. Récupère les règles
    │              │                                 │
    │              │                                 ▼
    │              │                      ┌─────────────────────┐
    │              │                      │ GameTypeRulesFactory│
    │              │                      └──────────┬──────────┘
    │              │                                 │
    │              │                     CreateRules(gameType)
    │              │                                 │
    │              │                                 ▼
    │              │                      ┌─────────────────────┐
    │              │       ┌──────────────┤  IGameTypeRules     │
    │              │       │              └─────────────────────┘
    │              │       │                       │
    │              │       │            ┌──────────┴──────────┐
    │              │       │            ▼                     ▼
    │              │       │    ┌─────────────┐      ┌─────────────┐
    │              │       │    │ DuelRules   │      │CommanderRules│
    │              │       │    └─────────────┘      └─────────────┘
    │              │       │
    │              │       └─── 2. Valide le nombre de joueurs
    │              │                     │
    │              │             IsValidPlayerCount(2)
    │              │                     │
    │              │             ┌───────▼────────┐
    │              │             │  Validation    │
    │              │             │   ✅ OK        │
    │              │             └───────┬────────┘
    │              │                     │
    │              └──── 3. Crée la session
    │                                    │
    │                          new Session { ... }
    │                                    │
    │                                    ▼
    │                         ┌─────────────────────┐
    │                         │ SessionCreationResult│
    │                         │  IsSuccess: true    │
    │  ◄──────────────────────│  Session: {...}     │
    │  201 Created            └─────────────────────┘
    │
    ▼
┌────────┐
│ Client │
│receives│
│Session │
└────────┘
```

---

## 🎯 Pattern Strategy - Règles de jeu

```
                    ┌──────────────────────────┐
                    │   IGameTypeRules         │
                    │  (Strategy Interface)    │
                    ├──────────────────────────┤
                    │ + MinPlayers             │
                    │ + MaxPlayers             │
                    │ + StartingLifePoints     │
                    │ + GameTypeName           │
                    │ + IsValidPlayerCount()   │
                    │ + GetRulesDescription()  │
                    └───────────┬──────────────┘
                                │
                     implements │
                ┌───────────────┴────────────────┐
                │                                │
                ▼                                ▼
    ┌─────────────────────┐        ┌─────────────────────┐
    │    DuelRules        │        │  CommanderRules     │
    │  (Concrete Strategy)│        │ (Concrete Strategy) │
    ├─────────────────────┤        ├─────────────────────┤
    │ MinPlayers = 2      │        │ MinPlayers = 2      │
    │ MaxPlayers = 2      │        │ MaxPlayers = 6      │
    │ LifePoints = 20     │        │ LifePoints = 40     │
    │ Name = "Duel"       │        │ Name = "Commander"  │
    └─────────────────────┘        └─────────────────────┘

                Utilisés par
                     │
                     ▼
         ┌─────────────────────────┐
         │  GameTypeRulesFactory   │
         │     (Context)           │
         ├─────────────────────────┤
         │ + CreateRules(GameType) │
         │                         │
         │ Returns: IGameTypeRules │
         └─────────────────────────┘
```

### Avantage du pattern Strategy
- ✅ Ajout de nouveaux algorithmes (règles) sans modifier le code existant
- ✅ Choix dynamique de l'algorithme à l'exécution
- ✅ Respect du Open/Closed Principle

---

## 🏭 Pattern Factory

```
         ┌───────────────────┐
         │    GameType       │
         │    (Enum)         │
         ├───────────────────┤
         │ • Duel = 0        │
         │ • Commander = 1   │
         └─────────┬─────────┘
                   │
            input  │
                   ▼
    ┌──────────────────────────────────┐
    │   IGameTypeRulesFactory          │
    │       (Factory Interface)        │
    ├──────────────────────────────────┤
    │ + CreateRules(GameType): Rules   │
    └────────────────┬─────────────────┘
                     │
             implements
                     │
                     ▼
    ┌──────────────────────────────────┐
    │   GameTypeRulesFactory           │
    │    (Concrete Factory)            │
    ├──────────────────────────────────┤
    │ - Dictionary<GameType, Rules>    │
    │                                  │
    │ + CreateRules(gameType)          │
    │   {                              │
    │     return _cache[gameType];     │
    │   }                              │
    └────────────────┬─────────────────┘
                     │
              creates │
                     ▼
         ┌───────────────────────┐
         │   IGameTypeRules      │
         │   (Product)           │
         └───────────────────────┘
              ▲           ▲
              │           │
      ┌───────┘           └────────┐
      │                            │
┌─────┴──────┐            ┌────────┴────┐
│ DuelRules  │            │ CommanderRules│
└────────────┘            └──────────────┘
```

---

## 💉 Injection de dépendances (DIP)

```
┌────────────────────────────────────────────────────────────┐
│                        Program.cs                          │
│                    (IoC Container)                         │
├────────────────────────────────────────────────────────────┤
│                                                            │
│  builder.Services.AddSingleton<                            │
│      IPlayerService,           PlayerService>();           │
│                                                            │
│  builder.Services.AddSingleton<                            │
│      IGameTypeRulesFactory,    GameTypeRulesFactory>();    │
│                                                            │
│  builder.Services.AddSingleton<                            │
│      ISessionService,          SessionService>();          │
│                                                            │
└────────────┬───────────────────────────────┬───────────────┘
             │                               │
             │ injects                       │ injects
             ▼                               ▼
┌────────────────────────┐    ┌─────────────────────────────┐
│  SessionsController    │    │    SessionService           │
├────────────────────────┤    ├─────────────────────────────┤
│ - ISessionService      │    │ - IGameTypeRulesFactory     │
│                        │    │ - IPlayerService            │
│ Constructor(           │    │                             │
│   ISessionService)     │    │ Constructor(                │
│ {                      │    │   IGameTypeRulesFactory,    │
│   _service = service;  │    │   IPlayerService)           │
│ }                      │    │ { ... }                     │
└────────────────────────┘    └─────────────────────────────┘

         Principe : Dépendre des ABSTRACTIONS, pas des IMPLÉMENTATIONS
```

---

## 📊 Diagramme de classes simplifié

```
┌─────────────────────┐
│   GameType (enum)   │
├─────────────────────┤
│ Duel                │
│ Commander           │
└─────────────────────┘

┌─────────────────────┐         ┌──────────────────────┐
│   Session           │         │     Player           │
├─────────────────────┤         ├──────────────────────┤
│ - Id: Guid          │  *    1 │ - Id: int            │
│ - GameType          │◄────────┤ - Name: string       │
│ - Players: List     │         │ - Email: string      │
│ - Winner: Player?   │         │ - PasswordHash       │
│ - CreatedAt         │         └──────────────────────┘
│ - CompletedAt?      │
│ - Status            │
└─────────────────────┘

┌──────────────────────────┐
│  IGameTypeRules          │◄──────────┐
├──────────────────────────┤           │
│ + MinPlayers             │           │
│ + MaxPlayers             │           │
│ + StartingLifePoints     │           │
│ + IsValidPlayerCount()   │           │
└────────────┬─────────────┘           │
             │                         │
     ┌───────┴────────┐                │
     │                │                │
     ▼                ▼                │
┌────────┐      ┌────────────┐        │
│Duel    │      │Commander   │        │
│Rules   │      │Rules       │        │
└────────┘      └────────────┘        │
                                      │
┌──────────────────────────┐          │
│ IGameTypeRulesFactory    │          │
├──────────────────────────┤          │
│ + CreateRules(GameType)  │──────────┘
└────────────┬─────────────┘
             │
             │ implements
             ▼
┌──────────────────────────┐
│ GameTypeRulesFactory     │
├──────────────────────────┤
│ - _rulesCache            │
│ + CreateRules()          │
└──────────────────────────┘

┌──────────────────────────┐          ┌──────────────────────┐
│  ISessionService         │          │  IPlayerService      │
├──────────────────────────┤          ├──────────────────────┤
│ + GetAllSessions()       │          │ + GetRandomPlayer()  │
│ + GetSessionById()       │          │ + CreatePlayer()     │
│ + CreateSession()        │          └──────────┬───────────┘
│ + StartSession()         │                     │
│ + CompleteSession()      │                     │ implements
│ + CancelSession()        │                     ▼
└────────────┬─────────────┘          ┌──────────────────────┐
             │ implements              │  PlayerService       │
             ▼                         └──────────────────────┘
┌──────────────────────────┐
│  SessionService          │
├──────────────────────────┤
│ - IGameTypeRulesFactory  │
│ - IPlayerService         │
│ + CreateSession()        │
│   • Valide règles        │
│   • Crée session         │
└──────────────────────────┘
```

---

## 🔁 Diagramme d'état - Session

```
                  ┌─────────────┐
                  │   Created   │ (État initial)
                  └──────┬──────┘
                         │
                         │ POST /api/sessions/{id}/start
                         │
                         ▼
                  ┌─────────────┐
             ┌────┤ InProgress  │
             │    └──────┬──────┘
             │           │
             │           │ POST /api/sessions/{id}/complete
             │           │ { winnerId: X }
             │           │
             │           ▼
             │    ┌─────────────┐
             │    │  Completed  │ (État final)
             │    └─────────────┘
             │
             │ POST /api/sessions/{id}/cancel
             │
             ▼
      ┌─────────────┐
      │  Cancelled  │ (État final)
      └─────────────┘
```

### Transitions valides
- Created → InProgress ✅
- Created → Cancelled ✅
- InProgress → Completed ✅
- InProgress → Cancelled ✅

### Transitions invalides
- Completed → * ❌ (état terminal)
- Cancelled → * ❌ (état terminal)

---

## 🎨 Diagramme de séquence - Validation

```
Client  Controller   Service   Factory   Rules
  │         │          │         │         │
  │  POST   │          │         │         │
  ├────────>│          │         │         │
  │         │ Create   │         │         │
  │         ├─────────>│         │         │
  │         │          │ Create  │         │
  │         │          ├────────>│         │
  │         │          │         │ new     │
  │         │          │         ├────────>│
  │         │          │         │ Rules   │
  │         │          │         │<────────┤
  │         │          │<────────┤         │
  │         │          │                   │
  │         │          │ IsValidPlayerCount│
  │         │          ├──────────────────>│
  │         │          │                   │
  │         │          │      true/false   │
  │         │          │<──────────────────┤
  │         │          │                   │
  │         │          ├─── Si invalide   │
  │         │          │    return Error  │
  │         │<─────────┤                  │
  │<────────┤          │                  │
  │ 400 Bad │          │                  │
  │ Request │          │                  │
  │         │          │                  │
  │         │          ├─── Si valide     │
  │         │          │    create Session│
  │         │<─────────┤                  │
  │<────────┤          │                  │
  │ 201     │          │                  │
  │ Created │          │                  │
```

---

## 🧩 Extensibilité - Ajout d'un nouveau format

```
Étape 1 : Ajouter enum
┌─────────────────────┐
│   GameType (enum)   │
├─────────────────────┤
│ Duel                │
│ Commander           │
│ Brawl            ⬅ NOUVEAU
└─────────────────────┘

Étape 2 : Créer règles
┌──────────────────────────┐
│  IGameTypeRules          │
└────────────┬─────────────┘
             │
     ┌───────┴────────────┐
     │                    │
     ▼                    ▼
┌─────────┐       ┌──────────────┐
│Existing │       │  BrawlRules  │ ⬅ NOUVEAU
│Rules    │       │              │
└─────────┘       │ Min = 2      │
                  │ Max = 2      │
                  │ Life = 25    │
                  └──────────────┘

Étape 3 : Enregistrer factory
┌──────────────────────────┐
│ GameTypeRulesFactory     │
├──────────────────────────┤
│ _rulesCache = {          │
│   Duel → DuelRules,      │
│   Commander → CmdRules,  │
│   Brawl → BrawlRules  ⬅ AJOUTER
│ }                        │
└──────────────────────────┘

✅ Aucune modification du code existant !
```

---

## 📈 Évolution de l'architecture

### Avant (Version 1.0)
```
Controller ──> [logique mélangée]
     │
     └──> Models
```
❌ Pas de séparation des responsabilités  
❌ Pas de validation métier  
❌ Difficile à étendre  

### Après (Version 2.0)
```
Controllers
    ↓ (dépend des abstractions)
Interfaces
    ↓ (implémentées par)
Services ──> Factories ──> Rules
    ↓
Models
```
✅ Séparation claire des responsabilités  
✅ Validation métier centralisée  
✅ Extensibilité par design  

---

## 🎯 Résumé visuel SOLID

```
┌─────────────────────────────────────────────────────────┐
│                  S - Single Responsibility              │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐             │
│  │  Rules   │  │ Services │  │Controller│             │
│  │1 job only│  │1 job only│  │1 job only│             │
│  └──────────┘  └──────────┘  └──────────┘             │
├─────────────────────────────────────────────────────────┤
│                  O - Open/Closed                        │
│        Extension sans modification                      │
│  ┌──────────┐                                           │
│  │ Strategy │──> + New Rules = + New Format            │
│  │ Pattern  │                                           │
│  └──────────┘                                           │
├─────────────────────────────────────────────────────────┤
│                  L - Liskov Substitution                │
│  IGameTypeRules                                         │
│      ↑        ↑                                         │
│   Duel    Commander  ←── Interchangeables              │
├─────────────────────────────────────────────────────────┤
│                  I - Interface Segregation              │
│  ┌─────────────┐ ┌─────────────┐                       │
│  │ IRules      │ │ IService    │  ←── Ciblées         │
│  │ (minimal)   │ │ (minimal)   │                       │
│  └─────────────┘ └─────────────┘                       │
├─────────────────────────────────────────────────────────┤
│                  D - Dependency Inversion               │
│  Controller ──depends──> IService (abstraction)        │
│                              ↑                          │
│                          implements                     │
│                              │                          │
│                         Service (concrete)              │
└─────────────────────────────────────────────────────────┘
```

---

## 🎓 Conclusion

Ces diagrammes illustrent comment l'architecture respecte **rigoureusement** les principes SOLID et facilite :
- ✅ La **compréhension** du système
- ✅ La **maintenance** du code
- ✅ L'**extension** avec de nouvelles fonctionnalités
- ✅ Les **tests** unitaires et d'intégration

L'architecture est **solide**, **élégante** et **prête pour l'évolution** ! 🚀

