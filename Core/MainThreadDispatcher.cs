using System;
using System.Collections.Concurrent;
using UnityEngine;

public class MainThreadDispatcher : MonoBehaviour
{
    private static readonly ConcurrentQueue<Action> Actions = new();

    public static void Enqueue(Action action)
    {
        Actions.Enqueue(action);
    }

    private void Update()
    {
        while (Actions.TryDequeue(out Action action))
        {
            action();
        }
    }
}