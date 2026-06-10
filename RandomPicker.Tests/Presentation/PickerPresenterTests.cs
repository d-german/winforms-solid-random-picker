using CSharpFunctionalExtensions;
using FluentAssertions;
using NSubstitute;
using RandomPicker.Core.Abstractions;
using RandomPicker.Core.Models;
using RandomPicker.Core.Presentation;
using Microsoft.Extensions.Options;
using RandomPicker.Core.Configuration;
using RandomPicker.Core.Strategies;

namespace RandomPicker.Tests.Presentation;

public class PickerPresenterTests
{
    private static readonly IReadOnlyList<PickItem> Items =
        [new PickItem("Alice"), new PickItem("Bob")];

    private (PickerPresenter sut, IPickerView view, IPickerService service, IAnimationStrategy animation, IAnimationCanvas canvas) CreateSut()
    {
        var canvas = Substitute.For<IAnimationCanvas>();
        canvas.ClearAsync().Returns(Task.CompletedTask);

        var view = Substitute.For<IPickerView>();
        view.Canvas.Returns(canvas);

        var service = Substitute.For<IPickerService>();
        service.PickAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Result.Success(
                new PickResult(Items[0], DateTimeOffset.UtcNow, "Random"))));

        var animation = Substitute.For<IAnimationStrategy>();
        animation.RunAsync(Arg.Any<IAnimationCanvas>(), Arg.Any<IReadOnlyList<string>>(),
                           Arg.Any<string>(), Arg.Any<CancellationToken>())
                 .Returns(Task.CompletedTask);

        var repo = Substitute.For<IItemRepository>();
        repo.GetItemsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Result.Success<IReadOnlyList<PickItem>>(Items)));

        var options = Substitute.For<IOptionsMonitor<AppSettings>>();
        options.CurrentValue.Returns(new AppSettings { Title = "Test", SpinButtonLabel = "Spin!" });
        options.OnChange(Arg.Any<Action<AppSettings, string?>>()).Returns(Substitute.For<IDisposable>());

        var animationSelector = Substitute.For<IStrategySelector<IAnimationStrategy>>();
        animationSelector.Current.Returns(animation);
        animationSelector.AvailableNames.Returns(["SlotMachine"]);

        var selectionSelector = Substitute.For<IStrategySelector<ISelectionStrategy>>();
        selectionSelector.AvailableNames.Returns(["Random"]);

        var presenter = new PickerPresenter(service, animationSelector, selectionSelector, repo, options);
        return (presenter, view, service, animation, canvas);
    }

    [Fact]
    public async Task InitializeAsync_SetsViewTitleAndButtonLabel()
    {
        var (sut, view, _, _, _) = CreateSut();
        await sut.InitializeAsync(view);

        view.Received().SetTitle("Test");
        view.Received().SetButtonLabel("Spin!");
    }

    [Fact]
    public async Task InitializeAsync_SetsItemsOnCanvas()
    {
        var (sut, view, _, _, canvas) = CreateSut();
        await sut.InitializeAsync(view);

        canvas.Received().SetItems(Arg.Is<IReadOnlyList<string>>(
            l => l.SequenceEqual(new[] { "Alice", "Bob" })));
    }

    [Fact]
    public async Task SpinClicked_SetsBusyTrueThenFalse()
    {
        var (sut, view, _, _, _) = CreateSut();
        await sut.InitializeAsync(view);

        view.SpinClicked += Raise.Event();
        await Task.Delay(200); // let async handler complete

        Received.InOrder(() =>
        {
            view.SetBusy(true);
            view.SetBusy(false);
        });
    }

    [Fact]
    public async Task SpinClicked_CallsAnimationWithWinnerName()
    {
        var (sut, view, _, animation, canvas) = CreateSut();
        await sut.InitializeAsync(view);

        view.SpinClicked += Raise.Event();
        await Task.Delay(200);

        // animation is the object returned by animationSelector.Current, so verify on it directly
        await animation.Received().RunAsync(canvas,
            Arg.Any<IReadOnlyList<string>>(),
            "Alice",
            Arg.Any<CancellationToken>());
    }
}
