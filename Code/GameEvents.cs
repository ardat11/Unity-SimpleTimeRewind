using System;
public static class GameEvents
{   
    public static event Action<TimeManager> OnAddTimeManager;
    public static void AddTimeManager(TimeManager timeManager) => OnAddTimeManager?.Invoke(timeManager);
    public static event Action<TimeManager> OnRemoveTimeManager;
    public static void RemoveTimeManager(TimeManager timeManager) => OnRemoveTimeManager?.Invoke(timeManager);


    public static event Action OnStartGlobalRewind;
    public static void StartGlobalRewind() => OnStartGlobalRewind?.Invoke();

}