using FluentAssertions;
using Microsoft.Extensions.Options;
using NSubstitute;
using RandomPicker.Core.Configuration;
using RandomPicker.Infrastructure.Persistence;

namespace RandomPicker.Tests.Persistence;

public class JsonItemRepositoryTests
{
    private static IOptionsMonitor<AppSettings> MonitorFor(AppSettings settings)
    {
        var monitor = Substitute.For<IOptionsMonitor<AppSettings>>();
        monitor.CurrentValue.Returns(settings);
        return monitor;
    }

    [Fact]
    public async Task GetItemsAsync_WithEmptyItems_ReturnsFailure()
    {
        var sut = new JsonItemRepository(MonitorFor(new AppSettings { Items = [] }));

        var result = await sut.GetItemsAsync(CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("No items configured");
    }

    [Fact]
    public async Task GetItemsAsync_WithThreeItems_ReturnsSuccessWithCorrectNames()
    {
        var settings = new AppSettings { Items = ["Alice", "Bob", "Carol"] };
        var sut = new JsonItemRepository(MonitorFor(settings));

        var result = await sut.GetItemsAsync(CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Select(i => i.Name).Should().BeEquivalentTo(["Alice", "Bob", "Carol"]);
    }

    [Fact]
    public async Task GetItemsAsync_ReturnsReadOnlyList()
    {
        var sut = new JsonItemRepository(MonitorFor(new AppSettings { Items = ["X"] }));

        var result = await sut.GetItemsAsync(CancellationToken.None);

        result.Value.Should().BeAssignableTo<IReadOnlyList<object>>();
    }
}
