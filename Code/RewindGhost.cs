using UnityEngine;

internal sealed class RewindGhost
{
    private readonly GameObject root;
    public IRewindable[] Targets { get; }

    public RewindGhost(Transform source, IRewindable[] originals)
    {
        // Clone under an inactive parent to suppress gameplay OnEnable callbacks.
        root = new GameObject(source.name + "_Ghost");
        root.SetActive(false);
        var clone = Object.Instantiate(source, root.transform, true);
        foreach (var script in clone.GetComponentsInChildren<MonoBehaviour>(true))
            if (script != null) script.enabled = false;
        foreach (var body in clone.GetComponentsInChildren<Rigidbody2D>(true))
            body.simulated = false;
        foreach (var collider in clone.GetComponentsInChildren<Collider2D>(true))
            collider.enabled = false;
        foreach (var body in clone.GetComponentsInChildren<Rigidbody>(true))
            body.isKinematic = true;
        foreach (var collider in clone.GetComponentsInChildren<Collider>(true))
            collider.enabled = false;
        foreach (var sprite in clone.GetComponentsInChildren<SpriteRenderer>(true))
        {
            var color = sprite.color;
            color.a *= 0.5f;
            sprite.color = color;
        }

        Targets = clone.GetComponentsInChildren<IRewindable>(true);
        root.SetActive(true);
        for (int i = 0; i < Targets.Length; i++)
            Targets[i].Id = originals[i].Id;
    }

    public void Destroy()
    {
        root.SetActive(false);
        Object.Destroy(root);
    }
}
