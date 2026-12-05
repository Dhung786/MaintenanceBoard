using MaintenanceBoard.Api.Models;

namespace MaintenanceBoard.Api.Services;

public sealed class RepairStore
{
    private readonly List<RepairItem> _items = [];
    private readonly object _sync = new();
    private int _nextId = 0;

    public IReadOnlyList<RepairItem> GetAll()
    {
        lock (_sync)
        {
            return _items.ToList();
        }
    }

    public RepairItem? GetById(int id)
    {
        lock (_sync)
        {
            return _items.FirstOrDefault(item => item.Id == id);
        }
    }

    public RepairItem Add(string title)
    {
        lock (_sync)
        {
            var item = new RepairItem(++_nextId, title, false);
            _items.Add(item);
            return item;
        }
    }

    public RepairItem? Remove(int id)
    {
        lock (_sync)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item is null)
                return null;

            _items.Remove(item);
            return item;
        }
    }
}
