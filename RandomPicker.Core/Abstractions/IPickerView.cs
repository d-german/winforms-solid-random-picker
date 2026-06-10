namespace RandomPicker.Core.Abstractions;

public interface IPickerView
{
    void SetTitle(string title);
    void SetButtonLabel(string label);
    void SetBusy(bool busy);
    void ShowError(string message);
    void SetAvailableStrategies(IReadOnlyList<string> selectionNames, IReadOnlyList<string> animationNames);

    event EventHandler SpinClicked;
    event EventHandler StopClicked;
    event EventHandler<string> SelectionStrategyChanged;
    event EventHandler<string> AnimationStrategyChanged;

    IAnimationCanvas Canvas { get; }
}
