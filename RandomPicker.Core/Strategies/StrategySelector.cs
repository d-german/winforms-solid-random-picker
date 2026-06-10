using RandomPicker.Core.Abstractions;

namespace RandomPicker.Core.Strategies;

public sealed class StrategySelector<T> : IStrategySelector<T>
{
    private readonly IReadOnlyDictionary<string, T> _strategies;
    private string _currentName;

    public StrategySelector(IReadOnlyDictionary<string, T> strategies, string initialName)
    {
        _strategies = strategies;
        _currentName = strategies.ContainsKey(initialName)
            ? initialName
            : strategies.Keys.First();
    }

    public T Current => _strategies[_currentName];

    public IReadOnlyList<string> AvailableNames =>
        _strategies.Keys.ToList().AsReadOnly();

    public void Select(string name) =>
        _currentName = _strategies.ContainsKey(name)
            ? name
            : throw new ArgumentException($"Unknown strategy: '{name}'.", nameof(name));
}
