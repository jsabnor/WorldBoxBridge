# WorldBox Bridge - ES

> 🌍 También disponible en: [EN](README_en.md) · [FR](README_fr.md) · [DE](README_de.md) · [IT](README_it.md)

Puente HTTP para conectar **WorldBox - God Simulator** con herramientas externas (CLI, IA, scripts). Expone una API REST completa en `localhost:18888` para controlar el juego: crear civilizaciones, lanzar poderes de dios, modificar terreno, controlar tiempo, gestionar traits y declarar guerras.

---

## Tabla de contenidos

- [📋 Requisitos](#requisitos)
- [📦 Instalación](#instalación)
  - [1. Activar modo experimental](#1-activar-modo-experimental)
  - [2. Instalar NeoModLoader](#2-instalar-neomodloader)
  - [3. Instalar WorldBox Bridge](#3-instalar-worldbox-bridge)
  - [4. Verificar instalación](#4-verificar-instalación)
  - [5. Compilar desde código (desarrollo)](#5-compilar-desde-código-desarrollo)
- [⌨️ Uso de la CLI](#uso-de-la-cli)
  - [📊 Estado del mundo](#estado-del-mundo)
  - [👥 Unidades](#unidades)
  - [🏰 Civilizaciones](#civilizaciones)
  - [🧬 Traits](#traits)
  - [⚡ Poderes de dios](#poderes-de-dios)
  - [🏔️ Terreno](#terreno)
  - [⏱️ Control de tiempo](#control-de-tiempo)
  - [💾 Guardar/Cargar](#guardarcargar)
  - [⚔️ Guerra](#guerra)
  - [🗺️ Info de tiles](#info-de-tiles)
- [🌐 API REST](#api-rest)
- [⚡ Poderes de Dios Disponibles](#poderes-de-dios-disponibles)
- [🧬 Traits Disponibles](#traits-disponibles)
- [🗺️ Tipos de Terreno](#tipos-de-terreno)
- [🏗️ Arquitectura del Proyecto](#arquitectura-del-proyecto)
- [🔄 Flujo de Peticiones](#flujo-de-peticiones)
- [🔧 Solución de Problemas](#solución-de-problemas)
- [⚠️ Limitaciones Conocidas](#limitaciones-conocidas)
- [🤖 Integración con IA](#integración-con-ia)
- [📄 Licencia](#licencia)

---

## 📋 Requisitos

| Componente | Detalle |
|---|---|
| **WorldBox** | Instalado vía Steam, modo experimental activado |
| **NeoModLoader** | v1.2.0+ en `worldbox_Data/StreamingAssets/mods/` |
| **Python 3** | Para la CLI (`wbcli.py`) |
| **.NET Framework 4.8 Dev Pack** | Para compilar el mod |

---

## 📦 Instalación

### 1. Activar modo experimental

1. Abre WorldBox
2. Ve a **Settings**
3. Haz clic en el icono ☰ (esquina superior derecha) **11 veces seguidas** hasta que aparezca la sección "Experimental"
4. Activa el toggle **Experimental Mode → ON**
5. Cierra y reabre el juego

### 2. Instalar NeoModLoader

Descarga `NeoModLoader.dll` del [GitHub oficial](https://github.com/WorldBoxOpenMods/ModLoader/releases) y colócalo en:

```
C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\
```

### 3. Instalar WorldBox Bridge

**Opción A — Descargar Release (recomendado, sin compilar):**

1. Ve a [Releases](https://github.com/jsabnor/WorldBoxBridge/releases)
2. Descarga `WorldBoxBridge_v0.2.0.zip`
3. Extrae el zip. Contiene una carpeta `WorldBoxBridge/` con:
   - `WorldBoxBridge.dll`
   - `mod.json`
   - `icon.png`
4. Copia la carpeta `WorldBoxBridge/` a:
   ```
   C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\
   ```

**Opción B — Compilar desde código (desarrolladores):**

Ver [Compilar desde código](#5-compilar-desde-código-desarrollo) abajo.

La estructura final debe ser:

```
mods/
├── NeoModLoader.dll
└── WorldBoxBridge/
    ├── WorldBoxBridge.dll
    ├── mod.json
    └── icon.png
```

### 4. Verificar instalación

Abre WorldBox. En el log (`Player.log`) deberías ver:

```
[NML]: [WorldBox Bridge]: WorldBox Bridge starting...
[NML]: [Bridge] WorldBox Bridge HTTP server started on http://localhost:18888
```

### 5. Compilar desde código (desarrollo)

```powershell
# Requisito previo: .NET 8 SDK + .NET Framework 4.8 Developer Pack
$env:Path = "C:\Program Files\dotnet;$env:Path"
dotnet build worldbox-bridge\WorldBoxBridge.csproj

# Copiar a la carpeta de mods
Copy-Item worldbox-bridge\bin\Debug\net48\WorldBoxBridge.dll `
    "C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\WorldBoxBridge\"
```

---

## ⌨️ Uso de la CLI

```bash
python wbcli.py <comando> [opciones]
```

### 📊 Estado del mundo

```bash
python wbcli.py status
```

**Campos de respuesta:** tamaño del mundo, año, unidades totales, reinos, escala de tiempo, pausa, población por raza.

### 👥 Unidades

```bash
# Listar todas las unidades (límite 100)
python wbcli.py units

# Filtrar por raza
python wbcli.py units --race elf

# Filtrar por reino
python wbcli.py units --kingdom "Moria"

# Limitar resultados
python wbcli.py units --limit 50
```

**Campos por unidad:** id, raza, reino, posición (x,y), salud, edad, traits.

### 🏰 Civilizaciones

```bash
# Crear una civilización
python wbcli.py civ human -n 10 -x 60 -y 60
python wbcli.py civ elf -n 10 -x 180 -y 60 --name "Bosque Eterno"
python wbcli.py civ orc -n 10 -x 60 -y 180 --name "Horda"
python wbcli.py civ dwarf -n 10 -x 180 -y 180
```

**Razas disponibles:** `human`, `elf`, `orc`, `dwarf`

### Unidades individuales

```bash
# Crear unidades
python wbcli.py spawn human 5 -x 100 -y 100

# Matar unidades
python wbcli.py kill --all
python wbcli.py kill --race orc
python wbcli.py kill --kingdom "Moria"
```

### 🧬 Traits

```bash
# Añadir trait
python wbcli.py trait 1 immortal
python wbcli.py trait 2 genius

# Quitar trait
python wbcli.py trait 3 slow --remove
```

### ⚡ Poderes de dios

```bash
# Desastres
python wbcli.py power meteorite 128 128
python wbcli.py power atomic_bomb 128 128
python wbcli.py power volcano 100 200
python wbcli.py power tornado 100 100
python wbcli.py power earthquake 128 128

# Efectos globales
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

### ⏱️ Control de tiempo

```bash
python wbcli.py time pause         # Pausar
python wbcli.py time slow          # Lento (0.1x)
python wbcli.py time normal        # Normal (1x)
python wbcli.py time fast          # Rápido (~3x)
python wbcli.py time veryfast      # Muy rápido (~5x)
python wbcli.py time sonic         # Máximo (~10x)
python wbcli.py time 2.5           # Velocidad numérica
```

### 💾 Guardar/Cargar

```bash
# Guardar con timestamp
python wbcli.py save

# Guardar con nombre personalizado
python wbcli.py save mi_mundo

# Cargar partida
python wbcli.py load mi_mundo

# Listar partidas guardadas
python wbcli.py saves
```

### ⚔️ Guerra

```bash
# Declarar guerra entre reinos
python wbcli.py war "Moria" "Horda"
python wbcli.py war "Elvendon" "Khazar" -t war
```

### 🗺️ Info de tiles

```bash
# Un solo tile
python wbcli.py tile 100 100

# Área de 5x5
python wbcli.py tile 100 100 -w 5 -H 5
```

---

## 🌐 API REST

Todos los endpoints en `http://localhost:18888/api/`. Respuestas en JSON.

| Endpoint | Método | Body | Descripción |
|---|---|---|---|
| `/status` | GET | — | Estado completo del mundo |
| `/unit/spawn` | POST | `{race, x?, y?, count?}` | Crear unidades |
| `/unit/kill` | POST | `{all? / race? / kingdom?}` | Matar unidades |
| `/civ/spawn` | POST | `{race, count?, x?, y?, name?}` | Crear civilización |
| `/terrain` | POST | `{type, x, y, brush?}` | Modificar terreno |
| `/power` | POST | `{power, x?, y?}` | Usar poder de dios |
| `/time` | POST | `{speed}` | Controlar velocidad |
| `/world/save` | POST | `{name?}` | Guardar mundo |
| `/world/load` | POST | `{name}` | Cargar mundo |
| `/world/list` | GET | — | Listar saves |
| `/map/tile` | GET | `{x, y, w?, h?}` | Info de tiles |
| `/units/list` | GET | `{race?, kingdom?, limit?}` | Listar unidades |
| `/actor/trait/add` | POST | `{id, trait}` | Añadir trait |
| `/actor/trait/remove` | POST | `{id, trait}` | Quitar trait |
| `/war/start` | POST | `{kingdom1, kingdom2, type?}` | Declarar guerra |

### 📡 Ejemplos con curl

```bash
# Estado del mundo
curl http://localhost:18888/api/status

# Crear 5 humanos en posición (100,100)
curl -X POST http://localhost:18888/api/unit/spawn \
  -H "Content-Type: application/json" \
  -d '{"race":"human","x":100,"y":100,"count":5}'

# Velocidad rápida
curl -X POST http://localhost:18888/api/time \
  -H "Content-Type: application/json" \
  -d '{"speed":"fast"}'

# Usar poder de dios
curl -X POST http://localhost:18888/api/power \
  -H "Content-Type: application/json" \
  -d '{"power":"meteorite","x":128,"y":128}'

# Declarar guerra
curl -X POST http://localhost:18888/api/war/start \
  -H "Content-Type: application/json" \
  -d '{"kingdom1":"Moria","kingdom2":"Horda"}'

# Guardar el mundo
curl -X POST http://localhost:18888/api/world/save \
  -H "Content-Type: application/json" \
  -d '{"name":"mi_save"}'
```

---

## ⚡ Poderes de Dios Disponibles

### Spawn de criaturas
`human`, `elf`, `orc`, `dwarf`, `demon`, `cold_one`, `necromancer`, `druid`, `evil_mage`, `white_mage`, `bandit`, `snowman`, `zombie`, `skeleton`, `dragon`, `UFO`, `fairy`, `greg`, `alien`, `ghost`, `crabzilla`

### Animales
`civ_cat`, `civ_dog`, `civ_fox`, `civ_wolf`, `civ_bear`, `civ_sheep`, `civ_cow`, `civ_rhino`, `civ_rat`, `civ_monkey`, `civ_rabbit`, `civ_chicken`, `civ_goat`, `civ_penguin`, `civ_turtle`, `civ_crocodile`, `civ_snake`, `civ_frog`, `civ_piranha`, `civ_scorpion`, `civ_crab`, `sheep`, `fox`, `wolf`, `bear`, `dog`, `cat`, `rabbit`, `chicken`, `cow`, `rat`, `butterfly`, `bee`, `grasshopper`, `fly`, `beetle`, `ant_blue`, `ant_green`, `ant_black`, `ant_red`, `worm`, `lemon_snail`

### Desastres
`meteorite`, `earthquake`, `tornado`, `volcano`, `lightning`, `fire`, `acid`, `lava`, `plague`, `rain`, `blood_rain`, `cloud_rain`, `cloud_fire`, `cloud_acid`, `cloud_lightning`, `cloud_magic`

### Bombas
`bomb`, `grenade`, `napalm_bomb`, `atomic_bomb`, `antimatter_bomb`, `czar_bomba`, `crab_bomb`, `landmine`, `tnt`, `tnt_timed`, `water_bomb`, `fireworks`

### Efectos
`blessing`, `curse`, `shield`, `divine_light`, `inspiration`, `madness`, `sleep`, `coffee`, `zombie_infection`, `mush_spores`, `powerup`, `grey_goo`, `conway`, `finger`, `life_eraser`, `heatray`, `god_finger`, `infinity_coin`, `vortex`, `magnet`

---

## 🧬 Traits Disponibles

### Físicos
`miracle_born`, `regeneration`, `blessed`, `immortal`, `giant`, `strong`, `tough`, `fast`, `slow`, `weightless`, `hard_skin`, `crippled`, `fat`, `skinny`, `attractive`, `ugly`

### Mentales
`genius`, `wise`, `psychopath`, `paranoid`, `ambitious`, `content`, `peaceful`, `honest`, `greedy`, `lustful`, `deceitful`, `savage`, `barbarian`, `lucky`, `unlucky`, `mad`

### Sobrenaturales
`immortal`, `miracle_born`, `regeneration`, `blessed`, `cursed`, `fireproof`, `acid_proof`, `venomous`, `poison_immunity`, `eagle_eyed`, `night_child`, `light_lamp`, `glowing`, `long_liver`, `boosted_vitality`, `super_health`

### Profesiones
`miner`, `warrior`, `farmer`, `fisherman`, `hunter`, `gatherer`, `craftsman`, `merchant`, `sailor`, `leader`

### Estados
`infected`, `zombie`, `mush`, `plague`, `sleepy`, `energized`, `drunk`, `inspired`, `depressed`, `angry`, `scared`, `burning`, `frozen`, `poisoned`, `bleeding`, `stunned`

---

## 🗺️ Tipos de Terreno

| Alias | Tipo real | Descripción |
|---|---|---|
| `mountain`, `hill` | `HILL` | Montaña/colina |
| `forest` | `FOREST` | Bosque |
| `water`, `ocean`, `deep` | `DEEP_WATER` | Océano profundo |
| `shallow`, `shallow_water` | `SHALLOW_WATER` | Agua poco profunda |
| `sand`, `desert` | `SAND` | Arena/desierto |
| `plains`, `grass`, `soil`, `ground` | `GRASS` | Pradera/suelo |
| `snow`, `ice` | `SNOW` | Nieve/hielo |
| `lava`, `volcano` | `LAVA` | Lava/volcán |

---

## 🏗️ Arquitectura del Proyecto

```
GenesisIA/
├── worldbox-bridge/                    # Mod C# (.NET Framework 4.8)
│   ├── WorldBoxBridge.csproj           # Archivo de proyecto
│   ├── mod.json                        # Metadatos del mod
│   ├── icon.png                        # Icono del mod
│   ├── BridgeMod.cs                    # Punto de entrada (BasicMod<BridgeMod>)
│   ├── BridgeHttpServer.cs             # Servidor HTTP + router
│   ├── MainThreadInvoker.cs            # Cola para Unity main thread
│   ├── GameAPI.cs                      # Wrapper de la API del juego (reflection)
│   └── Commands/
│       ├── WorldCommands.cs            # status, save, load, unidades, tiles
│       ├── SpawnCommands.cs            # spawn, kill
│       ├── CivCommands.cs              # creación de civilizaciones
│       ├── PowerCommands.cs            # poderes de dios
│       ├── TerrainCommands.cs          # modificación de terreno
│       ├── TimeCommands.cs             # control de tiempo/velocidad
│       ├── ModifyCommands.cs           # gestión de traits (añadir/quitar)
│       └── WarCommands.cs              # declaración de guerras
├── wbcli.py                            # CLI en Python
└── README.md
```

---

## 🔄 Flujo de Peticiones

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
      ▼ (cola)           │ (resultado)
BridgeMod.Update()  ─────┘
      │
      ▼
CivCommands.SpawnCiv() → GameAPI.SpawnUnit() → loopWithBrush()
```

1. **BridgeMod** carga al iniciar el juego. Crea un `BridgeHttpServer` en `localhost:18888`.
2. **BridgeHttpServer** escucha peticiones HTTP en un hilo separado.
3. Cada petición se encola en **MainThreadInvoker** porque Unity solo acepta llamadas desde el hilo principal.
4. **BridgeMod.Update()** (llamado cada frame por Unity) procesa la cola.
5. **GameAPI** usa reflection para acceder a la API interna del juego (`Assembly-CSharp-Publicized.dll`).
6. El spawn usa `MapBox.loopWithBrush()` con los `GodPower.click_action` del juego.

---

## 🔧 Solución de Problemas

### El bridge no responde
1. Asegúrate de que el modo experimental está activado
2. Reinicia el juego completamente
3. Verifica que el log muestra `"HTTP server started on http://localhost:18888"`

### El spawn devuelve 0 unidades creadas
- Es normal. Las unidades se crean pero el contador no es preciso.
- Verifica con `python wbcli.py status` o `python wbcli.py units --limit 5`.

### No se forman reinos (`totalKingdoms: 0`)
- Las unidades necesitan tiempo para agruparse y formar ciudades.
- Acelera: `python wbcli.py time sonic`, espera 10-30s, luego `python wbcli.py status`.
- Nota: la API puede no detectar reinos aunque aparezcan en el juego (problema conocido).

### El tiempo no avanza (`year: 0`)
- El año se actualiza cada 12 meses de simulación.
- Verifica que no esté pausado: `python wbcli.py time normal`.
- El contador de años puede marcar 0 aunque la simulación esté corriendo (problema de display).

### Error de conexión
- WorldBox no está corriendo, o
- El mod no se cargó (revisa `Player.log` en `%USERPROFILE%\AppData\LocalLow\mkarpenko\WorldBox\`), o
- El puerto 18888 está bloqueado por firewall

### Error al compilar el mod
- Necesitas .NET Framework 4.8 Developer Pack instalado.
- NML debe haber generado `Assembly-CSharp-Publicized.dll` (ejecuta el juego al menos una vez con NML).

---

## ⚠️ Limitaciones Conocidas

- El contador `unitsCreated` puede ser inexacto
- La velocidad `sonic` puede no aplicarse correctamente
- La modificación de terreno (`SetTile`) no está completamente funcional
- El `kill` de unidades no está verificado al 100%
- La salud (HP) de las unidades muestra 0 en la CLI
- Los reinos se detectan por nombre; reinos sin nombre no aparecen
- Guardar/Cargar puede devolver Internal Server Error (problema de hilo principal de Unity)
- La detección de reinos vía API puede fallar aunque sean visibles en el juego

---

## 🤖 Integración con IA

> ⚠️ **Importante:** WorldBox Bridge se ejecuta localmente en tu PC (`localhost:18888`). **No es accesible desde internet.** Los proveedores de IA deben ejecutarse en la misma máquina o conectarse localmente.

WorldBox Bridge funciona con estas herramientas locales de IA:

| Proveedor | Configuración Local |
|---|---|
| **OpenCode** | `.opencode/skills/worldbox-bridge/SKILL.md` — Skill integrado |
| **OpenAI** | VS Code + script Python (usa tu API key local de OpenAI) |
| **GitHub Copilot** | `.github/copilot-instructions.md` — Copilot en VS Code |
| **Claude** | `mcp-server/worldbox_bridge.py` — Servidor MCP (local) |
| **Cursor AI** | `.cursorrules` — Reglas de Cursor |
| **Windsurf** | `.windsurfrules` — Reglas de Windsurf |
| **Continue.dev** | `~/.continue/config.json` — Comandos personalizados |
| **VS Code** | `.vscode/tasks.json` — Atajos de tareas |

📖 **Guías de integración paso a paso disponibles en 5 idiomas:**

| Idioma | Guía |
|---|---|
| 🇬🇧 English | [AI_INTEGRATION_en.md](AI_INTEGRATION_en.md) |
| 🇪🇸 Español | [AI_INTEGRATION_es.md](AI_INTEGRATION_es.md) |
| 🇫🇷 Français | [AI_INTEGRATION_fr.md](AI_INTEGRATION_fr.md) |
| 🇩🇪 Deutsch | [AI_INTEGRATION_de.md](AI_INTEGRATION_de.md) |
| 🇮🇹 Italiano | [AI_INTEGRATION_it.md](AI_INTEGRATION_it.md) |

> 🌍 Selector de idioma: [AI_INTEGRATION.md](AI_INTEGRATION.md)

### Prompt rápido para IA
```
Controlas WorldBox mediante wbcli.py (localhost:18888). Comandos: status, spawn, civ, kill, time, power, terrain, trait, war, save, load, units, tile.
Mapa: 256x256. Razas: human, elf, orc, dwarf. Verifica el terreno antes de spawnear. Acelera el tiempo para formar reinos.
Ejecuta: python wbcli.py <comando>
```

---

## 📄 Licencia

MIT
