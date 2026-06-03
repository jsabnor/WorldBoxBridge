# WorldBox Bridge - Guía de Integración con IA v0.2.0

Esta guía explica cómo conectar WorldBox Bridge con diferentes proveedores de IA y asistentes de codificación para controlar WorldBox - God Simulator de forma programática.

## Índice

- [Descripción General de la Arquitectura](#descripción-general-de-la-arquitectura)
- [OpenCode](#opencode)
- [OpenAI (GPTs Personalizados)](#openai-gpts-personalizados)
- [GitHub Copilot](#github-copilot)
- [Claude (Servidor MCP)](#claude-servidor-mcp)
- [Cursor AI](#cursor-ai)
- [Continue.dev](#continuedev)
- [Windsurf](#windsurf)
- [Configuración Genérica de VS Code](#configuración-genérica-de-vs-code)
- [Referencia de API para Prompts de IA](#referencia-de-api-para-prompts-de-ia)

## Descripción General de la Arquitectura

```
┌──────────────────────────────────────────────────────┐
│                  Proveedor de IA                      │
│ (OpenCode, OpenAI, Copilot, Claude, Cursor, etc.)    │
└──────────┬───────────────────────────────────────────┘
           │ Peticiones HTTP / comandos CLI
           ▼
┌──────────────────────┐     ┌──────────────────────┐
│   wbcli.py (CLI)     │────▶│  localhost:18888     │
│   Script Python      │     │  API REST HTTP       │
└──────────────────────┘     └──────────┬───────────┘
                                        │ Hilo principal de Unity
                                        ▼
                               ┌──────────────────────┐
                               │   WorldBox Bridge    │
                               │   (C# NeoModLoader)  │
                               └──────────┬───────────┘
                                          │ Reflexión
                                          ▼
                               ┌──────────────────────┐
                               │   API del juego      │
                               │   WorldBox           │
                               └──────────────────────┘
```

La IA envía comandos a `wbcli.py`, que los reenvía como peticiones HTTP al mod bridge ejecutándose dentro de WorldBox. El mod traduce estas acciones en acciones del juego mediante la API de reflexión de Unity.

## OpenCode

OpenCode tiene soporte integrado para WorldBox Bridge a través de un archivo de habilidad (skill).

### Ubicación del Archivo de Habilidad
```
.opencode/skills/worldbox-bridge/SKILL.md
```

### Cómo Funciona
- El archivo de habilidad se carga automáticamente en OpenCode
- Se activa con palabras clave: `WorldBox`, `worldbox`, `wbcli`, `god power`, `spawn`, `civilization`, `terrain`, `war`, `trait`, `kingdom`
- OpenCode puede invocar directamente comandos de `wbcli.py`

### Ejemplo de Sesión
```
Usuario: Crea 4 reinos en WorldBox
OpenCode: [Carga la habilidad worldbox-bridge, ejecuta comandos de spawn]
Usuario: Acelera el tiempo hasta el año 100
OpenCode: python wbcli.py time sonic
```

## OpenAI

> ⚠️ **Solo local:** WorldBox Bridge se ejecuta en `localhost:18888` y **no es accesible desde internet**. Los Custom GPTs de OpenAI no pueden alcanzar tu PC local. Usa uno de estos métodos locales.

### Opción 1: VS Code + API de OpenAI (Recomendado)

Crea un script Python que use la API de OpenAI para procesar comandos y ejecutar `wbcli.py`:

```python
#!/usr/bin/env python3
"""Controlador IA de WorldBox - Usa la API de OpenAI para controlar WorldBox localmente."""
import subprocess as sp
from openai import OpenAI

client = OpenAI(api_key="tu-api-key-aqui")

SYSTEM_PROMPT = """\
Eres un controlador de WorldBox God Simulator.
Tienes acceso a wbcli.py para controlar el juego mediante API REST en localhost:18888.

COMANDOS DISPONIBLES (ejecutar: python wbcli.py <comando>):
- status — Estado completo del mundo
- spawn <raza> <cantidad> -x <X> -y <Y> — Crear unidades
- civ <raza> -n <cantidad> -x <X> -y <Y> [--name <nombre>] — Crear civilización
- kill --all|--race <r>|--kingdom <k> — Matar unidades
- time pause|slow|normal|fast|veryfast|sonic — Controlar velocidad
- power <poder> [x] [y] — Poderes de dios
- terrain <tipo> <x> <y> [--brush <tamaño>] — Modificar terreno
- trait <id> <rasgo> [--remove] — Gestionar rasgos
- war <reino1> <reino2> — Declarar guerra
- save <nombre> / load <nombre> — Guardar/Cargar
- units --race <r> [--limit <n>] — Listar unidades
- tile <x> <y> -w <w> -H <h> — Info de terreno

REGLAS:
- Mapa: 256x256. Razas: human, elf, orc, dwarf
- Verificar terreno antes de spawnear (mueren en agua/lava)
- Acelerar tiempo (sonic) para formar reinos
- Al ejecutar un comando, mostrar SOLO: python wbcli.py <comando>
"""

def ejecutar_wbcli(comando):
    resultado = sp.run(["python", "wbcli.py"] + comando.split(), capture_output=True, text=True)
    return resultado.stdout

def chatear_con_worldbox(entrada):
    respuesta = client.chat.completions.create(
        model="gpt-4o",
        messages=[
            {"role": "system", "content": SYSTEM_PROMPT},
            {"role": "user", "content": entrada}
        ]
    )
    return respuesta.choices[0].message.content

if __name__ == "__main__":
    while True:
        usuario = input("\n🗣️  Tú: ")
        if usuario.lower() in ("salir", "exit", "quit"):
            break
        respuesta = chatear_con_worldbox(usuario)
        print(f"🤖 IA: {respuesta}")
        if "python wbcli.py" in respuesta:
            cmd = respuesta.split("python wbcli.py", 1)[1].strip()
            salida = ejecutar_wbcli(cmd)
            print(salida)
```

### Opción 2: GitHub Copilot en VS Code

Usa `.github/copilot-instructions.md` (incluido en este repositorio) para dar contexto a Copilot. Luego pregunta a Copilot en VS Code Chat: "Crea 10 humanos en 100,100 en WorldBox."

### Opción 3: Continue.dev + OpenAI

Configura [Continue.dev](https://continue.dev) con tu API key de OpenAI y añade los comandos de la sección [Continue.dev](#continuedev).

### System Prompt para IA (cualquier herramienta local)

```
Controlas WorldBox mediante wbcli.py (localhost:18888). Comandos: status, spawn, civ, kill, time, power, terrain, trait, war, save, load, units, tile.
Mapa: 256x256. Razas: human, elf, orc, dwarf. Verifica terreno antes de spawnear. Acelera tiempo para formar reinos. Ejecuta: python wbcli.py <comando>
```

## GitHub Copilot

### Opción 1: Instrucciones Personalizadas de Copilot

Crea `.github/copilot-instructions.md` en tu espacio de trabajo (ya proporcionado en este repositorio).

### Opción 2: Participante de Chat de VS Code

Crea `.github/copilot/chat/worldbox.md` con la referencia de comandos.

## Claude (Servidor MCP)

Para que Claude interactúe con WorldBox, configura un servidor MCP (Model Context Protocol).

### Configuración

Usa el servidor proporcionado en `mcp-server/worldbox_bridge.py`.

### Configuración de Claude Desktop

Añade a tu archivo de configuración de Claude Desktop:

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

Crea `.cursorrules` en la raíz de tu proyecto (ya proporcionado en este repositorio).

## Continue.dev

Añade a `~/.continue/config.json` bajo `customCommands`:

```json
{
  "customCommands": [
    {
      "name": "wb-status",
      "description": "Estado del mundo de WorldBox",
      "prompt": "python wbcli.py status"
    },
    {
      "name": "wb-spawn",
      "description": "Generar unidades en WorldBox",
      "prompt": "python wbcli.py spawn {{race}} {{count}} -x {{x}} -y {{y}}"
    },
    {
      "name": "wb-civ",
      "description": "Crear civilización",
      "prompt": "python wbcli.py civ {{race}} -n {{count}} -x {{x}} -y {{y}} --name \"{{name}}\""
    },
    {
      "name": "wb-time",
      "description": "Controlar velocidad del juego",
      "prompt": "python wbcli.py time {{speed}}"
    },
    {
      "name": "wb-power",
      "description": "Usar poder divino",
      "prompt": "python wbcli.py power {{power}} {{x}} {{y}}"
    },
    {
      "name": "wb-war",
      "description": "Declarar guerra",
      "prompt": "python wbcli.py war \"{{kingdom1}}\" \"{{kingdom2}}\""
    }
  ]
}
```

## Windsurf

Crea `.windsurfrules` en la raíz del proyecto (ya proporcionado en este repositorio).

## Configuración Genérica de VS Code

### settings.json

Añade a `.vscode/settings.json`:

```json
{
  "terminal.integrated.env.windows": {
    "PYTHONPATH": "${workspaceFolder}"
  },
  "python.defaultInterpreterPath": "python"
}
```

### tasks.json

Las tareas se proporcionan en `.vscode/tasks.json` en este repositorio para acceso rápido a comandos comunes de WorldBox.

## Referencia de API para Prompts de IA

Usa esta referencia concisa en cualquier prompt de sistema de IA:

```
### API de WorldBox Bridge (localhost:18888)

COMANDOS:
status — Obtener estado del mundo {loaded, worldWidth, worldHeight, totalUnits, totalKingdoms, kingdoms[], units{}, year, paused, timeScale}
spawn <raza> <cantidad> -x <X> -y <Y> — generar unidades
civ <raza> -n <cantidad> -x <X> -y <Y> [--name <nombre>] — crear civilización
kill --all|--race <r>|--kingdom <k> — eliminar unidades
time <velocidad> — pause|slow|normal|fast|veryfast|sonic|<número>
power <poder> [x] [y] — usar poder divino
terrain <tipo> <x> <y> [--brush <tamaño>] — modificar terreno
trait <id> <rasgo> [--remove] — añadir/eliminar rasgo
war <reino1> <reino2> [-t <tipo>] — declarar guerra
save [nombre] / load <nombre> / saves — guardar/cargar mundo
units [--race <r>] [--kingdom <k>] [--limit <n>] — listar unidades
tile <x> <y> [-w <w> -H <h>] — revisar terreno

RAZAS: human, elf, orc, dwarf
TERRENO: forest, mountain, water/ocean, sand/desert, plains/grass/soil, snow/ice, lava/volcano
TAMAÑO DEL MAPA: 256x256

REGLAS:
- Siempre revisa el terreno antes de generar unidades (mueren en agua/lava)
- Acelera el tiempo para que se formen los reinos
- Las unidades se generan con el rasgo miracle_born
- El juego genera automáticamente nombres de reinos cuando se forman ciudades
```

## Referencia de Archivos

| Archivo | Propósito |
|---|---|
| `.opencode/skills/worldbox-bridge/SKILL.md` | Definición de habilidad de OpenCode |
| `.cursorrules` | Instrucciones para Cursor AI |
| `.windsurfrules` | Instrucciones para Windsurf AI |
| `.github/copilot-instructions.md` | Instrucciones para GitHub Copilot |
| `.vscode/settings.json` | Configuración del terminal de VS Code |
| `.vscode/tasks.json` | Definiciones de tareas de VS Code |
| `mcp-server/worldbox_bridge.py` | Servidor MCP para Claude |
