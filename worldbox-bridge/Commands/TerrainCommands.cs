using System;
using Newtonsoft.Json.Linq;

namespace WorldBoxBridge.Commands
{
    public static class TerrainCommands
    {
        public static object Modify(JObject args)
        {
            if (args == null)
                throw new ArgumentException("Missing arguments. Required: type, x, y, [radius]");

            var type = args["type"]?.ToString() ?? "mountain";
            var x = args["x"]?.Value<int>() ?? 0;
            var y = args["y"]?.Value<int>() ?? 0;
            var brushSize = args["brush"]?.Value<int>()
                ?? args["radius"]?.Value<int>()
                ?? 2;

            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var tileType = NormalizeTileType(type);
            GameAPI.SetTile(tileType, x, y, brushSize);

            return new { success = true, type, x, y, brush = brushSize };
        }

        private static string NormalizeTileType(string type)
        {
            switch (type.ToLowerInvariant())
            {
                case "mountain": return "HILL";
                case "hill": return "HILL";
                case "forest": return "FOREST";
                case "water":
                case "ocean":
                case "deep":
                case "deep_water": return "DEEP_WATER";
                case "shallow":
                case "shallow_water": return "SHALLOW_WATER";
                case "sand":
                case "desert": return "SAND";
                case "plains":
                case "grass":
                case "soil":
                case "ground": return "GRASS";
                case "snow":
                case "ice": return "SNOW";
                case "lava":
                case "volcano": return "LAVA";
                default:
                    return type.ToUpperInvariant();
            }
        }
    }
}
