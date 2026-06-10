using System.Collections.Immutable;
using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using RandomPicker.Core.Abstractions;
using RandomPicker.Core.Models;

namespace RandomPicker.Core.Services;

public sealed class PickerService(
    IItemRepository repository,
    IStrategySelector<ISelectionStrategy> strategySelector,
    IClock clock,
    ILogger<PickerService>? logger = null) : IPickerService
{
    private ImmutableList<PickResult> _history = ImmutableList<PickResult>.Empty;

    public IReadOnlyList<PickResult> History => _history;

    public Task<Result<PickResult>> PickAsync(CancellationToken ct) =>
        repository.GetItemsAsync(ct)
            .Ensure(items => items.Count > 0, "Nothing to pick from.")
            .Map(items => strategySelector.Current.Pick(items))
            .Map(winner => new PickResult(winner, clock.UtcNow, strategySelector.Current.Name))
            .Tap(result => ImmutableInterlocked.Update(ref _history, h => h.Add(result)))
            .TapError(err => logger?.LogError("Pick failed: {Error}", err));
}
