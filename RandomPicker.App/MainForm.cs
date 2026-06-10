using RandomPicker.Core.Abstractions;
using RandomPicker.Core.Presentation;

namespace RandomPicker.App;

public partial class MainForm : Form, IPickerView, IAnimationCanvas
{
    private readonly PickerPresenter _presenter;

    public MainForm(PickerPresenter presenter)
    {
        _presenter = presenter;
        InitializeComponent();
    }

    // ── IPickerView ────────────────────────────────────────────────────────────

    public IAnimationCanvas Canvas => this;

    public event EventHandler? SpinClicked;
    public event EventHandler? StopClicked;
    public event EventHandler<string>? SelectionStrategyChanged;
    public event EventHandler<string>? AnimationStrategyChanged;

    private bool _initializing;

    public void SetTitle(string title) => RunOnUiThread(() =>
    {
        Text = title;
        _titleLabel.Text = title;
    });

    public void SetButtonLabel(string label) => RunOnUiThread(() =>
        _spinButton.Text = label);

    public void SetBusy(bool busy) => RunOnUiThread(() =>
    {
        _spinButton.Enabled = !busy;
        _stopButton.Enabled = busy;
        _selectionComboBox.Enabled = !busy;
        _animationComboBox.Enabled = !busy;
        _statusLabel.Text = busy ? "Running…" : "Ready";
    });

    public void ShowError(string message) => RunOnUiThread(() =>
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning));

    public void SetAvailableStrategies(IReadOnlyList<string> selectionNames, IReadOnlyList<string> animationNames) =>
        RunOnUiThread(() =>
        {
            _initializing = true;
            _selectionComboBox.Items.Clear();
            foreach (var name in selectionNames) _selectionComboBox.Items.Add(name);
            if (_selectionComboBox.Items.Count > 0) _selectionComboBox.SelectedIndex = 0;

            _animationComboBox.Items.Clear();
            foreach (var name in animationNames) _animationComboBox.Items.Add(name);
            if (_animationComboBox.Items.Count > 0) _animationComboBox.SelectedIndex = 0;
            _initializing = false;
        });

    // ── IAnimationCanvas ───────────────────────────────────────────────────────

    private IReadOnlyList<string> _originalItemNames = [];

    public void SetItems(IReadOnlyList<string> items) => RunOnUiThread(() =>
    {
        _originalItemNames = items;
        _itemsListBox.Items.Clear();
        foreach (var item in items)
            _itemsListBox.Items.Add(item);
        _resultLabel.Text = string.Empty;
    });

    public void UpdateItemLabel(int index, string label) => RunOnUiThread(() =>
    {
        if (index >= 0 && index < _itemsListBox.Items.Count)
            _itemsListBox.Items[index] = label;
    });

    public void HighlightItem(int index) => RunOnUiThread(() =>
    {
        if (index >= 0 && index < _itemsListBox.Items.Count)
            _itemsListBox.SelectedIndex = index;
    });

    public void ShowWinner(string name) => RunOnUiThread(() =>
    {
        _resultLabel.Text = $"🎉  {name}  🎉";
        _resultLabel.ForeColor = Color.DarkGreen;
        _statusLabel.Text = $"Winner: {name}";
    });

    public Task ClearAsync()
    {
        RunOnUiThread(() =>
        {
            _itemsListBox.SelectedIndex = -1;
            _resultLabel.Text = string.Empty;
            _resultLabel.ForeColor = SystemColors.ControlText;
            // Restore original labels (Race may have changed them)
            for (int i = 0; i < _originalItemNames.Count; i++)
                if (i < _itemsListBox.Items.Count)
                    _itemsListBox.Items[i] = _originalItemNames[i];
        });
        return Task.CompletedTask;
    }

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await _presenter.InitializeAsync(this); // method injection breaks the circular dep
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _presenter.Dispose();
        base.OnFormClosed(e);
    }

    // ── Event forwarders ───────────────────────────────────────────────────────

    private void SpinButton_Click(object sender, EventArgs e) =>
        SpinClicked?.Invoke(this, e);

    private void StopButton_Click(object sender, EventArgs e) =>
        StopClicked?.Invoke(this, e);

    private void SelectionComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_initializing && _selectionComboBox.SelectedItem is string name)
            SelectionStrategyChanged?.Invoke(this, name);
    }

    private void AnimationComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_initializing && _animationComboBox.SelectedItem is string name)
            AnimationStrategyChanged?.Invoke(this, name);
    }

    // ── Thread marshaling ──────────────────────────────────────────────────────

    private void RunOnUiThread(Action action)
    {
        if (InvokeRequired)
            Invoke(action);
        else
            action();
    }
}
