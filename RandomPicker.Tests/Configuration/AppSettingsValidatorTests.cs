using FluentAssertions;
using RandomPicker.Core.Configuration;

namespace RandomPicker.Tests.Configuration;

public class AppSettingsValidatorTests
{
    private static readonly IReadOnlySet<string> Selection = new HashSet<string> { "Random", "RoundRobin" };
    private static readonly IReadOnlySet<string> Animation = new HashSet<string> { "SlotMachine", "Race" };

    private static AppSettings Valid() => new()
    {
        Title = "Test",
        SpinButtonLabel = "Go!",
        SelectionStrategy = "Random",
        AnimationStrategy = "SlotMachine",
        Items = ["Alice"]
    };

    [Fact]
    public void Validate_WithValidSettings_Succeeds()
    {
        var result = AppSettingsValidator.Validate(Valid(), Selection, Animation);
        result.IsSuccess.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_WithBlankTitle_Fails(string title)
    {
        var settings = new AppSettings { Title = title, SpinButtonLabel = "Go!", SelectionStrategy = "Random", AnimationStrategy = "SlotMachine", Items = ["Alice"] };
        var result = AppSettingsValidator.Validate(settings, Selection, Animation);
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Title");
    }

    [Fact]
    public void Validate_WithEmptyItems_Fails()
    {
        var settings = new AppSettings { Title = "T", SpinButtonLabel = "S", SelectionStrategy = "Random", AnimationStrategy = "SlotMachine", Items = [] };
        var result = AppSettingsValidator.Validate(settings, Selection, Animation);
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("item");
    }

    [Fact]
    public void Validate_WithUnknownSelectionStrategy_Fails()
    {
        var settings = new AppSettings { Title = "T", SpinButtonLabel = "S", SelectionStrategy = "Unknown", AnimationStrategy = "SlotMachine", Items = ["X"] };
        var result = AppSettingsValidator.Validate(settings, Selection, Animation);
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Unknown");
    }

    [Fact]
    public void Validate_WithUnknownAnimationStrategy_Fails()
    {
        var settings = new AppSettings { Title = "T", SpinButtonLabel = "S", SelectionStrategy = "Random", AnimationStrategy = "Unknown", Items = ["X"] };
        var result = AppSettingsValidator.Validate(settings, Selection, Animation);
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Unknown");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_WithBlankButtonLabel_Fails(string label)
    {
        var settings = new AppSettings { Title = "T", SpinButtonLabel = label, SelectionStrategy = "Random", AnimationStrategy = "SlotMachine", Items = ["X"] };
        var result = AppSettingsValidator.Validate(settings, Selection, Animation);
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("SpinButtonLabel");
    }
}
