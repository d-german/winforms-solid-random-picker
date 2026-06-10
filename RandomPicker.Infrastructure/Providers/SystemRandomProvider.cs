using RandomPicker.Core.Abstractions;

namespace RandomPicker.Infrastructure.Providers;

public sealed class SystemRandomProvider : IRandomProvider
{
    public int Next(int maxExclusive) => Random.Shared.Next(maxExclusive);
    public double NextDouble() => Random.Shared.NextDouble();
}
