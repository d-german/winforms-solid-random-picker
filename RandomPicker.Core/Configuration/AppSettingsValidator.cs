using CSharpFunctionalExtensions;
using RandomPicker.Core.Configuration;

namespace RandomPicker.Core.Configuration;

public static class AppSettingsValidator
{
    public static Result<AppSettings> Validate(
        AppSettings settings,
        IReadOnlySet<string> knownSelectionStrategies,
        IReadOnlySet<string> knownAnimationStrategies) =>
        Result.Success(settings)
            .Ensure(s => !string.IsNullOrWhiteSpace(s.Title),           "Title is required.")
            .Ensure(s => !string.IsNullOrWhiteSpace(s.SpinButtonLabel), "SpinButtonLabel is required.")
            .Ensure(s => s.Items is { Count: > 0 },                     "At least one item must be configured.")
            .Ensure(s => knownSelectionStrategies.Contains(s.SelectionStrategy),
                        $"Unknown SelectionStrategy '{settings.SelectionStrategy}'. " +
                        $"Known values: {string.Join(", ", knownSelectionStrategies)}.")
            .Ensure(s => knownAnimationStrategies.Contains(s.AnimationStrategy),
                        $"Unknown AnimationStrategy '{settings.AnimationStrategy}'. " +
                        $"Known values: {string.Join(", ", knownAnimationStrategies)}.");
}
