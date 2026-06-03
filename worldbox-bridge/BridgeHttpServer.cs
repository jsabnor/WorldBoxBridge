using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WorldBoxBridge.Commands;

namespace WorldBoxBridge
{
    public class BridgeHttpServer
    {
        private HttpListener _listener;
        private Thread _thread;
        private volatile bool _running;
        private readonly int _port;

        public BridgeHttpServer(int port = 18888)
        {
            _port = port;
        }

        public void Start()
        {
            if (_running) return;

            _running = true;
            _thread = new Thread(Listen) { Name = "WB-Bridge-HTTP", IsBackground = true };
            _thread.Start();
        }

        public void Stop()
        {
            _running = false;
            try { _listener?.Stop(); } catch { }
            try { _listener?.Close(); } catch { }
        }

        private void Listen()
        {
            try
            {
                _listener = new HttpListener();
                _listener.Prefixes.Add($"http://localhost:{_port}/");
                _listener.Prefixes.Add($"http://127.0.0.1:{_port}/");
                _listener.Start();
            }
            catch (Exception ex)
            {
                LogError($"Failed to start HTTP server: {ex.Message}");
                return;
            }

            LogInfo($"WorldBox Bridge HTTP server started on http://localhost:{_port}");

            while (_running)
            {
                try
                {
                    var context = _listener.GetContext();
                    ThreadPool.QueueUserWorkItem(_ => HandleRequest(context));
                }
                catch (HttpListenerException) { break; }
                catch (Exception ex)
                {
                    if (_running)
                        LogError($"HTTP listener error: {ex.Message}");
                    break;
                }
            }
        }

        private void HandleRequest(HttpListenerContext context)
        {
            var request = context.Request;
            var response = context.Response;

            try
            {
                var result = RouteRequest(request);
                var json = JObject.FromObject(result).ToString(Formatting.None);
                var buffer = Encoding.UTF8.GetBytes(json);
                response.ContentType = "application/json; charset=utf-8";
                response.StatusCode = (int)HttpStatusCode.OK;
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
            }
            catch (Exception ex)
            {
                var error = new { error = ex.Message };
                var json = JObject.FromObject(error).ToString(Formatting.None);
                var buffer = Encoding.UTF8.GetBytes(json);
                response.ContentType = "application/json; charset=utf-8";
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
            }
            finally
            {
                response.OutputStream.Close();
            }
        }

        private object RouteRequest(HttpListenerRequest request)
        {
            var path = request.Url.AbsolutePath.ToLowerInvariant();

            JToken body = null;
            if (request.HasEntityBody)
            {
                using (var reader = new StreamReader(request.InputStream, request.ContentEncoding))
                {
                    var bodyText = reader.ReadToEnd();
                    if (!string.IsNullOrEmpty(bodyText))
                    {
                        try { body = JToken.Parse(bodyText); }
                        catch { /* ignore invalid JSON */ }
                    }
                }
            }

            if (path.StartsWith("/api/"))
            {
                var endpoint = path.Substring(5);

                switch (endpoint)
                {
                    case "status":
                        return MainThreadInvoker.Invoke(() => WorldCommands.GetStatus());

                    case "unit/spawn":
                        return MainThreadInvoker.Invoke(() => SpawnCommands.Spawn(body as JObject));

                    case "unit/kill":
                        return MainThreadInvoker.Invoke(() => SpawnCommands.Kill(body as JObject));

                    case "terrain":
                        return MainThreadInvoker.Invoke(() => TerrainCommands.Modify(body as JObject));

                    case "power":
                        return MainThreadInvoker.Invoke(() => PowerCommands.UsePower(body as JObject));

                    case "time":
                        return MainThreadInvoker.Invoke(() => TimeCommands.SetSpeed(body as JObject));

                    case "world/save":
                        return MainThreadInvoker.Invoke(() => WorldCommands.Save(body as JObject));

                    case "world/load":
                        return MainThreadInvoker.Invoke(() => WorldCommands.Load(body as JObject));

                    case "world/list":
                        return MainThreadInvoker.Invoke(() => WorldCommands.ListSaves());

                    case "map/tile":
                        return MainThreadInvoker.Invoke(() => WorldCommands.GetTileInfo(body as JObject));

                    case "units/list":
                        return MainThreadInvoker.Invoke(() => WorldCommands.GetUnits(body as JObject));

                    case "civ/spawn":
                        return MainThreadInvoker.Invoke(() => CivCommands.SpawnCiv(body as JObject));

                    case "actor/trait/add":
                        return MainThreadInvoker.Invoke(() => ModifyCommands.AddTrait(body as JObject));

                    case "actor/trait/remove":
                        return MainThreadInvoker.Invoke(() => ModifyCommands.RemoveTrait(body as JObject));

                    case "war/start":
                        return MainThreadInvoker.Invoke(() => WarCommands.StartWar(body as JObject));

                    case "unit/move":
                        return MainThreadInvoker.Invoke(() => SpawnCommands.Move(body as JObject));

                    case "unit/detail":
                        return MainThreadInvoker.Invoke(() => WorldCommands.GetUnitDetail(body as JObject));

                    case "city/list":
                        return MainThreadInvoker.Invoke(() => WorldCommands.GetCities());

                    case "war/list":
                        return MainThreadInvoker.Invoke(() => WorldCommands.GetWars());

                    default:
                        throw new Exception($"Unknown endpoint: {endpoint}");
                }
            }

            throw new Exception($"Unknown path: {path}");
        }

        internal static void LogInfo(string msg) => NeoModLoader.services.LogService.LogInfo($"[Bridge] {msg}");
        internal static void LogError(string msg) => NeoModLoader.services.LogService.LogError($"[Bridge] {msg}");
    }
}
