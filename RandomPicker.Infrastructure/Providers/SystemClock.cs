using RandomPicker.Core.Abstractions;

namespace RandomPicker.Infrastructure.Providers;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
