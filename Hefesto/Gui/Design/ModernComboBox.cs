using System.ComponentModel;
using System.Drawing.Drawing2D;
using Hefesto.Gui.Design;

namespace Hefesto.Gui.Design;

/// <summary>
/// ComboBox moderno con tema, dibujado a medida (OwnerDraw), y soporte para íconos.
/// </summary>
[ToolboxItem(true)]
public class ModernComboBox : ComboBox
{
    // ===== PROPIEDADES =====
    private int _cornerRadius = Theme.RadiusM;
    private bool _showIcon = false;
    private Image? _dropdownIcon;
    private string _placeholder = "";

    [Category("Design"), DefaultValue(typeof(int), "8")]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = Math.Max(0, value); Invalidate(); }
    }

    [Category("Design"), DefaultValue(false)]
    public bool ShowCustomIcon
    {
        get => _showIcon;
        set { _showIcon = value; Invalidate(); }
    }

    [Category("Design"), DefaultValue(null)]
    public Image? DropdownIcon
    {
        get => _dropdownIcon;
        set { _dropdownIcon = value; Invalidate(); }
    }

    [Category("Appearance"), DefaultValue("")]
    public string Placeholder
    {
        get => _placeholder;
        set { _placeholder = value ?? ""; Invalidate(); }
    }

    [Category("Appearance"), DefaultValue("")]
    public string Label { get; set; } = "";

    // ===== ESTADO =====
    private bool _isFocused = false;
    private bool _isHovered = false;
    private bool _isDroppedDown = false;

    // ===== CONSTRUCTOR =====
    public ModernComboBox()
    {
        // Configuración base
        DrawMode = DrawMode.OwnerDrawVariable;
        DropDownStyle = ComboBoxStyle.DropDownList;
        FlatStyle = FlatStyle.Flat;
        BackColor = Theme.InputBackground;
        Font = Theme.BodyM;
        MinimumSize = new Size(200, 40);
        Size = new Size(280, 40);
        ItemHeight = 36;
        DropDownHeight = 200;
        IntegralHeight = false;

        // Doble buffer
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        // Eventos
        DropDown += (s, e) => { _isDroppedDown = true; Invalidate(); };
        DropDownClosed += (s, e) => { _isDroppedDown = false; Invalidate(); };
        Enter += (s, e) => { _isFocused = true; Invalidate(); };
        Leave += (s, e) => { _isFocused = false; Invalidate(); };
        MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
        MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };

        Theme.ThemeChanged += OnThemeChanged;
        HandleDestroyed += (s, e) => Theme.ThemeChanged -= OnThemeChanged;

        ApplyTheme();
    }

    private void OnThemeChanged()
    {
        if (!IsHandleCreated || IsDisposed) return;
        try { BeginInvoke(() => ApplyTheme()); } catch { }
    }

    private void ApplyTheme()
    {
        ForeColor = Theme.TextPrimary;
        Font = Theme.BodyM;
        Invalidate();
    }

    // ===== MEDIDA DE ITEMS =====
    protected override void OnMeasureItem(MeasureItemEventArgs e)
    {
        base.OnMeasureItem(e);
        if (e.Index >= 0)
        {
            e.ItemHeight = 36;
        }
    }

    // ===== DIBUJO DE ITEMS (DROPDOWN) =====
    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0) return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var rect = e.Bounds;
        bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        bool focused = (e.State & DrawItemState.Focus) == DrawItemState.Focus;

        // Fondo
        Color backColor = selected ? Theme.Primary : Theme.Surface;
        Color foreColor = selected ? Theme.PrimaryForeground : Theme.TextPrimary;

        using (var brush = new SolidBrush(backColor))
        {
            g.FillRectangle(brush, rect);
        }

        // Texto
        string text = GetItemText(Items[e.Index]);
        using var textBrush = new SolidBrush(foreColor);
        using var sf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        g.DrawString(text, Font, textBrush, new RectangleF(rect.X + 12, rect.Y, rect.Width - 24, rect.Height), sf);

        // Línea separadora sutil
        if (e.Index < Items.Count - 1)
        {
            using var pen = new Pen(Theme.GridGridLines, 1);
            g.DrawLine(pen, rect.X + 12, rect.Bottom - 1, rect.Right - 12, rect.Bottom - 1);
        }

        e.DrawFocusRectangle();
    }

    // ===== DIBUJO DEL CONTROL PRINCIPAL =====
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var rect = ClientRectangle;
        rect.Inflate(-1, -1);

        // Colores según estado
        Color borderColor, backColor, foreColor;

        if (!Enabled)
        {
            borderColor = Theme.SurfaceBorder;
            backColor = Theme.Surface;
            foreColor = Theme.TextDisabled;
        }
        else if (_isFocused || _isDroppedDown)
        {
            borderColor = Theme.InputBorderFocus;
            backColor = Theme.InputBackground;
            foreColor = Theme.TextPrimary;
        }
        else if (_isHovered)
        {
            borderColor = Theme.SurfaceBorderFocus;
            backColor = Theme.InputBackground;
            foreColor = Theme.TextPrimary;
        }
        else
        {
            borderColor = Theme.InputBorder;
            backColor = Theme.InputBackground;
            foreColor = Theme.TextPrimary;
        }

        // Fondo redondeado
        using (var path = Theme.CreateRoundedRectPath(rect, _cornerRadius))
        {
            using var brush = new SolidBrush(backColor);
            g.FillPath(brush, path);

            using var pen = new Pen(borderColor, _isFocused ? 2 : 1);
            pen.Alignment = PenAlignment.Inset;
            g.DrawPath(pen, path);
        }

        // Anillo de foco
        if (_isFocused && Enabled)
        {
            using var focusPath = Theme.CreateRoundedRectPath(new Rectangle(rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4), _cornerRadius + 2);
            using var focusPen = new Pen(Color.FromArgb(60, Theme.FocusRing), 2);
            g.DrawPath(focusPen, focusPath);
        }

        // Texto seleccionado o placeholder
        string displayText = SelectedItem != null ? GetItemText(SelectedItem) : _placeholder;
        Color textColor = SelectedItem != null ? foreColor : Theme.InputPlaceholder;

        // Área de texto (dejar espacio para flecha)
        int arrowSize = 24;
        var textRect = new Rectangle(rect.X + 12, rect.Y, rect.Width - 12 - arrowSize - 8, rect.Height);

        using (var textBrush = new SolidBrush(textColor))
        using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
        {
            g.DrawString(displayText, Font, textBrush, textRect, sf);
        }

        // Flecha dropdown
        DrawDropdownArrow(g, rect, foreColor);
    }

    private void DrawDropdownArrow(Graphics g, Rectangle rect, Color color)
    {
        int size = 10;
        int cx = rect.Right - 20;
        int cy = rect.Y + rect.Height / 2;

        var points = new[]
        {
            new Point(cx - size / 2, cy - size / 4),
            new Point(cx + size / 2, cy - size / 4),
            new Point(cx, cy + size / 3)
        };

        using var brush = new SolidBrush(Enabled ? color : Theme.TextDisabled);
        g.FillPolygon(brush, points);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        ItemHeight = Math.Max(36, Font.Height + 16);
        Invalidate();
    }
}