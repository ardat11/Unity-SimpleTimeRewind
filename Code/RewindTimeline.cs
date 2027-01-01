using System;

// One slot per component in hierarchy order, even when types or IDs repeat.
public sealed class RewindTimeline
{
    private readonly IRewindable[] targets;
    private readonly object[,] frames;
    private readonly float interval;
    private int next;
    private int remaining;
    private float elapsed;

    public int Count { get; private set; }
    public int Capacity => frames.GetLength(0);
    public bool IsRewinding => remaining > 0;

    public RewindTimeline(IRewindable[] targets, float seconds, float interval)
    {
        if (targets == null || targets.Length == 0)
            throw new ArgumentException("At least one target is required.", nameof(targets));
        if (!(interval > 0) || float.IsInfinity(interval))
            throw new ArgumentOutOfRangeException(nameof(interval));
        if (!(seconds > 0) || float.IsInfinity(seconds))
            throw new ArgumentOutOfRangeException(nameof(seconds));

        this.targets = (IRewindable[])targets.Clone();
        this.interval = interval;
        int capacity = Math.Max(1, checked((int)Math.Ceiling(seconds / interval)));
        frames = new object[capacity, targets.Length];
    }

    public bool Begin(float seconds)
    {
        if (IsRewinding || Count == 0 || !(seconds > 0)) return false;

        remaining = (int)Math.Min(Count, Math.Ceiling(seconds / interval));
        elapsed = 0;
        return true;
    }

    public void Stop()
    {
        remaining = 0;
        elapsed = 0;
    }

    public void Clear()
    {
        Stop();
        Array.Clear(frames, 0, frames.Length);
        next = Count = 0;
    }

    private static bool ValidDelta(float deltaTime) => deltaTime > 0 && !float.IsInfinity(deltaTime);

    internal bool SampleDue(float deltaTime) => ValidDelta(deltaTime) && elapsed + deltaTime >= interval;

    public void Advance(float deltaTime, IRewindable[] ghost = null, int delay = 1)
    {
        if (!ValidDelta(deltaTime)) return;
        elapsed += deltaTime;
        if (elapsed < interval) return;

        if (!IsRewinding)
        {
            // A slow frame supplies only one actual snapshot.
            elapsed %= interval;
            if (ghost != null && delay > 0 && delay <= Count)
                Restore(ghost, (next + Capacity - delay) % Capacity, false);

            for (int i = 0; i < targets.Length; i++)
                frames[next, i] = targets[i].SaveState();

            next = (next + 1) % Capacity;
            if (Count < Capacity) Count++;
            return;
        }

        while (IsRewinding && elapsed >= interval)
        {
            elapsed -= interval;
            next = (next + Capacity - 1) % Capacity;
            Count--;
            remaining--;
            Restore(targets, next, true);
        }
        if (!IsRewinding) elapsed = 0;
    }

    private void Restore(IRewindable[] receivers, int index, bool real)
    {
        for (int i = 0; i < targets.Length; i++)
        {
            receivers[i].Rewind(frames[index, i], real);
            if (real) frames[index, i] = null;
        }
    }
}
