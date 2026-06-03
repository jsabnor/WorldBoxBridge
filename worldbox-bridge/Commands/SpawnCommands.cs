using System;
using Newtonsoft.Json.Linq;

namespace WorldBoxBridge.Commands
{
    public static class SpawnCommands
    {
        public static object Spawn(JObject args)
        {
            if (args == null)
                throw new ArgumentException("Missing arguments. Required: race, [x, y, count]");

            var race = args["race"]?.ToString() ?? "human";
            var x = args["x"]?.Value<int>() ?? -1;
            var y = args["y"]?.Value<int>() ?? -1;
            var count = args["count"]?.Value<int>() ?? 1;

            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            if (x < 0) x = GameAPI.WorldWidth / 2;
            if (y < 0) y = GameAPI.WorldHeight / 2;

            var spawned = 0;
            for (var i = 0; i < count; i++)
            {
                var result = GameAPI.SpawnUnit(race, x, y);
                if (result != null) spawned++;
            }

            return new { success = true, race, x, y, count = spawned };
        }

        public static object Kill(JObject args)
        {
            if (args == null)
                throw new ArgumentException("Missing arguments. Use {\"all\": true} or {\"race\": \"human\"} or {\"kingdom\": \"name\"}");

            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var race = args["race"]?.ToString();
            var killAll = args["all"]?.Value<bool>() ?? false;
            var kingdom = args["kingdom"]?.ToString();
            var killed = 0;

            foreach (var actor in GameAPI.GetUnitList())
            {
                if (!GameAPI.IsUnitAlive(actor)) continue;

                var shouldKill = killAll;

                if (!shouldKill && !string.IsNullOrEmpty(race))
                {
                    var actorRace = GameAPI.GetUnitRace(actor);
                    shouldKill = actorRace.IndexOf(race, StringComparison.OrdinalIgnoreCase) >= 0;
                }

                if (!shouldKill && !string.IsNullOrEmpty(kingdom))
                {
                    var actorKingdom = GameAPI.GetUnitKingdom(actor);
                    shouldKill = actorKingdom.IndexOf(kingdom, StringComparison.OrdinalIgnoreCase) >= 0;
                }

                if (shouldKill)
                {
                    GameAPI.KillUnit(actor);
                    killed++;
                }
            }

            return new { success = true, killed };
        }

        public static object Move(JObject args)
        {
            if (args == null)
                throw new ArgumentException("Missing arguments. Required: id, x, y");

            var unitId = args["id"]?.Value<long>() ?? 0;
            var x = args["x"]?.Value<int>() ?? 0;
            var y = args["y"]?.Value<int>() ?? 0;

            if (unitId == 0)
                throw new ArgumentException("Required: id (unit id), x, y");

            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var actor = GameAPI.FindActorById(unitId);
            if (actor == null)
                throw new InvalidOperationException($"Unit with id {unitId} not found");

            GameAPI.MoveUnit(actor, x, y);

            return new { success = true, unitId, x, y };
        }
    }
}
