using ECom.ES.Domain;

namespace ECom.ES.Infrastructure;

public interface IEventBus
{
    void Subscribe<T>(Func<T, Task> handler) where T : class, IEvent;
    Task PublishAsync(IEnumerable<IEvent> events);
}

public class SimpleEventBus : IEventBus
{
    private readonly Dictionary<Type, List<Func<IEvent, Task>>> _handlers = new();

    public void Subscribe<T>(Func<T, Task> handler) where T : class, IEvent
    {
        var t = typeof(T);
        if (!_handlers.TryGetValue(t, out var list))
        {
            list = new List<Func<IEvent, Task>>();
            _handlers[t] = list;
        }
        list.Add(e => handler((T)e));
    }

    public async Task PublishAsync(IEnumerable<IEvent> events)
    {
        foreach (var e in events)
        {
            if (_handlers.TryGetValue(e.GetType(), out var list))
            {
                foreach (var h in list)
                    await h(e);
            }
        }
    }
}