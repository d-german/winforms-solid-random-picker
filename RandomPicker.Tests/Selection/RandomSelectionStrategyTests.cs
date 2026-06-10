using FluentAssertions;
using RandomPicker.Core.Abstractions;
using RandomPicker.Core.Models;
using RandomPicker.Core.Strategies.Selection;
using NSubstitute;

namespace RandomPicker.Tests.Selection;

public class RandomSelectionStrategyTests
{
    private static IReadOnlyList<PickItem> ThreeItems() =>
        [new PickItem("Alice"), new PickItem("Bob"), new PickItem("Carol")];

    [Fact]
    public void Pick_WhenRandomReturns0_ReturnsFirstItem()
    {
        var random = Substitute.For<IRandomProvider>();
        random.Next(3).Returns(0);
        var sut = new RandomSelectionStrategy(random);

        sut.Pick(ThreeItems()).Name.Should().Be("Alice");
    }

    [Fact]
    public void Pick_WhenRandomReturns2_ReturnsThirdItem()
    {
        var random = Substitute.For<IRandomProvider>();
        random.Next(3).Returns(2);
        var sut = new RandomSelectionStrategy(random);

        sut.Pick(ThreeItems()).Name.Should().Be("Carol");
    }

    [Fact]
    public void Pick_AlwaysReturnsItemFromInputList()
    {
        var random = Substitute.For<IRandomProvider>();
        random.Next(Arg.Any<int>()).Returns(ci => ci.Arg<int>() - 1); // always last index
        var sut = new RandomSelectionStrategy(random);
        var items = ThreeItems();

        var picked = sut.Pick(items);

        items.Should().Contain(picked);
    }

    [Fact]
    public void Name_ReturnsRandom()
    {
        var sut = new RandomSelectionStrategy(Substitute.For<IRandomProvider>());
        sut.Name.Should().Be("Random");
    }
}
