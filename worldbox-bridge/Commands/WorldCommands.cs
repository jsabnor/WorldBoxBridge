using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace WorldBoxBridge.Commands
{
    public static class WorldCommands
    {
        public static object GetStatus()
        {
            if (!GameAPI.IsWorldLoaded())
                return new { loaded = false };

            try
            {
                var units = new Dictionary<string, int>();
                var totalUnits = 0;

                foreach (var actor in GameAPI.GetUnitList())
                {
                    if (GameAPI.IsUnitAlive(actor))
                    {
                        totalUnits++;
                        var race = GameAPI.GetUnitRace(actor);
                        if (units.ContainsKey(race))
                            units[race]++;
                        else
                            units[race] = 1;
                    }
                }

                var kingdoms = GameAPI.GetKingdomList();

                return new
                {
                    loaded = true,
                    worldWidth = GameAPI.WorldWidth,
                    worldHeight = GameAPI.WorldHeight,
                    totalUnits,
                    totalKingdoms = kingdoms.Count,
                    kingdoms,
                    units,
                    year = GameAPI.GetYear(),
                    paused = GameAPI.GetIsPaused(),
                    timeScale = GameAPI.GetTimeScale()
                };
            }
            catch (Exception ex)
            {
                return new { loaded = true, error = ex.Message };
            }
        }

        public static object Save(JObject args)
        {
            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var saveName = args?["name"]?.ToString() ?? DateTime.Now.ToString("yyyyMMdd_HHmmss");
            GameAPI.SaveWorld(saveName);

            return new { success = true, name = saveName };
        }

        public static object Load(JObject args)
        {
            if (args == null || args["name"] == null)
                throw new ArgumentException("Missing argument: name");

            var saveName = args["name"].ToString();
            GameAPI.LoadWorld(saveName);

            return new { success = true, name = saveName };
        }

        public static object ListSaves()
        {
            var saves = GameAPI.ListSaves();
            return new { saves };
        }

        public static object GetTileInfo(JObject args)
        {
            if (args == null)
                throw new ArgumentException("Missing arguments: x, y, [w, h]");

            var x = args["x"]?.Value<int>() ?? 0;
            var y = args["y"]?.Value<int>() ?? 0;
            var w = args["w"]?.Value<int>() ?? 1;
            var h = args["h"]?.Value<int>() ?? 1;

            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var tiles = new List<object>();

            for (var dx = 0; dx < w; dx++)
            {
                for (var dy = 0; dy < h; dy++)
                {
                    var tile = GameAPI.GetTile(x + dx, y + dy);
                    tiles.Add(new { x = x + dx, y = y + dy, type = GameAPI.GetTileType(tile) });
                }
            }

            return new { tiles };
        }

        public static object GetUnits(JObject args)
        {
            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var race = args?["race"]?.ToString();
            var kingdom = args?["kingdom"]?.ToString();
            var limit = args?["limit"]?.Value<int>() ?? 100;

            var result = new List<object>();
            var count = 0;

            foreach (var actor in GameAPI.GetUnitList())
            {
                if (!GameAPI.IsUnitAlive(actor)) continue;
                if (count >= limit) break;

                if (!string.IsNullOrEmpty(race))
                {
                    var actorRace = GameAPI.GetUnitRace(actor);
                    if (actorRace.IndexOf(race, StringComparison.OrdinalIgnoreCase) < 0)
                        continue;
                }

                if (!string.IsNullOrEmpty(kingdom))
                {
                    var actorKingdom = GameAPI.GetUnitKingdom(actor);
                    if (actorKingdom.IndexOf(kingdom, StringComparison.OrdinalIgnoreCase) < 0)
                        continue;
                }

                result.Add(new
                {
                    id = GameAPI.GetUnitId(actor),
                    race = GameAPI.GetUnitRace(actor),
                    kingdom = GameAPI.GetUnitKingdom(actor),
                    x = GameAPI.GetUnitX(actor),
                    y = GameAPI.GetUnitY(actor),
                    health = GameAPI.GetUnitHealth(actor),
                    age = GameAPI.GetUnitAge(actor),
                    traits = GameAPI.GetUnitTraits(actor)
                });

                count++;
            }

            return new { total = count, units = result };
        }

        public static object GetUnitDetail(JObject args)
        {
            if (args == null)
                throw new ArgumentException("Missing argument: id");

            var unitId = args["id"]?.Value<long>() ?? 0;
            if (unitId == 0)
                throw new ArgumentException("Required: id (unit id)");

            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var detail = GameAPI.GetUnitDetailById(unitId);
            if (detail == null)
                throw new InvalidOperationException($"Unit with id {unitId} not found");

            return detail;
        }

        public static object GetCities()
        {
            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var cities = GameAPI.GetCitiesList();
            return new { total = cities.Count, cities };
        }

        public static object GetWars()
        {
            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var wars = GameAPI.GetWarsList();
            return new { total = wars.Count, wars };
        }
    }
}
