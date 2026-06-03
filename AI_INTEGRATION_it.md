# WorldBox Bridge - Guida all'Integrazione IA v0.1.0

Questa guida spiega come connettere WorldBox Bridge con diversi provider IA e assistenti di codifica per controllare WorldBox - God Simulator in modo programmatico.

## Indice

- [Panoramica dell'Architettura](#panoramica-dellarchitettura)
- [OpenCode](#opencode)
- [OpenAI (GPT Personalizzati)](#openai-gpt-personalizzati)
- [GitHub Copilot](#github-copilot)
- [Claude (Server MCP)](#claude-server-mcp)
- [Cursor AI](#cursor-ai)
- [Continue.dev](#continuedev)
- [Windsurf](#windsurf)
- [Configurazione Generica di VS Code](#configurazione-generica-di-vs-code)
- [Riferimento API per Prompt IA](#riferimento-api-per-prompt-ia)

## Panoramica dell'Architettura

```
┌──────────────────────────────────────────────────────┐
│                    Provider IA                        │
│  (OpenCode, OpenAI, Copilot, Claude, Cursor, ecc.)   │
└──────────┬───────────────────────────────────────────┘
           │ Richieste HTTP / comandi CLI
           ▼
┌──────────────────────┐     ┌──────────────────────┐
│   wbcli.py (CLI)     │────▶│  localhost:18888     │
│   Script Python      │     │  API REST HTTP       │
└──────────────────────┘     └──────────┬───────────┘
                                        │ Thread Principale Unity
                                        ▼
                               ┌──────────────────────┐
                               │   WorldBox Bridge    │
                               │   (C# NeoModLoader)  │
                               └──────────┬───────────┘
                                          │ Reflection
                                          ▼
                               ┌──────────────────────┐
                               │   API di Gioco       │
                               │   WorldBox           │
                               └──────────────────────┘
```

L'IA invia comandi a `wbcli.py`, che li inoltra come richieste HTTP alla mod bridge in esecuzione all'interno di WorldBox. La mod traduce questi comandi in azioni di gioco tramite l'API reflection di Unity.

## OpenCode

OpenCode ha supporto integrato per WorldBox Bridge tramite un file skill.

### Posizione del File Skill
```
.opencode/skills/worldbox-bridge/SKILL.md
```

### Come Funziona
- Il file skill viene caricato automaticamente da OpenCode
- Si attiva con le parole chiave: `WorldBox`, `worldbox`, `wbcli`, `god power`, `spawn`, `civilization`, `terrain`, `war`, `trait`, `kingdom`
- OpenCode può invocare direttamente i comandi di `wbcli.py`

### Esempio di Sessione
```
Utente: Crea 4 regni in WorldBox
OpenCode: [Carica la skill worldbox-bridge, esegue comandi spawn]
Utente: Accelera il tempo fino all'anno 100
OpenCode: python wbcli.py time sonic
```

## OpenAI (GPT Personalizzati)

Crea un GPT Personalizzato che controlla WorldBox tramite l'esecuzione di comandi.

### Passo 1: Creare un GPT Personalizzato

1. Vai su https://chat.openai.com/gpts
2. Clicca "Crea" → "Configura"
3. Usa queste istruzioni:

### Istruzioni GPT

```markdown
Sei un controllore di WorldBox God Simulator. Hai accesso a wbcli.py per controllare il gioco tramite un'API REST.

## Comandi Disponibili
Eseguili come comandi Python usando wbcli.py:

### Stato del Mondo
- `python wbcli.py status` — Ottieni lo stato completo del mondo (popolazione, regni, anno, terreno)

### Unità e Civiltà
- `python wbcli.py spawn <razza> <quantità> -x <X> -y <Y>` — Genera unità in una posizione
- `python wbcli.py civ <razza> -n <quantità> -x <X> -y <Y> --name <nome>` — Genera una civiltà con nome
- `python wbcli.py kill --all` — Uccidi tutte le unità
- `python wbcli.py kill --race <razza>` — Uccidi le unità per razza
- `python wbcli.py units --race <razza> --limit <N>` — Elenca le unità con tratti
- `python wbcli.py tile <X> <Y> -w <W> -H <H>` — Visualizza il tipo di terreno in un'area

### Poteri Divini
- `python wbcli.py power meteorite <X> <Y>` — Impatto meteorico
- `python wbcli.py power atomic_bomb <X> <Y>` — Esplosione nucleare
- `python wbcli.py power volcano <X> <Y>` — Vulcano
- `python wbcli.py power rain` — Pioggia globale
- `python wbcli.py power blessing` — Benedici tutte le unità
- `python wbcli.py power plague` — Pestilenza globale

### Terreno
- `python wbcli.py terrain forest <X> <Y> --brush <dimensione>` — Crea foresta
- `python wbcli.py terrain mountain <X> <Y>` — Crea montagna
- `python wbcli.py terrain water <X> <Y> --brush <dimensione>` — Crea oceano

### Tempo
- `python wbcli.py time pause` — Pausa
- `python wbcli.py time normal` — Velocità normale
- `python wbcli.py time fast` — Veloce
- `python wbcli.py time sonic` — Velocità massima

### Tratti
- `python wbcli.py trait <id_unità> <tratto>` — Aggiungi tratto
- `python wbcli.py trait <id_unità> <tratto> --remove` — Rimuovi tratto

### Guerra
- `python wbcli.py war <regno1> <regno2>` — Dichiara guerra

### Salva/Carica
- `python wbcli.py save <nome>` — Salva mondo
- `python wbcli.py load <nome>` — Carica mondo
- `python wbcli.py saves` — Elenca salvataggi

## Regole del Gioco
- Dimensione mappa: 256x256
- Le unità hanno bisogno di tempo per formare città e regni
- Razze disponibili: human, elf, orc, dwarf
- Accelera il tempo (sonic) per far formare rapidamente i regni
- Controlla il terreno prima di generare (le unità muoiono in acqua/lava)

## Comportamento
1. Controlla sempre `status` prima per capire lo stato del mondo
2. Pianifica le tue azioni, poi eseguile in sequenza
3. Dopo aver apportato modifiche, verifica con `status` o `units`
4. Salva prima degli eventi importanti
5. Spiega visivamente cosa stai facendo nel mondo di gioco
```

### Passo 2: Azioni (Chiamata di Funzioni)

Aggiungi queste funzioni allo schema Azioni del GPT:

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

### Opzione 1: Istruzioni Personalizzate di Copilot

Crea `.github/copilot-instructions.md` nel tuo workspace (già fornito in questo repo).

### Opzione 2: Partecipante Chat di VS Code

Crea `.github/copilot/chat/worldbox.md` con il riferimento ai comandi.

## Claude (Server MCP)

Per far interagire Claude con WorldBox, configura un server MCP (Model Context Protocol).

### Configurazione

Usa il server fornito in `mcp-server/worldbox_bridge.py`.

### Configurazione Claude Desktop

Aggiungi al tuo file di configurazione di Claude Desktop:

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

Crea `.cursorrules` nella radice del progetto (già fornito in questo repo).

## Continue.dev

Aggiungi a `~/.continue/config.json` sotto `customCommands`:

```json
{
  "customCommands": [
    {
      "name": "wb-status",
      "description": "Stato del mondo WorldBox",
      "prompt": "python wbcli.py status"
    },
    {
      "name": "wb-spawn",
      "description": "Genera unità in WorldBox",
      "prompt": "python wbcli.py spawn {{race}} {{count}} -x {{x}} -y {{y}}"
    },
    {
      "name": "wb-civ",
      "description": "Crea civiltà",
      "prompt": "python wbcli.py civ {{race}} -n {{count}} -x {{x}} -y {{y}} --name \"{{name}}\""
    },
    {
      "name": "wb-time",
      "description": "Controlla la velocità di gioco",
      "prompt": "python wbcli.py time {{speed}}"
    },
    {
      "name": "wb-power",
      "description": "Usa potere divino",
      "prompt": "python wbcli.py power {{power}} {{x}} {{y}}"
    },
    {
      "name": "wb-war",
      "description": "Dichiara guerra",
      "prompt": "python wbcli.py war \"{{kingdom1}}\" \"{{kingdom2}}\""
    }
  ]
}
```

## Windsurf

Crea `.windsurfrules` nella radice del progetto (già fornito in questo repo).

## Configurazione Generica di VS Code

### settings.json

Aggiungi a `.vscode/settings.json`:

```json
{
  "terminal.integrated.env.windows": {
    "PYTHONPATH": "${workspaceFolder}"
  },
  "python.defaultInterpreterPath": "python"
}
```

### tasks.json

Le task sono fornite in `.vscode/tasks.json` in questo repo per un accesso rapido ai comandi comuni di WorldBox.

## Riferimento API per Prompt IA

Usa questo riferimento conciso in qualsiasi prompt di sistema IA:

```
### API WorldBox Bridge (localhost:18888)

COMANDI:
status — GET stato del mondo {loaded, worldWidth, worldHeight, totalUnits, totalKingdoms, kingdoms[], units{}, year, paused, timeScale}
spawn <razza> <quantità> -x <X> -y <Y> — genera unità
civ <razza> -n <quantità> -x <X> -y <Y> [--name <nome>] — crea civiltà
kill --all|--race <r>|--kingdom <k> — uccidi unità
time <velocità> — pause|slow|normal|fast|veryfast|sonic|<numero>
power <potere> [x] [y] — usa potere divino
terrain <tipo> <x> <y> [--brush <dimensione>] — modifica terreno
trait <id> <tratto> [--remove] — aggiungi/rimuovi tratto
war <regno1> <regno2> [-t <tipo>] — dichiara guerra
save [nome] / load <nome> / saves — salva/carica mondo
units [--race <r>] [--kingdom <k>] [--limit <n>] — elenca unità
tile <x> <y> [-w <w> -H <h>] — controlla terreno

RAZZE: human, elf, orc, dwarf
TERRENO: forest, mountain, water/ocean, sand/desert, plains/grass/soil, snow/ice, lava/volcano
DIMENSIONE MAPPA: 256x256

REGOLE:
- Controlla sempre il terreno prima di generare (le unità muoiono in acqua/lava)
- Accelera il tempo per far formare i regni
- Le unità vengono generate con il tratto miracle_born
- Il gioco genera automaticamente i nomi dei regni quando si formano le città
```

## Riferimento File

| File | Scopo |
|---|---|
| `.opencode/skills/worldbox-bridge/SKILL.md` | Definizione skill OpenCode |
| `.cursorrules` | Istruzioni Cursor AI |
| `.windsurfrules` | Istruzioni Windsurf AI |
| `.github/copilot-instructions.md` | Istruzioni GitHub Copilot |
| `.vscode/settings.json` | Impostazioni terminale VS Code |
| `.vscode/tasks.json` | Definizioni task VS Code |
| `mcp-server/worldbox_bridge.py` | Server MCP per Claude |
