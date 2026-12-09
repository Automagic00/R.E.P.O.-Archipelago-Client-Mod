using System;
using System.Collections.Concurrent;
using UnityEngine;

namespace RepoAP {
    public class MainThreadDispatcher : MonoBehaviour
    {
        private static readonly ConcurrentQueue<Action> Actions = new();

        public static void Enqueue(Action action)
        {
            Actions.Enqueue(action);
        }

        private void ProcessEvents()
        {
            while (Actions.TryDequeue(out Action action))
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    Plugin.Logger.LogError($"An error occurred when invoking a linked event on the main thread:\n{ex}");
                }
            }
        }
    }
}