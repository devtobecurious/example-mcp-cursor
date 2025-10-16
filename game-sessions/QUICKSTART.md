# 🚀 Guide de démarrage rapide

Guide pour démarrer rapidement avec l'API Game Sessions.

---

## ⚡ Démarrage en 3 étapes

### 1️⃣ Lancer l'application

```bash
cd game-sessions
dotnet run
```

L'API sera accessible sur : **https://localhost:5001**

### 2️⃣ Ouvrir OpenAPI/Swagger

Dans le navigateur, aller sur :
```
https://localhost:5001/openapi/v1.json
```

Ou utiliser un outil comme Swagger UI pour visualiser l'API.

### 3️⃣ Tester l'API

Utiliser le fichier `game-sessions-v2.http` avec VS Code REST Client ou tout autre client HTTP.

---

## 📝 Exemples rapides

### Créer une session Duel

```http
POST https://localhost:5001/api/sessions
Content-Type: application/json

{
  "gameType": 0,
  "playerIds": [1, 2]
}
```

**Réponse** (201 Created) :
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "gameType": 0,
  "players": [
    {
      "id": 1,
      "name": "Player1",
      "email": "player1@example.com",
      "passwordHash": ""
    },
    {
      "id": 2,
      "name": "Player2",
      "email": "player2@example.com",
      "passwordHash": ""
    }
  ],
  "winner": null,
  "createdAt": "2025-10-16T14:30:00Z",
  "completedAt": null,
  "status": 0
}
```

### Créer une session Commander

```http
POST https://localhost:5001/api/sessions
Content-Type: application/json

{
  "gameType": 1,
  "playerIds": [1, 2, 3, 4]
}
```

### Démarrer une session

```http
POST https://localhost:5001/api/sessions/{id}/start
```

### Terminer une session

```http
POST https://localhost:5001/api/sessions/{id}/complete
Content-Type: application/json

{
  "winnerId": 1
}
```

### Récupérer toutes les sessions

```http
GET https://localhost:5001/api/sessions
```

---

## 🎮 Types de jeux disponibles

| GameType | Valeur | Joueurs | Vie |
|----------|--------|---------|-----|
| Duel     | 0      | 2       | 20  |
| Commander| 1      | 2-6     | 40  |

---

## ⚠️ Gestion des erreurs

### Exemple : Nombre de joueurs invalide

**Requête** :
```json
{
  "gameType": 0,
  "playerIds": [1, 2, 3]
}
```

**Réponse** (400 Bad Request) :
```json
{
  "errors": [
    "Nombre de joueurs invalide pour le format Duel.",
    "Le format Duel nécessite exactement 2 joueurs avec 20 points de vie chacun."
  ]
}
```

---

## 🔄 Scénario complet

### 1. Créer une session
```bash
POST /api/sessions
{
  "gameType": 0,
  "playerIds": [1, 2]
}
```
↓ Récupérer l'ID de la session

### 2. Démarrer la session
```bash
POST /api/sessions/{id}/start
```

### 3. Jouer...
(Logique de jeu externe)

### 4. Terminer avec un gagnant
```bash
POST /api/sessions/{id}/complete
{
  "winnerId": 1
}
```

### 5. Vérifier le résultat
```bash
GET /api/sessions/{id}
```

---

## 📊 États d'une session

```
Created (0) → InProgress (1) → Completed (2)
                            ↘ Cancelled (3)
```

### Transitions valides
- ✅ Created → InProgress (start)
- ✅ Created → Cancelled (cancel)
- ✅ InProgress → Completed (complete)
- ✅ InProgress → Cancelled (cancel)

### Transitions invalides
- ❌ Completed → * (état final)
- ❌ Cancelled → * (état final)

---

## 🧪 Tests avec curl

### Créer une session
```bash
curl -X POST https://localhost:5001/api/sessions \
  -H "Content-Type: application/json" \
  -d '{"gameType": 0, "playerIds": [1, 2]}'
```

### Récupérer toutes les sessions
```bash
curl https://localhost:5001/api/sessions
```

### Démarrer une session
```bash
curl -X POST https://localhost:5001/api/sessions/{id}/start
```

---

## 🛠️ Configuration

### Ports
Par défaut :
- HTTPS : `5001`
- HTTP : `5000`

Modifier dans `Properties/launchSettings.json` si nécessaire.

### Environnement
- Development : `dotnet run`
- Production : `dotnet run --environment Production`

---

## 📚 Documentation complète

Pour plus de détails, consulter :

| Fichier | Contenu |
|---------|---------|
| **README.md** | Vue d'ensemble et utilisation |
| **ARCHITECTURE.md** | Architecture SOLID détaillée |
| **DIAGRAMS.md** | Diagrammes visuels |
| **EXTENDING.md** | Guide pour ajouter de nouveaux formats |
| **CHANGELOG.md** | Historique des modifications |
| **SUMMARY.md** | Récapitulatif complet |

---

## 🐛 Résolution de problèmes

### Erreur : Port déjà utilisé
```bash
# Changer le port dans launchSettings.json
# ou tuer le processus existant
```

### Erreur de certificat SSL
```bash
dotnet dev-certs https --trust
```

### Erreur de compilation
```bash
dotnet clean
dotnet restore
dotnet build
```

---

## 💡 Astuces

### VS Code REST Client
Installer l'extension "REST Client" et ouvrir `game-sessions-v2.http` pour tester directement depuis VS Code.

### Hot Reload
```bash
dotnet watch run
```
Les modifications du code sont automatiquement rechargées.

### Logs détaillés
Modifier `appsettings.Development.json` :
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  }
}
```

---

## 🎯 Prochaines étapes

Une fois familiarisé avec l'API de base :

1. **Ajouter un nouveau format de jeu** (voir EXTENDING.md)
2. **Implémenter la persistance** (base de données)
3. **Ajouter l'authentification** (JWT)
4. **Créer des tests unitaires**
5. **Dockeriser l'application**

---

## ✅ Checklist de démarrage

- [ ] Projet compilé avec succès (`dotnet build`)
- [ ] Application lancée (`dotnet run`)
- [ ] Accès à l'API (https://localhost:5001)
- [ ] Session Duel créée avec succès
- [ ] Session Commander créée avec succès
- [ ] Validation testée (nombre de joueurs invalide)
- [ ] Cycle de vie complet testé (Create → Start → Complete)

---

## 🎉 Prêt à coder !

L'API est maintenant opérationnelle. Profitez de l'architecture SOLID pour étendre facilement les fonctionnalités ! 🚀

Pour toute question, consultez la documentation complète dans les fichiers MD à la racine du projet.

