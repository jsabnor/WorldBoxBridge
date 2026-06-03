# WorldBox Bridge - AI Integration Guide v0.2.0

This guide explains how to connect WorldBox Bridge with different AI providers and coding assistants to control WorldBox - God Simulator programmatically.

## Table of Contents

- [Architecture Overview](#architecture-overview)
- [OpenCode](#opencode)
- [OpenAI (Custom GPTs)](#openai-custom-gpts)
- [GitHub Copilot](#github-copilot)
- [Claude (MCP Server)](#claude-mcp-server)
- [Cursor AI](#cursor-ai)
- [Continue.dev](#continuedev)
- [Windsurf](#windsurf)
- [VS Code Generic Setup](#vs-code-generic-setup)
- [API Reference for AI Prompts](#api-reference-for-ai-prompts)

## Architecture Overview

```
┌──────────────────────────────────────────────────────┐
│                    AI Provider                        │
│  (OpenCode, OpenAI, Copilot, Claude, Cursor, etc.)   │
└──────────┬───────────────────────────────────────────┘
           │ HTTP requests / CLI commands
           ▼
┌──────────────────────┐     ┌──────────────────────┐
│   wbcli.py (CLI)     │────▶│  localhost:18888     │
│   Python script      │     │  HTTP REST API       │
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

The AI sends commands to `wbcli.py`, which forwards them as HTTP requests to the bridge mod running inside WorldBox. The mod translates these into game actions via Unity's reflection API.

## OpenCode

OpenCode has built-in support for WorldBox Bridge via a skill file.

### Skill File Location
```
.opencode/skills/worldbox-bridge/SKILL.md
```

### How It Works
- The skill file is automatically loaded by OpenCode
- Triggers on keywords: `WorldBox`, `worldbox`, `wbcli`, `god power`, `spawn`, `civilization`, `terrain`, `war`, `trait`, `kingdom`
- OpenCode can directly invoke `wbcli.py` commands

### Example Session
```
User: Create 4 kingdoms in WorldBox
OpenCode: [Loads worldbox-bridge skill, executes spawn commands]
User: Speed up time to year 100
OpenCode: python wbcli.py time sonic
```

## OpenAI

> ⚠️ **Local only:** WorldBox Bridge runs on `localhost:18888` and is **not accessible from the internet**. OpenAI Custom GPTs cannot reach your local PC. Use one of these local methods instead.

### Option 1: VS Code + OpenAI API (Recommended)

Create a Python script that uses the OpenAI API to process natural language commands and executes `wbcli.py`:

```python
#!/usr/bin/env python3
"""WorldBox AI Controller - Uses OpenAI API to control WorldBox locally."""
import subprocess as sp
import json
from openai import OpenAI

client = OpenAI(api_key="your-api-key-here")

SYSTEM_PROMPT = """\
You are a WorldBox God Simulator controller.
You have access to wbcli.py to control the game via REST API on localhost:18888.

AVAILABLE COMMANDS (execute via: python wbcli.py <command>):
- status — Full world state
- spawn <race> <count> -x <X> -y <Y> — Spawn units
- civ <race> -n <count> -x <X> -y <Y> [--name <name>] — Create civilization
- kill --all|--race <r>|--kingdom <k> — Kill units
- time pause|slow|normal|fast|veryfast|sonic — Control speed
- power <power> [x] [y] — God powers
- terrain <type> <x> <y> [--brush <size>] — Modify terrain
- trait <id> <trait> [--remove] — Manage traits
- war <kingdom1> <kingdom2> — Declare war
- save <name> / load <name> — Save/Load
- units --race <r> [--limit <n>] — List units
- tile <x> <y> -w <w> -H <h> — Terrain info

RULES:
- Map: 256x256. Races: human, elf, orc, dwarf
- Always check terrain before spawning (units die in water/lava)
- Speed up time (sonic) to let kingdoms form
- When executing a command, output ONLY: python wbcli.py <command>
"""

def execute_wbcli(command):
    result = sp.run(["python", "wbcli.py"] + command.split(), capture_output=True, text=True)
    return result.stdout

def chat_with_worldbox(user_input):
    response = client.chat.completions.create(
        model="gpt-4o",
        messages=[
            {"role": "system", "content": SYSTEM_PROMPT},
            {"role": "user", "content": user_input}
        ]
    )
    return response.choices[0].message.content

if __name__ == "__main__":
    while True:
        user = input("\n🗣️  You: ")
        if user.lower() in ("exit", "quit"):
            break
        reply = chat_with_worldbox(user)
        print(f"🤖 AI: {reply}")
        if "python wbcli.py" in reply:
            cmd = reply.split("python wbcli.py", 1)[1].strip()
            output = execute_wbcli(cmd)
            print(output)
```

### Option 2: GitHub Copilot in VS Code

Use `.github/copilot-instructions.md` (included in this repo) to give Copilot WorldBox context. Then ask Copilot directly in VS Code Chat: "Spawn 10 humans at 100,100 in WorldBox."

### Option 3: Continue.dev + OpenAI

Set up [Continue.dev](https://continue.dev) with your OpenAI API key and add the custom commands from the [Continue.dev](#continuedev) section below.

### AI System Prompt (for any local tool)

Use this prompt with Copilot, Cursor, Windsurf, or any VS Code AI extension:

```markdown
You control WorldBox via wbcli.py (localhost:18888). Available commands:
status, spawn, civ, kill, time, power, terrain, trait, war, save, load, units, tile.
Map: 256x256. Races: human, elf, orc, dwarf. Check terrain before spawning.
Speed up time to let kingdoms form. Execute: python wbcli.py <command>
```

## GitHub Copilot

### Option 1: Copilot Custom Instructions

Create `.github/copilot-instructions.md` in your workspace (already provided in this repo).

### Option 2: VS Code Chat Participant

Create `.github/copilot/chat/worldbox.md` with the command reference.

## Claude (MCP Server)

For Claude to interact with WorldBox, set up an MCP (Model Context Protocol) server.

### Setup

Use the provided server at `mcp-server/worldbox_bridge.py`.

### Claude Desktop Config

Add to your Claude Desktop configuration file:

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

Create `.cursorrules` in your project root (already provided in this repo).

## Continue.dev

Add to `~/.continue/config.json` under `customCommands`:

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

Create `.windsurfrules` in project root (already provided in this repo).

## VS Code Generic Setup

### settings.json

Add to `.vscode/settings.json`:

```json
{
  "terminal.integrated.env.windows": {
    "PYTHONPATH": "${workspaceFolder}"
  },
  "python.defaultInterpreterPath": "python"
}
```

### tasks.json

Tasks are provided in `.vscode/tasks.json` in this repo for quick access to common WorldBox commands.

## API Reference for AI Prompts

Use this concise reference in any AI system prompt:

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

## Files Reference

| File | Purpose |
|---|---|
| `.opencode/skills/worldbox-bridge/SKILL.md` | OpenCode skill definition |
| `.cursorrules` | Cursor AI instructions |
| `.windsurfrules` | Windsurf AI instructions |
| `.github/copilot-instructions.md` | GitHub Copilot instructions |
| `.vscode/settings.json` | VS Code terminal settings |
| `.vscode/tasks.json` | VS Code task definitions |
| `mcp-server/worldbox_bridge.py` | MCP server for Claude |

