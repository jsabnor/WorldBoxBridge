using System;
using Newtonsoft.Json.Linq;

namespace WorldBoxBridge.Commands
{
    public static class PowerCommands
    {
        public static object UsePower(JObject args)
        {
            if (args == null)
                throw new ArgumentException("Missing arguments. Required: power, [x, y]");

            var powerName = args["power"]?.ToString() ?? "";
            var x = args["x"]?.Value<int>() ?? -1;
            var y = args["y"]?.Value<int>() ?? -1;

            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            if (x < 0) x = GameAPI.WorldWidth / 2;
            if (y < 0) y = GameAPI.WorldHeight / 2;

            GameAPI.UsePower(powerName, x, y);

            return new { success = true, power = powerName, x, y };
        }
    }
}
