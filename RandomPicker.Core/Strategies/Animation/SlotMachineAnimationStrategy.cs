using RandomPicker.Core.Abstractions;

namespace RandomPicker.Core.Strategies.Animation;

public sealed class SlotMachineAnimationStrategy : IAnimationStrategy
{
    private const int Ticks = 32;
    private const int StartDelayMs = 40;
    private const int EndDelayMs = 300;

    public string Name => "SlotMachine";

    public async Task RunAsync(
        IAnimationCanvas canvas,
        IReadOnlyList<string> items,
        string winner,
        CancellationToken ct)
    {
        await canvas.ClearAsync();

        for (int tick = 0; tick < Ticks; tick++)
        {
            ct.ThrowIfCancellationRequested();

            canvas.HighlightItem(tick % items.Count);
            await Task.Delay(CalculateDelay(tick), ct);
        }

        // Land on winner
        var winnerIndex = IndexOf(items, winner);
        if (winnerIndex >= 0)
            canvas.HighlightItem(winnerIndex);

        canvas.ShowWinner(winner);
    }

    private static int IndexOf(IReadOnlyList<string> items, string value)
    {
        for (int i = 0; i < items.Count; i++)
            if (items[i] == value) return i;
        return 0;
    }

    private static int CalculateDelay(int tick)
    {
        var progress = (double)tick / Ticks;
        return (int)(StartDelayMs + (EndDelayMs - StartDelayMs) * progress * progress);
    }
}
