using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing.Drawing2D;
using Hefesto.Gui.Design;

namespace Hefesto.Gui.Design;

/// <summary>
/// Panel tipo "Card" con sombra, borde redondeado, y soporte para header/content/footer.
/// </summary>
[ToolboxItem(true)]
public class ModernCard : Panel
{
    // ===== PROPIEDADES =====
    private int _cornerRadius = Theme.RadiusL;
    private bool _showShadow = true;
    private bool _showBorder = true;
    private Color _backgroundColor = Theme.CardBackground;
    private Color _borderColor = Theme.CardBorder;
    private Padding _contentPadding = new Padding(Theme.Space4);

    [Category("Design"), DefaultValue(typeof(int), "12")]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = Math.Max(0, value); Invalidate(); }
    }

    [Category("Design"), DefaultValue(true)]
    public bool ShowShadow
    {
        get => _showShadow;
        set { _showShadow = value; Invalidate(); }
    }

    [Category("Design"), DefaultValue(true)]
    public bool ShowBorder
    {
        get => _showBorder;
        set { _showBorder = value; Invalidate(); }
    }

    [Category("Design")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color CardBackgroundColor
    {
        get => _backgroundColor;
        set { _backgroundColor = value; Invalidate(); }
    }

    [Category("Design")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color CardBorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [Category("Layout"), DefaultValue(typeof(Padding), "16, 16, 16, 16")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new Padding Padding
    {
        get => _contentPadding;
        set { _contentPadding = value; base.Padding = value; Invalidate(); }
    }

    // ===== CONSTRUCTOR =====
    public ModernCard()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        base.Padding = _contentPadding;
        Margin = new Padding(Theme.Space2);

        Theme.ThemeChanged += OnThemeChanged;
        HandleDestroyed += (s, e) => Theme.ThemeChanged -= OnThemeChanged;
    }

    private void OnThemeChanged()
    {
        if (!IsHandleCreated || IsDisposed) return;
        try { BeginInvoke(() => { _backgroundColor = Theme.CardBackground; _borderColor = Theme.CardBorder; Invalidate(); }); } catch { }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = ClientRectangle;
        rect.Inflate(-1, -1);

        // Sombra (dibujada primero, detrás de todo)
        if (_showShadow)
        {
            DrawShadow(g, rect);
        }

        // Fondo y borde
        using var path = Theme.CreateRoundedRectPath(rect, _cornerRadius);

        using (var brush = new SolidBrush(_backgroundColor))
        {
            g.FillPath(brush, path);
        }

        if (_showBorder)
        {
            using var pen = new Pen(_borderColor, 1);
            pen.Alignment = PenAlignment.Inset;
            g.DrawPath(pen, path);
        }
    }

    private void DrawShadow(Graphics g, Rectangle rect)
    {
        // Sombra en capas para simular blur
        int layers = 4;
        int maxOffset = 8;
        int baseOpacity = 25;

        for (int i = 1; i <= layers; i++)
        {
            int offset = (int)Math.Round(maxOffset * i / (float)layers);
            int opacity = baseOpacity * (layers - i + 1) / layers;
            Color shadowColor = Color.FromArgb(opacity, Theme.CardShadow);

            var shadowRect = new Rectangle(
                rect.X + offset,
                rect.Y + offset,
                rect.Width - offset,
                rect.Height - offset
            );

            using var path = Theme.CreateRoundedRectPath(shadowRect, _cornerRadius);
            using var brush = new SolidBrush(shadowColor);
            g.FillPath(brush, path);
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }
}

/// <summary>
/// Card con estructura Header / Content / Footer predefinida.
/// El header usa TableLayoutPanel explícito para evitar solapamiento de textos.
/// </summary>
[ToolboxItem(true)]
public class StructuredCard : ModernCard
{
    // Header con layout explícito: columna 0 = título/subtítulo (filas separadas), columna 1 = acción
    private readonly TableLayoutPanel _header = new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        ColumnCount = 2,
        RowCount = 2,
        BackColor = Color.Transparent,
        Padding = new Padding(0),
        Margin = new Padding(0)
    };
    private readonly Panel _content = new() { Dock = DockStyle.Fill, BackColor = Color.Transparent };
    private readonly Panel _footer = new() { Dock = DockStyle.Bottom, AutoSize = true, BackColor = Color.Transparent, Padding = new Padding(0, Theme.Space3, 0, 0) };

    private Label? _titleLabel;
    private Label? _subtitleLabel;
    private Control? _headerAction;

    public StructuredCard()
    {
        _header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _header.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        _header.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));

        Controls.Add(_footer);
        Controls.Add(_content);
        Controls.Add(_header);

        Padding = new Padding(Theme.Space4);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Title
    {
        get => _titleLabel?.Text ?? "";
        set
        {
            if (_titleLabel == null)
            {
                _titleLabel = new Label
                {
                    Text = value,
                    Font = Theme.HeadingS,
                    ForeColor = Theme.TextPrimary,
                    Dock = DockStyle.Fill,
                    AutoEllipsis = true,
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = Color.Transparent,
                    Padding = new Padding(0)
                };
                _header.Controls.Add(_titleLabel, 0, 0);
            }
            else _titleLabel.Text = value;
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Subtitle
    {
        get => _subtitleLabel?.Text ?? "";
        set
        {
            if (_subtitleLabel == null)
            {
                _subtitleLabel = new Label
                {
                    Text = value,
                    Font = Theme.CaptionS,
                    ForeColor = Theme.TextMuted,
                    Dock = DockStyle.Fill,
                    AutoEllipsis = true,
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = Color.Transparent,
                    Padding = new Padding(0)
                };
                _header.Controls.Add(_subtitleLabel, 0, 1);
            }
            else _subtitleLabel.Text = value;
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Control? HeaderAction
    {
        get => _headerAction;
        set
        {
            if (_headerAction != null) _header.Controls.Remove(_headerAction);
            _headerAction = value;
            if (value != null)
            {
                value.Dock = DockStyle.Right;
                value.Margin = new Padding(0, 0, Theme.Space4, 0);
                _header.Controls.Add(value, 1, 0);
                _header.SetRowSpan(value, 2);
            }
        }
    }

    public Panel ContentPanel => _content;
    public Panel FooterPanel => _footer;
    public Panel HeaderPanel => _header;

    public void SetContent(Control control)
    {
        _content.Controls.Clear();
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0);
        _content.Controls.Add(control);
    }

    public void AddFooterControl(Control control)
    {
        control.Dock = DockStyle.Right;
        control.Margin = new Padding(Theme.Space2, 0, 0, 0);
        _footer.Controls.Add(control);
    }
}