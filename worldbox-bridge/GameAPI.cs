using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Linq;

namespace WorldBoxBridge
{
    public static class GameAPI
    {
        private static object _cachedWorld;

        public static object GetWorld()
        {
            try
            {
                if (_cachedWorld == null)
                {
                    var worldType = Type.GetType("World, Assembly-CSharp");
                    if (worldType != null)
                    {
                        var worldProp = worldType.GetProperty("world", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                        if (worldProp != null)
                            _cachedWorld = worldProp.GetValue(null);
                    }
                }
                else
                {
                    try
                    {
                        var tilesField = _cachedWorld.GetType().GetField("tiles_map", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (tilesField != null && tilesField.GetValue(_cachedWorld) != null)
                            return _cachedWorld;
                    }
                    catch { _cachedWorld = null; }
                    if (_cachedWorld == null) return GetWorld();
                }
            }
            catch { _cachedWorld = null; }
            return _cachedWorld;
        }

        public static int WorldWidth
        {
            get
            {
                var world = GetWorld();
                if (world == null) return 0;
                try
                {
                    var tilesField = world.GetType().GetField("tiles_map", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (tilesField != null)
                    {
                        var tiles = tilesField.GetValue(world) as Array;
                        if (tiles != null) return tiles.GetLength(0);
                    }
                }
                catch { }
                return 0;
            }
        }

        public static int WorldHeight
        {
            get
            {
                var world = GetWorld();
                if (world == null) return 0;
                try
                {
                    var tilesField = world.GetType().GetField("tiles_map", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (tilesField != null)
                    {
                        var tiles = tilesField.GetValue(world) as Array;
                        if (tiles != null) return tiles.GetLength(1);
                    }
                }
                catch { }
                return 0;
            }
        }

        public static bool IsWorldLoaded()
        {
            var world = GetWorld();
            if (world == null) return false;
            try
            {
                var initField = world.GetType().GetField("_initiated", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (initField != null) return (bool)initField.GetValue(world);
            }
            catch { }
            return true;
        }

        public static List<object> GetUnitList()
        {
            var world = GetWorld();
            if (world == null) return new List<object>();

            try
            {
                var unitsField = world.GetType().GetField("units", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (unitsField == null) return new List<object>();

                var actorManager = unitsField.GetValue(world);
                if (actorManager == null) return new List<object>();

                var method = actorManager.GetType().GetMethod("getSimpleList", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (method != null)
                {
                    var result = method.Invoke(actorManager, null);
                    var list = result as System.Collections.IList;
                    if (list != null) return list.Cast<object>().ToList();
                }
            }
            catch { }
            return new List<object>();
        }

        public static bool IsUnitAlive(object actor)
        {
            if (actor == null) return false;
            try
            {
                var aliveField = actor.GetType().GetField("_alive", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (aliveField != null) return (bool)aliveField.GetValue(actor);

                var existsField = actor.GetType().GetField("exists", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (existsField != null) return (bool)existsField.GetValue(actor);
            }
            catch { }
            return false;
        }

        public static string GetUnitRace(object actor)
        {
            if (actor == null) return "unknown";
            try
            {
                var dataField = actor.GetType().GetField("data", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (dataField != null)
                {
                    var data = dataField.GetValue(actor);
                    if (data != null)
                    {
                        var assetIdField = data.GetType().GetField("asset_id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (assetIdField != null)
                        {
                            var assetId = assetIdField.GetValue(data)?.ToString();
                            if (!string.IsNullOrEmpty(assetId)) return assetId;
                        }
                    }
                }

                var assetField = actor.GetType().GetField("asset", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (assetField != null)
                {
                    var asset = assetField.GetValue(actor);
                    if (asset != null)
                    {
                        var idField = asset.GetType().GetField("id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (idField != null)
                        {
                            var id = idField.GetValue(asset)?.ToString();
                            if (!string.IsNullOrEmpty(id)) return id;
                        }
                        return asset.ToString();
                    }
                }
            }
            catch { }
            return "unknown";
        }

        public static string GetUnitKingdom(object actor)
        {
            if (actor == null) return "";
            try
            {
                // Try 1: actor.kingdom -> name
                var kingdomField = actor.GetType().GetField("kingdom", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (kingdomField == null)
                    kingdomField = actor.GetType().GetField("_kingdom", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (kingdomField == null)
                    kingdomField = actor.GetType().GetField("kingdom_data", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

                if (kingdomField != null)
                {
                    var kingdom = kingdomField.GetValue(actor);
                    if (kingdom != null)
                    {
                        var nameField = kingdom.GetType().GetField("name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (nameField != null)
                        {
                            var name = nameField.GetValue(kingdom)?.ToString();
                            if (!string.IsNullOrEmpty(name)) return name;
                        }
                        var idField = kingdom.GetType().GetField("id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (idField != null) return "Kingdom_" + idField.GetValue(kingdom);
                    }
                }

                // Try 2: actor.data.kingdom
                var dataField = actor.GetType().GetField("data", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (dataField != null)
                {
                    var data = dataField.GetValue(actor);
                    if (data != null)
                    {
                        var kdField = data.GetType().GetField("kingdom", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (kdField == null)
                            kdField = data.GetType().GetField("_kingdom", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (kdField != null)
                        {
                            var kingdom = kdField.GetValue(data);
                            if (kingdom != null)
                            {
                                var nameField = kingdom.GetType().GetField("name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                                if (nameField != null)
                                {
                                    var name = nameField.GetValue(kingdom)?.ToString();
                                    if (!string.IsNullOrEmpty(name)) return name;
                                }
                            }
                        }

                        // Try 3: actor.data.kingdom_id or kingdomName string
                        var knField = data.GetType().GetField("kingdom_name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (knField != null)
                        {
                            var name = knField.GetValue(data)?.ToString();
                            if (!string.IsNullOrEmpty(name)) return name;
                        }
                    }
                }

                // Try 4: Look for any field with "kingdom" in name containing a string
                foreach (var field in actor.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (field.Name.ToLowerInvariant().Contains("kingdom") && field.FieldType == typeof(string))
                    {
                        var val = field.GetValue(actor)?.ToString();
                        if (!string.IsNullOrEmpty(val)) return val;
                    }
                }
            }
            catch { }
            return "";
        }

        public static void KillUnit(object actor)
        {
            if (actor == null) return;
            try
            {
                var world = GetWorld();
                if (world == null) return;

                var dataField = actor.GetType().GetField("data", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (dataField != null)
                {
                    var data = dataField.GetValue(actor);
                    if (data != null)
                    {
                        var healthField = data.GetType().GetField("health", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (healthField != null)
                        {
                            healthField.SetValue(data, -1);
                            return;
                        }
                    }
                }

                var unitsField = world.GetType().GetField("units", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                var actorManager = unitsField?.GetValue(world);
                if (actorManager != null)
                {
                    var destroyMethod = actorManager.GetType().GetMethod("destroyObject", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (destroyMethod != null)
                        destroyMethod.Invoke(actorManager, new[] { actor });
                }
            }
            catch { }
        }

        public static int GetYear()
        {
            var world = GetWorld();
            if (world == null) return 0;
            try
            {
                var mapStatsField = world.GetType().GetField("map_stats", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (mapStatsField != null)
                {
                    var mapStats = mapStatsField.GetValue(world);
                    if (mapStats != null)
                    {
                        var yearField = mapStats.GetType().GetField("year", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (yearField != null) return Convert.ToInt32(yearField.GetValue(mapStats));
                    }
                }
            }
            catch { }
            return 0;
        }

        public static object SpawnUnit(string race, int x, int y)
        {
            var world = GetWorld();
            if (world == null) return null;

            try
            {
                var godPower = FindPower(race);
                if (godPower == null)
                {
                    BridgeHttpServer.LogError($"SpawnUnit: Power '{race}' not found");
                    return null;
                }

                var brushData = GetBrushForPower(godPower);
                var getTile = world.GetType().GetMethod("GetTileSimple",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getTile == null) return null;

                var targetTile = getTile.Invoke(world, new object[] { x, y });
                if (targetTile == null) return null;

                // Try PowerActionWithID variant (click_brush_action takes WorldTile, String)
                var clickBrushAction = godPower.GetType().GetField("click_brush_action",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                var brushActionDelegate = clickBrushAction?.GetValue(godPower) as Delegate;

                if (brushActionDelegate != null && brushData != null)
                {
                    var actorAssetId = GetPowerActorAssetId(godPower);
                    if (!string.IsNullOrEmpty(actorAssetId))
                    {
                        var loopBrushWithId = world.GetType().GetMethod("loopWithBrush",
                            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                            null,
                            new[] {
                                targetTile.GetType(),
                                brushData.GetType(),
                                clickBrushAction.FieldType,
                                typeof(string)
                            }, null);

                        if (loopBrushWithId != null)
                        {
                            loopBrushWithId.Invoke(world, new[] { targetTile, brushData, brushActionDelegate, actorAssetId });
                            BridgeHttpServer.LogInfo($"Spawn OK: power '{race}' at ({x},{y})");
                            return new { race, x, y };
                        }
                    }
                }

                // Try click_action (PowerActionWithID)
                var clickActionField = godPower.GetType().GetField("click_action",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                var clickAction = clickActionField?.GetValue(godPower) as Delegate;

                if (clickAction != null && brushData != null)
                {
                    var actorAssetId = GetPowerActorAssetId(godPower);
                    var loopBrushWithId = world.GetType().GetMethod("loopWithBrush",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                        null,
                        new[] { targetTile.GetType(), brushData.GetType(), clickActionField.FieldType, typeof(string) }, null);

                    if (loopBrushWithId != null && !string.IsNullOrEmpty(actorAssetId))
                    {
                        loopBrushWithId.Invoke(world, new[] { targetTile, brushData, clickAction, actorAssetId });
                        BridgeHttpServer.LogInfo($"Spawn OK (click_action): power '{race}' at ({x},{y})");
                        return new { race, x, y };
                    }
                }

                // Try direct DynamicInvoke on click_power_action as fallback
                var clickPowerAction = godPower.GetType().GetField("click_power_action",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                var powerAction = clickPowerAction?.GetValue(godPower) as Delegate;

                if (powerAction != null)
                {
                    powerAction.DynamicInvoke(targetTile, godPower);
                    BridgeHttpServer.LogInfo($"Spawn OK (direct): power '{race}' at ({x},{y})");
                    return new { race, x, y };
                }

                BridgeHttpServer.LogError($"SpawnUnit: All action delegates are null for power '{race}'");
            }
            catch (Exception ex)
            {
                BridgeHttpServer.LogError($"SpawnUnit error: {ex.Message}");
            }
            return null;
        }

        private static string GetPowerActorAssetId(object godPower)
        {
            try
            {
                var method = godPower.GetType().GetMethod("getActorAssetID",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (method != null)
                {
                    var result = method.Invoke(godPower, null);
                    if (result != null) return result.ToString();
                }

                var field = godPower.GetType().GetField("actor_asset_id",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field != null)
                {
                    var val = field.GetValue(godPower);
                    if (val != null) return val.ToString();
                }
            }
            catch { }
            return null;
        }

        private static object FindPower(string powerId)
        {
            try
            {
                var am = FindType("AssetManager");
                if (am == null) return null;

                var pf = am.GetField("powers", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (pf == null) return null;

                var powers = pf.GetValue(null);
                if (powers == null) return null;

                var getMethod = powers.GetType().GetMethod("get", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getMethod != null)
                {
                    var result = getMethod.Invoke(powers, new object[] { powerId });
                    if (result != null) return result;
                }

                var getSimple = powers.GetType().GetMethod("getSimple", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getSimple != null)
                {
                    var result = getSimple.Invoke(powers, new object[] { powerId });
                    if (result != null) return result;
                }
            }
            catch { }
            return null;
        }

        private static object GetBrushForPower(object godPower)
        {
            try
            {
                var forceBrushField = godPower.GetType().GetField("force_brush",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                var forceBrush = forceBrushField?.GetValue(godPower)?.ToString();

                var am = FindType("AssetManager");
                if (am == null) return null;

                var blf = am.GetField("brush_library", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (blf == null) return null;

                var brushLib = blf.GetValue(null);
                if (brushLib == null) return null;

                if (!string.IsNullOrEmpty(forceBrush))
                {
                    var getMethod = brushLib.GetType().GetMethod("get", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (getMethod != null)
                    {
                        var brush = getMethod.Invoke(brushLib, new object[] { forceBrush });
                        if (brush != null) return brush;
                    }
                }

                var getArray = brushLib.GetType().GetMethod("getArray", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getArray != null)
                {
                    var all = (System.Collections.IEnumerable)getArray.Invoke(brushLib, null);
                    if (all != null)
                    {
                        foreach (var b in all)
                        {
                            var sizeField = b.GetType().GetField("size", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                            if (sizeField != null && (int)sizeField.GetValue(b) == 1)
                                return b;
                        }
                        foreach (var b in all)
                            return b;
                    }
                }
            }
            catch { }
            return null;
        }

        public static void SetTile(string tileType, int x, int y, int brushSize)
        {
            var world = GetWorld();
            if (world == null) return;

            try
            {
                var tilesMapField = world.GetType().GetField("tiles_map", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (tilesMapField == null) return;

                var tilesMap = tilesMapField.GetValue(world) as Array;
                if (tilesMap == null) return;

                var tileTypeObj = FindTileType(tileType);
                if (tileTypeObj == null) return;

                var w = tilesMap.GetLength(0);
                var h = tilesMap.GetLength(1);

                var worldTileType = tilesMap.GetValue(0, 0)?.GetType();
                if (worldTileType == null) return;

                var setTypeMethod = worldTileType.GetMethod("setType", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (setTypeMethod == null) return;

                for (var dx = -brushSize; dx <= brushSize; dx++)
                {
                    for (var dy = -brushSize; dy <= brushSize; dy++)
                    {
                        if (dx * dx + dy * dy > brushSize * brushSize) continue;
                        var tx = x + dx;
                        var ty = y + dy;
                        if (tx >= 0 && tx < w && ty >= 0 && ty < h)
                        {
                            var tile = tilesMap.GetValue(tx, ty);
                            if (tile != null)
                            {
                                setTypeMethod.Invoke(tile, new[] { tileTypeObj });
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private static object FindTileType(string tileType)
        {
            try
            {
                var tileTypeEnumType = Type.GetType("TileType, Assembly-CSharp");
                if (tileTypeEnumType != null && tileTypeEnumType.IsEnum)
                {
                    foreach (var name in Enum.GetNames(tileTypeEnumType))
                    {
                        if (name.Equals(tileType, StringComparison.OrdinalIgnoreCase))
                            return Enum.Parse(tileTypeEnumType, name);
                    }
                }

                var typedefType = Type.GetType("MapObjectType, Assembly-CSharp");
                if (typedefType != null && typedefType.IsEnum)
                {
                    foreach (var name in Enum.GetNames(typedefType))
                    {
                        if (name.Equals(tileType, StringComparison.OrdinalIgnoreCase))
                            return Enum.Parse(typedefType, name);
                    }
                }
            }
            catch { }
            return null;
        }

        public static object GetTile(int x, int y)
        {
            var world = GetWorld();
            if (world == null) return null;

            try
            {
                var tilesMapField = world.GetType().GetField("tiles_map", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (tilesMapField == null) return null;

                var tilesMap = tilesMapField.GetValue(world) as Array;
                if (tilesMap == null) return null;

                var w = tilesMap.GetLength(0);
                var h = tilesMap.GetLength(1);
                if (x >= 0 && x < w && y >= 0 && y < h)
                    return tilesMap.GetValue(x, y);
            }
            catch { }
            return null;
        }

        public static string GetTileType(object tile)
        {
            if (tile == null) return "unknown";
            try
            {
                var mainTypeField = tile.GetType().GetField("main_type", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (mainTypeField != null)
                {
                    var val = mainTypeField.GetValue(tile);
                    if (val != null)
                    {
                        var idField = val.GetType().GetField("id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (idField != null) return idField.GetValue(val)?.ToString() ?? val.ToString();
                        return val.ToString();
                    }
                }

                var typeProp = tile.GetType().GetProperty("Type", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (typeProp != null)
                {
                    var val = typeProp.GetValue(tile);
                    if (val != null)
                    {
                        var idField = val.GetType().GetField("id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (idField != null) return idField.GetValue(val)?.ToString() ?? val.ToString();
                        return val.ToString();
                    }
                }
            }
            catch { }
            return tile.ToString();
        }

        public static int GetTileX(object tile)
        {
            if (tile == null) return 0;
            var field = tile.GetType().GetField("x", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (field != null) return (int)field.GetValue(tile);
            return 0;
        }

        public static int GetTileY(object tile)
        {
            if (tile == null) return 0;
            var field = tile.GetType().GetField("y", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (field != null) return (int)field.GetValue(tile);
            return 0;
        }

        public static void UsePower(string powerName, int x, int y)
        {
            var world = GetWorld();
            if (world == null) return;

            try
            {
                var godPower = FindPower(powerName);
                if (godPower == null)
                {
                    BridgeHttpServer.LogError($"Power not found: {powerName}");
                    return;
                }

                var brushData = GetBrushForPower(godPower);
                var clickActionField = godPower.GetType().GetField("click_power_action",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (clickActionField == null) return;

                var action = clickActionField.GetValue(godPower) as Delegate;
                if (action == null) return;

                var getTile = world.GetType().GetMethod("GetTileSimple",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getTile == null) return;

                var targetTile = getTile.Invoke(world, new object[] { x, y });
                if (targetTile == null) return;

                if (brushData != null)
                {
                    var loopBrushMethod = world.GetType().GetMethod("loopWithBrush",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                        null, new[] { targetTile.GetType(), brushData.GetType(), action.GetType(), godPower.GetType() }, null);

                    if (loopBrushMethod != null)
                    {
                        loopBrushMethod.Invoke(world, new[] { targetTile, brushData, action, godPower });
                        return;
                    }
                }

                try { action.DynamicInvoke(targetTile, godPower); }
                catch (Exception ex) { BridgeHttpServer.LogError($"Power invoke error: {ex.Message}"); }
            }
            catch (Exception ex)
            {
                BridgeHttpServer.LogError($"UsePower failed: {ex.Message}");
            }
        }

        private static Type FindType(string typeName)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = asm.GetType(typeName);
                if (type != null) return type;
            }
            return Type.GetType(typeName);
        }

        public static void SetTimeScale(float speed)
        {
            try
            {
                var configType = FindType("Config");
                if (configType == null) return;

                if (speed <= 0f)
                {
                    var setPaused = configType.GetMethod("set_paused", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    if (setPaused != null)
                        setPaused.Invoke(null, new object[] { true });
                    return;
                }

                var unpause = configType.GetMethod("set_paused", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (unpause != null)
                    unpause.Invoke(null, new object[] { false });

                // Direct approach: set the speed asset's value directly
                var scaleField = configType.GetField("time_scale_asset", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (scaleField != null)
                {
                    var asset = scaleField.GetValue(null);
                    if (asset != null)
                    {
                        var speedField = asset.GetType().GetField("speed", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (speedField != null)
                        {
                            speedField.SetValue(asset, speed);
                            return;
                        }
                        var speedProp = asset.GetType().GetProperty("speed", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (speedProp != null)
                        {
                            speedProp.SetValue(asset, speed);
                            return;
                        }
                    }
                }

                // Fallback: cycle through speeds
                var nextSpeed = configType.GetMethod("nextWorldSpeed", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (nextSpeed != null)
                {
                    var current = GetTimeScale();
                    var maxAttempts = 15;
                    var attempts = 0;
                    while (Math.Abs(GetTimeScale() - speed) > 0.1f && attempts < maxAttempts)
                    {
                        nextSpeed.Invoke(null, new object[] { false });
                        attempts++;
                    }
                }
            }
            catch { }
        }

        public static float GetTimeScale()
        {
            try
            {
                var configType = Type.GetType("Config, Assembly-CSharp");
                if (configType != null)
                {
                    var pausedProp = configType.GetProperty("paused", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    if (pausedProp != null && (bool)pausedProp.GetValue(null)) return 0f;

                    var scaleField = configType.GetField("time_scale_asset", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    if (scaleField != null)
                    {
                        var asset = scaleField.GetValue(null);
                        if (asset != null)
                        {
                            var speedField = asset.GetType().GetField("speed", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                            if (speedField != null) return Convert.ToSingle(speedField.GetValue(asset));

                            var speedProp = asset.GetType().GetProperty("speed", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                            if (speedProp != null) return Convert.ToSingle(speedProp.GetValue(asset));
                        }
                    }
                }
            }
            catch { }
            return 1f;
        }

        public static bool GetIsPaused()
        {
            try
            {
                var configType = Type.GetType("Config, Assembly-CSharp");
                if (configType != null)
                {
                    var getPaused = configType.GetMethod("get_paused", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    if (getPaused != null) return (bool)getPaused.Invoke(null, null);

                    var pausedProp = configType.GetProperty("paused", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    if (pausedProp != null) return (bool)pausedProp.GetValue(null);

                    var pausedField = configType.GetField("_paused", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    if (pausedField != null) return (bool)pausedField.GetValue(null);
                }
            }
            catch { }
            return false;
        }

        public static void SaveWorld(string name)
        {
            var world = GetWorld();
            if (world == null) throw new InvalidOperationException("No world loaded");

            try
            {
                var saveManagerField = world.GetType().GetField("save_manager", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (saveManagerField != null)
                {
                    var sm = saveManagerField.GetValue(world);
                    if (sm != null)
                    {
                        var saveMethod = sm.GetType().GetMethod("saveWorld", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (saveMethod != null)
                        {
                            saveMethod.Invoke(sm, new object[] { name });
                            return;
                        }

                        var saveSimple = sm.GetType().GetMethod("save", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (saveSimple != null)
                        {
                            var paramTypes = saveSimple.GetParameters();
                            if (paramTypes.Length == 1 && paramTypes[0].ParameterType == typeof(string))
                            {
                                saveSimple.Invoke(sm, new object[] { name });
                                return;
                            }
                        }
                    }
                }
            }
            catch { }

            throw new InvalidOperationException("Save method not found");
        }

        public static void LoadWorld(string name)
        {
            try
            {
                var worldType = Type.GetType("World, Assembly-CSharp");
                if (worldType != null)
                {
                    var loadMethod = worldType.GetMethod("loadWorld", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    if (loadMethod != null)
                    {
                        _cachedWorld = null;
                        loadMethod.Invoke(null, new object[] { name });
                        return;
                    }
                }
            }
            catch { }

            try
            {
                var world = GetWorld();
                if (world != null)
                {
                    var smField = world.GetType().GetField("save_manager", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    var sm = smField?.GetValue(world);
                    if (sm != null)
                    {
                        var loadMethod = sm.GetType().GetMethod("loadWorld", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (loadMethod != null)
                        {
                            _cachedWorld = null;
                            loadMethod.Invoke(sm, new object[] { name });
                            return;
                        }
                    }
                }
            }
            catch { }

            throw new InvalidOperationException("Load method not found");
        }

        public static List<string> ListSaves()
        {
            var saves = new List<string>();

            string[] searchPaths =
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "..", "LocalLow", "mkarpenko", "WorldBox", "saves"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "WorldBox", "saves")
            };

            foreach (var path in searchPaths)
            {
                try
                {
                    if (Directory.Exists(path))
                    {
                        var dirs = Directory.GetDirectories(path);
                        foreach (var dir in dirs)
                        {
                            var dirName = Path.GetFileName(dir);
                            if (File.Exists(Path.Combine(dir, "map.wbox")) || File.Exists(Path.Combine(dir, "map.wbax")))
                                saves.Add(dirName);
                        }
                    }
                }
                catch { }
            }

            return saves;
        }

        public static int GetUnitHealth(object actor)
        {
            if (actor == null) return 0;
            try
            {
                var dataField = actor.GetType().GetField("data", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (dataField != null)
                {
                    var data = dataField.GetValue(actor);
                    if (data != null)
                    {
                        var healthField = data.GetType().GetField("health", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (healthField != null)
                        {
                            var val = healthField.GetValue(data);
                            return val != null ? Convert.ToInt32(val) : 0;
                        }
                    }
                }
            }
            catch { }
            return 0;
        }

        public static int GetUnitAge(object actor)
        {
            if (actor == null) return 0;
            try
            {
                var ageProp = actor.GetType().GetProperty("age", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (ageProp != null) return Convert.ToInt32(ageProp.GetValue(actor));

                var dataField = actor.GetType().GetField("data", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (dataField != null)
                {
                    var data = dataField.GetValue(actor);
                    if (data != null)
                    {
                        var ageField = data.GetType().GetField("age", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (ageField != null) return Convert.ToInt32(ageField.GetValue(data));
                    }
                }
            }
            catch { }
            return 0;
        }

        public static int GetUnitX(object actor)
        {
            if (actor == null) return 0;
            try
            {
                var tileField = actor.GetType().GetField("current_tile", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (tileField == null) return 0;

                var tile = tileField.GetValue(actor);
                if (tile == null) return 0;

                var xField = tile.GetType().GetField("x", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (xField != null) return Convert.ToInt32(xField.GetValue(tile));
            }
            catch { }
            return 0;
        }

        public static int GetUnitY(object actor)
        {
            if (actor == null) return 0;
            try
            {
                var tileField = actor.GetType().GetField("current_tile", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (tileField == null) return 0;

                var tile = tileField.GetValue(actor);
                if (tile == null) return 0;

                var yField = tile.GetType().GetField("y", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (yField != null) return Convert.ToInt32(yField.GetValue(tile));
            }
            catch { }
            return 0;
        }

        public static string GetUnitId(object actor)
        {
            if (actor == null) return "";
            try
            {
                var idProp = actor.GetType().GetProperty("id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (idProp != null) return idProp.GetValue(actor)?.ToString() ?? "";

                var idField = actor.GetType().GetField("id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (idField != null) return idField.GetValue(actor)?.ToString() ?? "";
            }
            catch { }
            return "";
        }

        public static string[] GetUnitTraits(object actor)
        {
            if (actor == null) return new string[0];
            try
            {
                var dataField = actor.GetType().GetField("data", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (dataField != null)
                {
                    var data = dataField.GetValue(actor);
                    if (data != null)
                    {
                        var traitsField = data.GetType().GetField("traits", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (traitsField != null)
                        {
                            var traits = traitsField.GetValue(data) as System.Collections.IEnumerable;
                            if (traits != null)
                            {
                                var result = new List<string>();
                                foreach (var trait in traits)
                                {
                                    var idField = trait.GetType().GetField("id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                                    if (idField != null) result.Add(idField.GetValue(trait)?.ToString() ?? "");
                                }
                                return result.ToArray();
                            }
                        }
                    }
                }

                var traitsHashField = actor.GetType().GetField("traits", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (traitsHashField != null)
                {
                    var traits = traitsHashField.GetValue(actor) as System.Collections.IEnumerable;
                    if (traits != null)
                    {
                        var result = new List<string>();
                        foreach (var trait in traits)
                        {
                            var idField = trait.GetType().GetField("id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                            if (idField != null) result.Add(idField.GetValue(trait)?.ToString() ?? "");
                        }
                        return result.ToArray();
                    }
                }
            }
            catch { }
            return new string[0];
        }

        public static bool AddTrait(object actor, string traitId)
        {
            if (actor == null) return false;
            try
            {
                var method = actor.GetType().GetMethod("addTrait",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                    null, new[] { typeof(string), typeof(bool) }, null);
                if (method != null)
                    return (bool)method.Invoke(actor, new object[] { traitId, false });
            }
            catch { }
            return false;
        }

        public static bool RemoveTrait(object actor, string traitId)
        {
            if (actor == null) return false;
            try
            {
                var method = actor.GetType().GetMethod("removeTrait",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                    null, new[] { typeof(string) }, null);
                if (method != null)
                {
                    method.Invoke(actor, new object[] { traitId });
                    return true;
                }
            }
            catch { }
            return false;
        }

        public static object StartWar(object kingdom1, object kingdom2, string warTypeId)
        {
            var world = GetWorld();
            if (world == null) return null;

            try
            {
                var warsField = world.GetType().GetField("wars",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                var warManager = warsField?.GetValue(world);
                if (warManager == null) return null;

                var warType = FindWarType(warTypeId);
                if (warType == null)
                {
                    warType = FindFirstWarType();
                }
                if (warType == null) return null;

                var newWarMethod = warManager.GetType().GetMethod("newWar",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (newWarMethod != null)
                    return newWarMethod.Invoke(warManager, new[] { kingdom1, kingdom2, warType });
            }
            catch { }
            return null;
        }

        private static object FindWarType(string warTypeId)
        {
            try
            {
                var am = FindType("AssetManager");
                if (am == null) return null;

                var wtlField = am.GetField("war_types_library", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (wtlField == null) return null;

                var wtl = wtlField.GetValue(null);
                if (wtl == null) return null;

                var getMethod = wtl.GetType().GetMethod("get", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getMethod != null)
                    return getMethod.Invoke(wtl, new object[] { warTypeId });
            }
            catch { }
            return null;
        }

        private static object FindFirstWarType()
        {
            try
            {
                var am = FindType("AssetManager");
                if (am == null) return null;

                var wtlField = am.GetField("war_types_library", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (wtlField == null) return null;

                var wtl = wtlField.GetValue(null);
                if (wtl == null) return null;

                var getArrayMethod = wtl.GetType().GetMethod("getArray", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getArrayMethod != null)
                {
                    var all = (System.Collections.IEnumerable)getArrayMethod.Invoke(wtl, null);
                    if (all != null)
                    {
                        foreach (var wt in all)
                            return wt;
                    }
                }
            }
            catch { }
            return null;
        }

        public static List<string> GetKingdomList()
        {
            var result = new List<string>();
            var world = GetWorld();
            if (world == null) return result;

            try
            {
                // Try multiple field names for the kingdom manager
                var fieldNames = new[] { "kingdoms", "kingdom_manager", "diplomacy", "diplomacy_manager" };
                string[] methodNames = { "getSimpleList", "getList", "get_list" };
                string[] listFieldNames = { "list", "_list", "items" };

                object km = null;
                foreach (var fn in fieldNames)
                {
                    var kf = world.GetType().GetField(fn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (kf != null)
                    {
                        km = kf.GetValue(world);
                        if (km != null) break;
                    }
                }

                if (km == null)
                {
                    // Try extracting from units directly
                    var kingdomsFromUnits = new HashSet<string>();
                    foreach (var actor in GetUnitList())
                    {
                        if (IsUnitAlive(actor))
                        {
                            var kn = GetUnitKingdom(actor);
                            if (!string.IsNullOrEmpty(kn) && !kn.StartsWith("Kingdom_"))
                                kingdomsFromUnits.Add(kn);
                        }
                    }
                    result.AddRange(kingdomsFromUnits);
                    return result;
                }

                System.Collections.IEnumerable list = null;

                foreach (var mn in methodNames)
                {
                    var method = km.GetType().GetMethod(mn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (method != null)
                    {
                        try
                        {
                            list = method.Invoke(km, null) as System.Collections.IEnumerable;
                            if (list != null) break;
                        }
                        catch { }
                    }
                }

                if (list == null)
                {
                    foreach (var fn in listFieldNames)
                    {
                        var lf = km.GetType().GetField(fn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (lf != null)
                        {
                            var propVal = lf.GetValue(km);
                            if (propVal is System.Collections.IEnumerable enumVal)
                            {
                                list = enumVal;
                                break;
                            }
                        }
                    }
                }

                if (list != null)
                {
                    foreach (var kd in list)
                    {
                        if (kd == null) continue;

                        var aliveField = kd.GetType().GetField("_alive", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (aliveField != null && !(bool)aliveField.GetValue(kd)) continue;

                        var aliveProp = kd.GetType().GetProperty("alive", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (aliveProp != null && !(bool)aliveProp.GetValue(kd)) continue;

                        var nameField = kd.GetType().GetField("name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        var name = nameField?.GetValue(kd)?.ToString();

                        if (string.IsNullOrEmpty(name))
                        {
                            var nameProp = kd.GetType().GetProperty("name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                            name = nameProp?.GetValue(kd)?.ToString();
                        }

                        if (!string.IsNullOrEmpty(name))
                            result.Add(name);
                        else
                        {
                            var idField = kd.GetType().GetField("id", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                            if (idField != null)
                                result.Add("Kingdom_" + idField.GetValue(kd));
                        }
                    }
                }
            }
            catch { }

            // Fallback: collect unique kingdom names from all units
            if (result.Count == 0)
            {
                var kingdomsFromUnits = new HashSet<string>();
                foreach (var actor in GetUnitList())
                {
                    if (IsUnitAlive(actor))
                    {
                        var kn = GetUnitKingdom(actor);
                        if (!string.IsNullOrEmpty(kn) && !kn.StartsWith("Kingdom_"))
                            kingdomsFromUnits.Add(kn);
                    }
                }
                result.AddRange(kingdomsFromUnits);
            }

            return result;
        }

        public static object GetKingdomByName(string name)
        {
            var world = GetWorld();
            if (world == null) return null;

            try
            {
                var fieldNames = new[] { "kingdoms", "kingdom_manager", "diplomacy", "diplomacy_manager" };
                string[] methodNames = { "getSimpleList", "getList", "get_list" };
                string[] listFieldNames = { "list", "_list", "items" };

                object km = null;
                foreach (var fn in fieldNames)
                {
                    var kf = world.GetType().GetField(fn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (kf != null)
                    {
                        km = kf.GetValue(world);
                        if (km != null) break;
                    }
                }
                if (km == null) return null;

                System.Collections.IEnumerable list = null;
                foreach (var mn in methodNames)
                {
                    var method = km.GetType().GetMethod(mn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (method != null)
                    {
                        try { list = method.Invoke(km, null) as System.Collections.IEnumerable; if (list != null) break; }
                        catch { }
                    }
                }
                if (list == null)
                {
                    foreach (var fn in listFieldNames)
                    {
                        var lf = km.GetType().GetField(fn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (lf != null)
                        {
                            var propVal = lf.GetValue(km);
                            if (propVal is System.Collections.IEnumerable enumVal) { list = enumVal; break; }
                        }
                    }
                }

                if (list != null)
                {
                    foreach (var kd in list)
                    {
                        if (kd == null) continue;
                        var nameField = kd.GetType().GetField("name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        var kdName = nameField?.GetValue(kd)?.ToString();
                        if (string.IsNullOrEmpty(kdName))
                        {
                            var nameProp = kd.GetType().GetProperty("name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                            kdName = nameProp?.GetValue(kd)?.ToString();
                        }
                        if (kdName == name) return kd;
                    }
                }
            }
            catch { }
            return null;
        }

        public static void MoveUnit(object actor, int x, int y)
        {
            if (actor == null) return;
            try
            {
                var world = GetWorld();
                if (world == null) return;

                var getTile = world.GetType().GetMethod("GetTileSimple",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getTile == null) return;

                var targetTile = getTile.Invoke(world, new object[] { x, y });
                if (targetTile == null) return;

                var tileField = actor.GetType().GetField("current_tile",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (tileField == null)
                    tileField = actor.GetType().GetField("_current_tile",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (tileField == null)
                    tileField = actor.GetType().GetField("tile",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

                if (tileField != null)
                {
                    tileField.SetValue(actor, targetTile);
                    return;
                }

                var setTileMethod = actor.GetType().GetMethod("setTile",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (setTileMethod != null)
                {
                    setTileMethod.Invoke(actor, new[] { targetTile });
                    return;
                }

                var setPositionMethod = actor.GetType().GetMethod("setPositionDirty",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (setPositionMethod != null)
                {
                    setPositionMethod.Invoke(actor, new object[] { targetTile });
                    return;
                }
            }
            catch { }
        }

        public static object FindActorById(long id)
        {
            foreach (var actor in GetUnitList())
            {
                if (actor != null && GetUnitId(actor) == id.ToString())
                    return actor;
            }
            return null;
        }

        public static List<object> GetCitiesList()
        {
            var result = new List<object>();
            var world = GetWorld();
            if (world == null) return result;

            try
            {
                var fieldNames = new[] { "buildings", "buildings_manager", "zones", "villages", "cities" };
                string[] methodNames = { "getSimpleList", "getList", "get_list" };
                string[] listFieldNames = { "list", "_list", "items" };

                object bm = null;
                foreach (var fn in fieldNames)
                {
                    var bf = world.GetType().GetField(fn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (bf != null)
                    {
                        bm = bf.GetValue(world);
                        if (bm != null) break;
                    }
                }

                if (bm == null) return result;

                System.Collections.IEnumerable list = null;
                foreach (var mn in methodNames)
                {
                    var method = bm.GetType().GetMethod(mn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (method != null)
                    {
                        try { list = method.Invoke(bm, null) as System.Collections.IEnumerable; if (list != null) break; }
                        catch { }
                    }
                }
                if (list == null)
                {
                    foreach (var fn in listFieldNames)
                    {
                        var lf = bm.GetType().GetField(fn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (lf != null)
                        {
                            var propVal = lf.GetValue(bm);
                            if (propVal is System.Collections.IEnumerable enumVal) { list = enumVal; break; }
                        }
                    }
                }

                if (list != null)
                {
                    foreach (var city in list)
                    {
                        if (city == null) continue;

                        var aliveField = city.GetType().GetField("_alive", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (aliveField != null && !(bool)aliveField.GetValue(city)) continue;

                        int cx = 0, cy = 0;
                        var xField = city.GetType().GetField("x", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (xField != null) cx = Convert.ToInt32(xField.GetValue(city));
                        var yField = city.GetType().GetField("y", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (yField != null) cy = Convert.ToInt32(yField.GetValue(city));

                        string cityName = "";
                        var nameField = city.GetType().GetField("name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (nameField == null)
                            nameField = city.GetType().GetField("data_name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (nameField != null) cityName = nameField.GetValue(city)?.ToString() ?? "";

                        string kingdomName = "";
                        var kingdomField = city.GetType().GetField("kingdom", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (kingdomField != null)
                        {
                            var kd = kingdomField.GetValue(city);
                            if (kd != null)
                            {
                                var knField = kd.GetType().GetField("name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                                if (knField != null) kingdomName = knField.GetValue(kd)?.ToString() ?? "";
                            }
                        }

                        int pop = 0;
                        var popField = city.GetType().GetField("population", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (popField == null) popField = city.GetType().GetField("_population", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (popField != null) pop = Convert.ToInt32(popField.GetValue(city));

                        result.Add(new {
                            name = cityName,
                            kingdom = kingdomName,
                            x = cx,
                            y = cy,
                            population = pop
                        });
                    }
                }
            }
            catch { }
            return result;
        }

        public static List<object> GetWarsList()
        {
            var result = new List<object>();
            var world = GetWorld();
            if (world == null) return result;

            try
            {
                var fieldNames = new[] { "wars", "war_manager", "diplomacy", "diplomacy_manager" };
                string[] methodNames = { "getSimpleList", "getList", "get_list" };
                string[] listFieldNames = { "list", "_list", "items", "wars" };

                object wm = null;
                foreach (var fn in fieldNames)
                {
                    var wf = world.GetType().GetField(fn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (wf != null)
                    {
                        wm = wf.GetValue(world);
                        if (wm != null) break;
                    }
                }

                if (wm == null) return result;

                System.Collections.IEnumerable list = null;
                foreach (var mn in methodNames)
                {
                    var method = wm.GetType().GetMethod(mn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (method != null)
                    {
                        try { list = method.Invoke(wm, null) as System.Collections.IEnumerable; if (list != null) break; }
                        catch { }
                    }
                }
                if (list == null)
                {
                    foreach (var fn in listFieldNames)
                    {
                        var lf = wm.GetType().GetField(fn, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (lf != null)
                        {
                            var propVal = lf.GetValue(wm);
                            if (propVal is System.Collections.IEnumerable enumVal) { list = enumVal; break; }
                        }
                    }
                }

                if (list != null)
                {
                    foreach (var war in list)
                    {
                        if (war == null) continue;

                        string k1 = "", k2 = "";
                        var k1Field = war.GetType().GetField("kingdom1", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        var k2Field = war.GetType().GetField("kingdom2", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (k1Field == null) k1Field = war.GetType().GetField("main_kingdom", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (k2Field == null) k2Field = war.GetType().GetField("enemy_kingdom", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (k1Field == null) k1Field = war.GetType().GetField("target_kingdom_1", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (k2Field == null) k2Field = war.GetType().GetField("target_kingdom_2", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

                        if (k1Field != null)
                        {
                            var k1Obj = k1Field.GetValue(war);
                            if (k1Obj != null)
                            {
                                var nameField = k1Obj.GetType().GetField("name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                                if (nameField != null) k1 = nameField.GetValue(k1Obj)?.ToString() ?? "";
                                if (string.IsNullOrEmpty(k1)) k1 = k1Obj.ToString();
                            }
                        }
                        if (k2Field != null)
                        {
                            var k2Obj = k2Field.GetValue(war);
                            if (k2Obj != null)
                            {
                                var nameField = k2Obj.GetType().GetField("name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                                if (nameField != null) k2 = nameField.GetValue(k2Obj)?.ToString() ?? "";
                                if (string.IsNullOrEmpty(k2)) k2 = k2Obj.ToString();
                            }
                        }

                        result.Add(new { kingdom1 = k1, kingdom2 = k2 });
                    }
                }
            }
            catch { }
            return result;
        }

        public static object GetUnitDetailById(long id)
        {
            var actor = FindActorById(id);
            if (actor == null) return null;

            try
            {
                string job = "";
                var jobField = actor.GetType().GetField("job", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (jobField == null) jobField = actor.GetType().GetField("profession", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (jobField != null)
                {
                    var jobVal = jobField.GetValue(actor);
                    if (jobVal != null) job = jobVal.ToString();
                }

                string equipment = "";
                var equipField = actor.GetType().GetField("equipment", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (equipField != null)
                {
                    var equipVal = equipField.GetValue(actor) as System.Collections.IEnumerable;
                    if (equipVal != null)
                    {
                        var items = new List<string>();
                        foreach (var item in equipVal)
                        {
                            if (item != null) items.Add(item.ToString());
                        }
                        equipment = string.Join(", ", items);
                    }
                }

                string status = "";
                var statusField = actor.GetType().GetField("status", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (statusField != null) status = statusField.GetValue(actor)?.ToString() ?? "";

                return new
                {
                    id = GetUnitId(actor),
                    race = GetUnitRace(actor),
                    kingdom = GetUnitKingdom(actor),
                    x = GetUnitX(actor),
                    y = GetUnitY(actor),
                    health = GetUnitHealth(actor),
                    age = GetUnitAge(actor),
                    traits = GetUnitTraits(actor),
                    job,
                    equipment,
                    status
                };
            }
            catch { }
            return null;
        }
    }
}
