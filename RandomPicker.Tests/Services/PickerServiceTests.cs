using CSharpFunctionalExtensions;
using FluentAssertions;
using NSubstitute;
using RandomPicker.Core.Abstractions;
using RandomPicker.Core.Models;
using RandomPicker.Core.Services;
using RandomPicker.Core.Strategies;

namespace RandomPicker.Tests.Services;

public class PickerServiceTests
{
    private static readonly IReadOnlyList<PickItem> Items =
        [new PickItem("Alice"), new PickItem("Bob")];

    private static readonly DateTimeOffset FixedTime =
        new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private (PickerService sut, IItemRepository repo, ISelectionStrategy strategy, IClock clock) CreateSut()
    {
        var repo = Substitute.For<IItemRepository>();
        repo.GetItemsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Result.Success<IReadOnlyList<PickItem>>(Items)));

        var strategy = Substitute.For<ISelectionStrategy>();
        strategy.Name.Returns("TestStrategy");
        strategy.Pick(Arg.Any<IReadOnlyList<PickItem>>()).Returns(Items[0]);

        var clock = Substitute.For<IClock>();
        clock.UtcNow.Returns(FixedTime);

        var selector = Substitute.For<IStrategySelector<ISelectionStrategy>>();
        selector.Current.Returns(strategy);

        return (new PickerService(repo, selector, clock), repo, strategy, clock);
    }

    [Fact]
    public async Task PickAsync_ReturnsSuccessWithCorrectWinner()
    {
        var (sut, _, _, _) = CreateSut();

        var result = await sut.PickAsync(CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Winner.Name.Should().Be("Alice");
        result.Value.StrategyName.Should().Be("TestStrategy");
        result.Value.PickedAt.Should().Be(FixedTime);
    }

    [Fact]
    public async Task PickAsync_AddsResultToHistory()
    {
        var (sut, _, _, _) = CreateSut();

        await sut.PickAsync(CancellationToken.None);
        await sut.PickAsync(CancellationToken.None);

        sut.History.Should().HaveCount(2);
    }

    [Fact]
    public async Task PickAsync_WhenRepoFails_ReturnsFailure()
    {
        var (sut, repo, _, _) = CreateSut();
        repo.GetItemsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Result.Failure<IReadOnlyList<PickItem>>("No items configured.")));

        var result = await sut.PickAsync(CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("No items configured");
    }
}
