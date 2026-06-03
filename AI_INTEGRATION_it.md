# WorldBox Bridge - Guida all'Integrazione IA v0.2.0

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

## OpenAI

> ⚠️ **Solo locale:** WorldBox Bridge viene eseguito su `localhost:18888` e **non è accessibile da Internet**. I GPT personalizzati di OpenAI non possono raggiungere il tuo PC. Usa uno di questi metodi locali.

### Opzione 1: VS Code + API OpenAI (Consigliato)

Crea uno script Python che usi l'API OpenAI per elaborare comandi ed eseguire `wbcli.py`:

```python
#!/usr/bin/env python3
"""Controller IA WorldBox - Usa l'API OpenAI per controllare WorldBox localmente."""
import subprocess as sp
from openai import OpenAI

client = OpenAI(api_key="la-tua-api-key")

SYSTEM_PROMPT = """\
Sei un controller di WorldBox God Simulator.
Hai accesso a wbcli.py per controllare il gioco tramite API REST su localhost:18888.

COMANDI DISPONIBILI (eseguire: python wbcli.py <comando>):
- status — Stato completo del mondo
- spawn <razza> <quantità> -x <X> -y <Y> — Generare unità
- civ <razza> -n <quantità> -x <X> -y <Y> [--name <nome>] — Creare civiltà
- kill --all|--race <r>|--kingdom <k> — Uccidere unità
- time pause|slow|normal|fast|veryfast|sonic — Controllare velocità
- power <potere> [x] [y] — Poteri divini
- terrain <tipo> <x> <y> [--brush <dimensione>] — Modificare terreno
- trait <id> <tratto> [--remove] — Gestire tratti
- war <regno1> <regno2> — Dichiarare guerra
- save <nome> / load <nome> — Salvare/Caricare
- units --race <r> [--limit <n>] — Elencare unità
- tile <x> <y> -w <w> -H <h> — Info terreno

REGOLE:
- Mappa: 256x256. Razze: human, elf, orc, dwarf
- Controllare il terreno prima di generare (morte in acqua/lava)
- Accelerare il tempo (sonic) per formare regni
- Durante l'esecuzione, mostrare SOLO: python wbcli.py <comando>
"""

def esegui_wbcli(comando):
    risultato = sp.run(["python", "wbcli.py"] + comando.split(), capture_output=True, text=True)
    return risultato.stdout

def chatta_con_worldbox(input_utente):
    risposta = client.chat.completions.create(
        model="gpt-4o",
        messages=[
            {"role": "system", "content": SYSTEM_PROMPT},
            {"role": "user", "content": input_utente}
        ]
    )
    return risposta.choices[0].message.content

if __name__ == "__main__":
    while True:
        utente = input("\n🗣️  Tu: ")
        if utente.lower() in ("esci", "exit", "quit"):
            break
        risposta = chatta_con_worldbox(utente)
        print(f"🤖 IA: {risposta}")
        if "python wbcli.py" in risposta:
            cmd = risposta.split("python wbcli.py", 1)[1].strip()
            output = esegui_wbcli(cmd)
            print(output)
```

### Opzione 2: GitHub Copilot in VS Code

Usa `.github/copilot-instructions.md` (incluso in questo repository). Chiedi a Copilot in VS Code Chat: "Genera 10 umani a 100,100 in WorldBox."

### Opzione 3: Continue.dev + OpenAI

Configura [Continue.dev](https://continue.dev) con la tua API key OpenAI e aggiungi i comandi dalla sezione [Continue.dev](#continuedev).

### System Prompt per IA (qualsiasi strumento locale)

```
Controlli WorldBox tramite wbcli.py (localhost:18888). Comandi: status, spawn, civ, kill, time, power, terrain, trait, war, save, load, units, tile.
Mappa: 256x256. Razze: human, elf, orc, dwarf. Controlla il terreno prima di generare. Accelera il tempo per formare regni. Esegui: python wbcli.py <comando>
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
