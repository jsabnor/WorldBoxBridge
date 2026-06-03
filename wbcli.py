#!/usr/bin/env python3
"""
WorldBox Bridge CLI - Control WorldBox from the command line.

Usage:
  python wbcli.py status
  python wbcli.py spawn human 5
  python wbcli.py kill --all
  python wbcli.py kill --race orc
  python wbcli.py terrain mountain 100 100 --brush 3
  python wbcli.py power meteor 200 200
  python wbcli.py time fast
  python wbcli.py time pause
  python wbcli.py save my_world
  python wbcli.py load my_world
  python wbcli.py saves
  python wbcli.py units --limit 10
  python wbcli.py tile 50 50
"""

import argparse
import json
import sys
import urllib.request
import urllib.error

DEFAULT_URL = "http://localhost:18888"


def api(url, method="GET", data=None):
    try:
        req = urllib.request.Request(
            f"{DEFAULT_URL}/api/{url}",
            data=json.dumps(data).encode() if data else None,
            headers={"Content-Type": "application/json"} if data else {},
            method=method,
        )
        with urllib.request.urlopen(req, timeout=10) as resp:
            return json.loads(resp.read().decode())
    except urllib.error.URLError as e:
        return {"error": f"Cannot connect to WorldBox Bridge: {e.reason}"}
    except Exception as e:
        return {"error": str(e)}


def cmd_status(args):
    result = api("status")
    if result.get("error"):
        print(f"Error: {result['error']}")
        return
    if not result.get("loaded"):
        print("No world loaded in WorldBox")
        return
    print("=" * 50)
    print("  WORLD STATUS")
    print("=" * 50)
    print(f"  Size:          {result.get('worldWidth', '?')}x{result.get('worldHeight', '?')}")
    print(f"  Year:          {result.get('year', 0)}")
    print(f"  Total units:   {result.get('totalUnits', 0)}")
    print(f"  Total kingdoms:{result.get('totalKingdoms', 0)}")
    print(f"  Time scale:    {result.get('timeScale', 1)}x")
    print(f"  Paused:        {result.get('paused', False)}")
    units = result.get("units", {})
    if units:
        print("-" * 50)
        print("  Population:")
        for race, count in sorted(units.items(), key=lambda x: -x[1]):
            print(f"    {race}: {count}")
    print("=" * 50)


def cmd_spawn(args):
    result = api("unit/spawn", method="POST", data={
        "race": args.race,
        "x": args.x,
        "y": args.y,
        "count": args.count,
    })
    if result.get("error"):
        print(f"Error: {result['error']}")
    else:
        print(f"Spawned {result.get('count', 0)} {result.get('race', '')}(s) at ({result.get('x')}, {result.get('y')})")


def cmd_kill(args):
    data = {}
    if args.all:
        data["all"] = True
    elif args.race:
        data["race"] = args.race
    elif args.kingdom:
        data["kingdom"] = args.kingdom
    else:
        print("Specify --all, --race, or --kingdom")
        return
    result = api("unit/kill", method="POST", data=data)
    if result.get("error"):
        print(f"Error: {result['error']}")
    else:
        print(f"Killed {result.get('killed', 0)} units")


def cmd_terrain(args):
    result = api("terrain", method="POST", data={
        "type": args.type,
        "x": args.x,
        "y": args.y,
        "brush": args.brush,
    })
    if result.get("error"):
        print(f"Error: {result['error']}")
    else:
        print(f"Set {args.type} at ({args.x}, {args.y}) brush={args.brush}")


def cmd_power(args):
    result = api("power", method="POST", data={
        "power": args.power,
        "x": args.x,
        "y": args.y,
    })
    if result.get("error"):
        print(f"Error: {result['error']}")
    else:
        print(f"Used power '{args.power}' at ({result.get('x')}, {result.get('y')})")


def cmd_time(args):
    result = api("time", method="POST", data={"speed": args.speed})
    if result.get("error"):
        print(f"Error: {result['error']}")
    else:
        print(f"Game speed set to {args.speed}")


def cmd_save(args):
    result = api("world/save", method="POST", data={"name": args.name})
    if result.get("error"):
        print(f"Error: {result['error']}")
    else:
        print(f"World saved as '{args.name}'")


def cmd_load(args):
    result = api("world/load", method="POST", data={"name": args.name})
    if result.get("error"):
        print(f"Error: {result['error']}")
    else:
        print(f"Loaded world '{args.name}'")


def cmd_saves(args):
    result = api("world/list")
    if result.get("error"):
        print(f"Error: {result['error']}")
        return
    saves = result.get("saves", [])
    if saves:
        print("Saved worlds:")
        for s in saves:
            print(f"  - {s}")
    else:
        print("No saved worlds found")


def cmd_units(args):
    data = {"limit": args.limit}
    if args.race:
        data["race"] = args.race
    if args.kingdom:
        data["kingdom"] = args.kingdom
    result = api("units/list", data=data)
    if result.get("error"):
        print(f"Error: {result['error']}")
        return
    units = result.get("units", [])
    if not units:
        print("No units found")
        return
    print(f"Units ({result.get('total', 0)}):")
    for u in units:
        traits = ", ".join(u.get("traits", []))
        print(f"  [{u['race']}] {u.get('id', '?')} | {u.get('kingdom', '?')} | "
              f"({u['x']}, {u['y']}) | HP:{u.get('health', '?')} | Age:{u.get('age', 0)} | "
              f"Traits: {traits if traits else 'none'}")


def cmd_tile(args):
    w = args.w if hasattr(args, 'w') and args.w else 1
    h = args.h if hasattr(args, 'h') and args.h else 1
    result = api("map/tile", data={"x": args.x, "y": args.y, "w": w, "h": h})
    if result.get("error"):
        print(f"Error: {result['error']}")
        return
    tiles = result.get("tiles", [])
    for t in tiles:
        print(f"  ({t['x']}, {t['y']}): {t['type']}")


def cmd_civ(args):
    data = {
        "race": args.race,
        "count": args.units,
        "x": args.x if args.x is not None else -1,
        "y": args.y if args.y is not None else -1,
    }
    if args.name:
        data["name"] = args.name
    result = api("civ/spawn", method="POST", data=data)
    if result.get("error"):
        print(f"Error: {result['error']}")
    else:
        print(f"Civilization '{args.race}' created: {result.get('unitsCreated', 0)} units at ({result.get('x')}, {result.get('y')})")


def cmd_trait(args):
    if args.remove:
        data = {"id": args.id, "trait": args.trait}
        result = api("actor/trait/remove", method="POST", data=data)
    else:
        data = {"id": args.id, "trait": args.trait}
        result = api("actor/trait/add", method="POST", data=data)
    if result.get("error"):
        print(f"Error: {result['error']}")
    else:
        action = "removed from" if args.remove else "added to"
        print(f"Trait '{args.trait}' {action} unit {args.id}: {result.get('success', False)}")


def cmd_war(args):
    data = {"kingdom1": args.kingdom1, "kingdom2": args.kingdom2}
    if args.type:
        data["type"] = args.type
    result = api("war/start", method="POST", data=data)
    if result.get("error"):
        print(f"Error: {result['error']}")
    else:
        print(f"War started: {args.kingdom1} vs {args.kingdom2}")


def cmd_move(args):
    result = api("unit/move", method="POST", data={
        "id": args.id,
        "x": args.x,
        "y": args.y,
    })
    if result.get("error"):
        print(f"Error: {result['error']}")
    else:
        print(f"Unit {args.id} moved to ({args.x}, {args.y}): {result.get('success', False)}")


def cmd_detail(args):
    result = api("unit/detail", data={"id": args.id})
    if result.get("error"):
        print(f"Error: {result['error']}")
        return
    print("=" * 50)
    print("  UNIT DETAIL")
    print("=" * 50)
    for key, val in result.items():
        if key == "traits":
            print(f"  Traits: {', '.join(val) if val else 'none'}")
        else:
            print(f"  {key}: {val}")
    print("=" * 50)


def cmd_cities(args):
    result = api("city/list")
    if result.get("error"):
        print(f"Error: {result['error']}")
        return
    cities = result.get("cities", [])
    if not cities:
        print("No cities found")
        return
    print(f"Cities ({result.get('total', 0)}):")
    for c in cities:
        print(f"  {c.get('name', '?')} | Kingdom: {c.get('kingdom', '?')} | "
              f"({c['x']}, {c['y']}) | Pop: {c.get('population', 0)}")


def cmd_wars(args):
    result = api("war/list")
    if result.get("error"):
        print(f"Error: {result['error']}")
        return
    wars = result.get("wars", [])
    if not wars:
        print("No active wars")
        return
    print(f"Active wars ({result.get('total', 0)}):")
    for w in wars:
        print(f"  {w.get('kingdom1', '?')} ⚔️ {w.get('kingdom2', '?')}")


def main():
    parser = argparse.ArgumentParser(
        description="WorldBox Bridge CLI - Control WorldBox from the command line",
        formatter_class=argparse.RawDescriptionHelpFormatter,
        epilog=__doc__,
    )
    subparsers = parser.add_subparsers(dest="command", help="Commands")

    sp_status = subparsers.add_parser("status", help="Show world status")
    sp_status.set_defaults(func=cmd_status)

    sp_spawn = subparsers.add_parser("spawn", help="Spawn units")
    sp_spawn.add_argument("race", help="Race to spawn (human, elf, orc, dwarf, etc.)")
    sp_spawn.add_argument("count", type=int, nargs="?", default=1, help="Number of units")
    sp_spawn.add_argument("-x", type=int, default=-1, help="X coordinate")
    sp_spawn.add_argument("-y", type=int, default=-1, help="Y coordinate")
    sp_spawn.set_defaults(func=cmd_spawn)

    sp_kill = subparsers.add_parser("kill", help="Kill units")
    sp_kill.add_argument("--all", action="store_true", help="Kill all units")
    sp_kill.add_argument("--race", help="Kill by race")
    sp_kill.add_argument("--kingdom", help="Kill by kingdom")
    sp_kill.set_defaults(func=cmd_kill)

    sp_terrain = subparsers.add_parser("terrain", help="Modify terrain")
    sp_terrain.add_argument("type", help="Terrain type (mountain, forest, water, desert, etc.)")
    sp_terrain.add_argument("x", type=int, help="X coordinate")
    sp_terrain.add_argument("y", type=int, help="Y coordinate")
    sp_terrain.add_argument("--brush", type=int, default=2, help="Brush size (default: 2)")
    sp_terrain.set_defaults(func=cmd_terrain)

    sp_power = subparsers.add_parser("power", help="Use a god power")
    sp_power.add_argument("power", help="Power name (meteor, earthquake, tornado, etc.)")
    sp_power.add_argument("x", type=int, nargs="?", default=-1, help="X coordinate")
    sp_power.add_argument("y", type=int, nargs="?", default=-1, help="Y coordinate")
    sp_power.set_defaults(func=cmd_power)

    sp_time = subparsers.add_parser("time", help="Control game speed")
    sp_time.add_argument("speed", help="Speed: pause, slow, normal, fast, veryfast, sonic, or a number")
    sp_time.set_defaults(func=cmd_time)

    sp_save = subparsers.add_parser("save", help="Save the world")
    sp_save.add_argument("name", nargs="?", default=None, help="Save name (default: timestamp)")
    sp_save.set_defaults(func=cmd_save)

    sp_load = subparsers.add_parser("load", help="Load a world")
    sp_load.add_argument("name", help="Save name to load")
    sp_load.set_defaults(func=cmd_load)

    sp_saves = subparsers.add_parser("saves", help="List saved worlds")
    sp_saves.set_defaults(func=cmd_saves)

    sp_units = subparsers.add_parser("units", help="List units")
    sp_units.add_argument("--limit", type=int, default=100, help="Max units to show")
    sp_units.add_argument("--race", help="Filter by race")
    sp_units.add_argument("--kingdom", help="Filter by kingdom")
    sp_units.set_defaults(func=cmd_units)

    sp_tile = subparsers.add_parser("tile", help="Get tile info")
    sp_tile.add_argument("x", type=int, help="X coordinate")
    sp_tile.add_argument("y", type=int, help="Y coordinate")
    sp_tile.add_argument("-w", type=int, default=1, help="Width area")
    sp_tile.add_argument("-H", type=int, default=1, dest="h", help="Height area")
    sp_tile.set_defaults(func=cmd_tile)

    sp_civ = subparsers.add_parser("civ", help="Spawn a civilization")
    sp_civ.add_argument("race", help="Race (human, elf, orc, dwarf, etc.)")
    sp_civ.add_argument("-n", "--units", type=int, default=5, help="Number of starting units")
    sp_civ.add_argument("-x", type=int, default=None, help="X coordinate")
    sp_civ.add_argument("-y", type=int, default=None, help="Y coordinate")
    sp_civ.add_argument("--name", help="Kingdom name")
    sp_civ.set_defaults(func=cmd_civ)

    sp_trait = subparsers.add_parser("trait", help="Add/remove traits from a unit")
    sp_trait.add_argument("id", type=int, help="Unit ID")
    sp_trait.add_argument("trait", help="Trait name (e.g., immortal, genius, strong)")
    sp_trait.add_argument("--remove", action="store_true", help="Remove the trait instead of adding")
    sp_trait.set_defaults(func=cmd_trait)

    sp_war = subparsers.add_parser("war", help="Start a war between kingdoms")
    sp_war.add_argument("kingdom1", help="First kingdom name")
    sp_war.add_argument("kingdom2", help="Second kingdom name")
    sp_war.add_argument("-t", "--type", default=None, help="War type (default: war)")
    sp_war.set_defaults(func=cmd_war)

    sp_move = subparsers.add_parser("move", help="Move a unit to a position")
    sp_move.add_argument("id", type=int, help="Unit ID")
    sp_move.add_argument("x", type=int, help="X coordinate")
    sp_move.add_argument("y", type=int, help="Y coordinate")
    sp_move.set_defaults(func=cmd_move)

    sp_detail = subparsers.add_parser("detail", help="Show detailed unit info")
    sp_detail.add_argument("id", type=int, help="Unit ID")
    sp_detail.set_defaults(func=cmd_detail)

    sp_cities = subparsers.add_parser("cities", help="List cities/villages")
    sp_cities.set_defaults(func=cmd_cities)

    sp_wars_list = subparsers.add_parser("warlist", help="List active wars")
    sp_wars_list.set_defaults(func=cmd_wars)

    args = parser.parse_args()
    if args.command is None:
        parser.print_help()
        sys.exit(1)
    args.func(args)


if __name__ == "__main__":
    main()
