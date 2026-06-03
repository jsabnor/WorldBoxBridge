using System;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace WorldBoxBridge.Commands
{
    public static class ModifyCommands
    {
        public static object AddTrait(JObject args)
        {
            if (args == null)
                throw new ArgumentException("Missing arguments. Required: id (unit id), trait");

            var unitId = args["id"]?.Value<long>() ?? 0;
            var traitId = args["trait"]?.ToString() ?? "";

            if (unitId == 0 || string.IsNullOrEmpty(traitId))
                throw new ArgumentException("Required: id (unit id), trait (trait name)");

            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var actor = FindActorById(unitId);
            if (actor == null)
                throw new InvalidOperationException($"Unit with id {unitId} not found");

            var result = GameAPI.AddTrait(actor, traitId);

            return new { success = result, unitId, traitId };
        }

        public static object RemoveTrait(JObject args)
        {
            if (args == null)
                throw new ArgumentException("Missing arguments. Required: id (unit id), trait");

            var unitId = args["id"]?.Value<long>() ?? 0;
            var traitId = args["trait"]?.ToString() ?? "";

            if (!GameAPI.IsWorldLoaded())
                throw new InvalidOperationException("No world loaded");

            var actor = FindActorById(unitId);
            if (actor == null)
                throw new InvalidOperationException($"Unit with id {unitId} not found");

            var result = GameAPI.RemoveTrait(actor, traitId);

            return new { success = result, unitId, traitId };
        }

        private static object FindActorById(long id)
        {
            foreach (var actor in GameAPI.GetUnitList())
            {
                if (actor != null)
                {
                    var aid = GameAPI.GetUnitId(actor);
                    if (aid == id.ToString())
                        return actor;
                }
            }
            return null;
        }
    }
}
