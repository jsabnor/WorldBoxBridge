# WorldBox Bridge - DE

> 🌍 Auch verfügbar auf: [EN](README_en.md) · [ES](README_es.md) · [FR](README_fr.md) · [IT](README_it.md)

HTTP-Bridge zur Verbindung von **WorldBox - God Simulator** mit externen Werkzeugen (CLI, KI, Scripts). Bietet eine vollständige REST-API auf `localhost:18888` zur Steuerung des Spiels: Zivilisationen erstellen, Götterkräfte einsetzen, Gelände verändern, Zeit steuern, Eigenschaften verwalten und Kriege erklären.

---

## Inhaltsverzeichnis

- [📋 Voraussetzungen](#voraussetzungen)
- [📦 Installation](#installation)
  - [1. Experimentellen Modus aktivieren](#1-experimentellen-modus-aktivieren)
  - [2. NeoModLoader installieren](#2-neomodloader-installieren)
  - [3. WorldBox Bridge installieren](#3-worldbox-bridge-installieren)
  - [4. Installation überprüfen](#4-installation-überprüfen)
  - [5. Aus dem Quellcode kompilieren (Entwicklung)](#5-aus-dem-quellcode-kompilieren-entwicklung)
- [⌨️ CLI-Nutzung](#cli-nutzung)
  - [📊 Weltstatus](#weltstatus)
  - [👥 Einheiten](#einheiten)
  - [🏰 Zivilisationen](#zivilisationen)
  - [🧬 Eigenschaften](#eigenschaften)
  - [⚡ Götterkräfte](#götterkräfte)
  - [🏔️ Gelände](#gelände)
  - [⏱️ Zeitsteuerung](#zeitsteuerung)
  - [💾 Speichern/Laden](#speichernladen)
  - [⚔️ Krieg](#krieg)
  - [🗺️ Kachel-Info](#kachel-info)
- [🌐 REST API](#rest-api)
- [⚡ Verfügbare Götterkräfte](#verfügbare-götterkräfte)
- [🧬 Verfügbare Eigenschaften](#verfügbare-eigenschaften)
- [🗺️ Geländetypen](#geländetypen)
- [🏗️ Projektarchitektur](#projektarchitektur)
- [🔄 Anfrageablauf](#anfrageablauf)
- [🔧 Fehlerbehebung](#fehlerbehebung)
- [⚠️ Bekannte Einschränkungen](#bekannte-einschränkungen)
- [📄 Lizenz](#lizenz)

---

## 📋 Voraussetzungen

| Komponente | Detail |
|---|---|
| **WorldBox** | Über Steam installiert, experimenteller Modus aktiviert |
| **NeoModLoader** | v1.2.0+ in `worldbox_Data/StreamingAssets/mods/` |
| **Python 3** | Für CLI (`wbcli.py`) |
| **.NET Framework 4.8 Dev Pack** | Zum Kompilieren des Mods |

---

## 📦 Installation

### 1. Experimentellen Modus aktivieren

1. Öffnen Sie WorldBox
2. Gehen Sie zu **Settings**
3. Klicken Sie **11 Mal hintereinander** auf das ☰-Symbol (oben rechts), bis der Abschnitt "Experimental" erscheint
4. Aktivieren Sie den Schalter **Experimental Mode → ON**
5. Schließen und öffnen Sie das Spiel erneut

### 2. NeoModLoader installieren

Laden Sie `NeoModLoader.dll` vom [offiziellen GitHub](https://github.com/WorldBoxOpenMods/ModLoader/releases) herunter und legen Sie sie hier ab:

```
C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\
```

### 3. WorldBox Bridge installieren

**Option A — Release herunterladen (empfohlen, keine Kompilierung):**

1. Gehen Sie zu [Releases](https://github.com/jsabnor/WorldBoxBridge/releases)
2. Laden Sie `WorldBoxBridge_v0.2.0.zip` herunter
3. Entpacken Sie die ZIP-Datei. Sie enthält einen `WorldBoxBridge/`-Ordner mit:
   - `WorldBoxBridge.dll`
   - `mod.json`
   - `icon.png`
4. Kopieren Sie den `WorldBoxBridge/`-Ordner nach:
   ```
   C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\
   ```

**Option B — Aus dem Quellcode kompilieren (Entwickler):**

Siehe [Aus dem Quellcode kompilieren](#5-aus-dem-quellcode-kompilieren-entwicklung) unten.

Endgültige Struktur:

```
mods/
├── NeoModLoader.dll
└── WorldBoxBridge/
    ├── WorldBoxBridge.dll
    ├── mod.json
    └── icon.png
```

### 4. Installation überprüfen

Öffnen Sie WorldBox. Im Log (`Player.log`) sollten Sie sehen:

```
[NML]: [WorldBox Bridge]: WorldBox Bridge starting...
[NML]: [Bridge] WorldBox Bridge HTTP server started on http://localhost:18888
```

### 5. Aus dem Quellcode kompilieren (Entwicklung)

```powershell
# Voraussetzung: .NET 8 SDK + .NET Framework 4.8 Developer Pack
$env:Path = "C:\Program Files\dotnet;$env:Path"
dotnet build worldbox-bridge\WorldBoxBridge.csproj

# In den Mods-Ordner kopieren
Copy-Item worldbox-bridge\bin\Debug\net48\WorldBoxBridge.dll `
    "C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\WorldBoxBridge\"
```

---

## ⌨️ CLI-Nutzung

```bash
python wbcli.py <befehl> [optionen]
```

### 📊 Weltstatus

```bash
python wbcli.py status
```

**Antwortfelder:** Weltgröße, Jahr, Gesamteinheiten, Königreiche, Zeitskala, Pause, Bevölkerung nach Rasse.

### 👥 Einheiten

```bash
# Alle Einheiten auflisten (Limit 100)
python wbcli.py units

# Nach Rasse filtern
python wbcli.py units --race elf

# Nach Königreich filtern
python wbcli.py units --kingdom "Moria"

# Ergebnisse begrenzen
python wbcli.py units --limit 50
```

**Felder pro Einheit:** id, Rasse, Königreich, Position (x,y), Gesundheit, Alter, Eigenschaften.

### 🏰 Zivilisationen

```bash
# Zivilisation erstellen
python wbcli.py civ human -n 10 -x 60 -y 60
python wbcli.py civ elf -n 10 -x 180 -y 60 --name "Ewiger Wald"
python wbcli.py civ orc -n 10 -x 60 -y 180 --name "Horde"
python wbcli.py civ dwarf -n 10 -x 180 -y 180
```

**Verfügbare Rassen:** `human`, `elf`, `orc`, `dwarf`

### Einzelne Einheiten

```bash
# Einheiten spawnen
python wbcli.py spawn human 5 -x 100 -y 100

# Einheiten töten
python wbcli.py kill --all
python wbcli.py kill --race orc
python wbcli.py kill --kingdom "Moria"
```

### 🧬 Eigenschaften

```bash
# Eigenschaft hinzufügen
python wbcli.py trait 1 immortal
python wbcli.py trait 2 genius

# Eigenschaft entfernen
python wbcli.py trait 3 slow --remove
```

### ⚡ Götterkräfte

```bash
# Katastrophen
python wbcli.py power meteorite 128 128
python wbcli.py power atomic_bomb 128 128
python wbcli.py power volcano 100 200
python wbcli.py power tornado 100 100
python wbcli.py power earthquake 128 128

# Globale Effekte
python wbcli.py power rain
python wbcli.py power blessing
python wbcli.py power plague
```

### 🏔️ Gelände

```bash
python wbcli.py terrain forest 100 100 --brush 5
python wbcli.py terrain mountain 150 150
python wbcli.py terrain water 200 50 --brush 10
python wbcli.py terrain desert 50 200
python wbcli.py terrain lava 128 128
```

### ⏱️ Zeitsteuerung

```bash
python wbcli.py time pause         # Pause
python wbcli.py time slow          # Langsam (0.1x)
python wbcli.py time normal        # Normal (1x)
python wbcli.py time fast          # Schnell (~3x)
python wbcli.py time veryfast      # Sehr schnell (~5x)
python wbcli.py time sonic         # Maximal (~10x)
python wbcli.py time 2.5           # Numerischer Wert
```

### 💾 Speichern/Laden

```bash
# Mit Zeitstempel speichern
python wbcli.py save

# Mit benutzerdefiniertem Namen speichern
python wbcli.py save meine_welt

# Spiel laden
python wbcli.py load meine_welt

# Gespeicherte Spiele auflisten
python wbcli.py saves
```

### ⚔️ Krieg

```bash
# Krieg zwischen Königreichen erklären
python wbcli.py war "Moria" "Horde"
python wbcli.py war "Elvendon" "Khazar" -t war
```

### 🗺️ Kachel-Info

```bash
# Einzelne Kachel
python wbcli.py tile 100 100

# 5x5 Bereich
python wbcli.py tile 100 100 -w 5 -H 5
```

---

## 🌐 REST API

Alle Endpunkte unter `http://localhost:18888/api/`. Antworten in JSON.

| Endpunkt | Methode | Body | Beschreibung |
|---|---|---|---|
| `/status` | GET | — | Vollständiger Weltstatus |
| `/unit/spawn` | POST | `{race, x?, y?, count?}` | Einheiten spawnen |
| `/unit/kill` | POST | `{all? / race? / kingdom?}` | Einheiten töten |
| `/civ/spawn` | POST | `{race, count?, x?, y?, name?}` | Zivilisation spawnen |
| `/terrain` | POST | `{type, x, y, brush?}` | Gelände ändern |
| `/power` | POST | `{power, x?, y?}` | Götterkraft einsetzen |
| `/time` | POST | `{speed}` | Geschwindigkeit steuern |
| `/world/save` | POST | `{name?}` | Welt speichern |
| `/world/load` | POST | `{name}` | Welt laden |
| `/world/list` | GET | — | Speicherstände auflisten |
| `/map/tile` | GET | `{x, y, w?, h?}` | Kachel-Informationen |
| `/units/list` | GET | `{race?, kingdom?, limit?}` | Einheiten auflisten |
| `/actor/trait/add` | POST | `{id, trait}` | Eigenschaft hinzufügen |
| `/actor/trait/remove` | POST | `{id, trait}` | Eigenschaft entfernen |
| `/war/start` | POST | `{kingdom1, kingdom2, type?}` | Krieg erklären |

### 📡 Beispiele mit curl

```bash
# Weltstatus
curl http://localhost:18888/api/status

# 5 Menschen an Position (100,100) spawnen
curl -X POST http://localhost:18888/api/unit/spawn \
  -H "Content-Type: application/json" \
  -d '{"race":"human","x":100,"y":100,"count":5}'

# Schnelle Geschwindigkeit
curl -X POST http://localhost:18888/api/time \
  -H "Content-Type: application/json" \
  -d '{"speed":"fast"}'

# Götterkraft einsetzen
curl -X POST http://localhost:18888/api/power \
  -H "Content-Type: application/json" \
  -d '{"power":"meteorite","x":128,"y":128}'

# Krieg erklären
curl -X POST http://localhost:18888/api/war/start \
  -H "Content-Type: application/json" \
  -d '{"kingdom1":"Moria","kingdom2":"Horde"}'

# Welt speichern
curl -X POST http://localhost:18888/api/world/save \
  -H "Content-Type: application/json" \
  -d '{"name":"mein_save"}'
```

---

## ⚡ Verfügbare Götterkräfte

### Kreaturen spawnen
`human`, `elf`, `orc`, `dwarf`, `demon`, `cold_one`, `necromancer`, `druid`, `evil_mage`, `white_mage`, `bandit`, `snowman`, `zombie`, `skeleton`, `dragon`, `UFO`, `fairy`, `greg`, `alien`, `ghost`, `crabzilla`

### Tiere
`civ_cat`, `civ_dog`, `civ_fox`, `civ_wolf`, `civ_bear`, `civ_sheep`, `civ_cow`, `civ_rhino`, `civ_rat`, `civ_monkey`, `civ_rabbit`, `civ_chicken`, `civ_goat`, `civ_penguin`, `civ_turtle`, `civ_crocodile`, `civ_snake`, `civ_frog`, `civ_piranha`, `civ_scorpion`, `civ_crab`, `sheep`, `fox`, `wolf`, `bear`, `dog`, `cat`, `rabbit`, `chicken`, `cow`, `rat`, `butterfly`, `bee`, `grasshopper`, `fly`, `beetle`, `ant_blue`, `ant_green`, `ant_black`, `ant_red`, `worm`, `lemon_snail`

### Katastrophen
`meteorite`, `earthquake`, `tornado`, `volcano`, `lightning`, `fire`, `acid`, `lava`, `plague`, `rain`, `blood_rain`, `cloud_rain`, `cloud_fire`, `cloud_acid`, `cloud_lightning`, `cloud_magic`

### Bomben
`bomb`, `grenade`, `napalm_bomb`, `atomic_bomb`, `antimatter_bomb`, `czar_bomba`, `crab_bomb`, `landmine`, `tnt`, `tnt_timed`, `water_bomb`, `fireworks`

### Effekte
`blessing`, `curse`, `shield`, `divine_light`, `inspiration`, `madness`, `sleep`, `coffee`, `zombie_infection`, `mush_spores`, `powerup`, `grey_goo`, `conway`, `finger`, `life_eraser`, `heatray`, `god_finger`, `infinity_coin`, `vortex`, `magnet`

---

## 🧬 Verfügbare Eigenschaften

### Physisch
`miracle_born`, `regeneration`, `blessed`, `immortal`, `giant`, `strong`, `tough`, `fast`, `slow`, `weightless`, `hard_skin`, `crippled`, `fat`, `skinny`, `attractive`, `ugly`

### Mental
`genius`, `wise`, `psychopath`, `paranoid`, `ambitious`, `content`, `peaceful`, `honest`, `greedy`, `lustful`, `deceitful`, `savage`, `barbarian`, `lucky`, `unlucky`, `mad`

### Übernatürlich
`immortal`, `miracle_born`, `regeneration`, `blessed`, `cursed`, `fireproof`, `acid_proof`, `venomous`, `poison_immunity`, `eagle_eyed`, `night_child`, `light_lamp`, `glowing`, `long_liver`, `boosted_vitality`, `super_health`

### Berufe
`miner`, `warrior`, `farmer`, `fisherman`, `hunter`, `gatherer`, `craftsman`, `merchant`, `sailor`, `leader`

### Zustände
`infected`, `zombie`, `mush`, `plague`, `sleepy`, `energized`, `drunk`, `inspired`, `depressed`, `angry`, `scared`, `burning`, `frozen`, `poisoned`, `bleeding`, `stunned`

---

## 🗺️ Geländetypen

| Alias | Echter Typ | Beschreibung |
|---|---|---|
| `mountain`, `hill` | `HILL` | Berg/Hügel |
| `forest` | `FOREST` | Wald |
| `water`, `ocean`, `deep` | `DEEP_WATER` | Tiefer Ozean |
| `shallow`, `shallow_water` | `SHALLOW_WATER` | Flachwasser |
| `sand`, `desert` | `SAND` | Sand/Wüste |
| `plains`, `grass`, `soil`, `ground` | `GRASS` | Ebene/Boden |
| `snow`, `ice` | `SNOW` | Schnee/Eis |
| `lava`, `volcano` | `LAVA` | Lava/Vulkan |

---

## 🏗️ Projektarchitektur

```
GenesisIA/
├── worldbox-bridge/                    # C# Mod (.NET Framework 4.8)
│   ├── WorldBoxBridge.csproj           # Projektdatei
│   ├── mod.json                        # Mod-Metadaten
│   ├── icon.png                        # Mod-Icon
│   ├── BridgeMod.cs                    # Einstiegspunkt (BasicMod<BridgeMod>)
│   ├── BridgeHttpServer.cs             # HTTP-Server + Router
│   ├── MainThreadInvoker.cs            # Warteschlange für Unity-Hauptthread
│   ├── GameAPI.cs                      # Wrapper für Spiel-API (Reflection)
│   └── Commands/
│       ├── WorldCommands.cs            # status, save, load, Einheiten, Kacheln
│       ├── SpawnCommands.cs            # spawn, kill
│       ├── CivCommands.cs              # Zivilisationen spawnen
│       ├── PowerCommands.cs            # Götterkräfte
│       ├── TerrainCommands.cs          # Geländemodifikation
│       ├── TimeCommands.cs             # Zeit-/Geschwindigkeitssteuerung
│       ├── ModifyCommands.cs           # Eigenschaftenverwaltung (hinzufügen/entfernen)
│       └── WarCommands.cs              # Kriegserklärung
├── wbcli.py                            # Python CLI
└── README.md
```

---

## 🔄 Anfrageablauf

```
CLI / curl / KI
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
      ▼ (Warteschlange)  │ (Ergebnis)
BridgeMod.Update()  ─────┘
      │
      ▼
CivCommands.SpawnCiv() → GameAPI.SpawnUnit() → loopWithBrush()
```

1. **BridgeMod** lädt beim Spielstart. Erstellt einen `BridgeHttpServer` auf `localhost:18888`.
2. **BridgeHttpServer** hört HTTP-Anfragen in einem separaten Thread.
3. Jede Anfrage wird in **MainThreadInvoker** eingereiht, da Unity nur Aufrufe vom Hauptthread akzeptiert.
4. **BridgeMod.Update()** (von Unity jeden Frame aufgerufen) verarbeitet die Warteschlange.
5. **GameAPI** verwendet Reflection für den Zugriff auf die interne Spiel-API (`Assembly-CSharp-Publicized.dll`).
6. Das Spawnen verwendet `MapBox.loopWithBrush()` mit den `GodPower.click_action` des Spiels.

---

## 🔧 Fehlerbehebung

### Bridge antwortet nicht
1. Stellen Sie sicher, dass der experimentelle Modus aktiviert ist
2. Starten Sie das Spiel vollständig neu
3. Überprüfen Sie, ob das Log `"HTTP server started on http://localhost:18888"` anzeigt

### Spawn liefert 0 erstellte Einheiten
- Normales Verhalten. Einheiten werden erstellt, aber der Zähler ist ungenau.
- Überprüfen Sie mit `python wbcli.py status` oder `python wbcli.py units --limit 5`.

### Königreiche erscheinen nicht (`totalKingdoms: 0`)
- Einheiten brauchen Zeit, um sich zu gruppieren und Städte zu bilden.
- Zeit beschleunigen: `python wbcli.py time sonic`, 10-30s warten, dann `python wbcli.py status`.
- Hinweis: Die API erkennt Königreiche möglicherweise nicht, auch wenn sie im Spiel sichtbar sind (bekanntes Problem).

### Zeit läuft nicht (`year: 0`)
- Das Jahr wird alle 12 Simulationsmonate aktualisiert.
- Überprüfen Sie, ob das Spiel pausiert ist: `python wbcli.py time normal`.
- Der Jahreszähler kann 0 anzeigen, auch wenn die Simulation läuft (Anzeigeproblem).

### Verbindungsfehler
- WorldBox läuft nicht, oder
- Der Mod wurde nicht geladen (überprüfen Sie `Player.log` in `%USERPROFILE%\AppData\LocalLow\mkarpenko\WorldBox\`), oder
- Port 18888 wird von der Firewall blockiert

### Kompilierungsfehler
- Erfordert .NET Framework 4.8 Developer Pack.
- NML muss `Assembly-CSharp-Publicized.dll` generiert haben (Spiel mindestens einmal mit NML ausführen).

---

## ⚠️ Bekannte Einschränkungen

- Der `unitsCreated`-Zähler kann ungenau sein
- Die `sonic`-Geschwindigkeit wird möglicherweise nicht korrekt angewendet
- Geländemodifikation (`SetTile`) ist nicht voll funktionsfähig
- Das Töten von Einheiten ist nicht zu 100% verifiziert
- Gesundheit (HP) der Einheiten zeigt 0 in der CLI
- Königreiche werden nach Namen erkannt; unbenannte Königreiche erscheinen nicht
- Speichern/Laden kann Internal Server Error zurückgeben (Unity-Hauptthread-Problem)
- Königreicherkennung über API kann fehlschlagen, selbst wenn sie im Spiel sichtbar sind

---

## 🤖 KI-Integration

> ⚠️ **Wichtig:** WorldBox Bridge läuft lokal auf Ihrem PC (`localhost:18888`). Es ist **nicht aus dem Internet erreichbar.** KI-Anbieter müssen auf demselben Rechner ausgeführt werden.

WorldBox Bridge funktioniert mit diesen lokalen KI-Tools:

| Anbieter | Lokale Einrichtung |
|---|---|
| **OpenCode** | `.opencode/skills/worldbox-bridge/SKILL.md` — Integrierter Skill |
| **OpenAI** | VS Code + Python-Skript (verwendet Ihren lokalen OpenAI-API-Schlüssel) |
| **GitHub Copilot** | `.github/copilot-instructions.md` — Copilot in VS Code |
| **Claude** | `mcp-server/worldbox_bridge.py` — MCP-Server (lokal) |
| **Cursor AI** | `.cursorrules` — Cursor-Regeln |
| **Windsurf** | `.windsurfrules` — Windsurf-Regeln |
| **Continue.dev** | `~/.continue/config.json` — Benutzerdefinierte Befehle |
| **VS Code** | `.vscode/tasks.json` — Aufgabenverknüpfungen |

📖 **Schritt-für-Schritt-Integrationsleitfäden in 5 Sprachen:**

| Sprache | Leitfaden |
|---|---|
| 🇬🇧 English | [AI_INTEGRATION_en.md](AI_INTEGRATION_en.md) |
| 🇪🇸 Español | [AI_INTEGRATION_es.md](AI_INTEGRATION_es.md) |
| 🇫🇷 Français | [AI_INTEGRATION_fr.md](AI_INTEGRATION_fr.md) |
| 🇩🇪 Deutsch | [AI_INTEGRATION_de.md](AI_INTEGRATION_de.md) |
| 🇮🇹 Italiano | [AI_INTEGRATION_it.md](AI_INTEGRATION_it.md) |

> 🌍 Sprachauswahl: [AI_INTEGRATION.md](AI_INTEGRATION.md)

### Schneller KI-Prompt
```
Du steuerst WorldBox über wbcli.py (localhost:18888). Befehle: status, spawn, civ, kill, time, power, terrain, trait, war, save, load, units, tile.
Karte: 256x256. Rassen: human, elf, orc, dwarf. Prüfe das Gelände vor dem Spawnen. Beschleunige die Zeit, um Königreiche zu bilden.
Ausführen mit: python wbcli.py <befehl>
```

---

## 📄 Lizenz

MIT
