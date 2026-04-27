using System.Collections.Concurrent;
using StandupBuddy.Models;

namespace StandupBuddy.Stores;

public class StandupStore
{
    private readonly ConcurrentDictionary<Guid, StandupEntry> _data = new();

    public StandupStore()
    {
        var id = Guid.NewGuid();
        _data.TryAdd(id, new StandupEntry(id, "Alice", "Finished API", "Writing tests", "None", DateTime.UtcNow));
    }

    public IEnumerable<StandupEntry> GetAll() => _data.Values;
    public StandupEntry? Get(Guid id) => _data.GetValueOrDefault(id);
    public void Add(StandupEntry entry) => _data.TryAdd(entry.Id, entry);
    public void Update(StandupEntry entry) => _data[entry.Id] = entry;
    public void Delete(Guid id) => _data.TryRemove(id, out _);
}