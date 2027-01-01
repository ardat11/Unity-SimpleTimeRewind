using System;
using NUnit.Framework;

public class RewindTimelineTests
{
    private sealed class Target : IRewindable
    {
        public int Value;
        public int Id { get; set; }
        public bool Real;
        public void Initialize() { }
        public object SaveState() => Value;
        public void Rewind(object obj, bool isReal = true)
        {
            Value = (int)obj;
            Real = isReal;
        }
    }

    private Target target;
    private RewindTimeline timeline;

    [SetUp]
    public void SetUp()
    {
        target = new Target();
        timeline = new RewindTimeline(new[] { target }, 3f, 1f);
    }

    private void Record(int value)
    {
        target.Value = value;
        timeline.Advance(1f);
    }

    [Test]
    public void TimedRewindResumesRecordingWithHistoryLeft()
    {
        Record(1);
        Record(2);
        timeline.Begin(1);
        target.Value = 3;
        timeline.Advance(1);
        Assert.AreEqual(2, target.Value);
        Assert.IsFalse(timeline.IsRewinding);
        Record(4);
        Assert.AreEqual(2, timeline.Count);
        timeline.Begin(2);
        timeline.Advance(1);
        Assert.AreEqual(4, target.Value);
        timeline.Advance(1);
        Assert.AreEqual(1, target.Value);
    }

    [Test]
    public void WrapDropsOnlyOldestAndExhaustionStopsPlayback()
    {
        for (int i = 1; i <= 10; i++) Record(i);
        Assert.AreEqual(3, timeline.Count);
        Assert.IsTrue(timeline.Begin(float.PositiveInfinity));
        timeline.Advance(4);
        Assert.AreEqual(8, target.Value);
        Assert.IsFalse(timeline.IsRewinding);
        Assert.AreEqual(0, timeline.Count);
    }

    [Test]
    public void DuplicateStartsAndStopsDoNotLoseHistory()
    {
        Record(1);
        Record(2);
        Assert.IsTrue(timeline.Begin(2));
        Assert.IsFalse(timeline.Begin(1));
        timeline.Advance(1);
        Assert.IsTrue(timeline.IsRewinding);
        timeline.Stop();
        timeline.Stop();
        Assert.AreEqual(1, timeline.Count);
        Assert.IsFalse(timeline.IsRewinding);
    }

    [Test]
    public void SameTypeAndIdUseIndependentSlotsForGhostAndPlayback()
    {
        var other = new Target { Value = 9 };
        var first = new Target();
        var second = new Target();
        target.Value = 7;
        timeline = new RewindTimeline(new[] { target, other }, 3, 1);
        timeline.Advance(1);
        target.Value = other.Value = 0;
        timeline.Advance(1, new[] { first, second }, 1);
        Assert.AreEqual(7, first.Value);
        Assert.AreEqual(9, second.Value);
        Assert.IsFalse(first.Real);
        timeline.Begin(2);
        timeline.Advance(2);
        Assert.AreEqual(7, target.Value);
        Assert.AreEqual(9, other.Value);
        Assert.IsTrue(other.Real);
    }

    [Test]
    public void GhostReadsOldestBeforeOverwrite()
    {
        Record(1);
        Record(2);
        Record(3);
        var ghost = new Target();
        timeline.Advance(1, new[] { ghost }, 3);
        Assert.AreEqual(1, ghost.Value);
        Assert.AreEqual(3, timeline.Count);
    }

    [Test]
    public void ClearResetsPlaybackAndClock()
    {
        Record(1);
        timeline.Begin(1);
        timeline.Advance(0.5f);
        timeline.Clear();
        timeline.Advance(0.5f);
        Assert.AreEqual(0, timeline.Count);
        Assert.IsFalse(timeline.Begin(1));
    }

    [Test]
    public void CapacityUsesDurationAndSampleRate()
    {
        var history = new RewindTimeline(new[] { target }, 5f, 0.1f);
        Assert.AreEqual(50, history.Capacity);
    }

    [TestCase(0f)]
    [TestCase(-1f)]
    [TestCase(float.NaN)]
    public void InvalidDurationsCannotStartPlayback(float seconds)
    {
        Record(1);
        Assert.IsFalse(timeline.Begin(seconds));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new RewindTimeline(new[] { target }, 5f, seconds));
    }

    [TestCase(float.NaN)]
    [TestCase(float.PositiveInfinity)]
    [TestCase(-1f)]
    public void InvalidTimeDoesNotCorruptRecordingOrPlayback(float delta)
    {
        timeline.Advance(0.5f);
        timeline.Advance(delta);
        Assert.AreEqual(0, timeline.Count);
        timeline.Advance(0.5f);
        Assert.AreEqual(1, timeline.Count);
        Assert.IsTrue(timeline.Begin(1));
        timeline.Advance(delta);
        Assert.IsTrue(timeline.IsRewinding);
        timeline.Advance(1);
        Assert.IsFalse(timeline.IsRewinding);
    }

    [Test]
    public void CallerCannotRedirectRecordedStateByReplacingTargetArrayEntries()
    {
        var slots = new[] { target };
        timeline = new RewindTimeline(slots, 3, 1);
        Record(7);
        slots[0] = new Target();
        target.Value = 0;
        timeline.Begin(1);
        timeline.Advance(1);
        Assert.AreEqual(7, target.Value);
        Assert.AreEqual(0, slots[0].Value);
    }
}
