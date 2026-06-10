namespace RandomPicker.App;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label _titleLabel = null!;
    private ListBox _itemsListBox = null!;
    private Button _spinButton = null!;
    private Button _stopButton = null!;
    private Label _resultLabel = null!;
    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _statusLabel = null!;
    private Panel _strategyPanel = null!;
    private Label _selectionLabel = null!;
    private ComboBox _selectionComboBox = null!;
    private Label _animationLabel = null!;
    private ComboBox _animationComboBox = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        _titleLabel       = new Label();
        _itemsListBox     = new ListBox();
        _spinButton       = new Button();
        _stopButton       = new Button();
        _resultLabel      = new Label();
        _statusStrip      = new StatusStrip();
        _statusLabel      = new ToolStripStatusLabel();
        _strategyPanel    = new Panel();
        _selectionLabel   = new Label();
        _selectionComboBox = new ComboBox();
        _animationLabel   = new Label();
        _animationComboBox = new ComboBox();

        SuspendLayout();

        // _titleLabel
        _titleLabel.Dock = DockStyle.Top;
        _titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _titleLabel.Height = 60;
        _titleLabel.TextAlign = ContentAlignment.MiddleCenter;

        // _itemsListBox
        _itemsListBox.Dock = DockStyle.Fill;
        _itemsListBox.Font = new Font("Segoe UI", 14F);
        _itemsListBox.ItemHeight = 32;
        _itemsListBox.SelectionMode = SelectionMode.One;
        _itemsListBox.Enabled = false;

        // _spinButton
        _spinButton.Text = "Spin!";
        _spinButton.Height = 50;
        _spinButton.Dock = DockStyle.Bottom;
        _spinButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _spinButton.BackColor = Color.SteelBlue;
        _spinButton.ForeColor = Color.White;
        _spinButton.FlatStyle = FlatStyle.Flat;
        _spinButton.Click += SpinButton_Click;

        // _stopButton
        _stopButton.Text = "Stop";
        _stopButton.Height = 50;
        _stopButton.Dock = DockStyle.Bottom;
        _stopButton.Font = new Font("Segoe UI", 12F);
        _stopButton.BackColor = Color.Tomato;
        _stopButton.ForeColor = Color.White;
        _stopButton.FlatStyle = FlatStyle.Flat;
        _stopButton.Enabled = false;
        _stopButton.Click += StopButton_Click;

        // _resultLabel
        _resultLabel.Dock = DockStyle.Bottom;
        _resultLabel.Height = 60;
        _resultLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _resultLabel.TextAlign = ContentAlignment.MiddleCenter;

        // _strategyPanel  (two labeled ComboBoxes side-by-side)
        _strategyPanel.Dock = DockStyle.Bottom;
        _strategyPanel.Height = 54;
        _strategyPanel.Padding = new Padding(8, 6, 8, 4);

        _selectionLabel.Text = "Pick Method:";
        _selectionLabel.AutoSize = true;
        _selectionLabel.Location = new Point(8, 16);

        _selectionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _selectionComboBox.Width = 130;
        _selectionComboBox.Location = new Point(90, 12);
        _selectionComboBox.SelectedIndexChanged += SelectionComboBox_SelectedIndexChanged;

        _animationLabel.Text = "Animation:";
        _animationLabel.AutoSize = true;
        _animationLabel.Location = new Point(238, 16);

        _animationComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _animationComboBox.Width = 130;
        _animationComboBox.Location = new Point(310, 12);
        _animationComboBox.SelectedIndexChanged += AnimationComboBox_SelectedIndexChanged;

        _strategyPanel.Controls.AddRange([_selectionLabel, _selectionComboBox,
                                           _animationLabel, _animationComboBox]);

        // _statusStrip
        _statusStrip.Items.Add(_statusLabel);
        _statusLabel.Text = "Ready";

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 640);
        Controls.Add(_itemsListBox);
        Controls.Add(_resultLabel);
        Controls.Add(_spinButton);
        Controls.Add(_stopButton);
        Controls.Add(_strategyPanel);
        Controls.Add(_titleLabel);
        Controls.Add(_statusStrip);
        MinimumSize = new Size(400, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Pick One!";

        ResumeLayout(false);
        PerformLayout();
    }
}
