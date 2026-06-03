# WorldBox Bridge - Guide d'Intégration IA v0.2.0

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

## OpenAI

> ⚠️ **Local uniquement :** WorldBox Bridge s'exécute sur `localhost:18888` et n'est **pas accessible depuis Internet**. Les GPTs personnalisés d'OpenAI ne peuvent pas atteindre votre PC. Utilisez l'une des méthodes locales suivantes.

### Option 1 : VS Code + API OpenAI (Recommandé)

Créez un script Python qui utilise l'API OpenAI pour traiter les commandes et exécuter `wbcli.py` :

```python
#!/usr/bin/env python3
"""Contrôleur IA WorldBox - Utilise l'API OpenAI pour contrôler WorldBox localement."""
import subprocess as sp
from openai import OpenAI

client = OpenAI(api_key="votre-cle-api")

SYSTEM_PROMPT = """\
Vous êtes un contrôleur de WorldBox God Simulator.
Vous avez accès à wbcli.py pour contrôler le jeu via l'API REST sur localhost:18888.

COMMANDES DISPONIBLES (exécuter : python wbcli.py <commande>) :
- status — État complet du monde
- spawn <race> <nombre> -x <X> -y <Y> — Créer des unités
- civ <race> -n <nombre> -x <X> -y <Y> [--name <nom>] — Créer une civilisation
- kill --all|--race <r>|--kingdom <k> — Tuer des unités
- time pause|slow|normal|fast|veryfast|sonic — Contrôler la vitesse
- power <pouvoir> [x] [y] — Pouvoirs divins
- terrain <type> <x> <y> [--brush <taille>] — Modifier le terrain
- trait <id> <trait> [--remove] — Gérer les traits
- war <royaume1> <royaume2> — Déclarer la guerre
- save <nom> / load <nom> — Sauvegarder/Charger
- units --race <r> [--limit <n>] — Lister les unités
- tile <x> <y> -w <w> -H <h> — Info terrain

RÈGLES :
- Carte : 256x256. Races : human, elf, orc, dwarf
- Vérifier le terrain avant d'apparaître (mort dans l'eau/lave)
- Accélérer le temps (sonic) pour former des royaumes
- Lors de l'exécution, afficher UNIQUEMENT : python wbcli.py <commande>
"""

def executer_wbcli(commande):
    resultat = sp.run(["python", "wbcli.py"] + commande.split(), capture_output=True, text=True)
    return resultat.stdout

def chatter_avec_worldbox(entree):
    reponse = client.chat.completions.create(
        model="gpt-4o",
        messages=[
            {"role": "system", "content": SYSTEM_PROMPT},
            {"role": "user", "content": entree}
        ]
    )
    return reponse.choices[0].message.content

if __name__ == "__main__":
    while True:
        utilisateur = input("\n🗣️  Vous : ")
        if utilisateur.lower() in ("quitter", "exit", "quit"):
            break
        reponse = chatter_avec_worldbox(utilisateur)
        print(f"🤖 IA : {reponse}")
        if "python wbcli.py" in reponse:
            cmd = reponse.split("python wbcli.py", 1)[1].strip()
            sortie = executer_wbcli(cmd)
            print(sortie)
```

### Option 2 : GitHub Copilot dans VS Code

Utilisez `.github/copilot-instructions.md` (inclus dans ce dépôt). Demandez à Copilot dans VS Code Chat : "Créez 10 humains à 100,100 dans WorldBox."

### Option 3 : Continue.dev + OpenAI

Configurez [Continue.dev](https://continue.dev) avec votre clé API OpenAI et ajoutez les commandes de la section [Continue.dev](#continuedev).

### Prompt système pour IA (tout outil local)

```
Vous contrôlez WorldBox via wbcli.py (localhost:18888). Commandes : status, spawn, civ, kill, time, power, terrain, trait, war, save, load, units, tile.
Carte : 256x256. Races : human, elf, orc, dwarf. Vérifiez le terrain avant d'apparaître. Accélérez le temps pour former des royaumes. Exécutez : python wbcli.py <commande>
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
