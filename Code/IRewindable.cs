public interface IRewindable
{
    int Id { get; set; }
    void Initialize();
    object SaveState();
    void Rewind(object obj, bool isReal = true);
}

// Kept for existing components. History no longer depends on external IDs.
public static class RandomIdGiver
{
    private static int nextId;
    public static int GetRandomId() => ++nextId;
}
