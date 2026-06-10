using RandomPicker.Core.Models;

namespace RandomPicker.Core.Abstractions;

public interface ISelectionStrategy
{
    string Name { get; }
    PickItem Pick(IReadOnlyList<PickItem> items);
}
