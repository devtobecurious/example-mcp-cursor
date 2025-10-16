# Changelog - Game Sessions API

## Version 2.0.0 - Ajout des types de jeu Magic (Duel/Commander)

### 🎮 Nouvelles fonctionnalités

#### Types de jeu supportés
- ✨ **Format Duel** : 2 joueurs, 20 points de vie
- ✨ **Format Commander** : 2-6 joueurs, 40 points de vie
- ✨ Validation automatique selon les règles de chaque format

#### API améliorée
- ✨ Gestion complète du cycle de vie des sessions (Created → InProgress → Completed/Cancelled)
- ✨ Endpoints pour démarrer, terminer et annuler une session
- ✨ Validation métier avec messages d'erreur détaillés
- ✨ Support des identifiants uniques (GUID) pour les sessions
- ✨ Timestamps pour suivre la création et la fin des parties

### 🏗️ Architecture refactorisée (SOLID)

#### Nouveaux fichiers créés

**Models**
- `GameType.cs` - Énumération des types de jeux (Duel, Commander)
- `SessionStatus` - États possibles d'une session (ajouté dans Session.cs)

**Rules** (Pattern Strategy)
- `IGameTypeRules.cs` - Interface pour les règles de jeu
- `DuelRules.cs` - Règles spécifiques au format Duel
- `CommanderRules.cs` - Règles spécifiques au format Commander

**Factories** (Pattern Factory)
- `IGameTypeRulesFactory.cs` - Interface de factory
- `GameTypeRulesFactory.cs` - Factory pour créer les règles appropriées

**Services**
- `ISessionService.cs` - Interface du service de sessions
- `SessionService.cs` - Implémentation avec validation métier
- `SessionCreationResult.cs` - Pattern Result pour la gestion d'erreurs

#### Fichiers refactorisés

**Session.cs**
- ➕ Ajout de `Id` (Guid)
- ➕ Ajout de `GameType` (enum)
- ➕ Ajout de `CreatedAt` (DateTime)
- ➕ Ajout de `CompletedAt` (DateTime?)
- ➕ Ajout de `Status` (SessionStatus)
- ➕ Ajout de namespace
- ➕ Documentation XML complète
- 🔄 `Players` initialisée automatiquement
- 🔄 `Winner` nullable

**Player.cs**
- ➕ Ajout de namespace
- ➕ Documentation XML complète
- 🔄 Propriétés initialisées avec valeurs par défaut

**SessionsController.cs**
- ➕ Injection de `ISessionService`
- ➕ Endpoint `GET /api/sessions` - Liste toutes les sessions
- ➕ Endpoint `GET /api/sessions/{id}` - Récupère une session
- ➕ Endpoint `POST /api/sessions` - Crée une session (avec validation)
- ➕ Endpoint `POST /api/sessions/{id}/start` - Démarre une session
- ➕ Endpoint `POST /api/sessions/{id}/complete` - Termine une session
- ➕ Endpoint `POST /api/sessions/{id}/cancel` - Annule une session
- ➕ DTOs : `CreateSessionRequest`, `CompleteSessionRequest`, `ErrorResponse`
- ➕ Documentation XML et attributs ProducesResponseType
- 🔄 Refactoring complet avec architecture SOLID

**PlayersController.cs**
- ➕ Ajout de namespace
- ➕ Documentation XML complète
- ➕ Validation null pour les paramètres
- 🔄 Route `GET /{id}` → `GET /random` (plus cohérent)
- 🔄 Messages d'erreur améliorés

**Program.cs**
- ➕ Enregistrement de `IGameTypeRulesFactory`
- ➕ Enregistrement de `ISessionService`
- ➕ Commentaires explicatifs

### 📚 Documentation

- ✨ `README.md` - Guide complet d'utilisation de l'API
- ✨ `ARCHITECTURE.md` - Documentation détaillée de l'architecture SOLID
- ✨ `game-sessions-v2.http` - Collection complète de tests HTTP

### 🎯 Principes SOLID appliqués

#### 1. Single Responsibility Principle (SRP)
- Chaque classe a une seule responsabilité
- Séparation claire entre modèles, règles, services et contrôleurs

#### 2. Open/Closed Principle (OCP)
- Système ouvert à l'extension (nouveaux formats de jeu)
- Fermé à la modification (pas besoin de changer le code existant)

#### 3. Liskov Substitution Principle (LSP)
- Toutes les implémentations de `IGameTypeRules` sont substituables
- Polymorphisme respecté partout

#### 4. Interface Segregation Principle (ISP)
- Interfaces ciblées et spécifiques
- Pas de méthodes inutiles dans les interfaces

#### 5. Dependency Inversion Principle (DIP)
- Toutes les dépendances sont des abstractions (interfaces)
- Injection de dépendances utilisée partout

### 🔧 Patterns utilisés

- ✅ **Strategy Pattern** - Règles de jeu interchangeables
- ✅ **Factory Pattern** - Création des règles appropriées
- ✅ **Repository Pattern** - Services pour l'accès aux données
- ✅ **Dependency Injection** - IoC avec ASP.NET Core
- ✅ **Result Pattern** - Gestion élégante des erreurs métier

### 📊 Structure des dossiers

```
game-sessions/
├── Features/
│   └── Sessions/
│       ├── Controllers/         [Refactorisé]
│       ├── Factories/           [Nouveau]
│       ├── Models/              [Refactorisé]
│       ├── Rules/               [Nouveau]
│       └── Services/            [Étendu]
```

### ✅ Tests de validation

La validation métier fonctionne correctement :

**Duel**
- ✅ 2 joueurs → Accepté
- ❌ 1 joueur → Rejeté avec message explicite
- ❌ 3 joueurs → Rejeté avec message explicite

**Commander**
- ✅ 2 joueurs → Accepté
- ✅ 4 joueurs → Accepté
- ✅ 6 joueurs → Accepté
- ❌ 1 joueur → Rejeté
- ❌ 7 joueurs → Rejeté

### 🚀 Migration

Pour migrer depuis la version précédente :

1. **Appels API modifiés** :
   ```json
   // Avant
   POST /api/sessions
   {
     "game": "Magic",
     "players": [...],
     "winner": {...}
   }
   
   // Maintenant
   POST /api/sessions
   {
     "gameType": 0,  // 0=Duel, 1=Commander
     "playerIds": [1, 2]
   }
   ```

2. **Nouveaux endpoints** :
   - `POST /api/sessions/{id}/start`
   - `POST /api/sessions/{id}/complete`
   - `POST /api/sessions/{id}/cancel`

3. **Modèle Session** :
   - Utiliser `Id` au lieu d'un identifiant custom
   - `GameType` remplace le champ `Game`
   - Nouveaux champs : `Status`, `CreatedAt`, `CompletedAt`

### 🔍 Compatibilité

- **Framework** : .NET 9.0+ (actuellement .NET 10.0 preview)
- **Breaking Changes** : Oui, nouvelle API incompatible avec la v1
- **Migration** : Nécessaire pour les clients existants

### 📝 Notes techniques

- Thread-safety : Utilisation de locks pour les opérations sur les collections partagées
- Validation : Centralisée dans les services métier
- Erreurs : Messages détaillés et contextuels
- Extensibilité : Facile d'ajouter de nouveaux formats de jeu

### 🎓 Apprentissage

Ce projet démontre :
- Application rigoureuse des principes SOLID
- Clean Architecture avec séparation des responsabilités
- Patterns de conception modernes
- Code autodocumenté avec XML comments
- API RESTful bien structurée

---

## Version 1.0.0 - Version initiale

### Fonctionnalités
- Modèles de base : `Session`, `Player`
- Contrôleurs basiques : `SessionsController`, `PlayersController`
- Service : `PlayerService` avec génération aléatoire
- Configuration ASP.NET Core avec OpenAPI

