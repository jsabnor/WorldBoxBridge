using System;
using Newtonsoft.Json.Linq;

namespace WorldBoxBridge.Commands
{
    public static class WarCommands
    {
        public static object StartWar(JObject args)
        {
            if (args == null)
                throw new ArgumentException("Missing arguments. Required: kingdom1, kingdom2, [type]");

            var kingdom1Name = args["kingdom1"]?.ToString() ?? "";
            var kingdom2Name = args["kingdom2"]?.ToString() ?? "";
            var warType = args["type"]?.ToString() ?? "war";

            if (string.IsNullOrEmpty(kingdom1Name) || string.IsNullOrEmpty(kingdom2Name))
                throw new ArgumentException("Required: kingdom1, kingdom2");

            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var kd1 = GameAPI.GetKingdomByName(kingdom1Name);
            var kd2 = GameAPI.GetKingdomByName(kingdom2Name);

            if (kd1 == null)
                throw new InvalidOperationException($"Kingdom '{kingdom1Name}' not found");
            if (kd2 == null)
                throw new InvalidOperationException($"Kingdom '{kingdom2Name}' not found");

            var war = GameAPI.StartWar(kd1, kd2, warType);

            return new { success = war != null, kingdom1 = kingdom1Name, kingdom2 = kingdom2Name };
        }
    }
}
