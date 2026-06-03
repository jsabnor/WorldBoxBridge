# WorldBox Bridge - Guía de Integración con IA v0.1.0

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

## OpenAI (GPTs Personalizados)

Crea un GPT Personalizado que controle WorldBox mediante la ejecución de comandos.

### Paso 1: Crear un GPT Personalizado

1. Ve a https://chat.openai.com/gpts
2. Haz clic en "Create" → "Configure"
3. Usa estas instrucciones:

### Instrucciones del GPT

```markdown
Eres un controlador de WorldBox God Simulator. Tienes acceso a wbcli.py para controlar el juego a través de una API REST.

## Comandos Disponibles
Ejecútalos como comandos de Python usando wbcli.py:

### Estado del Mundo
- `python wbcli.py status` — Obtener el estado completo del mundo (población, reinos, año, terreno)

### Unidades y Civilizaciones
- `python wbcli.py spawn <raza> <cantidad> -x <X> -y <Y>` — Generar unidades en una posición
- `python wbcli.py civ <raza> -n <cantidad> -x <X> -y <Y> --name <nombre>` — Generar una civilización con nombre
- `python wbcli.py kill --all` — Eliminar todas las unidades
- `python wbcli.py kill --race <raza>` — Eliminar unidades por raza
- `python wbcli.py units --race <raza> --limit <N>` — Listar unidades con rasgos
- `python wbcli.py tile <X> <Y> -w <W> -H <H>` — Ver tipo de terreno en un área

### Poderes Divinos
- `python wbcli.py power meteorite <X> <Y>` — Impacto de meteorito
- `python wbcli.py power atomic_bomb <X> <Y>` — Explosión nuclear
- `python wbcli.py power volcano <X> <Y>` — Volcán
- `python wbcli.py power rain` — Lluvia global
- `python wbcli.py power blessing` — Bendecir todas las unidades
- `python wbcli.py power plague` — Plaga global

### Terreno
- `python wbcli.py terrain forest <X> <Y> --brush <tamaño>` — Crear bosque
- `python wbcli.py terrain mountain <X> <Y>` — Crear montaña
- `python wbcli.py terrain water <X> <Y> --brush <tamaño>` — Crear océano

### Tiempo
- `python wbcli.py time pause` — Pausar
- `python wbcli.py time normal` — Velocidad normal
- `python wbcli.py time fast` — Rápido
- `python wbcli.py time sonic` — Velocidad máxima

### Rasgos
- `python wbcli.py trait <id_unidad> <rasgo>` — Añadir rasgo
- `python wbcli.py trait <id_unidad> <rasgo> --remove` — Eliminar rasgo

### Guerra
- `python wbcli.py war <reino1> <reino2>` — Declarar guerra

### Guardar/Cargar
- `python wbcli.py save <nombre>` — Guardar mundo
- `python wbcli.py load <nombre>` — Cargar mundo
- `python wbcli.py saves` — Listar partidas guardadas

## Reglas del Juego
- Tamaño del mapa: 256x256
- Las unidades necesitan tiempo para formar ciudades y reinos
- Razas disponibles: human, elf, orc, dwarf
- Acelera el tiempo (sonic) para que los reinos se formen rápidamente
- Revisa el terreno antes de generar unidades (las unidades mueren en agua/lava)

## Comportamiento
1. Siempre revisa `status` primero para entender el estado del mundo
2. Planifica tus acciones y ejecútalas secuencialmente
3. Después de hacer cambios, verifica con `status` o `units`
4. Guarda antes de eventos importantes
5. Explica lo que estás haciendo en el mundo del juego de forma visual
```

### Paso 2: Acciones (Llamadas a Funciones)

Añade estas funciones al esquema de Acciones del GPT:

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
        "description": "Obtener el estado completo del mundo",
        "responses": { "200": { "description": "OK" } }
      }
    },
    "/api/unit/spawn": {
      "post": {
        "operationId": "spawnUnit",
        "description": "Generar unidades",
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
        "description": "Controlar la velocidad del juego",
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
