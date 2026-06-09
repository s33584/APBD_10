namespace BlazorApp1.Services;

public class ObservedStudentsState
{
    private readonly HashSet<int> _ids = [];

    public event Action? OnChange;

    public int Count => _ids.Count;

    public bool IsObserved(int id) => _ids.Contains(id);

    public IReadOnlyCollection<int> GetIds() => _ids;

    public void Toggle(int id)
    {
        if (!_ids.Add(id))
            _ids.Remove(id);

        OnChange?.Invoke();
    }

    public void Remove(int id)
    {
        if (_ids.Remove(id))
            OnChange?.Invoke();
    }
}
