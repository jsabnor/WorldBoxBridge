## WorldBox Bridge - GitHub Copilot Instructions

You can control WorldBox via `wbcli.py`. Use these commands when asked to interact with the game.

### World info
- `python wbcli.py status` — Full world state
- `python wbcli.py units --race <race>` — List units
- `python wbcli.py tile <x> <y> -w <w> -H <h>` — Terrain info

### Control
- `python wbcli.py spawn <race> <count> -x <x> -y <y>` — Spawn units
- `python wbcli.py civ <race> -n <count> -x <x> -y <y> --name <name>` — Create civilization
- `python wbcli.py kill --all | --race <race> | --kingdom <name>` — Kill units
- `python wbcli.py time <speed>` — pause/slow/normal/fast/veryfast/sonic
- `python wbcli.py power <power> [x] [y]` — God powers
- `python wbcli.py terrain <type> <x> <y> --brush <size>` — Modify terrain
- `python wbcli.py trait <id> <trait> [--remove]` — Manage traits
- `python wbcli.py war <kingdom1> <kingdom2>` — Declare war
- `python wbcli.py save <name>` / `load <name>` — Save/Load

### Races
human, elf, orc, dwarf — all others are animals/monsters

### Terrain types
forest, mountain, water, desert, plains, snow, lava

### Key traits
immortal, genius, strong, fast, fertile, regeneration, blessed, miner, ambitious

### Notes
- Map is 256x256
- Check terrain before spawning (units die in water/lava)
- Kingdoms need time to form (use sonic speed)
- API: http://localhost:18888/api/
