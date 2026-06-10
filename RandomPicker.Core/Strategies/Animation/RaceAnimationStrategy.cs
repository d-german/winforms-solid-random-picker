using RandomPicker.Core.Abstractions;

namespace RandomPicker.Core.Strategies.Animation;

public sealed class RaceAnimationStrategy(IRandomProvider random) : IAnimationStrategy
{
    private const int FinishLine = 20;
    private const int TickDelayMs = 120;
    private const int BarWidth = 10;

    public string Name => "Race";

    public async Task RunAsync(
        IAnimationCanvas canvas,
        IReadOnlyList<string> items,
        string winner,
        CancellationToken ct)
    {
        await canvas.ClearAsync();

        var progress = new int[items.Count];
        var winnerIndex = IndexOf(items, winner);

        while (!HasWinnerFinished(progress, winnerIndex))
        {
            ct.ThrowIfCancellationRequested();

            AdvanceRacers(progress, winnerIndex, items.Count);
            UpdateProgressLabels(canvas, items, progress);

            await Task.Delay(TickDelayMs, ct);
        }

        // Final state: ensure winner is at 100%, show winner
        progress[winnerIndex] = FinishLine;
        UpdateProgressLabels(canvas, items, progress);
        canvas.HighlightItem(winnerIndex);
        canvas.ShowWinner(winner);
    }

    private void AdvanceRacers(int[] progress, int winnerIndex, int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (progress[i] >= FinishLine) continue;
            // Winner gets a slight speed bias to guarantee it wins
            var maxStep = i == winnerIndex ? 3 : 2;
            progress[i] += random.Next(maxStep) + 1;
        }
    }

    private static void UpdateProgressLabels(IAnimationCanvas canvas, IReadOnlyList<string> items, int[] progress)
    {
        for (int i = 0; i < items.Count; i++)
        {
            var pct = Math.Min(progress[i], FinishLine);
            canvas.UpdateItemLabel(i, FormatRacer(items[i], pct));
        }
    }

    private static string FormatRacer(string name, int progress)
    {
        var filled = (int)Math.Round((double)progress / FinishLine * BarWidth);
        var bar = new string('█', filled) + new string('░', BarWidth - filled);
        return $"{name,-12} [{bar}] {progress * 5,3}%";
    }

    private static bool HasWinnerFinished(int[] progress, int winnerIndex) =>
        progress[winnerIndex] >= FinishLine;

    private static int IndexOf(IReadOnlyList<string> items, string value)
    {
        for (int i = 0; i < items.Count; i++)
            if (items[i] == value) return i;
        return 0;
    }
}
