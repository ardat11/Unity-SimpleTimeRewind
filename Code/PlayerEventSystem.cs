using UnityEngine;

public class PlayerEventSystem : MonoBehaviour
{
    protected PlayerEventBase playerEventBase;
    protected virtual void Awake()
    {
        playerEventBase = GetComponentInParent<PlayerEventBase>();
    }
}
