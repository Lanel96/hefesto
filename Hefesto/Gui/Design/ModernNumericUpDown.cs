using System.ComponentModel;
using System.Drawing.Drawing2D;
using Hefesto.Gui.Design;

namespace Hefesto.Gui.Design;

/// <summary>
/// NumericUpDown moderno con botones integrados, tema completo, y validación visual.
/// </summary>
[ToolboxItem(true)]
public class ModernNumericUpDown : Control
{
    // ===== CONTROL INTERNO =====
    private readonly NumericUpDown _innerNumeric = new();
    private readonly Button _btnUp = new();
    private readonly Button _btnDown = new();

    // ===== PROPIEDADES =====
    private decimal _value = 0;
    private decimal _minimum = 0;
    private decimal _maximum = 1000000;
    private decimal _increment = 1;
    private int _decimalPlaces = 2;
    private int _cornerRadius = Theme.RadiusM;
    private HorizontalAlignment _textAlign = HorizontalAlignment.Right;
    private bool _showButtons = true;
    private string _placeholder = "";

    [Category("Behavior"), DefaultValue(typeof(decimal), "0")]
    public decimal Value
    {
        get => _value;
        set { _value = Math.Clamp(value, _minimum, _maximum); _innerNumeric.Value = _value; Invalidate(); }
    }

    [Category("Behavior"), DefaultValue(typeof(decimal), "0")]
    public decimal Minimum
    {
        get => _minimum;
        set { _minimum = value; _innerNumeric.Minimum = value; if (_value < value) Value = value; }
    }

    [Category("Behavior"), DefaultValue(typeof(decimal), "1000000")]
    public decimal Maximum
    {
        get => _maximum;
        set { _maximum = value; _innerNumeric.Maximum = value; if (_value > value) Value = value; }
    }

    [Category("Behavior"), DefaultValue(typeof(decimal), "1")]
    public decimal Increment
    {
        get => _increment;
        set { _increment = value; _innerNumeric.Increment = value; }
    }

    [Category("Behavior"), DefaultValue(2)]
    public int DecimalPlaces
    {
        get => _decimalPlaces;
        set { _decimalPlaces = Math.Max(0, value); _innerNumeric.DecimalPlaces = value; Invalidate(); }
    }

    [Category("Design"), DefaultValue(typeof(int), "8")]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = Math.Max(0, value); UpdateLayout(); Invalidate(); }
    }

    [Category("Design"), DefaultValue(HorizontalAlignment.Right)]
    public HorizontalAlignment TextAlign
    {
        get => _textAlign;
        set { _textAlign = value; _innerNumeric.TextAlign = value; Invalidate(); }
    }

    [Category("Design"), DefaultValue(true)]
    public bool ShowButtons
    {
        get => _showButtons;
        set { _showButtons = value; _btnUp.Visible = value; _btnDown.Visible = value; UpdateLayout(); Invalidate(); }
    }

    [Category("Appearance"), DefaultValue("")]
    public string Label { get; set; } = "";

    [Category("Appearance"), DefaultValue("")]
    public string Placeholder
    {
        get => _placeholder;
        set { _placeholder = value ?? ""; Invalidate(); }
    }

    [Browsable(false)]
    public override string Text => _innerNumeric.Text;

    // ===== EVENTOS =====
    private EventHandler? _valueChanged;
    public event EventHandler? ValueChanged
    {
        add
        {
            _valueChanged += value;
            _innerNumeric.ValueChanged += value;
        }
        remove
        {
            _valueChanged -= value;
            _innerNumeric.ValueChanged -= value;
        }
    }
    public new event EventHandler? Enter { add => _innerNumeric.Enter += value; remove => _innerNumeric.Enter -= value; }
    public new event EventHandler? Leave { add => _innerNumeric.Leave += value; remove => _innerNumeric.Leave -= value; }
    public new event KeyEventHandler? KeyDown { add => _innerNumeric.KeyDown += value; remove => _innerNumeric.KeyDown -= value; }

    // ===== ESTADO =====
    private bool _isFocused = false;
    private bool _isHovered = false;
    private bool _hasError = false;

    // ===== CONSTRUCTOR =====
    public ModernNumericUpDown()
    {
        // Contenedor
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = Theme.BodyM;
        MinimumSize = new Size(120, 40);
        Size = new Size(180, 40);
        Padding = new Padding(0);
        Margin = new Padding(0, 4, 0, 4);
        TabStop = false;

        // NumericUpDown interno
        _innerNumeric.BorderStyle = BorderStyle.None;
        _innerNumeric.BackColor = Theme.InputBackground;
        _innerNumeric.Font = Theme.BodyM;
        _innerNumeric.DecimalPlaces = _decimalPlaces;
        _innerNumeric.Minimum = _minimum;
        _innerNumeric.Maximum = _maximum;
        _innerNumeric.Increment = _increment;
        _innerNumeric.Value = _value;
        _innerNumeric.TextAlign = _textAlign;
        _innerNumeric.ThousandsSeparator = true;
        _innerNumeric.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _innerNumeric.TabStop = true;
        _innerNumeric.ValueChanged += (s, e) => { _value = _innerNumeric.Value; OnValueChanged(e); };

        // Botones
        ConfigureButton(_btnUp, "▲", () => { if (_value < _maximum) Value += _increment; });
        ConfigureButton(_btnDown, "▼", () => { if (_value > _minimum) Value -= _increment; });

        _btnUp.Visible = _showButtons;
        _btnDown.Visible = _showButtons;

        Controls.Add(_innerNumeric);
        Controls.Add(_btnUp);
        Controls.Add(_btnDown);

        // Eventos foco
        _innerNumeric.Enter += (s, e) => { _isFocused = true; Invalidate(); };
        _innerNumeric.Leave += (s, e) => { _isFocused = false; Invalidate(); };
        _innerNumeric.KeyDown += (s, e) => OnKeyDown(e);
        MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
        MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };

        Theme.ThemeChanged += OnThemeChanged;
        HandleDestroyed += (s, e) => Theme.ThemeChanged -= OnThemeChanged;

        ApplyTheme();
        UpdateLayout();
    }

    protected virtual void OnValueChanged(EventArgs e)
    {
        _valueChanged?.Invoke(this, e);
    }

    private void ConfigureButton(Button btn, string text, Action onClick)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = Color.Transparent;
        btn.ForeColor = Theme.TextSecondary;
        btn.Font = new Font("Segoe UI", 7, FontStyle.Bold);
        btn.Text = text;
        btn.Cursor = Cursors.Hand;
        btn.TabStop = false;
        btn.Click += (s, e) => { onClick(); _innerNumeric.Focus(); };
        btn.MouseEnter += (s, e) => btn.ForeColor = Theme.TextPrimary;
        btn.MouseLeave += (s, e) => btn.ForeColor = Theme.TextSecondary;
    }

    private void OnThemeChanged()
    {
        if (!IsHandleCreated || IsDisposed) return;
        try { BeginInvoke(() => ApplyTheme()); } catch { }
    }

    private void ApplyTheme()
    {
        _innerNumeric.ForeColor = Theme.TextPrimary;
        _innerNumeric.Font = Theme.BodyM;
        _btnUp.ForeColor = Theme.TextSecondary;
        _btnDown.ForeColor = Theme.TextSecondary;
        Invalidate();
    }

    private void UpdateLayout()
    {
        int btnSize = _showButtons ? 24 : 0;
        int padding = Theme.Space3;

        _innerNumeric.Location = new Point(padding, (Height - _innerNumeric.Height) / 2);
        _innerNumeric.Width = Width - padding * 2 - btnSize;

        if (_showButtons)
        {
            int btnW = btnSize;
            int btnH = Height / 2;
            _btnUp.Size = new Size(btnW, btnH);
            _btnDown.Size = new Size(btnW, btnH);
            _btnUp.Location = new Point(Width - btnW - 1, 1);
            _btnDown.Location = new Point(Width - btnW - 1, Height / 2);
        }
    }

    public void SetError(bool hasError)
    {
        _hasError = hasError;
        Invalidate();
    }

    public void FocusInput() => _innerNumeric.Focus();
    public void SelectAll() => _innerNumeric.Select(0, _innerNumeric.Text.Length);

    // ===== PINTADO =====
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var rect = ClientRectangle;
        rect.Inflate(-1, -1);

        Color borderColor, backColor;

        if (!Enabled)
        {
            borderColor = Theme.SurfaceBorder;
            backColor = Theme.Surface;
        }
        else if (_hasError)
        {
            borderColor = Theme.InputBorderError;
            backColor = Theme.StateErrorBackground;
        }
        else if (_isFocused)
        {
            borderColor = Theme.InputBorderFocus;
            backColor = Theme.InputBackground;
        }
        else if (_isHovered)
        {
            borderColor = Theme.SurfaceBorderFocus;
            backColor = Theme.InputBackground;
        }
        else
        {
            borderColor = Theme.InputBorder;
            backColor = Theme.InputBackground;
        }

        // Fondo redondeado (todo el control)
        using (var path = Theme.CreateRoundedRectPath(rect, _cornerRadius))
        {
            using var brush = new SolidBrush(backColor);
            g.FillPath(brush, path);

            using var pen = new Pen(borderColor, _isFocused || _hasError ? 2 : 1);
            pen.Alignment = PenAlignment.Inset;
            g.DrawPath(pen, path);
        }

        // Separador visual entre input y botones
        if (_showButtons)
        {
            int sepX = Width - 25;
            using var pen = new Pen(Theme.GridGridLines, 1);
            g.DrawLine(pen, sepX, 6, sepX, Height - 6);
        }

        // Anillo de foco
        if (_isFocused && !_hasError && Enabled)
        {
            using var focusPath = Theme.CreateRoundedRectPath(new Rectangle(rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4), _cornerRadius + 2);
            using var focusPen = new Pen(Color.FromArgb(60, Theme.FocusRing), 2);
            g.DrawPath(focusPen, focusPath);
        }

        // Placeholder si vacío y sin foco
        if (string.IsNullOrEmpty(_innerNumeric.Text) && !_isFocused && !string.IsNullOrEmpty(_placeholder))
        {
            // El NumericUpDown interno no muestra placeholder nativamente, lo dibujamos nosotros
            var textRect = new Rectangle(rect.X + 12, rect.Y, rect.Width - 12 - (_showButtons ? 28 : 12), rect.Height);
            using var brush = new SolidBrush(Theme.InputPlaceholder);
            using var sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = _textAlign == HorizontalAlignment.Right ? StringAlignment.Far : StringAlignment.Near };
            g.DrawString(_placeholder, Font, brush, textRect, sf);
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateLayout();
        Invalidate();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        _innerNumeric.Font = Font;
        UpdateLayout();
        Invalidate();
    }

    [Browsable(false)]
    public NumericUpDown InnerNumeric => _innerNumeric;
}