using UnityEngine;

// Managers entering a global rewind share the original scene time scale.
internal sealed class RewindEffects
{
    private static int activeIntros;
    private static float originalScale;
    private CanvasGroup panel;
    private float originalAlpha;
    private float duration;
    private float elapsed;

    public void Begin(CanvasGroup overlay, float seconds)
    {
        panel = overlay;
        if (panel != null) originalAlpha = panel.alpha;
        if (seconds <= 0)
        {
            if (panel != null) panel.alpha = 1f;
            return;
        }

        duration = seconds;
        elapsed = 0;
        if (activeIntros++ == 0) originalScale = Time.timeScale;
    }

    public bool InIntro(float delta)
    {
        if (duration <= 0) return false;
        elapsed += delta;
        float progress = Mathf.Clamp01(elapsed / duration);
        if (panel != null) panel.alpha = Mathf.Lerp(originalAlpha, 1f, progress);
        Time.timeScale = Mathf.Min(Time.timeScale, originalScale * (1f - progress));
        if (progress >= 1f) EndIntro();
        return true;
    }

    private void EndIntro()
    {
        if (duration <= 0) return;
        duration = 0;
        if (--activeIntros == 0) Time.timeScale = originalScale;
    }

    public void Reset()
    {
        EndIntro();
        if (panel != null) panel.alpha = originalAlpha;
        panel = null;
    }
}
