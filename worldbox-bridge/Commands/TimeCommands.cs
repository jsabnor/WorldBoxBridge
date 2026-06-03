using System;
using Newtonsoft.Json.Linq;

namespace WorldBoxBridge.Commands
{
    public static class TimeCommands
    {
        public static object SetSpeed(JObject args)
        {
            if (args == null)
                throw new ArgumentException("Missing arguments. Required: speed");

            var speed = args["speed"]?.ToString() ?? "normal";
            float targetSpeed;

            switch (speed.ToLowerInvariant())
            {
                case "pause":
                case "paused":
                case "0": targetSpeed = 0f; break;
                case "slow": targetSpeed = 0.1f; break;
                case "normal":
                case "1x": targetSpeed = 1f; break;
                case "2":
                case "2x": targetSpeed = 2f; break;
                case "fast":
                case "3x": targetSpeed = 3f; break;
                case "veryfast":
                case "5x": targetSpeed = 5f; break;
                case "sonic":
                case "10x": targetSpeed = 10f; break;
                default:
                    if (float.TryParse(speed, out var parsed))
                        targetSpeed = Math.Max(0, parsed);
                    else
                        throw new ArgumentException($"Unknown speed: {speed}. Valid: pause, slow, normal, fast, veryfast, sonic, or a number");
                    break;
            }

            GameAPI.SetTimeScale(targetSpeed);

            return new { success = true, speed = targetSpeed };
        }
    }
}
