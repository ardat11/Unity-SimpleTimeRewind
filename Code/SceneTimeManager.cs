using System.Collections.Generic;
using UnityEngine;

public class SceneTimeManager : MonoBehaviour
{   
    private readonly List<TimeManager> timeManagers = new List<TimeManager>();
    [SerializeField] private float GlobalRewindTime = 1f; // Total time to rewind in seconds
    private void AddTimeManager(TimeManager timeManager)
    {
        if(!timeManagers.Contains(timeManager))
        {
            timeManagers.Add(timeManager);
        }
    }
    private void RemoveTimeManager(TimeManager timeManager)
    {
        if(timeManagers.Contains(timeManager))
        {
            timeManagers.Remove(timeManager);
        }
    }
    private void OnGlobalRewind()
    {
        foreach (var timeManager in timeManagers)
        {
            //Do: Animation
            timeManager.StartRewinding(GlobalRewindTime);
        }
    }
    private void OnEnable()
    {
        GameEvents.OnAddTimeManager += AddTimeManager;
        GameEvents.OnRemoveTimeManager += RemoveTimeManager;

        GameEvents.OnStartGlobalRewind += OnGlobalRewind;
    }
    private void OnDisable()
    {
        GameEvents.OnAddTimeManager -= AddTimeManager;
        GameEvents.OnRemoveTimeManager -= RemoveTimeManager;

        GameEvents.OnStartGlobalRewind -= OnGlobalRewind;
    }
}
