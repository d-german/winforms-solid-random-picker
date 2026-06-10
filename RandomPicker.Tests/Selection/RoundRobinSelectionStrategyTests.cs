using FluentAssertions;
using RandomPicker.Core.Models;
using RandomPicker.Core.Strategies.Selection;

namespace RandomPicker.Tests.Selection;

public class RoundRobinSelectionStrategyTests
{
    private static IReadOnlyList<PickItem> ThreeItems() =>
        [new PickItem("Alice"), new PickItem("Bob"), new PickItem("Carol")];

    [Fact]
    public void Pick_ReturnsItemsInSequence()
    {
        var sut = new RoundRobinSelectionStrategy();
        var items = ThreeItems();

        sut.Pick(items).Name.Should().Be("Alice");
        sut.Pick(items).Name.Should().Be("Bob");
        sut.Pick(items).Name.Should().Be("Carol");
    }

    [Fact]
    public void Pick_WrapsAroundAfterLastItem()
    {
        var sut = new RoundRobinSelectionStrategy();
        var items = ThreeItems();

        sut.Pick(items); // Alice
        sut.Pick(items); // Bob
        sut.Pick(items); // Carol
        sut.Pick(items).Name.Should().Be("Alice"); // wraps
    }

    [Fact]
    public void Name_ReturnsRoundRobin()
    {
        new RoundRobinSelectionStrategy().Name.Should().Be("RoundRobin");
    }
}
