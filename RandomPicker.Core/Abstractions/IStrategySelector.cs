namespace RandomPicker.Core.Abstractions;

public interface IStrategySelector<T>
{
    T Current { get; }
    void Select(string name);
    IReadOnlyList<string> AvailableNames { get; }
}
