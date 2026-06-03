using NeoModLoader.api;
using UnityEngine;

namespace WorldBoxBridge
{
    public class BridgeMod : BasicMod<BridgeMod>
    {
        private BridgeHttpServer _server;

        protected override void OnModLoad()
        {
            LogInfo("WorldBox Bridge starting...");

            try
            {
                _server = new BridgeHttpServer(18888);
                _server.Start();
            }
            catch (System.Exception ex)
            {
                LogError($"Failed to start bridge server: {ex.Message}");
            }
        }

        private void Update()
        {
            MainThreadInvoker.Update();
        }

        private void OnDestroy()
        {
            _server?.Stop();
        }

        internal static void BridgeLogInfo(string msg)
        {
            BasicMod<BridgeMod>.LogInfo(msg);
        }

        internal static void BridgeLogError(string msg)
        {
            BasicMod<BridgeMod>.LogError(msg);
        }
    }
}
