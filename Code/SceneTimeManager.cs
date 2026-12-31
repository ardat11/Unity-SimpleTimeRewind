using UnityEngine;

public class SceneTimeManager : MonoBehaviour
{
    [SerializeField, Min(0f)] private float GlobalRewindTime = 1f;

    private void OnEnable() => GameEvents.OnStartGlobalRewind += OnGlobalRewind;
    private void OnDisable() => GameEvents.OnStartGlobalRewind -= OnGlobalRewind;

    private void OnGlobalRewind()
    {
        foreach (var manager in GameEvents.ActiveManagers)
            if (manager != null && manager.gameObject.scene == gameObject.scene)
                manager.StartRewinding(GlobalRewindTime);
    }
}
