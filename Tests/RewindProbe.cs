using UnityEngine;

public sealed class RewindProbe : MonoBehaviour, IRewindable
{
    public int Id { get; set; }
    public int Samples { get; private set; }
    public int Restores { get; private set; }

    public void Initialize() { }
    public object SaveState() => ++Samples;
    public void Rewind(object obj, bool isReal = true)
    {
        if (isReal) Restores++;
    }
}
