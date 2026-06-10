namespace RandomPicker.Core.Models;

public sealed record PickResult(PickItem Winner, DateTimeOffset PickedAt, string StrategyName);
