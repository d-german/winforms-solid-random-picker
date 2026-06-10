using RandomPicker.Core.Abstractions;
using RandomPicker.Core.Models;

namespace RandomPicker.Core.Strategies.Selection;

public sealed class RandomSelectionStrategy(IRandomProvider random) : ISelectionStrategy
{
    public string Name => "Random";

    public PickItem Pick(IReadOnlyList<PickItem> items) =>
        items[random.Next(items.Count)];
}
