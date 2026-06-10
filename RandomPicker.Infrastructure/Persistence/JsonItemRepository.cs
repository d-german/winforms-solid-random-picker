using CSharpFunctionalExtensions;
using Microsoft.Extensions.Options;
using RandomPicker.Core.Abstractions;
using RandomPicker.Core.Configuration;
using RandomPicker.Core.Models;

namespace RandomPicker.Infrastructure.Persistence;

public sealed class JsonItemRepository(IOptionsMonitor<AppSettings> options) : IItemRepository
{
    public Task<Result<IReadOnlyList<PickItem>>> GetItemsAsync(CancellationToken ct) =>
        Task.FromResult(
            Result.Try(() => options.CurrentValue.Items)
                  .Ensure(items => items.Count > 0, "No items configured.")
                  .Map(items => (IReadOnlyList<PickItem>)items
                      .Select(name => new PickItem(name))
                      .ToList()
                      .AsReadOnly()));
}
