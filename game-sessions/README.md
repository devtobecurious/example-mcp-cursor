# Game Sessions API - Magic: The Gathering

API pour gérer des sessions de jeu Magic: The Gathering avec support pour les formats **Duel** et **Commander**.

## 🏗️ Architecture SOLID

Ce projet suit les principes SOLID pour garantir un code maintenable et extensible :

### Single Responsibility Principle (SRP)
- Chaque classe a une responsabilité unique et bien définie
- `Session` : représente une session de jeu
- `Player` : représente un joueur
- `DuelRules` / `CommanderRules` : règles spécifiques à chaque format
- `SessionService` : logique métier des sessions
- `SessionsController` : gestion des requêtes HTTP

### Open/Closed Principle (OCP)
- Le système est ouvert à l'extension mais fermé à la modification
- Ajout de nouveaux formats de jeu sans modifier le code existant
- Utilisation du pattern Strategy pour les règles

### Liskov Substitution Principle (LSP)
- Les implémentations de `IGameTypeRules` sont substituables
- `DuelRules` et `CommanderRules` respectent le contrat de l'interface

### Interface Segregation Principle (ISP)
- Interfaces spécifiques et ciblées
- `IGameTypeRules` : règles de jeu
- `IPlayerService` : gestion des joueurs
- `ISessionService` : gestion des sessions
- `IGameTypeRulesFactory` : création des règles

### Dependency Inversion Principle (DIP)
- Les classes dépendent d'abstractions, pas d'implémentations
- Injection de dépendances utilisée partout
- Controllers dépendent des interfaces de services

## 🎮 Formats de jeu supportés

### Duel
- **Joueurs** : exactement 2
- **Points de vie** : 20
- Format classique 1 contre 1

### Commander
- **Joueurs** : de 2 à 6
- **Points de vie** : 40
- Format multijoueur

## 📋 API Endpoints

### Sessions

#### Récupérer toutes les sessions
```http
GET /api/sessions
```

#### Récupérer une session par ID
```http
GET /api/sessions/{id}
```

#### Créer une nouvelle session
```http
POST /api/sessions
Content-Type: application/json

{
  "gameType": 0,  // 0 = Duel, 1 = Commander
  "playerIds": [1, 2]
}
```

**Validation automatique** :
- Duel : nécessite exactement 2 joueurs
- Commander : nécessite entre 2 et 6 joueurs

#### Démarrer une session
```http
POST /api/sessions/{id}/start
```

#### Terminer une session
```http
POST /api/sessions/{id}/complete
Content-Type: application/json

{
  "winnerId": 1
}
```

#### Annuler une session
```http
POST /api/sessions/{id}/cancel
```

### Joueurs

#### Récupérer un joueur aléatoire
```http
GET /api/players/random
```

#### Créer un joueur
```http
POST /api/players
Content-Type: application/json

{
  "name": "Jace",
  "email": "jace@example.com",
  "passwordHash": "hash"
}
```

## 🚀 Lancement du projet

```bash
cd game-sessions
dotnet run
```

L'API sera accessible sur `https://localhost:5001` (ou le port configuré).

## 📝 Structure du projet

```
game-sessions/
├── Features/
│   └── Sessions/
│       ├── Controllers/
│       │   ├── PlayersController.cs
│       │   └── SessionsController.cs
│       ├── Factories/
│       │   ├── IGameTypeRulesFactory.cs
│       │   └── GameTypeRulesFactory.cs
│       ├── Models/
│       │   ├── GameType.cs
│       │   ├── Player.cs
│       │   └── Session.cs
│       ├── Rules/
│       │   ├── IGameTypeRules.cs
│       │   ├── DuelRules.cs
│       │   └── CommanderRules.cs
│       └── Services/
│           ├── IPlayerService.cs
│           ├── PlayerService.cs
│           ├── ISessionService.cs
│           └── SessionService.cs
├── Program.cs
└── game-sessions.csproj
```

## 🔧 Technologies

- **.NET 9.0**
- **ASP.NET Core Web API**
- **OpenAPI / Swagger**

## 📊 Patterns de conception utilisés

1. **Strategy Pattern** : Règles de jeu interchangeables (`IGameTypeRules`)
2. **Factory Pattern** : Création des règles (`GameTypeRulesFactory`)
3. **Repository Pattern** : Services pour l'accès aux données
4. **Dependency Injection** : Inversion de contrôle
5. **Result Pattern** : Gestion des erreurs (`SessionCreationResult`)

## ✅ Exemples de validation

### Création d'un Duel (valide)
```json
{
  "gameType": 0,
  "playerIds": [1, 2]
}
```
✅ Succès : exactement 2 joueurs

### Création d'un Duel (invalide)
```json
{
  "gameType": 0,
  "playerIds": [1, 2, 3]
}
```
❌ Erreur : "Le format Duel nécessite exactement 2 joueurs avec 20 points de vie chacun."

### Création d'un Commander (valide)
```json
{
  "gameType": 1,
  "playerIds": [1, 2, 3, 4]
}
```
✅ Succès : entre 2 et 6 joueurs

## 🔄 Cycle de vie d'une session

1. **Created** : Session créée
2. **InProgress** : Session démarrée
3. **Completed** : Session terminée avec un gagnant
4. **Cancelled** : Session annulée

## 🎯 Extensibilité

Pour ajouter un nouveau format de jeu :

1. Ajouter une valeur dans l'enum `GameType`
2. Créer une classe implémentant `IGameTypeRules`
3. Enregistrer dans `GameTypeRulesFactory`

Aucune modification nécessaire dans les contrôleurs ou services ! 🎉

