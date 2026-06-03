# WorldBox Bridge - EN

> 🌍 Also available in: [ES](README_es.md) · [FR](README_fr.md) · [DE](README_de.md) · [IT](README_it.md)

HTTP bridge to connect **WorldBox - God Simulator** with external tools (CLI, AI, scripts). Exposes a full REST API on `localhost:18888` to control the game: spawn civilizations, use god powers, modify terrain, control time, manage traits, and declare wars.

---

## Table of Contents

- [📋 Requirements](#requirements)
- [📦 Installation](#installation)
  - [1. Enable Experimental Mode](#1-enable-experimental-mode)
  - [2. Install NeoModLoader](#2-install-neomodloader)
  - [3. Install WorldBox Bridge](#3-install-worldbox-bridge)
  - [4. Verify installation](#4-verify-installation)
  - [5. Build from source (development)](#5-build-from-source-development)
- [⌨️ CLI Usage](#cli-usage)
  - [📊 World Status](#world-status)
  - [👥 Units](#units)
  - [🏰 Civilizations](#civilizations)
  - [🧬 Traits](#traits)
  - [⚡ God Powers](#god-powers)
  - [🏔️ Terrain](#terrain)
  - [⏱️ Time Control](#time-control)
  - [💾 Save/Load](#saveload)
  - [⚔️ War](#war)
  - [🗺️ Tile Info](#tile-info)
- [🌐 REST API](#rest-api)
- [⚡ Available God Powers](#available-god-powers)
- [🧬 Available Traits](#available-traits)
- [🗺️ Terrain Types](#terrain-types)
- [🏗️ Project Architecture](#project-architecture)
- [🔄 Request Flow](#request-flow)
- [🔧 Troubleshooting](#troubleshooting)
- [🤖 AI Integration](#ai-integration)
- [⚠️ Known Limitations](#known-limitations)
- [📄 License](#license)

---

## 📋 Requirements

| Component | Detail |
|---|---|
| **WorldBox** | Installed via Steam, experimental mode enabled |
| **NeoModLoader** | v1.2.0+ in `worldbox_Data/StreamingAssets/mods/` |
| **Python 3** | For CLI (`wbcli.py`) |
| **.NET Framework 4.8 Dev Pack** | To compile the mod |

---

## 📦 Installation

### 1. Enable Experimental Mode

1. Open WorldBox
2. Go to **Settings**
3. Click the ☰ icon (top right corner) **11 times in a row** until the "Experimental" section appears
4. Toggle **Experimental Mode → ON**
5. Close and reopen the game

### 2. Install NeoModLoader

Download `NeoModLoader.dll` from the [official GitHub](https://github.com/WorldBoxOpenMods/ModLoader/releases) and place it in:

```
C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\
```

### 3. Install WorldBox Bridge

**Option A — Download Release (recommended, no compilation):**

1. Go to [Releases](https://github.com/jsabnor/WorldBoxBridge/releases)
2. Download `WorldBoxBridge_v0.2.0.zip`
3. Extract the zip. It contains a `WorldBoxBridge/` folder with:
   - `WorldBoxBridge.dll`
   - `mod.json`
   - `icon.png`
4. Copy the `WorldBoxBridge/` folder to:
   ```
   C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\
   ```

**Option B — Build from source (developers):**

See [Build from source](#5-build-from-source-development) below.

The final structure should be:

```
mods/
├── NeoModLoader.dll
└── WorldBoxBridge/
    ├── WorldBoxBridge.dll
    ├── mod.json
    └── icon.png
```

### 4. Verify installation

Open WorldBox. In the log (`Player.log`) you should see:

```
[NML]: [WorldBox Bridge]: WorldBox Bridge starting...
[NML]: [Bridge] WorldBox Bridge HTTP server started on http://localhost:18888
```

### 5. Build from source (development)

```powershell
# Requirements: .NET 8 SDK + .NET Framework 4.8 Developer Pack
$env:Path = "C:\Program Files\dotnet;$env:Path"
dotnet build worldbox-bridge\WorldBoxBridge.csproj

# Copy to mods folder
Copy-Item worldbox-bridge\bin\Debug\net48\WorldBoxBridge.dll `
    "C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\WorldBoxBridge\"
```

---

## ⌨️ CLI Usage

```bash
python wbcli.py <command> [options]
```

### 📊 World Status

```bash
python wbcli.py status
```

**Response fields:** world size, year, total units, total kingdoms, time scale, paused state, population by race.

### 👥 Units

```bash
# List all units (limit 100)
python wbcli.py units

# Filter by race
python wbcli.py units --race elf

# Filter by kingdom
python wbcli.py units --kingdom "Moria"

# Limit results
python wbcli.py units --limit 50
```

**Response fields per unit:** id, race, kingdom, position (x,y), health, age, traits.

### 🏰 Civilizations

```bash
# Spawn a civilization
python wbcli.py civ human -n 10 -x 60 -y 60
python wbcli.py civ elf -n 10 -x 180 -y 60 --name "Eternal Forest"
python wbcli.py civ orc -n 10 -x 60 -y 180 --name "Horde"
python wbcli.py civ dwarf -n 10 -x 180 -y 180
```

**Available races:** `human`, `elf`, `orc`, `dwarf`

### Individual units

```bash
# Spawn units
python wbcli.py spawn human 5 -x 100 -y 100

# Kill units
python wbcli.py kill --all
python wbcli.py kill --race orc
python wbcli.py kill --kingdom "Moria"
```

### 🧬 Traits

```bash
# Add trait
python wbcli.py trait 1 immortal
python wbcli.py trait 2 genius

# Remove trait
python wbcli.py trait 3 slow --remove
```

### ⚡ God Powers

```bash
# Disasters
python wbcli.py power meteorite 128 128
python wbcli.py power atomic_bomb 128 128
python wbcli.py power volcano 100 200
python wbcli.py power tornado 100 100
python wbcli.py power earthquake 128 128

# Global effects
python wbcli.py power rain
python wbcli.py power blessing
python wbcli.py power plague
```

### 🏔️ Terrain

```bash
python wbcli.py terrain forest 100 100 --brush 5
python wbcli.py terrain mountain 150 150
python wbcli.py terrain water 200 50 --brush 10
python wbcli.py terrain desert 50 200
python wbcli.py terrain lava 128 128
```

### ⏱️ Time Control

```bash
python wbcli.py time pause         # Pause
python wbcli.py time slow          # 0.1x
python wbcli.py time normal        # 1x
python wbcli.py time fast          # ~3x
python wbcli.py time veryfast      # ~5x
python wbcli.py time sonic         # max
python wbcli.py time 2.5           # numeric
```

### 💾 Save/Load

```bash
# Save with timestamp
python wbcli.py save

# Save with custom name
python wbcli.py save my_world

# Load game
python wbcli.py load my_world

# List saved games
python wbcli.py saves
```

### ⚔️ War

```bash
# Start war between kingdoms
python wbcli.py war "Moria" "Horde"
python wbcli.py war "Elvendon" "Khazar" -t war
```

### 🗺️ Tile Info

```bash
# Single tile
python wbcli.py tile 100 100

# 5x5 area
python wbcli.py tile 100 100 -w 5 -H 5
```

---

## 🌐 REST API

All endpoints at `http://localhost:18888/api/`. Responses in JSON.

| Endpoint | Method | Body | Description |
|---|---|---|---|
| `/status` | GET | — | Full world status |
| `/unit/spawn` | POST | `{race, x?, y?, count?}` | Spawn units |
| `/unit/kill` | POST | `{all? / race? / kingdom?}` | Kill units |
| `/civ/spawn` | POST | `{race, count?, x?, y?, name?}` | Spawn civilization |
| `/terrain` | POST | `{type, x, y, brush?}` | Modify terrain |
| `/power` | POST | `{power, x?, y?}` | Use god power |
| `/time` | POST | `{speed}` | Control speed |
| `/world/save` | POST | `{name?}` | Save world |
| `/world/load` | POST | `{name}` | Load world |
| `/world/list` | GET | — | List saves |
| `/map/tile` | GET | `{x, y, w?, h?}` | Tile information |
| `/units/list` | GET | `{race?, kingdom?, limit?}` | List units |
| `/actor/trait/add` | POST | `{id, trait}` | Add trait |
| `/actor/trait/remove` | POST | `{id, trait}` | Remove trait |
| `/war/start` | POST | `{kingdom1, kingdom2, type?}` | Declare war |

### 📡 cURL Examples

```bash
# Check world status
curl http://localhost:18888/api/status

# Spawn 5 humans at position (100,100)
curl -X POST http://localhost:18888/api/unit/spawn \
  -H "Content-Type: application/json" \
  -d '{"race":"human","x":100,"y":100,"count":5}'

# Set speed to fast
curl -X POST http://localhost:18888/api/time \
  -H "Content-Type: application/json" \
  -d '{"speed":"fast"}'

# Use god power
curl -X POST http://localhost:18888/api/power \
  -H "Content-Type: application/json" \
  -d '{"power":"meteorite","x":128,"y":128}'

# Start a war
curl -X POST http://localhost:18888/api/war/start \
  -H "Content-Type: application/json" \
  -d '{"kingdom1":"Moria","kingdom2":"Horde"}'

# Save the world
curl -X POST http://localhost:18888/api/world/save \
  -H "Content-Type: application/json" \
  -d '{"name":"my_save"}'
```

---

## ⚡ Available God Powers

### Creature spawn
`human`, `elf`, `orc`, `dwarf`, `demon`, `cold_one`, `necromancer`, `druid`, `evil_mage`, `white_mage`, `bandit`, `snowman`, `zombie`, `skeleton`, `dragon`, `UFO`, `fairy`, `greg`, `alien`, `ghost`, `crabzilla`

### Animals
`civ_cat`, `civ_dog`, `civ_fox`, `civ_wolf`, `civ_bear`, `civ_sheep`, `civ_cow`, `civ_rhino`, `civ_rat`, `civ_monkey`, `civ_rabbit`, `civ_chicken`, `civ_goat`, `civ_penguin`, `civ_turtle`, `civ_crocodile`, `civ_snake`, `civ_frog`, `civ_piranha`, `civ_scorpion`, `civ_crab`, `sheep`, `fox`, `wolf`, `bear`, `dog`, `cat`, `rabbit`, `chicken`, `cow`, `rat`, `butterfly`, `bee`, `grasshopper`, `fly`, `beetle`, `ant_blue`, `ant_green`, `ant_black`, `ant_red`, `worm`, `lemon_snail`

### Disasters
`meteorite`, `earthquake`, `tornado`, `volcano`, `lightning`, `fire`, `acid`, `lava`, `plague`, `rain`, `blood_rain`, `cloud_rain`, `cloud_fire`, `cloud_acid`, `cloud_lightning`, `cloud_magic`

### Bombs
`bomb`, `grenade`, `napalm_bomb`, `atomic_bomb`, `antimatter_bomb`, `czar_bomba`, `crab_bomb`, `landmine`, `tnt`, `tnt_timed`, `water_bomb`, `fireworks`

### Effects
`blessing`, `curse`, `shield`, `divine_light`, `inspiration`, `madness`, `sleep`, `coffee`, `zombie_infection`, `mush_spores`, `powerup`, `grey_goo`, `conway`, `finger`, `life_eraser`, `heatray`, `god_finger`, `infinity_coin`, `vortex`, `magnet`

---

## 🧬 Available Traits

### Physical
`miracle_born`, `regeneration`, `blessed`, `immortal`, `giant`, `strong`, `tough`, `fast`, `slow`, `weightless`, `hard_skin`, `crippled`, `fat`, `skinny`, `attractive`, `ugly`

### Mental
`genius`, `wise`, `psychopath`, `paranoid`, `ambitious`, `content`, `peaceful`, `honest`, `greedy`, `lustful`, `deceitful`, `savage`, `barbarian`, `lucky`, `unlucky`, `mad`

### Supernatural
`immortal`, `miracle_born`, `regeneration`, `blessed`, `cursed`, `fireproof`, `acid_proof`, `venomous`, `poison_immunity`, `eagle_eyed`, `night_child`, `light_lamp`, `glowing`, `long_liver`, `boosted_vitality`, `super_health`

### Professions
`miner`, `warrior`, `farmer`, `fisherman`, `hunter`, `gatherer`, `craftsman`, `merchant`, `sailor`, `leader`

### States
`infected`, `zombie`, `mush`, `plague`, `sleepy`, `energized`, `drunk`, `inspired`, `depressed`, `angry`, `scared`, `burning`, `frozen`, `poisoned`, `bleeding`, `stunned`

---

## 🗺️ Terrain Types

| Alias | Real type | Description |
|---|---|---|
| `mountain`, `hill` | `HILL` | Mountain/hill |
| `forest` | `FOREST` | Forest |
| `water`, `ocean`, `deep` | `DEEP_WATER` | Deep ocean |
| `shallow`, `shallow_water` | `SHALLOW_WATER` | Shallow water |
| `sand`, `desert` | `SAND` | Sand/desert |
| `plains`, `grass`, `soil`, `ground` | `GRASS` | Plains/soil |
| `snow`, `ice` | `SNOW` | Snow/ice |
| `lava`, `volcano` | `LAVA` | Lava/volcano |

---

## 🏗️ Project Architecture

```
GenesisIA/
├── worldbox-bridge/                    # Mod C# (.NET Framework 4.8)
│   ├── WorldBoxBridge.csproj           # Project file
│   ├── mod.json                        # Mod metadata
│   ├── icon.png                        # Mod icon
│   ├── BridgeMod.cs                    # Entry point (BasicMod<BridgeMod>)
│   ├── BridgeHttpServer.cs             # HTTP server + router
│   ├── MainThreadInvoker.cs            # Unity main thread queue
│   ├── GameAPI.cs                      # Game API wrapper (reflection)
│   └── Commands/
│       ├── WorldCommands.cs            # status, save, load, units, tiles
│       ├── SpawnCommands.cs            # spawn, kill
│       ├── CivCommands.cs              # civilization spawning
│       ├── PowerCommands.cs            # god powers
│       ├── TerrainCommands.cs          # terrain modification
│       ├── TimeCommands.cs             # time/speed control
│       ├── ModifyCommands.cs           # trait management (add/remove)
│       └── WarCommands.cs              # war declaration
├── wbcli.py                            # Python CLI
└── README.md
```

---

## 🔄 Request Flow

```
CLI / curl / AI
      │
      ▼
HTTP POST http://localhost:18888/api/civ/spawn
      │
      ▼
BridgeHttpServer.RouteRequest()
      │
      ▼
MainThreadInvoker.Invoke(() => CivCommands.SpawnCiv(body))
      │                  ▲
      ▼ (queue)          │ (result)
BridgeMod.Update()  ─────┘
      │
      ▼
CivCommands.SpawnCiv() → GameAPI.SpawnUnit() → loopWithBrush()
```

1. **BridgeMod** loads on game start. Creates a `BridgeHttpServer` on `localhost:18888`.
2. **BridgeHttpServer** listens for HTTP requests on a separate thread.
3. Each request is enqueued in **MainThreadInvoker** because Unity only accepts calls from the main thread.
4. **BridgeMod.Update()** (called every frame by Unity) processes the queue.
5. **GameAPI** uses reflection to access the game's internal API (`Assembly-CSharp-Publicized.dll`).
6. Spawning uses `MapBox.loopWithBrush()` with the game's `GodPower.click_action`.

---

## 🔧 Troubleshooting

### Bridge is not responding
1. Ensure experimental mode is ON
2. Restart the game completely
3. Verify the log shows `"HTTP server started on http://localhost:18888"`

### Spawn returns 0 units created
- Normal behavior. Units are created but the counter is inaccurate.
- Verify with `python wbcli.py status` or `python wbcli.py units --limit 5`.

### Kingdoms don't appear (`totalKingdoms: 0`)
- Units need time to settle and group to form cities.
- Accelerate time: `python wbcli.py time sonic`, wait 10-30s, then `python wbcli.py status`.
- Note: the API may not detect kingdoms even if they appear in-game (known issue).

### Time doesn't progress (`year: 0`)
- Year updates every 12 simulation months.
- Verify the game is not paused: `python wbcli.py time normal`.
- The year counter may show 0 even when the simulation is running (display issue).

### Connection error
- WorldBox is not running, or
- The mod didn't load (check `Player.log` in `%USERPROFILE%\AppData\LocalLow\mkarpenko\WorldBox\`), or
- Port 18888 is blocked by firewall

### Compilation error
- Requires .NET Framework 4.8 Developer Pack.
- NML must have generated `Assembly-CSharp-Publicized.dll` (run the game at least once with NML).

---

## 🤖 AI Integration

> ⚠️ **Important:** WorldBox Bridge runs locally on your PC (`localhost:18888`). It is **not accessible from the internet**. AI providers must run on the same machine or connect locally.

WorldBox Bridge works with these local AI tools:

| Provider | Local Setup |
|---|---|
| **OpenCode** | `.opencode/skills/worldbox-bridge/SKILL.md` — Built-in skill |
| **OpenAI** | VS Code + Python script (uses your local OpenAI API key) |
| **GitHub Copilot** | `.github/copilot-instructions.md` — Copilot in VS Code |
| **Claude** | `mcp-server/worldbox_bridge.py` — MCP server (local) |
| **Cursor AI** | `.cursorrules` — Cursor rules |
| **Windsurf** | `.windsurfrules` — Windsurf rules |
| **Continue.dev** | `~/.continue/config.json` — Custom commands |
| **VS Code** | `.vscode/tasks.json` — Task shortcuts |

📖 **Step-by-step integration guides available in 5 languages:**

| Language | Guide |
|---|---|
| 🇬🇧 English | [AI_INTEGRATION_en.md](AI_INTEGRATION_en.md) |
| 🇪🇸 Español | [AI_INTEGRATION_es.md](AI_INTEGRATION_es.md) |
| 🇫🇷 Français | [AI_INTEGRATION_fr.md](AI_INTEGRATION_fr.md) |
| 🇩🇪 Deutsch | [AI_INTEGRATION_de.md](AI_INTEGRATION_de.md) |
| 🇮🇹 Italiano | [AI_INTEGRATION_it.md](AI_INTEGRATION_it.md) |

> 🌍 Language selector: [AI_INTEGRATION.md](AI_INTEGRATION.md)

### Quick AI System Prompt
```
You control WorldBox via wbcli.py (localhost:18888). Commands: status, spawn, civ, kill, time, power, terrain, trait, war, save, load, units, tile.
Map: 256x256. Races: human, elf, orc, dwarf. Check terrain before spawning. Speed up time to form kingdoms.
Execute: python wbcli.py <command>
```

---

## ⚠️ Known Limitations

- `unitsCreated` counter may be inaccurate
- `sonic` speed may not apply correctly
- Terrain modification (`SetTile`) has limited functionality
- Unit killing is not 100% verified
- Unit health (HP) shows 0 in the CLI
- Kingdoms are detected by name; unnamed kingdoms don't appear
- Save/Load may return Internal Server Error (Unity main thread issue)
- Kingdom detection via API may not work even when kingdoms are visible in-game

---

## 📄 License

MIT
