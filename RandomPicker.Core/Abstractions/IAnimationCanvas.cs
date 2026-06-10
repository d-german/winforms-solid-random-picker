namespace RandomPicker.Core.Abstractions;

public interface IAnimationCanvas
{
    void SetItems(IReadOnlyList<string> items);
    void HighlightItem(int index);

    /// <summary>Update the display text of one item (e.g., to show a progress bar).</summary>
    void UpdateItemLabel(int index, string label);

    void ShowWinner(string name);

    /// <summary>Reset selection highlight and restore all item labels to their original names.</summary>
    Task ClearAsync();
}
