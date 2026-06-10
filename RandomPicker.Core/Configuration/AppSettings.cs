namespace RandomPicker.Core.Configuration;

public sealed class AppSettings
{
    public string Title            { get; init; } = "Pick One!";
    public string SpinButtonLabel  { get; init; } = "Spin!";
    public string SelectionStrategy { get; init; } = "Random";
    public string AnimationStrategy { get; init; } = "SlotMachine";
    public IReadOnlyList<string> Items { get; init; } = [];
}
