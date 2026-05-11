using System.Collections.Concurrent;
using Task1Framework.Models;

namespace Task1Framework.Services;

public sealed class InMemoryStudyItemStore : IStudyItemStore
{
    private readonly ConcurrentDictionary<Guid, StudyItem> _items = new();
    private readonly object _addLock = new();

    public InMemoryStudyItemStore()
    {
        var seed = new StudyItem(Guid.Parse("00000000-0000-4000-8000-000000000001"), "Введение в конвейер HTTP", 2m);
        _items[seed.Id] = seed;
    }

    public IReadOnlyList<StudyItem> GetAll(string? sortBy, string? order, decimal? minHours)
    {
        IEnumerable<StudyItem> q = _items.Values;
        if (minHours is not null)
            q = q.Where(x => x.EstimatedHours >= minHours.Value);

        var asc = !string.Equals(order, "desc", StringComparison.OrdinalIgnoreCase);
        q = (sortBy?.ToLowerInvariant()) switch
        {
            "hours" or "estimatedhours" => asc ? q.OrderBy(x => x.EstimatedHours) : q.OrderByDescending(x => x.EstimatedHours),
            "title" => asc ? q.OrderBy(x => x.Title, StringComparer.OrdinalIgnoreCase) : q.OrderByDescending(x => x.Title, StringComparer.OrdinalIgnoreCase),
            _ => q.OrderBy(x => x.Title, StringComparer.OrdinalIgnoreCase)
        };
        return q.ToList();
    }

    public StudyItem? GetById(Guid id) => _items.GetValueOrDefault(id);

    public StudyItem Add(string title, decimal estimatedHours)
    {
        lock (_addLock)
        {
            var id = Guid.NewGuid();
            var item = new StudyItem(id, title.Trim(), estimatedHours);
            if (!_items.TryAdd(id, item))
                throw new InvalidOperationException("Не удалось добавить элемент.");
            return item;
        }
    }
}
