# WorldBox Bridge - KI-Integrationsleitfaden v0.1.0

Dieser Leitfaden erklärt, wie Sie WorldBox Bridge mit verschiedenen KI-Anbietern und Coding-Assistenten verbinden können, um WorldBox - God Simulator programmgesteuert zu steuern.

## Inhaltsverzeichnis

- [Architekturüberblick](#architekturüberblick)
- [OpenCode](#opencode)
- [OpenAI (Custom GPTs)](#openai-custom-gpts)
- [GitHub Copilot](#github-copilot)
- [Claude (MCP Server)](#claude-mcp-server)
- [Cursor AI](#cursor-ai)
- [Continue.dev](#continuedev)
- [Windsurf](#windsurf)
- [VS Code Allgemeine Einrichtung](#vs-code-allgemeine-einrichtung)
- [API-Referenz für KI-Prompts](#api-referenz-für-ki-prompts)

## Architekturüberblick

```
┌──────────────────────────────────────────────────────┐
│                    KI-Anbieter                        │
│  (OpenCode, OpenAI, Copilot, Claude, Cursor, etc.)   │
└──────────┬───────────────────────────────────────────┘
           │ HTTP-Anfragen / CLI-Befehle
           ▼
┌──────────────────────┐     ┌──────────────────────┐
│   wbcli.py (CLI)     │────▶│  localhost:18888     │
│   Python-Skript      │     │  HTTP REST API       │
└──────────────────────┘     └──────────┬───────────┘
                                        │ Unity Main Thread
                                        ▼
                               ┌──────────────────────┐
                               │   WorldBox Bridge    │
                               │   (C# NeoModLoader)  │
                               └──────────┬───────────┘
                                          │ Reflection
                                          ▼
                               ┌──────────────────────┐
                               │   WorldBox Game API  │
                               └──────────────────────┘
```

Die KI sendet Befehle an `wbcli.py`, die als HTTP-Anfragen an die Bridge-Mod weitergeleitet werden, die in WorldBox läuft. Die Mod übersetzt diese über die Reflection-API von Unity in Spielaktionen.

## OpenCode

OpenCode verfügt über integrierte Unterstützung für WorldBox Bridge über eine Skill-Datei.

### Speicherort der Skill-Datei
```
.opencode/skills/worldbox-bridge/SKILL.md
```

### Funktionsweise
- Die Skill-Datei wird automatisch von OpenCode geladen
- Wird durch Schlüsselwörter ausgelöst: `WorldBox`, `worldbox`, `wbcli`, `god power`, `spawn`, `civilization`, `terrain`, `war`, `trait`, `kingdom`
- OpenCode kann `wbcli.py`-Befehle direkt aufrufen

### Beispielsitzung
```
User: Create 4 kingdoms in WorldBox
OpenCode: [Loads worldbox-bridge skill, executes spawn commands]
User: Speed up time to year 100
OpenCode: python wbcli.py time sonic
```

## OpenAI (Custom GPTs)

Erstellen Sie einen Custom GPT, der WorldBox durch Befehlsausführung steuert.

### Schritt 1: Custom GPT erstellen

1. Gehen Sie zu https://chat.openai.com/gpts
2. Klicken Sie auf "Create" → "Configure"
3. Verwenden Sie diese Anweisungen:

### GPT-Anweisungen

```markdown
You are a WorldBox God Simulator controller. You have access to wbcli.py to control the game through a REST API.

## Available Commands
Execute them as Python commands using wbcli.py:

### World Status
- `python wbcli.py status` — Get full world state (population, kingdoms, year, terrain)

### Units & Civilizations
- `python wbcli.py spawn <race> <count> -x <X> -y <Y>` — Spawn units at position
- `python wbcli.py civ <race> -n <count> -x <X> -y <Y> --name <name>` — Spawn a named civilization
- `python wbcli.py kill --all` — Kill all units
- `python wbcli.py kill --race <race>` — Kill units by race
- `python wbcli.py units --race <race> --limit <N>` — List units with traits
- `python wbcli.py tile <X> <Y> -w <W> -H <H>` — View terrain type in area

### God Powers
- `python wbcli.py power meteorite <X> <Y>` — Meteor strike
- `python wbcli.py power atomic_bomb <X> <Y>` — Nuclear explosion
- `python wbcli.py power volcano <X> <Y>` — Volcano
- `python wbcli.py power rain` — Global rain
- `python wbcli.py power blessing` — Bless all units
- `python wbcli.py power plague` — Global plague

### Terrain
- `python wbcli.py terrain forest <X> <Y> --brush <size>` — Create forest
- `python wbcli.py terrain mountain <X> <Y>` — Create mountain
- `python wbcli.py terrain water <X> <Y> --brush <size>` — Create ocean

### Time
- `python wbcli.py time pause` — Pause
- `python wbcli.py time normal` — Normal speed
- `python wbcli.py time fast` — Fast
- `python wbcli.py time sonic` — Maximum speed

### Traits
- `python wbcli.py trait <unit_id> <trait>` — Add trait
- `python wbcli.py trait <unit_id> <trait> --remove` — Remove trait

### War
- `python wbcli.py war <kingdom1> <kingdom2>` — Declare war

### Save/Load
- `python wbcli.py save <name>` — Save world
- `python wbcli.py load <name>` — Load world
- `python wbcli.py saves` — List saves

## Game Rules
- Map size: 256x256
- Units need time to form cities and kingdoms
- Available races: human, elf, orc, dwarf
- Speed up time (sonic) to let kingdoms form quickly
- Check terrain before spawning (units die in water/lava)

## Behavior
1. Always check `status` first to understand the world state
2. Plan your actions, then execute them sequentially
3. After making changes, verify with `status` or `units`
4. Save before major events
5. Explain what you're doing in the game world visually
```

### Schritt 2: Aktionen (Function Calling)

Fügen Sie diese Funktionen zum GPT Actions-Schema hinzu:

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

### Option 1: Copilot-Benutzerdefinierte Anweisungen

Erstellen Sie `.github/copilot-instructions.md` in Ihrem Workspace (bereits in diesem Repo vorhanden).

### Option 2: VS Code Chat-Teilnehmer

Erstellen Sie `.github/copilot/chat/worldbox.md` mit der Befehlsreferenz.

## Claude (MCP Server)

Damit Claude mit WorldBox interagieren kann, richten Sie einen MCP (Model Context Protocol) Server ein.

### Einrichtung

Verwenden Sie den bereitgestellten Server unter `mcp-server/worldbox_bridge.py`.

### Claude Desktop Konfiguration

Fügen Sie zur Claude Desktop-Konfigurationsdatei hinzu:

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

Erstellen Sie `.cursorrules` in Ihrem Projektstammverzeichnis (bereits in diesem Repo vorhanden).

## Continue.dev

Fügen Sie zu `~/.continue/config.json` unter `customCommands` hinzu:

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

Erstellen Sie `.windsurfrules` im Projektstammverzeichnis (bereits in diesem Repo vorhanden).

## VS Code Allgemeine Einrichtung

### settings.json

Fügen Sie zu `.vscode/settings.json` hinzu:

```json
{
  "terminal.integrated.env.windows": {
    "PYTHONPATH": "${workspaceFolder}"
  },
  "python.defaultInterpreterPath": "python"
}
```

### tasks.json

Aufgaben sind in `.vscode/tasks.json` in diesem Repo für schnellen Zugriff auf gängige WorldBox-Befehle bereitgestellt.

## API-Referenz für KI-Prompts

Verwenden Sie diese kompakte Referenz in jedem KI-Systemprompt:

```
### WorldBox Bridge API (localhost:18888)

COMMANDS:
status — GET world state {loaded, worldWidth, worldHeight, totalUnits, totalKingdoms, kingdoms[], units{}, year, paused, timeScale}
spawn <race> <count> -x <X> -y <Y> — spawn units
civ <race> -n <count> -x <X> -y <Y> [--name <name>] — create civilization
kill --all|--race <r>|--kingdom <k> — kill units
time <speed> — pause|slow|normal|fast|veryfast|sonic|<number>
power <power> [x] [y] — use god power
terrain <type> <x> <y> [--brush <size>] — modify terrain
trait <id> <trait> [--remove] — add/remove trait
war <kingdom1> <kingdom2> [-t <type>] — declare war
save [name] / load <name> / saves — save/load world
units [--race <r>] [--kingdom <k>] [--limit <n>] — list units
tile <x> <y> [-w <w> -H <h>] — check terrain

RACES: human, elf, orc, dwarf
TERRAIN: forest, mountain, water/ocean, sand/desert, plains/grass/soil, snow/ice, lava/volcano
MAP SIZE: 256x256

RULES:
- Always check terrain before spawning (units die in water/lava)
- Speed up time to let kingdoms form
- Units spawn with miracle_born trait
- The game auto-generates kingdom names when cities form
```

## Dateireferenz

| Datei | Zweck |
|---|---|
| `.opencode/skills/worldbox-bridge/SKILL.md` | OpenCode Skill-Definition |
| `.cursorrules` | Cursor AI Anweisungen |
| `.windsurfrules` | Windsurf AI Anweisungen |
| `.github/copilot-instructions.md` | GitHub Copilot Anweisungen |
| `.vscode/settings.json` | VS Code Terminal-Einstellungen |
| `.vscode/tasks.json` | VS Code Aufgaben-Definitionen |
| `mcp-server/worldbox_bridge.py` | MCP-Server für Claude |
