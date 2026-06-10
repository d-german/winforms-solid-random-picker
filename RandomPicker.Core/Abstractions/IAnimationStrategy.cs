namespace RandomPicker.Core.Abstractions;

public interface IAnimationStrategy
{
    string Name { get; }
    Task RunAsync(IAnimationCanvas canvas, IReadOnlyList<string> items, string winner, CancellationToken ct);
}
