# WorldBox Bridge - KI-Integrationsleitfaden v0.2.0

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

## OpenAI

> ⚠️ **Nur lokal:** WorldBox Bridge läuft auf `localhost:18888` und ist **nicht aus dem Internet erreichbar**. Benutzerdefinierte GPTs von OpenAI können Ihren PC nicht erreichen. Verwenden Sie eine der folgenden lokalen Methoden.

### Option 1: VS Code + OpenAI API (Empfohlen)

Erstellen Sie ein Python-Skript, das die OpenAI-API verwendet und `wbcli.py` ausführt:

```python
#!/usr/bin/env python3
"""WorldBox KI-Controller - Verwendet OpenAI API zur lokalen Steuerung."""
import subprocess as sp
from openai import OpenAI

client = OpenAI(api_key="ihr-api-key")

SYSTEM_PROMPT = """\
Sie sind ein WorldBox God Simulator Controller.
Sie haben Zugriff auf wbcli.py zur Steuerung des Spiels über REST-API auf localhost:18888.

VERFÜGBARE BEFEHLE (ausführen: python wbcli.py <befehl>):
- status — Vollständiger Weltstatus
- spawn <rasse> <anzahl> -x <X> -y <Y> — Einheiten spawnen
- civ <rasse> -n <anzahl> -x <X> -y <Y> [--name <name>] — Zivilisation erstellen
- kill --all|--race <r>|--kingdom <k> — Einheiten töten
- time pause|slow|normal|fast|veryfast|sonic — Geschwindigkeit steuern
- power <kraft> [x] [y] — Götterkräfte
- terrain <typ> <x> <y> [--brush <größe>] — Gelände ändern
- trait <id> <eigenschaft> [--remove] — Eigenschaften verwalten
- war <reich1> <reich2> — Krieg erklären
- save <name> / load <name> — Speichern/Laden
- units --race <r> [--limit <n>] — Einheiten auflisten
- tile <x> <y> -w <w> -H <h> — Gelände-Info

REGELN:
- Karte: 256x256. Rassen: human, elf, orc, dwarf
- Gelände vor dem Spawnen prüfen (Tod in Wasser/Lava)
- Zeit beschleunigen (sonic) um Königreiche zu bilden
- Bei Ausführung NUR anzeigen: python wbcli.py <befehl>
"""

def wbcli_ausfuehren(befehl):
    ergebnis = sp.run(["python", "wbcli.py"] + befehl.split(), capture_output=True, text=True)
    return ergebnis.stdout

def mit_worldbox_chatten(eingabe):
    antwort = client.chat.completions.create(
        model="gpt-4o",
        messages=[
            {"role": "system", "content": SYSTEM_PROMPT},
            {"role": "user", "content": eingabe}
        ]
    )
    return antwort.choices[0].message.content

if __name__ == "__main__":
    while True:
        benutzer = input("\n🗣️  Sie: ")
        if benutzer.lower() in ("exit", "quit", "ende"):
            break
        antwort = mit_worldbox_chatten(benutzer)
        print(f"🤖 KI: {antwort}")
        if "python wbcli.py" in antwort:
            cmd = antwort.split("python wbcli.py", 1)[1].strip()
            ausgabe = wbcli_ausfuehren(cmd)
            print(ausgabe)
```

### Option 2: GitHub Copilot in VS Code

Verwenden Sie `.github/copilot-instructions.md` (in diesem Repository enthalten). Fragen Sie Copilot im VS Code Chat: "Spawne 10 Menschen bei 100,100 in WorldBox."

### Option 3: Continue.dev + OpenAI

Konfigurieren Sie [Continue.dev](https://continue.dev) mit Ihrem OpenAI-API-Schlüssel und fügen Sie die Befehle aus dem Abschnitt [Continue.dev](#continuedev) hinzu.

### System-Prompt für KI (jedes lokale Tool)

```
Sie steuern WorldBox über wbcli.py (localhost:18888). Befehle: status, spawn, civ, kill, time, power, terrain, trait, war, save, load, units, tile.
Karte: 256x256. Rassen: human, elf, orc, dwarf. Gelände vor dem Spawnen prüfen. Zeit beschleunigen für Königreiche. Ausführen: python wbcli.py <befehl>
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
