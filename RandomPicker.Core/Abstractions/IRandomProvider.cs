namespace RandomPicker.Core.Abstractions;

public interface IRandomProvider
{
    int Next(int maxExclusive);
    double NextDouble();
}
