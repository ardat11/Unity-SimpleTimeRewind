using UnityEngine;

public class TimeManager : PlayerEventSystem
{
    [SerializeField, Min(0.01f)] private float rewindTime = 5f;
    [SerializeField, Min(0.001f)] private float rewindInterval = 0.1f;
    [SerializeField] private Transform ManagedGO;

    [Header("Effects")]
    [SerializeField] private bool moreEffects = true;
    [SerializeField, Min(0f)] private float timeSlow = 0f;
    [SerializeField] private CanvasGroup RewindEffectaPanel = null;
    [SerializeField] private bool copyMode = true;
    [SerializeField, Min(1)] private int copyModeStateLatency = 100;

    private readonly RewindEffects effects = new RewindEffects();
    private IRewindable[] targets;
    private RewindTimeline timeline;
    private RewindGhost ghost;

    public bool IsRewinding => timeline != null && timeline.IsRewinding;

    protected override void Awake()
    {
        base.Awake();
        if (ManagedGO == null) ManagedGO = transform;
        targets = ManagedGO.GetComponentsInChildren<IRewindable>(true);
        if (targets.Length == 0)
        {
            Debug.LogWarning("TimeManager needs an IRewindable under ManagedGO.", this);
            enabled = false;
            return;
        }
        timeline = new RewindTimeline(targets, Mathf.Max(0.01f, rewindTime),
            Mathf.Max(0.001f, rewindInterval));
    }

    private void OnEnable()
    {
        if (timeline == null) return;
        GameEvents.AddTimeManager(this);
        if (playerEventBase == null) return;
        playerEventBase.playerEvents.OnRewindStart += StartRewinding;
        playerEventBase.playerEvents.OnRewindStop += StopRewinding;
    }

    private void OnDisable()
    {
        GameEvents.RemoveTimeManager(this);
        if (playerEventBase != null)
        {
            playerEventBase.playerEvents.OnRewindStart -= StartRewinding;
            playerEventBase.playerEvents.OnRewindStop -= StopRewinding;
        }
        effects.Reset();
        timeline?.Clear();
        RemoveGhost();
    }

    private void Update()
    {
        if (timeline == null || effects.InIntro(Time.unscaledDeltaTime)) return;
        bool wasRewinding = IsRewinding;
        int delay = Mathf.Clamp(copyModeStateLatency, 1, timeline.Capacity);
        if (!wasRewinding && copyMode && ghost == null && timeline.Count >= delay
            && timeline.SampleDue(Time.deltaTime))
            ghost = new RewindGhost(ManagedGO, targets);

        timeline.Advance(Time.deltaTime, ghost?.Targets, delay);
        if (wasRewinding && !IsRewinding) effects.Reset();
    }

    private void StartRewinding() => StartRewinding(Mathf.Infinity);

    public void StartRewinding(float timer)
    {
        if (!isActiveAndEnabled || timeline == null || !timeline.Begin(timer)) return;
        RemoveGhost();
        if (moreEffects) effects.Begin(RewindEffectaPanel, timeSlow);
    }

    public void StopRewinding()
    {
        if (!IsRewinding) return;
        timeline.Stop();
        effects.Reset();
    }

    private void RemoveGhost()
    {
        ghost?.Destroy();
        ghost = null;
    }
}
