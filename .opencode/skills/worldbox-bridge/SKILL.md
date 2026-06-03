---
name: worldbox-bridge
description: Use when the user wants to control or interact with WorldBox - God Simulator via the HTTP bridge mod. Covers spawning creatures/civilizations, modifying terrain, using god powers, controlling time, adding/removing traits, starting wars, saving/loading worlds, and querying world status. Triggers on keywords: WorldBox, worldbox, wbcli, god power, spawn creature, civilization, terrain, game time, save world, war, trait, kingdom.
version: 0.2.0
repo: https://github.com/jsabnor/WorldBoxBridge
---

# WorldBox Bridge v0.1.0 - Control Total del Juego

Controla WorldBox - God Simulator desde cualquier herramienta externa (CLI, IA, scripts) mediante `wbcli.py`.

El puente expone una API REST en `http://localhost:18888` dentro del juego.
Documentación multilingüe y guía de integración con IA: https://github.com/jsabnor/WorldBoxBridge

## Requisito previo

WorldBox debe estar abierto con el mod "WorldBox Bridge" cargado.
Verifica con: `python wbcli.py status`

---

## Mecánicas del juego

### Tiempo y velocidad
- El juego avanza en ticks de simulación. 12 meses = 1 año.
- La velocidad se controla con `time`. El año se muestra en `status`.
- Las unidades necesitan tiempo para envejecer, reproducirse y formar ciudades.
- Para que se formen reinos, acelera con `time sonic` durante 10-30s.

### Civilizaciones y reinos
- Las unidades de una misma raza agrupadas forman ciudades.
- Las ciudades forman reinos (kingdoms).
- Los reinos tienen rey (king), capital, cultura, religión.
- Los reinos pueden declararse guerra entre sí.

### Unidades (Actors)
- Cada unidad tiene: raza, edad, salud, posición, traits, reino.
- Las unidades envejecen y pueden morir de vejez, hambre, guerra, enfermedad.
- Los traits modifican estadísticas y comportamiento (immortal, genius, strong...).

### Traits
- Modifican permanentemente a una unidad.
- Algunos son opuestos (blessed/curse, strong/weak).
- Se pueden añadir/quitar con `trait add <id> <trait>` / `trait remove <id> <trait>`.

### Guerra
- Dos reinos pueden entrar en guerra con `war <reino1> <reino2>`.
- Las guerras causan bajas en ambos bandos.
- El tipo de guerra por defecto es "war".

---

## CLI - Todos los comandos

### Estado del mundo
```bash
python wbcli.py status
```

### Spawn de civilizaciones (múltiples unidades a la vez)
```bash
python wbcli.py civ <race> -n <unidades> -x <coord> -y <coord> [--name <nombre>]
```
Razas jugables: human, elf, orc, dwarf

Ejemplos:
```bash
python wbcli.py civ human -n 10 -x 60 -y 60
python wbcli.py civ elf -n 10 -x 180 -y 60 --name "Bosque Eterno"
python wbcli.py civ orc -n 10 -x 60 -y 180
python wbcli.py civ dwarf -n 10 -x 180 -y 180
```

### Spawn de unidades individuales
```bash
python wbcli.py spawn <race> [count] [-x X] [-y Y]
python wbcli.py spawn human 5 -x 100 -y 100
python wbcli.py spawn dragon
```

### Matar unidades
```bash
python wbcli.py kill --all                    # Matar todas las unidades
python wbcli.py kill --race orc               # Matar por raza
python wbcli.py kill --kingdom "Moria"        # Matar por reino
```

### Gestión de traits
```bash
python wbcli.py trait <unit_id> <trait>              # Añadir trait
python wbcli.py trait <unit_id> <trait> --remove      # Quitar trait
```
Ejemplos:
```bash
python wbcli.py trait 1 immortal
python wbcli.py trait 2 genius
python wbcli.py trait 3 slow --remove
```

### Guerra
```bash
python wbcli.py war <kingdom1> <kingdom2> [-t <tipo>]
python wbcli.py war "Moria" "Elvendon"
```

### Control de tiempo
```bash
python wbcli.py time pause       # Pausar
python wbcli.py time slow        # Lento (0.1x)
python wbcli.py time normal      # Normal (1x)
python wbcli.py time fast        # Rápido (~3x)
python wbcli.py time veryfast    # Muy rápido (~5x)
python wbcli.py time sonic       # Máximo (~10x)
python wbcli.py time 2.5         # Velocidad numérica
```

### Poderes de dios
```bash
python wbcli.py power <power> [x] [y]
```

### Terreno
```bash
python wbcli.py terrain <type> <x> <y> [--brush <size>]
```

### Guardar/Cargar
```bash
python wbcli.py save [nombre]
python wbcli.py load <nombre>
python wbcli.py saves
```

### Consulta de datos
```bash
python wbcli.py units [--limit N] [--race R] [--kingdom K]
python wbcli.py tile <x> <y> [-w W] [-H H]
```

---

## Catálogo completo de poderes de dios

### Spawn de criaturas inteligentes
human, elf, orc, dwarf, demon, cold_one, angle, necromancer, druid, plague_doctor, evil_mage, white_mage, bandit, snowman, zombie, skeleton

### Spawn de animales
sheep, rhino, monkey, buffalo, fox, hyena, dog, cow, frog, crocodile, snake, turtle, penguin, crab, rabbit, cat, chicken, wolf, armadillo, raccoon, seal, ostrich, unicorn, alpaca, capybara, scorpion, flower_bud, lemon_snail, garl, bear, piranha, worm, goat, rat

### Spawn de criaturas especiales
crystal_sword, jumpy_skull, fire_skull, fire_elemental, ghost, alien, greg, smore, sand_spider, acid_blob, dragon, UFO, fairy, butterfly, bee, grasshopper, fly, beetle, crabzilla, assimilator, necromancer, tumor_monster_unit, mush_unit, bioblob, lil_pumpkin

### Insectos
ant_blue, ant_green, ant_black, ant_red, beetle, grasshopper, fly, bee, butterfly, worm, scorpion, sand_spider

### Spawn de civilizaciones animales
civ_cat, civ_dog, civ_chicken, civ_rabbit, civ_monkey, civ_fox, civ_sheep, civ_cow, civ_armadillo, civ_wolf, civ_bear, civ_rhino, civ_buffalo, civ_hyena, civ_rat, civ_alpaca, civ_capybara, civ_goat, civ_crab, civ_penguin, civ_turtle, civ_crocodile, civ_snake, civ_frog, civ_piranha, civ_scorpion, civ_candy_man, civ_crystal_golem, civ_liliar, civ_garlic_man, civ_lemon_man, civ_acid_gentleman, civ_beetle, civ_seal, civ_unicorn

### Desastres
meteorite, earthquake, tornado, volcano, lightning, fire, acid, lava, plague, rain, blood_rain

### Nubes (efectos de área)
cloud, cloud_rain, cloud_fire, cloud_lightning, cloud_ash, cloud_magic, cloud_rage, cloud_acid, cloud_lava, cloud_snow

### Bombas y explosivos
bomb, grenade, napalm_bomb, atomic_bomb, antimatter_bomb, czar_bomba, crab_bomb, landmine, tnt, tnt_timed, water_bomb, fireworks

### Semillas (biomas)
seeds_grass, seeds_savanna, seeds_enchanted, seeds_corrupted, seeds_mushroom, seeds_swamp, seeds_infernal, seeds_jungle, seeds_desert, seeds_lemon, seeds_permafrost, seeds_candy, seeds_crystal, seeds_birch, seeds_maple, seeds_rocklands, seeds_garlic, seeds_flower, seeds_celestial, seeds_singularity, seeds_clover, seeds_paradox

### Recursos
stone, metals, gold, silver, mythril, adamantine, fruit_bush, fertilizer_plants, fertilizer_trees

### Estructuras y objetos especiales
tumor, biomass, super_pumpkin, cybercore, geyser, geyser_acid, volcano, golden_brain, monolith, corrupted_brain, ice_tower, beehive, flame_tower, angle_tower, living_plants, living_house

### Efectos y estados
blessing, curse, shield, divine_light, inspiration, friendship, spite, madness, zombie_infection, mush_spores, coffee, powerup, dispel, sleep, jazz

### Lluvias especiales
clone_rain, blood_rain, traits_gamma_rain, traits_delta_rain, traits_omega_rain, equipment_rain

### Herramientas de terreno
finger, life_eraser, demolish, scissors, border_brush, sponge, sickle, spade, axe, bucket, pickaxe, shovel_plus, shovel_minus

### Tiles (pintar terreno directamente)
tile_deep_ocean, tile_close_ocean, tile_shallow_waters, tile_sand, tile_soil, tile_high_soil, tile_hills, tile_mountains, tile_summit

### Muros
wall_order, wall_evil, wall_ancient, wall_wild, wall_green, wall_iron, wall_light

### Otros
grey_goo, conway, conway_inverse, vortex, force, finger_flick, infinity_coin, heatray, god_finger, magnet, fuse, temperature_plus, temperature_minus, bowling_ball, robot_santa

### Impresoras (patterns)
printer_hexagon, printer_skull, printer_squares, printer_yinyang, printer_island1, printer_star, printer_heart, printer_diamond, printer_alien_drawing, printer_crater, printer_labyrinth, printer_spiral, printer_star_fort, printer_code

### Polvo y pintura
paint, dust_white, dust_black, dust_red, dust_blue, dust_gold, dust_purple

### Waypoints y deseos
desire_alien_mold, desire_computer, desire_golden_egg, desire_harp, waypoint_alien_mold, waypoint_computer, waypoint_golden_egg, waypoint_harp

---

## Catálogo completo de traits

### Físicos
giant, strong, tough, fast, slow, weightless, hard_skin, crippled, fat, skinny, attractive, ugly

### Mentales
genius, wise, psychopath, paranoid, ambitious, content, peaceful, honest, greedy, lustful, deceitful, savage, barbarian, lucky, unlucky, mad

### Sobrenaturales
immortal, miracle_born, regeneration, blessed, cursed, fireproof, acid_proof, venomous, poison_immunity, eagle_eyed, night_child, light_lamp, glowing, long_liver, boosted_vitality, super_health

### Profesiones
miner, warrior, farmer, fisherman, hunter, gatherer, craftsman, merchant, sailor, leader

### Estados
infected, zombie, mush, plague, sleepy, energized, drunk, inspired, depressed, angry, scared, burning, frozen, poisoned, bleeding, stunned

---

## Tipos de terreno

| Alias | Tipo real | Descripción |
|---|---|---|
| mountain, hill | HILL | Montaña/colina |
| forest | FOREST | Bosque |
| water, ocean, deep | DEEP_WATER | Océano profundo |
| shallow, shallow_water | SHALLOW_WATER | Agua poco profunda |
| sand, desert | SAND | Arena/desierto |
| plains, grass, soil, ground | GRASS | Pradera/suelo |
| snow, ice | SNOW | Nieve/hielo |
| lava, volcano | LAVA | Lava/volcán |

---

## Arquitectura del proyecto

```
GenesisIA/
├── worldbox-bridge/          # Mod C# (.NET Framework 4.8)
│   ├── BridgeMod.cs          # Punto de entrada: BasicMod<BridgeMod>
│   ├── BridgeHttpServer.cs   # Servidor HTTP en localhost:18888
│   ├── MainThreadInvoker.cs  # Sincronización Unity main thread
│   ├── GameAPI.cs            # Wrapper reflection de TODA la API del juego
│   └── Commands/
│       ├── WorldCommands.cs    # status, save, load, tiles, units
│       ├── SpawnCommands.cs    # spawn, kill
│       ├── CivCommands.cs      # spawn de civilizaciones
│       ├── PowerCommands.cs    # poderes de dios
│       ├── TerrainCommands.cs  # modificar terreno
│       ├── TimeCommands.cs     # control de tiempo
│       ├── ModifyCommands.cs   # traits (add/remove)
│       └── WarCommands.cs      # declarar guerras
├── wbcli.py                  # CLI en Python
└── .opencode/
    └── skills/worldbox-bridge/SKILL.md
```

### Cómo funciona internamente

1. **BridgeMod** carga al iniciar el juego. Crea un `BridgeHttpServer` en `localhost:18888`.
2. **BridgeHttpServer** escucha peticiones HTTP en un hilo separado.
3. Cada petición se encola en **MainThreadInvoker** porque Unity solo acepta llamadas desde el hilo principal.
4. **BridgeMod.Update()** (llamado cada frame por Unity) procesa la cola.
5. **GameAPI** usa reflection para acceder a la API interna del juego (Assembly-CSharp-Publicized.dll).
6. El spawn usa `MapBox.loopWithBrush()` con los `GodPower.click_action` del juego.

---

## Solución de problemas

### El bridge no responde (connection refused)
1. Verifica que WorldBox esté abierto
2. El modo experimental debe estar ON (Settings → 11 clics en ☰ → Experimental Mode)
3. Reinicia el juego completamente
4. Busca en `%USERPROFILE%\AppData\LocalLow\mkarpenko\WorldBox\Player.log`:
   ```
   [NML]: [WorldBox Bridge]: WorldBox Bridge starting...
   [NML]: [Bridge] WorldBox Bridge HTTP server started on http://localhost:18888
   ```

### El spawn devuelve 0 unidades creadas
- Es normal. Las unidades se crean pero el contador no funciona tras múltiples spawns.
- Verifica con `python wbcli.py status` o `python wbcli.py units --limit 5`.
- Si realmente no hay unidades, espera a que el mundo termine de cargar (10-15s).

### No se forman reinos (totalKingdoms: 0)
- Las unidades necesitan agruparse y tiempo para formar ciudades.
- Acelera: `python wbcli.py time sonic`, espera 10-30s, luego `python wbcli.py status`.
- Si siguen sin formarse, los settlers están muy dispersos. Spawnea más unidades en el mismo punto.

### El tiempo no avanza (year: 0)
- El año se actualiza cada 12 meses de simulación.
- Verifica que no esté pausado: `python wbcli.py time normal`.
- Algunas velocidades pueden no aplicarse correctamente. Usa `normal` o `fast`.

### Error al compilar el mod
- Necesitas .NET Framework 4.8 Developer Pack instalado.
- Necesitas que NML haya generado `Assembly-CSharp-Publicized.dll` (ejecuta el juego al menos una vez con NML).
- Ruta de compilación: `dotnet build worldbox-bridge\WorldBoxBridge.csproj`

### ¿Dónde está el juego instalado?
- Steam: `C:\Program Files (x86)\Steam\steamapps\common\worldbox\`
- Mods: `worldbox_Data\StreamingAssets\mods\`
- Logs: `%USERPROFILE%\AppData\LocalLow\mkarpenko\WorldBox\Player.log`

---

## Para desarrolladores

### Reconstruir el mod tras cambios
```powershell
$env:Path = "C:\Program Files\dotnet;$env:Path"
dotnet build worldbox-bridge\WorldBoxBridge.csproj
Copy-Item worldbox-bridge\bin\Debug\net48\WorldBoxBridge.dll "C:\Program Files (x86)\Steam\steamapps\common\worldbox\worldbox_Data\StreamingAssets\mods\WorldBoxBridge\"
```

### Explorar la API del juego
Usa ILSpy o DnSpy sobre `Assembly-CSharp-Publicized.dll` en:
```
worldbox_Data\StreamingAssets\mods\NML\Assembly-CSharp-Publicized.dll
```

### Añadir nuevos endpoints
1. Crea una clase en `Commands/` con métodos estáticos que devuelvan `object`.
2. Añade el endpoint en `BridgeHttpServer.RouteRequest()`.
3. Añade el comando CLI en `wbcli.py`.
4. Recompila y reinicia el juego.

---

## Limitaciones conocidas

- El contador `unitsCreated` del spawn puede ser inexacto.
- La velocidad `sonic` puede no aplicarse correctamente (el juego maneja internamente las velocidades).
- La modificación de terreno (`SetTile`) no está completamente funcional.
- El `kill` de unidades no está verificado al 100%.
- La salud (HP) de las unidades muestra 0 en la CLI.
- Los reinos se detectan por nombre de kingdom; si no tienen nombre asignado no aparecen.
