using System.Collections.Concurrent;

namespace WebServiceBase.Core;

public class InMemoryItemStore : IItemStore
{
    private readonly ConcurrentDictionary<string, Item> _db = new();

    public Task<Item> UpsertAsync(string id, Item item)
    {
        _db[id] = item;
        return Task.FromResult(item);
    }

    public Task<bool> DeleteAsync(string id)
    {
        var ok = _db.TryRemove(id, out _);
        return Task.FromResult(ok);
    }
}
