using System;
using System.Collections.Concurrent;
using System.Threading;
using UnityEngine;

namespace WorldBoxBridge
{
    public static class MainThreadInvoker
    {
        private static readonly ConcurrentQueue<Action> _actions = new ConcurrentQueue<Action>();
        private static readonly ConcurrentDictionary<Guid, object> _results = new ConcurrentDictionary<Guid, object>();
        private static readonly ConcurrentDictionary<Guid, ManualResetEvent> _waitHandles = new ConcurrentDictionary<Guid, ManualResetEvent>();

        public static void Update()
        {
            while (_actions.TryDequeue(out var action))
            {
                action();
            }
        }

        public static T Invoke<T>(Func<T> action)
        {
            var id = Guid.NewGuid();
            var waitHandle = new ManualResetEvent(false);
            _waitHandles[id] = waitHandle;

            _actions.Enqueue(() =>
            {
                try
                {
                    _results[id] = action();
                }
                catch (Exception ex)
                {
                    _results[id] = ex;
                }
                finally
                {
                    waitHandle.Set();
                }
            });

            waitHandle.WaitOne();
            _waitHandles.TryRemove(id, out _);

            if (_results.TryRemove(id, out var result))
            {
                if (result is Exception ex)
                    throw new InvalidOperationException("Error on main thread", ex);
                return (T)result;
            }

            return default;
        }

        public static void Enqueue(Action action)
        {
            _actions.Enqueue(action);
        }
    }
}
