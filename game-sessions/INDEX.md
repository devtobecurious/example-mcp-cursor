# 📖 Index de la documentation

Bienvenue dans le projet **Game Sessions API** ! Cette page sert d'index pour naviguer facilement dans toute la documentation.

---

## 🚀 Pour commencer

| Document | Description | Quand l'utiliser |
|----------|-------------|------------------|
| **[QUICKSTART.md](QUICKSTART.md)** | Guide de démarrage rapide | Première utilisation, lancer l'API |
| **[README.md](README.md)** | Guide d'utilisation complet | Vue d'ensemble et référence API |

---

## 🏗️ Architecture et conception

| Document | Description | Quand l'utiliser |
|----------|-------------|------------------|
| **[ARCHITECTURE.md](ARCHITECTURE.md)** | Explication détaillée de l'architecture SOLID | Comprendre les principes de conception |
| **[DIAGRAMS.md](DIAGRAMS.md)** | Diagrammes visuels (flux, classes, séquences) | Visualiser l'architecture |
| **[SUMMARY.md](SUMMARY.md)** | Récapitulatif complet du développement | Vue d'ensemble des réalisations |

---

## 🔧 Développement et extension

| Document | Description | Quand l'utiliser |
|----------|-------------|------------------|
| **[EXTENDING.md](EXTENDING.md)** | Guide pour ajouter de nouveaux formats de jeu | Étendre les fonctionnalités |
| **[CHANGELOG.md](CHANGELOG.md)** | Historique des modifications | Suivre l'évolution du projet |

---

## 🧪 Tests

| Fichier | Description | Quand l'utiliser |
|---------|-------------|------------------|
| **[game-sessions-v2.http](game-sessions-v2.http)** | Collection de tests HTTP | Tester l'API avec VS Code REST Client |

---

## 📁 Structure du projet

### Code source (.cs)

#### Controllers (API REST)
- `Features/Sessions/Controllers/SessionsController.cs` - Endpoints pour les sessions
- `Features/Sessions/Controllers/PlayersController.cs` - Endpoints pour les joueurs

#### Models (Données)
- `Features/Sessions/Models/Session.cs` - Modèle de session
- `Features/Sessions/Models/Player.cs` - Modèle de joueur
- `Features/Sessions/Models/GameType.cs` - Types de jeux (enum)

#### Rules (Pattern Strategy)
- `Features/Sessions/Rules/IGameTypeRules.cs` - Interface des règles
- `Features/Sessions/Rules/DuelRules.cs` - Règles format Duel
- `Features/Sessions/Rules/CommanderRules.cs` - Règles format Commander

#### Factories (Pattern Factory)
- `Features/Sessions/Factories/IGameTypeRulesFactory.cs` - Interface factory
- `Features/Sessions/Factories/GameTypeRulesFactory.cs` - Implémentation factory

#### Services (Logique métier)
- `Features/Sessions/Services/ISessionService.cs` - Interface service sessions
- `Features/Sessions/Services/SessionService.cs` - Logique métier sessions
- `Features/Sessions/Services/IPlayerService.cs` - Interface service joueurs
- `Features/Sessions/Services/PlayerService.cs` - Logique métier joueurs

#### Configuration
- `Program.cs` - Point d'entrée et configuration DI

---

## 📚 Documentation par thème

### 🎯 Je veux...

#### ... Démarrer rapidement
→ [QUICKSTART.md](QUICKSTART.md)

#### ... Comprendre l'architecture SOLID
→ [ARCHITECTURE.md](ARCHITECTURE.md)

#### ... Voir des diagrammes
→ [DIAGRAMS.md](DIAGRAMS.md)

#### ... Ajouter un nouveau format de jeu (ex: Brawl)
→ [EXTENDING.md](EXTENDING.md)

#### ... Tester l'API
→ [game-sessions-v2.http](game-sessions-v2.http)

#### ... Voir ce qui a été développé
→ [SUMMARY.md](SUMMARY.md)

#### ... Consulter l'historique
→ [CHANGELOG.md](CHANGELOG.md)

#### ... Utiliser l'API en détail
→ [README.md](README.md)

---

## 🎓 Parcours d'apprentissage recommandé

### Niveau 1 : Débutant
1. **[QUICKSTART.md](QUICKSTART.md)** - Démarrer l'application
2. **[README.md](README.md)** - Comprendre les endpoints
3. **[game-sessions-v2.http](game-sessions-v2.http)** - Tester l'API

### Niveau 2 : Intermédiaire
4. **[SUMMARY.md](SUMMARY.md)** - Vue d'ensemble du projet
5. **[DIAGRAMS.md](DIAGRAMS.md)** - Visualiser l'architecture
6. **[ARCHITECTURE.md](ARCHITECTURE.md)** - Approfondir SOLID

### Niveau 3 : Avancé
7. **[EXTENDING.md](EXTENDING.md)** - Étendre le système
8. **Code source** - Explorer l'implémentation
9. **[CHANGELOG.md](CHANGELOG.md)** - Comprendre l'évolution

---

## 🎯 Principes SOLID appliqués

| Principe | Fichier référence | Section documentation |
|----------|-------------------|----------------------|
| **S**ingle Responsibility | Toutes les classes | [ARCHITECTURE.md#1-single-responsibility-principle](ARCHITECTURE.md) |
| **O**pen/Closed | Rules + Factory | [ARCHITECTURE.md#2-openclosed-principle](ARCHITECTURE.md) |
| **L**iskov Substitution | IGameTypeRules implémentations | [ARCHITECTURE.md#3-liskov-substitution-principle](ARCHITECTURE.md) |
| **I**nterface Segregation | Toutes les interfaces | [ARCHITECTURE.md#4-interface-segregation-principle](ARCHITECTURE.md) |
| **D**ependency Inversion | Program.cs + Services | [ARCHITECTURE.md#5-dependency-inversion-principle](ARCHITECTURE.md) |

---

## 🔍 Recherche rapide

### Par concept

| Concept | Documentation |
|---------|---------------|
| Types de jeux Magic | [README.md#formats-de-jeu](README.md) |
| Validation métier | [ARCHITECTURE.md](ARCHITECTURE.md) |
| Pattern Strategy | [DIAGRAMS.md#pattern-strategy](DIAGRAMS.md) |
| Pattern Factory | [DIAGRAMS.md#pattern-factory](DIAGRAMS.md) |
| Injection de dépendances | [ARCHITECTURE.md#dip](ARCHITECTURE.md) |
| Cycle de vie session | [DIAGRAMS.md#diagramme-detat](DIAGRAMS.md) |
| Extensibilité | [EXTENDING.md](EXTENDING.md) |

### Par tâche

| Tâche | Documentation |
|-------|---------------|
| Créer une session | [QUICKSTART.md#exemples-rapides](QUICKSTART.md) |
| Ajouter un format | [EXTENDING.md#exemple-ajouter-brawl](EXTENDING.md) |
| Gérer les erreurs | [README.md#exemples-de-validation](README.md) |
| Tester avec curl | [QUICKSTART.md#tests-avec-curl](QUICKSTART.md) |
| Compiler le projet | [QUICKSTART.md#resolution-de-problemes](QUICKSTART.md) |

---

## 📊 Métriques du projet

| Métrique | Valeur |
|----------|--------|
| Fichiers de code C# | 14 |
| Fichiers de documentation | 7 |
| Interfaces créées | 4 |
| Implémentations concrètes | 8 |
| Patterns utilisés | 5 |
| Principes SOLID | 5/5 ✅ |
| Endpoints API | 8 |
| Formats de jeu | 2 (extensible) |

---

## 🗂️ Arborescence complète

```
game-sessions/
│
├── 📄 INDEX.md                     ← Vous êtes ici
├── 📄 QUICKSTART.md                ← Démarrage rapide
├── 📄 README.md                    ← Documentation principale
├── 📄 ARCHITECTURE.md              ← Architecture SOLID
├── 📄 DIAGRAMS.md                  ← Diagrammes visuels
├── 📄 EXTENDING.md                 ← Guide d'extension
├── 📄 SUMMARY.md                   ← Récapitulatif
├── 📄 CHANGELOG.md                 ← Historique
├── 📄 game-sessions-v2.http        ← Tests HTTP
├── 📄 game-sessions.http           ← Tests HTTP v1
├── 📄 Program.cs                   ← Point d'entrée
├── 📄 game-sessions.csproj         ← Configuration projet
│
├── 📁 Features/Sessions/
│   ├── 📁 Controllers/
│   │   ├── SessionsController.cs
│   │   └── PlayersController.cs
│   │
│   ├── 📁 Models/
│   │   ├── Session.cs
│   │   ├── Player.cs
│   │   └── GameType.cs
│   │
│   ├── 📁 Rules/
│   │   ├── IGameTypeRules.cs
│   │   ├── DuelRules.cs
│   │   └── CommanderRules.cs
│   │
│   ├── 📁 Factories/
│   │   ├── IGameTypeRulesFactory.cs
│   │   └── GameTypeRulesFactory.cs
│   │
│   └── 📁 Services/
│       ├── ISessionService.cs
│       ├── SessionService.cs
│       ├── IPlayerService.cs
│       └── PlayerService.cs
│
├── 📁 Properties/
│   └── launchSettings.json
│
├── 📁 appsettings.json
└── 📁 appsettings.Development.json
```

---

## 🎯 Points d'entrée recommandés

### 👤 Pour les utilisateurs
**Commencez par :** [QUICKSTART.md](QUICKSTART.md) → [README.md](README.md)

### 👨‍💻 Pour les développeurs
**Commencez par :** [ARCHITECTURE.md](ARCHITECTURE.md) → [DIAGRAMS.md](DIAGRAMS.md) → Code source

### 🏗️ Pour les architectes
**Commencez par :** [SUMMARY.md](SUMMARY.md) → [ARCHITECTURE.md](ARCHITECTURE.md) → [EXTENDING.md](EXTENDING.md)

### 🧪 Pour les testeurs
**Commencez par :** [QUICKSTART.md](QUICKSTART.md) → [game-sessions-v2.http](game-sessions-v2.http)

---

## ✨ Highlights du projet

### 🏆 Architecture
- ✅ SOLID rigoureusement appliqué
- ✅ Clean Code et best practices
- ✅ 5 patterns de conception
- ✅ Documentation exhaustive

### 🎮 Fonctionnalités
- ✅ Support Duel et Commander
- ✅ Validation automatique
- ✅ Gestion cycle de vie complet
- ✅ API RESTful complète

### 🚀 Qualité
- ✅ 0 erreurs de compilation
- ✅ 0 warnings
- ✅ Code testable
- ✅ Extensible par design

---

## 📞 Navigation rapide

| Besoin | Document |
|--------|----------|
| 🚀 Lancer l'API | [QUICKSTART.md](QUICKSTART.md) |
| 📖 Documentation API | [README.md](README.md) |
| 🏗️ Comprendre l'architecture | [ARCHITECTURE.md](ARCHITECTURE.md) |
| 📐 Voir les diagrammes | [DIAGRAMS.md](DIAGRAMS.md) |
| 🔧 Étendre le système | [EXTENDING.md](EXTENDING.md) |
| 📊 Vue d'ensemble | [SUMMARY.md](SUMMARY.md) |
| 📝 Historique | [CHANGELOG.md](CHANGELOG.md) |
| 🧪 Tester | [game-sessions-v2.http](game-sessions-v2.http) |

---

## 🎉 Prêt à explorer !

Utilisez cet index comme point de départ pour naviguer dans la documentation. Chaque fichier est conçu pour être autonome tout en faisant partie d'un ensemble cohérent.

**Bon voyage dans le code ! 🚀**

