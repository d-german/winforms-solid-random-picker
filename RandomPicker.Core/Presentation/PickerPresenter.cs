using Microsoft.Extensions.Options;
using RandomPicker.Core.Abstractions;
using RandomPicker.Core.Configuration;

namespace RandomPicker.Core.Presentation;

public sealed class PickerPresenter : IDisposable
{
    private readonly IPickerService _pickerService;
    private readonly IStrategySelector<IAnimationStrategy> _animationSelector;
    private readonly IStrategySelector<ISelectionStrategy> _selectionSelector;
    private readonly IItemRepository _repository;
    private readonly IOptionsMonitor<AppSettings> _options;
    private IDisposable? _optionsChangeToken;
    private CancellationTokenSource? _cts;
    private IReadOnlyList<string> _currentItems = [];
    private IPickerView _view = null!;

    public PickerPresenter(
        IPickerService pickerService,
        IStrategySelector<IAnimationStrategy> animationSelector,
        IStrategySelector<ISelectionStrategy> selectionSelector,
        IItemRepository repository,
        IOptionsMonitor<AppSettings> options)
    {
        _pickerService = pickerService;
        _animationSelector = animationSelector;
        _selectionSelector = selectionSelector;
        _repository = repository;
        _options = options;
    }

    public async Task InitializeAsync(IPickerView view)
    {
        _view = view;
        _view.SpinClicked += OnSpinClicked;
        _view.StopClicked += OnStopClicked;
        _view.SelectionStrategyChanged += OnSelectionStrategyChanged;
        _view.AnimationStrategyChanged  += OnAnimationStrategyChanged;
        _optionsChangeToken = _options.OnChange(ApplySettings);

        ApplySettings(_options.CurrentValue);
        _view.SetAvailableStrategies(_selectionSelector.AvailableNames, _animationSelector.AvailableNames);

        var result = await _repository.GetItemsAsync(CancellationToken.None);
        if (result.IsSuccess)
        {
            _currentItems = result.Value.Select(i => i.Name).ToList().AsReadOnly();
            _view.Canvas.SetItems(_currentItems);
        }
        else
        {
            _view.ShowError(result.Error);
        }
    }

    private void ApplySettings(AppSettings settings)
    {
        _view.SetTitle(settings.Title);
        _view.SetButtonLabel(settings.SpinButtonLabel);
    }

    private void OnSelectionStrategyChanged(object? sender, string name) =>
        _selectionSelector.Select(name);

    private void OnAnimationStrategyChanged(object? sender, string name) =>
        _animationSelector.Select(name);

    private void OnSpinClicked(object? sender, EventArgs e)
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        _ = OnSpinAsync(_cts.Token);
    }

    private void OnStopClicked(object? sender, EventArgs e) =>
        _cts?.Cancel();

    private async Task OnSpinAsync(CancellationToken ct)
    {
        _view.SetBusy(true);
        try
        {
            var result = await _pickerService.PickAsync(ct);
            if (result.IsSuccess)
                await _animationSelector.Current.RunAsync(_view.Canvas, _currentItems, result.Value.Winner.Name, ct);
            else
                _view.ShowError(result.Error);
        }
        catch (OperationCanceledException)
        {
            // User pressed Stop — clean exit
        }
        finally
        {
            _view.SetBusy(false);
        }
    }

    public void Dispose()
    {
        if (_view is not null)
        {
            _view.SpinClicked -= OnSpinClicked;
            _view.StopClicked -= OnStopClicked;
            _view.SelectionStrategyChanged -= OnSelectionStrategyChanged;
            _view.AnimationStrategyChanged  -= OnAnimationStrategyChanged;
        }
        _optionsChangeToken?.Dispose();
        _cts?.Dispose();
    }
}
