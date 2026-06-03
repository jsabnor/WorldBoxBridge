#!/usr/bin/env python3
"""
MCP Server for WorldBox Bridge.
Exposes WorldBox control tools to Claude via MCP protocol.
Compatible with Claude Desktop and any MCP client.
"""
import json
import sys
import urllib.request

BASE_URL = "http://localhost:18888/api"

def api(endpoint, method="GET", data=None):
    req = urllib.request.Request(
        f"{BASE_URL}/{endpoint}",
        data=json.dumps(data).encode() if data else None,
        headers={"Content-Type": "application/json"} if data else {},
        method=method,
    )
    with urllib.request.urlopen(req, timeout=10) as resp:
        return json.loads(resp.read().decode())

TOOLS = [
    {
        "name": "worldbox_status",
        "description": "Get full WorldBox world status: population by race, kingdoms, year, terrain size, time state.",
        "inputSchema": {"type": "object", "properties": {}}
    },
    {
        "name": "worldbox_spawn",
        "description": "Spawn units at a position. Race: human, elf, orc, dwarf, or any creature ID.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "race": {"type": "string", "description": "Race/creature to spawn"},
                "count": {"type": "integer", "description": "Number of units", "default": 1},
                "x": {"type": "integer", "description": "X coordinate"},
                "y": {"type": "integer", "description": "Y coordinate"}
            },
            "required": ["race", "x", "y"]
        }
    },
    {
        "name": "worldbox_civ",
        "description": "Create a named civilization. Race: human, elf, orc, dwarf.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "race": {"type": "string", "description": "Race"},
                "count": {"type": "integer", "description": "Starting units", "default": 5},
                "x": {"type": "integer", "description": "X coordinate"},
                "y": {"type": "integer", "description": "Y coordinate"},
                "name": {"type": "string", "description": "Kingdom name"}
            },
            "required": ["race", "x", "y"]
        }
    },
    {
        "name": "worldbox_time",
        "description": "Control game speed: pause, slow, normal, fast, veryfast, sonic, or a number.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "speed": {"type": "string", "description": "Speed setting"}
            },
            "required": ["speed"]
        }
    },
    {
        "name": "worldbox_power",
        "description": "Use a god power. Examples: meteorite, atomic_bomb, volcano, blessing, plague, rain, tornado, earthquake.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "power": {"type": "string", "description": "Power name"},
                "x": {"type": "integer", "description": "X coordinate", "default": -1},
                "y": {"type": "integer", "description": "Y coordinate", "default": -1}
            },
            "required": ["power"]
        }
    },
    {
        "name": "worldbox_war",
        "description": "Declare war between two kingdoms by name.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "kingdom1": {"type": "string", "description": "First kingdom name"},
                "kingdom2": {"type": "string", "description": "Second kingdom name"}
            },
            "required": ["kingdom1", "kingdom2"]
        }
    },
    {
        "name": "worldbox_trait",
        "description": "Add or remove a trait from a unit by ID.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "unit_id": {"type": "integer", "description": "Unit ID number"},
                "trait": {"type": "string", "description": "Trait name (immortal, genius, strong, etc.)"},
                "remove": {"type": "boolean", "description": "Set true to remove trait instead of adding", "default": False}
            },
            "required": ["unit_id", "trait"]
        }
    },
    {
        "name": "worldbox_save",
        "description": "Save the current world state to a named save file.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "name": {"type": "string", "description": "Save name (optional, defaults to timestamp)"}
            }
        }
    },
    {
        "name": "worldbox_units",
        "description": "List units with optional race/kingdom filters.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "race": {"type": "string", "description": "Filter by race"},
                "kingdom": {"type": "string", "description": "Filter by kingdom name"},
                "limit": {"type": "integer", "description": "Max results", "default": 100}
            }
        }
    },
    {
        "name": "worldbox_tile",
        "description": "Check terrain type at a position or area.",
        "inputSchema": {
            "type": "object",
            "properties": {
                "x": {"type": "integer", "description": "X coordinate"},
                "y": {"type": "integer", "description": "Y coordinate"},
                "w": {"type": "integer", "description": "Width of area", "default": 1},
                "h": {"type": "integer", "description": "Height of area", "default": 1}
            },
            "required": ["x", "y"]
        }
    }
]

HANDLERS = {
    "worldbox_status": lambda args: api("status"),
    "worldbox_spawn": lambda args: api("unit/spawn", "POST", args),
    "worldbox_civ": lambda args: api("civ/spawn", "POST", args),
    "worldbox_time": lambda args: api("time", "POST", {"speed": args["speed"]}),
    "worldbox_power": lambda args: api("power", "POST", {"power": args["power"], "x": args.get("x", -1), "y": args.get("y", -1)}),
    "worldbox_war": lambda args: api("war/start", "POST", {"kingdom1": args["kingdom1"], "kingdom2": args["kingdom2"]}),
    "worldbox_trait": lambda args: api(f"actor/trait/{'remove' if args.get('remove') else 'add'}", "POST", {"id": args["unit_id"], "trait": args["trait"]}),
    "worldbox_save": lambda args: api("world/save", "POST", {"name": args.get("name")}),
    "worldbox_units": lambda args: api("units/list", None, {"race": args.get("race"), "kingdom": args.get("kingdom"), "limit": args.get("limit", 100)}),
    "worldbox_tile": lambda args: api("map/tile", None, {"x": args["x"], "y": args["y"], "w": args.get("w", 1), "h": args.get("h", 1)}),
}

def handle_message(msg):
    method = msg.get("method")
    msg_id = msg.get("id")

    if method == "tools/list":
        return {"jsonrpc": "2.0", "id": msg_id, "result": {"tools": TOOLS}}
    elif method == "tools/call":
        tool_name = msg["params"]["name"]
        args = msg["params"].get("arguments", {})
        handler = HANDLERS.get(tool_name)
        if handler:
            try:
                result = handler(args)
                return {"jsonrpc": "2.0", "id": msg_id, "result": {"content": [{"type": "text", "text": json.dumps(result, indent=2)}]}}
            except Exception as e:
                return {"jsonrpc": "2.0", "id": msg_id, "result": {"content": [{"type": "text", "text": f"Error: {e}"}], "isError": True}}
        return {"jsonrpc": "2.0", "id": msg_id, "error": {"code": -32601, "message": f"Unknown tool: {tool_name}"}}
    elif method == "initialize":
        return {"jsonrpc": "2.0", "id": msg_id, "result": {"protocolVersion": "2024-11-05", "capabilities": {}, "serverInfo": {"name": "worldbox-bridge", "version": "0.1.0"}}}
    return {"jsonrpc": "2.0", "id": msg_id, "result": {}}

if __name__ == "__main__":
    for line in sys.stdin:
        msg = json.loads(line)
        response = handle_message(msg)
        sys.stdout.write(json.dumps(response) + "\n")
        sys.stdout.flush()
