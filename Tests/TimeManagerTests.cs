using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class TimeManagerTests
{
    [UnityTest]
    public IEnumerator LateSceneManagerAndReenableResumeRecording()
    {
        var root = new GameObject("Rewind test");
        try
        {
            var probe = root.AddComponent<RewindProbe>();
            var manager = root.AddComponent<TimeManager>();
            yield return new WaitForSeconds(0.35f);
            Assert.Greater(probe.Samples, 0);

            root.AddComponent<SceneTimeManager>();
            GameEvents.StartGlobalRewind();
            Assert.IsTrue(manager.IsRewinding);
            yield return new WaitForSeconds(0.2f);
            Assert.Greater(probe.Restores, 0);

            manager.enabled = false;
            Assert.IsFalse(manager.IsRewinding);
            int previous = probe.Samples;
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(previous, probe.Samples);

            manager.enabled = true;
            yield return new WaitForSeconds(0.25f);
            Assert.Greater(probe.Samples, previous);
        }
        finally
        {
            Object.Destroy(root);
        }
    }
}
