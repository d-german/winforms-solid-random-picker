using RandomPicker.Core.Abstractions;
using RandomPicker.Core.Models;

namespace RandomPicker.Core.Strategies.Selection;

public sealed class RoundRobinSelectionStrategy : ISelectionStrategy
{
    private int _index = -1;

    public string Name => "RoundRobin";

    public PickItem Pick(IReadOnlyList<PickItem> items)
    {
        var next = Interlocked.Increment(ref _index) % items.Count;
        return items[next];
    }
}
