# WorldBox Bridge - IT

> 🌍 Disponibile anche in: [EN](README_en.md) · [ES](README_es.md) · [FR](README_fr.md) · [DE](README_de.md)

Ponte HTTP per connettere **WorldBox - God Simulator** a strumenti esterni (CLI, IA, script). Espone un'API REST completa su `localhost:18888` per controllare il gioco: creare civiltà, usare poteri divini, modificare il terreno, controllare il tempo, gestire i tratti e dichiarare guerre.

---

## Indice

- [📋 Requisiti](#requisiti)
- [📦 Installazione](#installazione)
  - [1. Attivare la modalità sperimentale](#1-attivare-la-modalità-sperimentale)
  - [2. Installare NeoModLoader](#2-installare-neomodloader)
  - [3. Installare WorldBox Bridge](#3-installare-worldbox-bridge)
  - [4. Verificare l'installazione](#4-verificare-linstallazione)
  - [5. Compilare dal sorgente (sviluppo)](#5-compilare-dal-sorgente-sviluppo)
- [⌨️ Utilizzo della CLI](#utilizzo-della-cli)
  - [📊 Stato del Mondo](#stato-del-mondo)
  - [👥 Unità](#unità)
  - [🏰 Civiltà](#civiltà)
  - [🧬 Tratti](#tratti)
  - [⚡ Poteri Divini](#poteri-divini)
  - [🏔️ Terreno](#terreno)
  - [⏱️ Controllo del Tempo](#controllo-del-tempo)
  - [💾 Salvare/Caricare](#salvarecaricare)
  - [⚔️ Guerra](#guerra)
  - [🗺️ Info Tile](#info-tile)
- [🌐 API REST](#api-rest)
- [⚡ Poteri Divini Disponibili](#poteri-divini-disponibili)
- [🧬 Tratti Disponibili](#tratti-disponibili)
- [🗺️ Tipi di Terreno](#tipi-di-terreno)
- [🏗️ Architettura del Progetto](#architettura-del-progetto)
- [🔄 Flusso delle Richieste](#flusso-delle-richieste)
- [🔧 Risoluzione dei Problemi](#risoluzione-dei-problemi)
- [⚠️ Limitazioni Note](#limitazioni-note)
- [🤖 Integrazione IA](#integrazione-ia)
- [📄 Licenza](#licenza)

---

## 📋 Requisiti

| Componente | Dettaglio |
|---|---|
| **WorldBox** | Installato via Steam, modalità sperimentale attivata |
| **NeoModLoader** | v1.2.0+ in `worldbox_Data/StreamingAssets/mods/` |
| **Python 3** | Per la CLI (`wbcli.py`) |
| **.NET Framework 4.8 Dev Pack** | Per compilare il mod |

---

## 📦 Installazione

### 1. Attivare la modalità sperimentale

1. Apri WorldBox
2. Vai su **Settings**
3. Clicca sull'icona ☰ (angolo in alto a destra) **11 volte di fila** fino a quando appare la sezione "Experimental"
4. Attiva l'interruttore **Experimental Mode → ON**
5. Chiudi e riapri il gioco

### 2. Installare NeoModLoader

Scarica `NeoModLoader.dll` dal [GitHub ufficiale](https://github.com/WorldBoxOpenMods/ModLoader/releases) e posizionalo in:

```
C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\
```

### 3. Installare WorldBox Bridge

**Opzione A — Scarica Release (consigliato, senza compilazione):**

1. Vai su [Releases](https://github.com/jsabnor/WorldBoxBridge/releases)
2. Scarica `WorldBoxBridge_v0.1.0.zip`
3. Estrai lo zip. Contiene una cartella `WorldBoxBridge/` con:
   - `WorldBoxBridge.dll`
   - `mod.json`
   - `icon.png`
4. Copia la cartella `WorldBoxBridge/` in:
   ```
   C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\
   ```

**Opzione B — Compilare dal sorgente (sviluppatori):**

Vedi [Compilare dal sorgente](#5-compilare-dal-sorgente-sviluppo) sotto.

Struttura finale:

```
mods/
├── NeoModLoader.dll
└── WorldBoxBridge/
    ├── WorldBoxBridge.dll
    ├── mod.json
    └── icon.png
```

### 4. Verificare l'installazione

Apri WorldBox. Nel log (`Player.log`) dovresti vedere:

```
[NML]: [WorldBox Bridge]: WorldBox Bridge starting...
[NML]: [Bridge] WorldBox Bridge HTTP server started on http://localhost:18888
```

### 5. Compilare dal sorgente (sviluppo)

```powershell
# Requisito: .NET 8 SDK + .NET Framework 4.8 Developer Pack
$env:Path = "C:\Program Files\dotnet;$env:Path"
dotnet build worldbox-bridge\WorldBoxBridge.csproj

# Copiare nella cartella mods
Copy-Item worldbox-bridge\bin\Debug\net48\WorldBoxBridge.dll `
    "C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\WorldBoxBridge\"
```

---

## ⌨️ Utilizzo della CLI

```bash
python wbcli.py <comando> [opzioni]
```

### 📊 Stato del Mondo

```bash
python wbcli.py status
```

**Campi di risposta:** dimensioni del mondo, anno, unità totali, regni, scala temporale, pausa, popolazione per razza.

### 👥 Unità

```bash
# Elencare tutte le unità (limite 100)
python wbcli.py units

# Filtrare per razza
python wbcli.py units --race elf

# Filtrare per regno
python wbcli.py units --kingdom "Moria"

# Limitare i risultati
python wbcli.py units --limit 50
```

**Campi per unità:** id, razza, regno, posizione (x,y), salute, età, tratti.

### 🏰 Civiltà

```bash
# Creare una civiltà
python wbcli.py civ human -n 10 -x 60 -y 60
python wbcli.py civ elf -n 10 -x 180 -y 60 --name "Foresta Eterna"
python wbcli.py civ orc -n 10 -x 60 -y 180 --name "Orda"
python wbcli.py civ dwarf -n 10 -x 180 -y 180
```

**Razze disponibili:** `human`, `elf`, `orc`, `dwarf`

### Unità individuali

```bash
# Generare unità
python wbcli.py spawn human 5 -x 100 -y 100

# Uccidere unità
python wbcli.py kill --all
python wbcli.py kill --race orc
python wbcli.py kill --kingdom "Moria"
```

### 🧬 Tratti

```bash
# Aggiungere tratto
python wbcli.py trait 1 immortal
python wbcli.py trait 2 genius

# Rimuovere tratto
python wbcli.py trait 3 slow --remove
```

### ⚡ Poteri Divini

```bash
# Disastri
python wbcli.py power meteorite 128 128
python wbcli.py power atomic_bomb 128 128
python wbcli.py power volcano 100 200
python wbcli.py power tornado 100 100
python wbcli.py power earthquake 128 128

# Effetti globali
python wbcli.py power rain
python wbcli.py power blessing
python wbcli.py power plague
```

### 🏔️ Terreno

```bash
python wbcli.py terrain forest 100 100 --brush 5
python wbcli.py terrain mountain 150 150
python wbcli.py terrain water 200 50 --brush 10
python wbcli.py terrain desert 50 200
python wbcli.py terrain lava 128 128
```

### ⏱️ Controllo del Tempo

```bash
python wbcli.py time pause         # Pausa
python wbcli.py time slow          # Lento (0.1x)
python wbcli.py time normal        # Normale (1x)
python wbcli.py time fast          # Veloce (~3x)
python wbcli.py time veryfast      # Molto veloce (~5x)
python wbcli.py time sonic         # Massimo (~10x)
python wbcli.py time 2.5           # Valore numerico
```

### 💾 Salvare/Caricare

```bash
# Salvare con timestamp
python wbcli.py save

# Salvare con nome personalizzato
python wbcli.py save mio_mondo

# Caricare partita
python wbcli.py load mio_mondo

# Elencare partite salvate
python wbcli.py saves
```

### ⚔️ Guerra

```bash
# Dichiarare guerra tra regni
python wbcli.py war "Moria" "Orda"
python wbcli.py war "Elvendon" "Khazar" -t war
```

### 🗺️ Info Tile

```bash
# Tile singola
python wbcli.py tile 100 100

# Area 5x5
python wbcli.py tile 100 100 -w 5 -H 5
```

---

## 🌐 API REST

Tutti gli endpoint su `http://localhost:18888/api/`. Risposte in JSON.

| Endpoint | Metodo | Body | Descrizione |
|---|---|---|---|
| `/status` | GET | — | Stato completo del mondo |
| `/unit/spawn` | POST | `{race, x?, y?, count?}` | Generare unità |
| `/unit/kill` | POST | `{all? / race? / kingdom?}` | Uccidere unità |
| `/civ/spawn` | POST | `{race, count?, x?, y?, name?}` | Creare civiltà |
| `/terrain` | POST | `{type, x, y, brush?}` | Modificare terreno |
| `/power` | POST | `{power, x?, y?}` | Usare potere divino |
| `/time` | POST | `{speed}` | Controllare velocità |
| `/world/save` | POST | `{name?}` | Salvare mondo |
| `/world/load` | POST | `{name}` | Caricare mondo |
| `/world/list` | GET | — | Elencare salvataggi |
| `/map/tile` | GET | `{x, y, w?, h?}` | Info tile |
| `/units/list` | GET | `{race?, kingdom?, limit?}` | Elencare unità |
| `/actor/trait/add` | POST | `{id, trait}` | Aggiungere tratto |
| `/actor/trait/remove` | POST | `{id, trait}` | Rimuovere tratto |
| `/war/start` | POST | `{kingdom1, kingdom2, type?}` | Dichiarare guerra |

### 📡 Esempi con curl

```bash
# Stato del mondo
curl http://localhost:18888/api/status

# Generare 5 umani alla posizione (100,100)
curl -X POST http://localhost:18888/api/unit/spawn \
  -H "Content-Type: application/json" \
  -d '{"race":"human","x":100,"y":100,"count":5}'

# Velocità veloce
curl -X POST http://localhost:18888/api/time \
  -H "Content-Type: application/json" \
  -d '{"speed":"fast"}'

# Usare potere divino
curl -X POST http://localhost:18888/api/power \
  -H "Content-Type: application/json" \
  -d '{"power":"meteorite","x":128,"y":128}'

# Dichiarare guerra
curl -X POST http://localhost:18888/api/war/start \
  -H "Content-Type: application/json" \
  -d '{"kingdom1":"Moria","kingdom2":"Orda"}'

# Salvare il mondo
curl -X POST http://localhost:18888/api/world/save \
  -H "Content-Type: application/json" \
  -d '{"name":"mio_salvataggio"}'
```

---

## ⚡ Poteri Divini Disponibili

### Generazione creature
`human`, `elf`, `orc`, `dwarf`, `demon`, `cold_one`, `necromancer`, `druid`, `evil_mage`, `white_mage`, `bandit`, `snowman`, `zombie`, `skeleton`, `dragon`, `UFO`, `fairy`, `greg`, `alien`, `ghost`, `crabzilla`

### Animali
`civ_cat`, `civ_dog`, `civ_fox`, `civ_wolf`, `civ_bear`, `civ_sheep`, `civ_cow`, `civ_rhino`, `civ_rat`, `civ_monkey`, `civ_rabbit`, `civ_chicken`, `civ_goat`, `civ_penguin`, `civ_turtle`, `civ_crocodile`, `civ_snake`, `civ_frog`, `civ_piranha`, `civ_scorpion`, `civ_crab`, `sheep`, `fox`, `wolf`, `bear`, `dog`, `cat`, `rabbit`, `chicken`, `cow`, `rat`, `butterfly`, `bee`, `grasshopper`, `fly`, `beetle`, `ant_blue`, `ant_green`, `ant_black`, `ant_red`, `worm`, `lemon_snail`

### Disastri
`meteorite`, `earthquake`, `tornado`, `volcano`, `lightning`, `fire`, `acid`, `lava`, `plague`, `rain`, `blood_rain`, `cloud_rain`, `cloud_fire`, `cloud_acid`, `cloud_lightning`, `cloud_magic`

### Bombe
`bomb`, `grenade`, `napalm_bomb`, `atomic_bomb`, `antimatter_bomb`, `czar_bomba`, `crab_bomb`, `landmine`, `tnt`, `tnt_timed`, `water_bomb`, `fireworks`

### Effetti
`blessing`, `curse`, `shield`, `divine_light`, `inspiration`, `madness`, `sleep`, `coffee`, `zombie_infection`, `mush_spores`, `powerup`, `grey_goo`, `conway`, `finger`, `life_eraser`, `heatray`, `god_finger`, `infinity_coin`, `vortex`, `magnet`

---

## 🧬 Tratti Disponibili

### Fisici
`miracle_born`, `regeneration`, `blessed`, `immortal`, `giant`, `strong`, `tough`, `fast`, `slow`, `weightless`, `hard_skin`, `crippled`, `fat`, `skinny`, `attractive`, `ugly`

### Mentali
`genius`, `wise`, `psychopath`, `paranoid`, `ambitious`, `content`, `peaceful`, `honest`, `greedy`, `lustful`, `deceitful`, `savage`, `barbarian`, `lucky`, `unlucky`, `mad`

### Soprannaturali
`immortal`, `miracle_born`, `regeneration`, `blessed`, `cursed`, `fireproof`, `acid_proof`, `venomous`, `poison_immunity`, `eagle_eyed`, `night_child`, `light_lamp`, `glowing`, `long_liver`, `boosted_vitality`, `super_health`

### Professioni
`miner`, `warrior`, `farmer`, `fisherman`, `hunter`, `gatherer`, `craftsman`, `merchant`, `sailor`, `leader`

### Stati
`infected`, `zombie`, `mush`, `plague`, `sleepy`, `energized`, `drunk`, `inspired`, `depressed`, `angry`, `scared`, `burning`, `frozen`, `poisoned`, `bleeding`, `stunned`

---

## 🗺️ Tipi di Terreno

| Alias | Tipo reale | Descrizione |
|---|---|---|
| `mountain`, `hill` | `HILL` | Montagna/collina |
| `forest` | `FOREST` | Foresta |
| `water`, `ocean`, `deep` | `DEEP_WATER` | Oceano profondo |
| `shallow`, `shallow_water` | `SHALLOW_WATER` | Acqua bassa |
| `sand`, `desert` | `SAND` | Sabbia/deserto |
| `plains`, `grass`, `soil`, `ground` | `GRASS` | Pianura/suolo |
| `snow`, `ice` | `SNOW` | Neve/ghiaccio |
| `lava`, `volcano` | `LAVA` | Lava/vulcano |

---

## 🏗️ Architettura del Progetto

```
GenesisIA/
├── worldbox-bridge/                    # Mod C# (.NET Framework 4.8)
│   ├── WorldBoxBridge.csproj           # File di progetto
│   ├── mod.json                        # Metadati del mod
│   ├── icon.png                        # Icona del mod
│   ├── BridgeMod.cs                    # Punto di ingresso (BasicMod<BridgeMod>)
│   ├── BridgeHttpServer.cs             # Server HTTP + router
│   ├── MainThreadInvoker.cs            # Coda per Unity main thread
│   ├── GameAPI.cs                      # Wrapper dell'API del gioco (reflection)
│   └── Commands/
│       ├── WorldCommands.cs            # status, save, load, unità, tile
│       ├── SpawnCommands.cs            # spawn, kill
│       ├── CivCommands.cs              # creazione civiltà
│       ├── PowerCommands.cs            # poteri divini
│       ├── TerrainCommands.cs          # modifica terreno
│       ├── TimeCommands.cs             # controllo tempo/velocità
│       ├── ModifyCommands.cs           # gestione tratti (aggiungi/rimuovi)
│       └── WarCommands.cs              # dichiarazione guerre
├── wbcli.py                            # CLI in Python
└── README.md
```

---

## 🔄 Flusso delle Richieste

```
CLI / curl / IA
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
      ▼ (coda)           │ (risultato)
BridgeMod.Update()  ─────┘
      │
      ▼
CivCommands.SpawnCiv() → GameAPI.SpawnUnit() → loopWithBrush()
```

1. **BridgeMod** si carica all'avvio del gioco. Crea un `BridgeHttpServer` su `localhost:18888`.
2. **BridgeHttpServer** ascolta le richieste HTTP su un thread separato.
3. Ogni richiesta viene accodata in **MainThreadInvoker** perché Unity accetta chiamate solo dal thread principale.
4. **BridgeMod.Update()** (chiamato ogni frame da Unity) elabora la coda.
5. **GameAPI** usa la reflection per accedere all'API interna del gioco (`Assembly-CSharp-Publicized.dll`).
6. Lo spawn usa `MapBox.loopWithBrush()` con i `GodPower.click_action` del gioco.

---

## 🔧 Risoluzione dei Problemi

### Il bridge non risponde
1. Assicurati che la modalità sperimentale sia attivata
2. Riavvia completamente il gioco
3. Verifica che il log mostri `"HTTP server started on http://localhost:18888"`

### Lo spawn restituisce 0 unità create
- Comportamento normale. Le unità vengono create ma il contatore è impreciso.
- Verifica con `python wbcli.py status` o `python wbcli.py units --limit 5`.

### I regni non appaiono (`totalKingdoms: 0`)
- Le unità hanno bisogno di tempo per raggrupparsi e formare città.
- Accelera il tempo: `python wbcli.py time sonic`, attendi 10-30s, poi `python wbcli.py status`.
- Nota: l'API potrebbe non rilevare i regni anche se appaiono nel gioco (problema noto).

### Il tempo non avanza (`year: 0`)
- L'anno si aggiorna ogni 12 mesi di simulazione.
- Verifica che non sia in pausa: `python wbcli.py time normal`.
- Il contatore degli anni può mostrare 0 anche se la simulazione è in esecuzione (problema di visualizzazione).

### Errore di connessione
- WorldBox non è in esecuzione, o
- Il mod non si è caricato (controlla `Player.log` in `%USERPROFILE%\AppData\LocalLow\mkarpenko\WorldBox\`), o
- La porta 18888 è bloccata dal firewall

### Errore di compilazione
- Richiede .NET Framework 4.8 Developer Pack.
- NML deve aver generato `Assembly-CSharp-Publicized.dll` (esegui il gioco almeno una volta con NML).

---

## ⚠️ Limitazioni Note

- Il contatore `unitsCreated` può essere impreciso
- La velocità `sonic` potrebbe non essere applicata correttamente
- La modifica del terreno (`SetTile`) non è completamente funzionale
- L'uccisione di unità non è verificata al 100%
- La salute (HP) delle unità mostra 0 nella CLI
- I regni sono rilevati per nome; i regni senza nome non appaiono
- Salvare/Caricare può restituire Internal Server Error (problema thread principale Unity)
- Il rilevamento dei regni via API potrebbe fallire anche se sono visibili nel gioco

---

## 🤖 Integrazione IA

> ⚠️ **Importante:** WorldBox Bridge viene eseguito localmente sul tuo PC (`localhost:18888`). **Non è accessibile da Internet.** I provider IA devono essere eseguiti sulla stessa macchina.

WorldBox Bridge funziona con questi strumenti IA locali:

| Provider | Configurazione Locale |
|---|---|
| **OpenCode** | `.opencode/skills/worldbox-bridge/SKILL.md` — Skill integrato |
| **OpenAI** | VS Code + script Python (usa la tua API key OpenAI locale) |
| **GitHub Copilot** | `.github/copilot-instructions.md` — Copilot in VS Code |
| **Claude** | `mcp-server/worldbox_bridge.py` — Server MCP (locale) |
| **Cursor AI** | `.cursorrules` — Regole Cursor |
| **Windsurf** | `.windsurfrules` — Regole Windsurf |
| **Continue.dev** | `~/.continue/config.json` — Comandi personalizzati |
| **VS Code** | `.vscode/tasks.json` — Scorciatoie attività |

📖 **Guide all'integrazione passo-passo disponibili in 5 lingue:**

| Lingua | Guida |
|---|---|
| 🇬🇧 English | [AI_INTEGRATION_en.md](AI_INTEGRATION_en.md) |
| 🇪🇸 Español | [AI_INTEGRATION_es.md](AI_INTEGRATION_es.md) |
| 🇫🇷 Français | [AI_INTEGRATION_fr.md](AI_INTEGRATION_fr.md) |
| 🇩🇪 Deutsch | [AI_INTEGRATION_de.md](AI_INTEGRATION_de.md) |
| 🇮🇹 Italiano | [AI_INTEGRATION_it.md](AI_INTEGRATION_it.md) |

> 🌍 Selettore lingua: [AI_INTEGRATION.md](AI_INTEGRATION.md)

### Prompt rapido per IA
```
Controlli WorldBox tramite wbcli.py (localhost:18888). Comandi: status, spawn, civ, kill, time, power, terrain, trait, war, save, load, units, tile.
Mappa: 256x256. Razze: human, elf, orc, dwarf. Controlla il terreno prima di generare. Accelera il tempo per formare regni.
Esegui con: python wbcli.py <comando>
```

---

## 📄 Licenza

MIT
