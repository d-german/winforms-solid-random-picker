using CSharpFunctionalExtensions;
using RandomPicker.Core.Models;

namespace RandomPicker.Core.Abstractions;

public interface IPickerService
{
    Task<Result<PickResult>> PickAsync(CancellationToken ct);
    IReadOnlyList<PickResult> History { get; }
}
