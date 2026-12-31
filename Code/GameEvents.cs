using System;
using System.Collections.Generic;

public static class GameEvents
{
    private static readonly HashSet<TimeManager> managers = new HashSet<TimeManager>();
    internal static IEnumerable<TimeManager> ActiveManagers => managers;

    public static event Action<TimeManager> OnAddTimeManager;
    public static event Action<TimeManager> OnRemoveTimeManager;
    public static event Action OnStartGlobalRewind;

    public static void AddTimeManager(TimeManager timeManager)
    {
        if (managers.Add(timeManager)) OnAddTimeManager?.Invoke(timeManager);
    }

    public static void RemoveTimeManager(TimeManager timeManager)
    {
        if (managers.Remove(timeManager)) OnRemoveTimeManager?.Invoke(timeManager);
    }

    public static void StartGlobalRewind() => OnStartGlobalRewind?.Invoke();
}
