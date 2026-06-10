using CSharpFunctionalExtensions;
using RandomPicker.Core.Models;

namespace RandomPicker.Core.Abstractions;

public interface IItemRepository
{
    Task<Result<IReadOnlyList<PickItem>>> GetItemsAsync(CancellationToken ct);
}
