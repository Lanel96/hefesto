using System.ComponentModel;
using System.Drawing.Drawing2D;
using Hefesto.Gui.Design;

namespace Hefesto.Gui.Design;

/// <summary>
/// TextBox moderno con label flotante, validación visual, icono opcional y tema completo.
/// </summary>
[ToolboxItem(true)]
public class ModernTextBox : Control
{
    // ===== CONTROL INTERNO =====
    private readonly TextBox _innerTextBox = new();
    private readonly Label _floatingLabel = new();
    private readonly PictureBox? _iconBox = null;

    // ===== PROPIEDADES =====
    private string _placeholder = "";
    private string _label = "";
    private bool _showFloatingLabel = true;
    private bool _isPassword = false;
    private Image? _leadingIcon;
    private Image? _trailingIcon;
    private bool _hasError = false;
    private string _errorText = "";
    private int _cornerRadius = Theme.RadiusM;
    private CharacterCasing _casing = CharacterCasing.Normal;
    private int _maxLength = 32767;

    [Category("Design"), DefaultValue("")]
    public string Placeholder
    {
        get => _placeholder;
        set { _placeholder = value ?? ""; _innerTextBox.PlaceholderText = _placeholder; UpdateFloatingLabel(); }
    }

    [Category("Design"), DefaultValue("")]
    public string Label
    {
        get => _label;
        set { _label = value ?? ""; _floatingLabel.Text = _label; UpdateFloatingLabel(); }
    }

    [Category("Design"), DefaultValue(true)]
    public bool ShowFloatingLabel
    {
        get => _showFloatingLabel;
        set { _showFloatingLabel = value; _floatingLabel.Visible = value && (Focused || !string.IsNullOrEmpty(Text)); Invalidate(); }
    }

    [Category("Behavior"), DefaultValue(false)]
    public bool UseSystemPasswordChar
    {
        get => _isPassword;
        set { _isPassword = value; _innerTextBox.UseSystemPasswordChar = value; }
    }

    [Category("Behavior"), DefaultValue(false)]
    public bool ReadOnly
    {
        get => _innerTextBox.ReadOnly;
        set { _innerTextBox.ReadOnly = value; _innerTextBox.BackColor = value ? Theme.Surface : Theme.InputBackground; Invalidate(); }
    }

    [Category("Behavior"), DefaultValue(false)]
    public bool Multiline
    {
        get => _innerTextBox.Multiline;
        set { _innerTextBox.Multiline = value; Invalidate(); }
    }

    [Category("Design"), DefaultValue(null)]
    public Image? LeadingIcon
    {
        get => _leadingIcon;
        set { _leadingIcon = value; UpdateIconVisibility(); Invalidate(); }
    }

    [Category("Design"), DefaultValue(null)]
    public Image? TrailingIcon
    {
        get => _trailingIcon;
        set { _trailingIcon = value; UpdateIconVisibility(); Invalidate(); }
    }

    [Category("Design"), DefaultValue(typeof(int), "8")]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = Math.Max(0, value); Invalidate(); }
    }

    [Category("Behavior"), DefaultValue(CharacterCasing.Normal)]
    public CharacterCasing CharacterCasing
    {
        get => _casing;
        set { _casing = value; _innerTextBox.CharacterCasing = value; }
    }

    [Category("Behavior"), DefaultValue(32767)]
    public int MaxLength
    {
        get => _maxLength;
        set { _maxLength = value; _innerTextBox.MaxLength = value; }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override string Text
    {
        get => _innerTextBox.Text;
        set { _innerTextBox.Text = value ?? ""; UpdateFloatingLabel(); Invalidate(); }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool HasError
    {
        get => _hasError;
        set { _hasError = value; UpdateErrorState(); Invalidate(); }
    }

    [Category("Appearance"), DefaultValue("")]
    public string ErrorText
    {
        get => _errorText;
        set { _errorText = value ?? ""; _hasError = !string.IsNullOrEmpty(_errorText); UpdateErrorState(); Invalidate(); }
    }

    // ===== EVENTOS PROXY =====
    public new event EventHandler? TextChanged { add => _innerTextBox.TextChanged += value; remove => _innerTextBox.TextChanged -= value; }
    public new event KeyEventHandler? KeyDown { add => _innerTextBox.KeyDown += value; remove => _innerTextBox.KeyDown -= value; }
    public new event KeyPressEventHandler? KeyPress { add => _innerTextBox.KeyPress += value; remove => _innerTextBox.KeyPress -= value; }
    public new event EventHandler? Enter { add => _innerTextBox.Enter += value; remove => _innerTextBox.Enter -= value; }
    public new event EventHandler? Leave { add => _innerTextBox.Leave += value; remove => _innerTextBox.Leave -= value; }

    // ===== CONSTRUCTOR =====
    public ModernTextBox()
    {
        // Configuración del control contenedor
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = Theme.BodyM;
        MinimumSize = new Size(200, 44);
        Size = new Size(280, 44);
        Padding = new Padding(0);
        Margin = new Padding(0, 4, 0, 4);
        TabStop = false; // El inner TextBox maneja el tab

        // Configurar TextBox interno
        _innerTextBox.BorderStyle = BorderStyle.None;
        _innerTextBox.BackColor = Theme.InputBackground;
        _innerTextBox.Font = Theme.BodyM;
        _innerTextBox.Location = new Point(12, 24);
        _innerTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _innerTextBox.TabStop = true;
        _innerTextBox.Multiline = false;
        _innerTextBox.TextChanged += (s, e) => { UpdateFloatingLabel(); OnTextChanged(e); };

        // Configurar label flotante
        _floatingLabel.Text = _label;
        _floatingLabel.Font = Theme.BodyM;
        _floatingLabel.ForeColor = Theme.TextMuted;
        _floatingLabel.BackColor = Theme.InputBackground;
        _floatingLabel.AutoSize = true;
        _floatingLabel.Location = new Point(12, 24);
        _floatingLabel.Visible = false;
        _floatingLabel.Cursor = Cursors.IBeam;
        _floatingLabel.Click += (s, e) => _innerTextBox.Focus();

        // Controles
        Controls.Add(_innerTextBox);
        Controls.Add(_floatingLabel);

        // Eventos de foco
        _innerTextBox.Enter += (s, e) => { _isFocused = true; UpdateFloatingLabel(); Invalidate(); };
        _innerTextBox.Leave += (s, e) => { _isFocused = false; UpdateFloatingLabel(); Invalidate(); };
        _innerTextBox.KeyDown += (s, e) => OnKeyDown(e);
        _innerTextBox.KeyPress += (s, e) => OnKeyPress(e);

        // Tema
        Theme.ThemeChanged += OnThemeChanged;
        HandleDestroyed += (s, e) => Theme.ThemeChanged -= OnThemeChanged;

        ApplyTheme();
    }

    // ===== ESTADO INTERNO =====
    private bool _isFocused = false;
    private bool _isHovered = false;

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _isHovered = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _isHovered = false;
        Invalidate();
    }

    private void OnThemeChanged()
    {
        if (!IsHandleCreated || IsDisposed) return;
        try { BeginInvoke(() => ApplyTheme()); } catch { }
    }

    private void ApplyTheme()
    {
        _innerTextBox.ForeColor = Theme.TextPrimary;
        _innerTextBox.Font = Theme.BodyM;
        _floatingLabel.Font = Theme.BodyS;
        _floatingLabel.ForeColor = Theme.TextMuted;
        Invalidate();
    }

    private void UpdateFloatingLabel()
    {
        bool shouldFloat = _showFloatingLabel && (_isFocused || !string.IsNullOrEmpty(Text));
        _floatingLabel.Visible = shouldFloat;

        if (shouldFloat)
        {
            _floatingLabel.Font = Theme.CaptionS;
            _floatingLabel.ForeColor = _isFocused ? Theme.Primary : Theme.TextMuted;
            _floatingLabel.Location = new Point(12, 4);
            _innerTextBox.Location = new Point(12, 22);
        }
        else
        {
            _floatingLabel.Font = Theme.BodyM;
            _floatingLabel.ForeColor = Theme.TextMuted;
            _floatingLabel.Location = new Point(12, 24);
            _innerTextBox.Location = new Point(12, 24);
        }
    }

    private void UpdateIconVisibility() { /* Para futuro icon leading/trailing */ }

    private void UpdateErrorState()
    {
        _innerTextBox.BackColor = _hasError ? Theme.StateErrorBackground : Theme.InputBackground;
        Invalidate();
    }

    // ===== PINTADO =====
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var rect = ClientRectangle;
        rect.Inflate(-1, -1);

        // Colores según estado
        Color borderColor;
        Color backColor = _hasError ? Theme.StateErrorBackground : Theme.InputBackground;

        if (!Enabled)
        {
            borderColor = Theme.SurfaceBorder;
            backColor = Theme.Surface;
        }
        else if (_hasError)
        {
            borderColor = Theme.InputBorderError;
        }
        else if (_isFocused)
        {
            borderColor = Theme.InputBorderFocus;
        }
        else if (_isHovered)
        {
            borderColor = Theme.SurfaceBorderFocus;
        }
        else
        {
            borderColor = Theme.InputBorder;
        }

        // Fondo redondeado
        using (var path = Theme.CreateRoundedRectPath(rect, _cornerRadius))
        {
            using var brush = new SolidBrush(backColor);
            g.FillPath(brush, path);

            using var pen = new Pen(borderColor, _isFocused || _hasError ? 2 : 1);
            pen.Alignment = PenAlignment.Inset;
            g.DrawPath(pen, path);
        }

        // Anillo de foco adicional
        if (_isFocused && !_hasError)
        {
            using var focusPath = Theme.CreateRoundedRectPath(new Rectangle(rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4), _cornerRadius + 2);
            using var focusPen = new Pen(Color.FromArgb(60, Theme.FocusRing), 2);
            g.DrawPath(focusPen, focusPath);
        }

        // Texto de error debajo (se dibuja en el parent form normalmente, aquí solo el borde)
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        _innerTextBox.Width = ClientSize.Width - 24;
        _innerTextBox.Height = ClientSize.Height - (_showFloatingLabel && _floatingLabel.Visible ? 26 : 28);
        Invalidate();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        _innerTextBox.Font = Font;
        _floatingLabel.Font = Theme.BodyM;
        Invalidate();
    }

    // ===== MÉTODOS PÚBLICOS =====
    public void SelectAll() => _innerTextBox.SelectAll();
    public void FocusInput() => _innerTextBox.Focus();
    public void ClearError() { ErrorText = ""; HasError = false; }

    // Exponer inner para casos avanzados
    [Browsable(false)]
    public TextBox InnerTextBox => _innerTextBox;
}