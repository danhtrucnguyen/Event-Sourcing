using ECom.ES.Domain;

namespace ECom.ES.Infrastructure;

public interface IEventStore
{
    Task AppendAsync(string streamId, IEnumerable<IEvent> events);
    Task<IReadOnlyList<IEvent>> LoadAsync(string streamId);
}

public class InMemoryEventStore : IEventStore
{
    private readonly Dictionary<string, List<IEvent>> _db = new();

    public Task AppendAsync(string streamId, IEnumerable<IEvent> events)
    {
        if (!_db.TryGetValue(streamId, out var list))
        {
            list = new List<IEvent>();
            _db[streamId] = list;
        }
        list.AddRange(events);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<IEvent>> LoadAsync(string streamId)
    {
        if (_db.TryGetValue(streamId, out var list))
            return Task.FromResult<IReadOnlyList<IEvent>>(list);
        return Task.FromResult<IReadOnlyList<IEvent>>(Array.Empty<IEvent>());
    }
}