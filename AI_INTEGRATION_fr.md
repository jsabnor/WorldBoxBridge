# WorldBox Bridge - Guide d'Intégration IA v0.1.0

Ce guide explique comment connecter WorldBox Bridge avec différents fournisseurs d'IA et assistants de codage pour contrôler WorldBox - God Simulator de manière programmatique.

## Table des matières

- [Vue d'ensemble de l'architecture](#vue-densemble-de-larchitecture)
- [OpenCode](#opencode)
- [OpenAI (Custom GPTs)](#openai-custom-gpts)
- [GitHub Copilot](#github-copilot)
- [Claude (MCP Server)](#claude-mcp-server)
- [Cursor AI](#cursor-ai)
- [Continue.dev](#continuedev)
- [Windsurf](#windsurf)
- [Configuration générique VS Code](#configuration-générique-vs-code)
- [Référence API pour les Prompts IA](#référence-api-pour-les-prompts-ia)

## Vue d'ensemble de l'architecture

```
┌──────────────────────────────────────────────────────┐
│                 Fournisseur d'IA                      │
│  (OpenCode, OpenAI, Copilot, Claude, Cursor, etc.)   │
└──────────┬───────────────────────────────────────────┘
           │ Requêtes HTTP / commandes CLI
           ▼
┌──────────────────────┐     ┌──────────────────────┐
│   wbcli.py (CLI)     │────▶│  localhost:18888     │
│   Script Python      │     │  API REST HTTP       │
└──────────────────────┘     └──────────┬───────────┘
                                        │ Thread principal Unity
                                        ▼
                               ┌──────────────────────┐
                               │   WorldBox Bridge    │
                               │   (C# NeoModLoader)  │
                               └──────────┬───────────┘
                                          │ Réflexion
                                          ▼
                               ┌──────────────────────┐
                               │  API de Jeu WorldBox │
                               └──────────────────────┘
```

L'IA envoie des commandes à `wbcli.py`, qui les transmet sous forme de requêtes HTTP au mod bridge exécuté dans WorldBox. Le mod les traduit en actions de jeu via l'API de réflexion d'Unity.

## OpenCode

OpenCode dispose d'une prise en charge intégrée de WorldBox Bridge via un fichier de compétence (skill).

### Emplacement du fichier de compétence
```
.opencode/skills/worldbox-bridge/SKILL.md
```

### Fonctionnement
- Le fichier de compétence est automatiquement chargé par OpenCode
- Se déclenche sur les mots-clés : `WorldBox`, `worldbox`, `wbcli`, `god power`, `spawn`, `civilization`, `terrain`, `war`, `trait`, `kingdom`
- OpenCode peut invoquer directement les commandes `wbcli.py`

### Exemple de session
```
Utilisateur : Crée 4 royaumes dans WorldBox
OpenCode : [Charge la compétence worldbox-bridge, exécute les commandes de spawn]
Utilisateur : Accélère le temps jusqu'à l'année 100
OpenCode : python wbcli.py time sonic
```

## OpenAI (Custom GPTs)

Créez un GPT personnalisé qui contrôle WorldBox via l'exécution de commandes.

### Étape 1 : Créer un GPT personnalisé

1. Allez sur https://chat.openai.com/gpts
2. Cliquez sur "Create" → "Configure"
3. Utilisez ces instructions :

### Instructions GPT

```markdown
Vous êtes un contrôleur de WorldBox God Simulator. Vous avez accès à wbcli.py pour contrôler le jeu via une API REST.

## Commandes disponibles
Exécutez-les en tant que commandes Python avec wbcli.py :

### État du monde
- `python wbcli.py status` — Obtenir l'état complet du monde (population, royaumes, année, terrain)

### Unités & Civilisations
- `python wbcli.py spawn <race> <count> -x <X> -y <Y>` — Faire apparaître des unités à une position
- `python wbcli.py civ <race> -n <count> -x <X> -y <Y> --name <name>` — Faire apparaître une civilisation nommée
- `python wbcli.py kill --all` — Tuer toutes les unités
- `python wbcli.py kill --race <race>` — Tuer les unités par race
- `python wbcli.py units --race <race> --limit <N>` — Lister les unités avec leurs traits
- `python wbcli.py tile <X> <Y> -w <W> -H <H>` — Voir le type de terrain dans une zone

### Pouvoirs divins
- `python wbcli.py power meteorite <X> <Y>` — Frappe de météore
- `python wbcli.py power atomic_bomb <X> <Y>` — Explosion nucléaire
- `python wbcli.py power volcano <X> <Y>` — Volcan
- `python wbcli.py power rain` — Pluie globale
- `python wbcli.py power blessing` — Bénir toutes les unités
- `python wbcli.py power plague` — Peste globale

### Terrain
- `python wbcli.py terrain forest <X> <Y> --brush <size>` — Créer une forêt
- `python wbcli.py terrain mountain <X> <Y>` — Créer une montagne
- `python wbcli.py terrain water <X> <Y> --brush <size>` — Créer un océan

### Temps
- `python wbcli.py time pause` — Pause
- `python wbcli.py time normal` — Vitesse normale
- `python wbcli.py time fast` — Rapide
- `python wbcli.py time sonic` — Vitesse maximale

### Traits
- `python wbcli.py trait <unit_id> <trait>` — Ajouter un trait
- `python wbcli.py trait <unit_id> <trait> --remove` — Retirer un trait

### Guerre
- `python wbcli.py war <kingdom1> <kingdom2>` — Déclarer la guerre

### Sauvegarde/Chargement
- `python wbcli.py save <name>` — Sauvegarder le monde
- `python wbcli.py load <name>` — Charger le monde
- `python wbcli.py saves` — Lister les sauvegardes

## Règles du jeu
- Taille de la carte : 256x256
- Les unités ont besoin de temps pour former des villes et des royaumes
- Races disponibles : human, elf, orc, dwarf
- Accélérez le temps (sonic) pour permettre aux royaumes de se former rapidement
- Vérifiez le terrain avant d'invoquer (les unités meurent dans l'eau/la lave)

## Comportement
1. Vérifiez toujours `status` d'abord pour comprendre l'état du monde
2. Planifiez vos actions, puis exécutez-les de manière séquentielle
3. Après avoir effectué des modifications, vérifiez avec `status` ou `units`
4. Sauvegardez avant les événements majeurs
5. Expliquez visuellement ce que vous faites dans le monde du jeu
```

### Étape 2 : Actions (Appel de fonctions)

Ajoutez ces fonctions au schéma GPT Actions :

```json
{
  "openapi": "3.1.0",
  "info": {
    "title": "WorldBox Bridge API",
    "version": "0.1.0"
  },
  "servers": [{ "url": "http://localhost:18888" }],
  "paths": {
    "/api/status": {
      "get": {
        "operationId": "getStatus",
        "description": "Get full world status",
        "responses": { "200": { "description": "OK" } }
      }
    },
    "/api/unit/spawn": {
      "post": {
        "operationId": "spawnUnit",
        "description": "Spawn units",
        "requestBody": {
          "content": {
            "application/json": {
              "schema": {
                "type": "object",
                "properties": {
                  "race": { "type": "string" },
                  "x": { "type": "integer" },
                  "y": { "type": "integer" },
                  "count": { "type": "integer" }
                }
              }
            }
          }
        },
        "responses": { "200": { "description": "OK" } }
      }
    },
    "/api/time": {
      "post": {
        "operationId": "setTime",
        "description": "Control game speed",
        "requestBody": {
          "content": {
            "application/json": {
              "schema": {
                "type": "object",
                "properties": {
                  "speed": { "type": "string" }
                }
              }
            }
          }
        },
        "responses": { "200": { "description": "OK" } }
      }
    }
  }
}
```

## GitHub Copilot

### Option 1 : Instructions personnalisées Copilot

Créez `.github/copilot-instructions.md` dans votre espace de travail (déjà fourni dans ce dépôt).

### Option 2 : Participant de chat VS Code

Créez `.github/copilot/chat/worldbox.md` avec la référence des commandes.

## Claude (MCP Server)

Pour que Claude interagisse avec WorldBox, configurez un serveur MCP (Model Context Protocol).

### Configuration

Utilisez le serveur fourni dans `mcp-server/worldbox_bridge.py`.

### Configuration Claude Desktop

Ajoutez à votre fichier de configuration Claude Desktop :

```json
{
  "mcpServers": {
    "worldbox": {
      "command": "python",
      "args": ["path/to/mcp-server/worldbox_bridge.py"]
    }
  }
}
```

## Cursor AI

Créez `.cursorrules` à la racine de votre projet (déjà fourni dans ce dépôt).

## Continue.dev

Ajoutez à `~/.continue/config.json` sous `customCommands` :

```json
{
  "customCommands": [
    {
      "name": "wb-status",
      "description": "WorldBox world status",
      "prompt": "python wbcli.py status"
    },
    {
      "name": "wb-spawn",
      "description": "Spawn units in WorldBox",
      "prompt": "python wbcli.py spawn {{race}} {{count}} -x {{x}} -y {{y}}"
    },
    {
      "name": "wb-civ",
      "description": "Create civilization",
      "prompt": "python wbcli.py civ {{race}} -n {{count}} -x {{x}} -y {{y}} --name \"{{name}}\""
    },
    {
      "name": "wb-time",
      "description": "Control game speed",
      "prompt": "python wbcli.py time {{speed}}"
    },
    {
      "name": "wb-power",
      "description": "Use god power",
      "prompt": "python wbcli.py power {{power}} {{x}} {{y}}"
    },
    {
      "name": "wb-war",
      "description": "Declare war",
      "prompt": "python wbcli.py war \"{{kingdom1}}\" \"{{kingdom2}}\""
    }
  ]
}
```

## Windsurf

Créez `.windsurfrules` à la racine du projet (déjà fourni dans ce dépôt).

## Configuration générique VS Code

### settings.json

Ajoutez à `.vscode/settings.json` :

```json
{
  "terminal.integrated.env.windows": {
    "PYTHONPATH": "${workspaceFolder}"
  },
  "python.defaultInterpreterPath": "python"
}
```

### tasks.json

Les tâches sont fournies dans `.vscode/tasks.json` dans ce dépôt pour un accès rapide aux commandes WorldBox courantes.

## Référence API pour les Prompts IA

Utilisez cette référence concise dans tout prompt système d'IA :

```
### API WorldBox Bridge (localhost:18888)

COMMANDES :
status — GET état du monde {loaded, worldWidth, worldHeight, totalUnits, totalKingdoms, kingdoms[], units{}, year, paused, timeScale}
spawn <race> <count> -x <X> -y <Y> — faire apparaître des unités
civ <race> -n <count> -x <X> -y <Y> [--name <name>] — créer une civilisation
kill --all|--race <r>|--kingdom <k> — tuer des unités
time <speed> — pause|slow|normal|fast|veryfast|sonic|<number>
power <power> [x] [y] — utiliser un pouvoir divin
terrain <type> <x> <y> [--brush <size>] — modifier le terrain
trait <id> <trait> [--remove] — ajouter/retirer un trait
war <kingdom1> <kingdom2> [-t <type>] — déclarer la guerre
save [name] / load <name> / saves — sauvegarder/charger le monde
units [--race <r>] [--kingdom <k>] [--limit <n>] — lister les unités
tile <x> <y> [-w <w> -H <h>] — vérifier le terrain

RACES : human, elf, orc, dwarf
TERRAIN : forest, mountain, water/ocean, sand/desert, plains/grass/soil, snow/ice, lava/volcano
TAILLE DE LA CARTE : 256x256

RÈGLES :
- Toujours vérifier le terrain avant d'invoquer (les unités meurent dans l'eau/la lave)
- Accélérer le temps pour permettre aux royaumes de se former
- Les unités apparaissent avec le trait miracle_born
- Le jeu génère automatiquement les noms des royaumes lorsque les villes se forment
```

## Référence des fichiers

| Fichier | Fonction |
|---|---|
| `.opencode/skills/worldbox-bridge/SKILL.md` | Définition de la compétence OpenCode |
| `.cursorrules` | Instructions pour Cursor AI |
| `.windsurfrules` | Instructions pour Windsurf AI |
| `.github/copilot-instructions.md` | Instructions pour GitHub Copilot |
| `.vscode/settings.json` | Paramètres du terminal VS Code |
| `.vscode/tasks.json` | Définitions des tâches VS Code |
| `mcp-server/worldbox_bridge.py` | Serveur MCP pour Claude |
