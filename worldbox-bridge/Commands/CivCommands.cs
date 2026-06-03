using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace WorldBoxBridge.Commands
{
    public static class CivCommands
    {
        public static object SpawnCiv(JObject args)
        {
            try
            {
                BridgeHttpServer.LogInfo($"CivCommands.SpawnCiv called with args={args}");

                if (args == null)
                    throw new ArgumentException("Missing arguments. Required: race, [x, y, count, name]");

                var race = args["race"]?.ToString() ?? "angle";
                var x = args["x"]?.Value<int>() ?? -1;
                var y = args["y"]?.Value<int>() ?? -1;
                var unitCount = args["count"]?.Value<int>() ?? 3;
                var kingdomName = args["name"]?.ToString() ?? "";

                BridgeHttpServer.LogInfo($"CivCommands: race={race}, x={x}, y={y}, count={unitCount}");

                if (!GameAPI.IsWorldLoaded())
                {
                    BridgeHttpServer.LogError("CivCommands: No world loaded");
                    throw new InvalidOperationException("No world loaded");
                }

                BridgeHttpServer.LogInfo("CivCommands: World is loaded, spawning...");

                if (x < 0) x = GameAPI.WorldWidth / 2;
                if (y < 0) y = GameAPI.WorldHeight / 2;

                var spawned = 0;
                var initialCount = GameAPI.GetUnitList().Count;
                for (var i = 0; i < unitCount; i++)
                {
                    var ox = x + new Random().Next(-10, 10);
                    var oy = y + new Random().Next(-10, 10);
                    GameAPI.SpawnUnit(race, Math.Max(0, Math.Min(GameAPI.WorldWidth - 1, ox)),
                                            Math.Max(0, Math.Min(GameAPI.WorldHeight - 1, oy)));
                }
                var finalCount = GameAPI.GetUnitList().Count;
                spawned = finalCount - initialCount;

                BridgeHttpServer.LogInfo($"CivCommands: Done spawning, created {spawned} units");

                return new
                {
                    success = true,
                    race,
                    x,
                    y,
                    kingdom = kingdomName,
                    unitsCreated = spawned
                };
            }
            catch (Exception ex)
            {
                BridgeHttpServer.LogError($"CivCommands error: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }
    }
}
