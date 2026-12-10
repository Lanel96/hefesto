using System.ComponentModel;
using System.Drawing.Drawing2D;
using Hefesto.Gui.Design;

namespace Hefesto.Gui.Design;

/// <summary>
/// Botón moderno construido sobre <see cref="Control"/> (no Button) para tener
/// control TOTAL del pintado. Heredar de Button hacía que el pintado base de
/// WinForms ensuciara el resultado (fondos grises, restos de texto vecino).
/// Implementa IButtonControl para que Form.AcceptButton siga funcionando.
/// </summary>
[ToolboxItem(true)]
public class ModernButton : Control, IButtonControl
{
    // ===== PROPIEDADES DE DISEÑO =====
    private ButtonVariant _variant = ButtonVariant.Primary;
    private int _cornerRadius = Theme.RadiusM;
    private bool _useThemeColors = true;
    private Image? _icon;
    private ContentAlignment _imageAlign = ContentAlignment.MiddleLeft;
    private int _iconTextGap = 8;

    [Category("Design"), DefaultValue(ButtonVariant.Primary)]
    public ButtonVariant Variant
    {
        get => _variant;
        set { _variant = value; Invalidate(); }
    }

    [Category("Design"), DefaultValue(typeof(int), "8")]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = Math.Max(0, value); Invalidate(); }
    }

    [Category("Design"), DefaultValue(true)]
    public bool UseThemeColors
    {
        get => _useThemeColors;
        set { _useThemeColors = value; Invalidate(); }
    }

    [Category("Design"), DefaultValue(null)]
    public Image? Icon
    {
        get => _icon;
        set { _icon = value; Invalidate(); }
    }

    [Category("Design"), DefaultValue(ContentAlignment.MiddleLeft)]
    public new ContentAlignment ImageAlign
    {
        get => _imageAlign;
        set { _imageAlign = value; Invalidate(); }
    }

    [Category("Design"), DefaultValue(8)]
    public int IconTextGap
    {
        get => _iconTextGap;
        set { _iconTextGap = Math.Max(0, value); Invalidate(); }
    }

    private ContentAlignment _textAlign = ContentAlignment.MiddleCenter;

    [Category("Appearance"), DefaultValue(ContentAlignment.MiddleCenter)]
    public new ContentAlignment TextAlign
    {
        get => _textAlign;
        set { _textAlign = value; Invalidate(); }
    }

    [Category("Appearance"), DefaultValue("")]
    public string ToolTipText { get; set; } = "";

    /// <summary>
    /// Apariencia de elemento seleccionado (p. ej. navegación activa):
    /// fondo claro con texto del color primario. Ignora los tokens de variante.
    /// </summary>
    [Category("Appearance"), DefaultValue(false)]
    public bool SelectedAppearance { get; set; }

    // ===== IButtonControl =====
    [Category("Behavior"), DefaultValue(DialogResult.None)]
    public DialogResult DialogResult { get; set; } = DialogResult.None;

    public void NotifyDefault(bool value) { } // Dibujamos el anillo de foco nosotros

    public void PerformClick() => OnClick(EventArgs.Empty);

    // ===== EVENTO CLICK propio =====
    public new event EventHandler? Click;

    // ===== ESTADOS INTERNOS =====
    private ButtonState _currentState = ButtonState.Default;
    private bool _spacePressed = false;

    // ===== CONSTRUCTOR =====
    public ModernButton()
    {
        // IMPORTANTE: SupportsTransparentBackColor debe activarse ANTES de
        // asignar un BackColor transparente, o WinForms lanza ArgumentException.
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);

        DoubleBuffered = true;

        // Configuración base
        BackColor = Color.Transparent;
        ForeColor = Color.White;
        Font = Theme.ButtonM;
        Cursor = Cursors.Hand;
        AutoSize = false;
        Size = new Size(140, 40);
        MinimumSize = new Size(80, 36);
        Padding = new Padding(16, 8, 16, 8);
        Margin = new Padding(4);
        TabStop = true;

        Theme.ThemeChanged += OnThemeChanged;
        HandleDestroyed += (s, e) => Theme.ThemeChanged -= OnThemeChanged;

        Invalidate();
    }

    // ===== TEMA =====
    private void OnThemeChanged()
    {
        if (!IsHandleCreated || IsDisposed) return;
        try { BeginInvoke(Invalidate); } catch { }
    }

    private void SetState(ButtonState state)
    {
        if (_currentState == state) return;
        _currentState = state;
        Invalidate();
    }

    // ===== COLORES =====
    private (Color Back, Color Fore, Color Border) GetColors()
    {
        if (SelectedAppearance)
        {
            // Elemento de navegación activo: superficie clara + texto primario
            var back = _currentState switch
            {
                ButtonState.Hover => Theme.SurfaceHover,
                ButtonState.Pressed => Theme.SurfacePressed,
                _ => Theme.Surface
            };
            return (back, Theme.Primary, Theme.Primary);
        }

        if (_useThemeColors)
        {
            var c = Theme.GetButtonColors(_variant, _currentState);
            return (c.Back, c.Fore, c.Border);
        }
        return (BackColor, ForeColor, Theme.SurfaceBorder);
    }

    /// <summary>
    /// Color de fondo efectivo: resuelve la transparencia buscando hacia arriba
    /// el primer ancestro con color opaco. Evita el "gris fantasma".
    /// </summary>
    private Color ResolveEffectiveBackground(Color requested)
    {
        if (requested.A == 255) return requested;

        Control? p = Parent;
        while (p != null)
        {
            if (p.BackColor.A == 255) return p.BackColor;
            p = p.Parent;
        }
        return Theme.Surface;
    }

    // ===== PINTADO (control total) =====
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        // NO llamamos a base: pintamos todo explícitamente en OnPaint.
        // Esto elimina restos de texto/gráfico del control vecino.
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var full = ClientRectangle;
        var (backColor, foreColor, borderColor) = GetColors();

        // Variantes Ghost/Outline: fondo transparente salvo hover/pressed
        if (_variant == ButtonVariant.Ghost || _variant == ButtonVariant.Outline)
        {
            backColor = _currentState switch
            {
                ButtonState.Hover => _useThemeColors ? Theme.SurfaceHover : Color.Transparent,
                ButtonState.Pressed => _useThemeColors ? Theme.SurfacePressed : Color.Transparent,
                _ => Color.Transparent
            };
        }

        // 1) Limpiar TODA el área con el fondo efectivo (nunca queda pixel residual)
        Color effective = ResolveEffectiveBackground(backColor);
        using (var clearBrush = new SolidBrush(effective))
        {
            g.FillRectangle(clearBrush, full);
        }

        // 2) Pintar la forma del botón
        var shape = new Rectangle(0, 0, full.Width - 1, full.Height - 1);
        if (backColor.A > 0 && _cornerRadius == 0)
        {
            using var brush = new SolidBrush(backColor);
            g.FillRectangle(brush, shape);
        }
        else if (backColor.A > 0)
        {
            using var path = Theme.CreateRoundedRectPath(shape, Math.Min(_cornerRadius, Math.Min(shape.Width, shape.Height) / 2));
            using var brush = new SolidBrush(backColor);
            g.FillPath(brush, path);
        }

        // 3) Borde (Outline siempre; sólidos solo si se pide)
        bool drawBorder = _variant == ButtonVariant.Outline ||
                          (_useThemeColors && _variant is not (ButtonVariant.Ghost or ButtonVariant.Outline) && _currentState == ButtonState.Focused);
        if (drawBorder && borderColor.A > 0)
        {
            int bw = _variant == ButtonVariant.Outline ? 2 : 1;
            var borderPath = Theme.CreateRoundedRectPath(shape, Math.Min(_cornerRadius, Math.Min(shape.Width, shape.Height) / 2));
            using var pen = new Pen(borderColor, bw) { Alignment = PenAlignment.Inset };
            g.DrawPath(pen, borderPath);
        }

        // 4) Anillo de foco (accesibilidad)
        if (Focused && Enabled)
        {
            var ring = new Rectangle(-1, -1, full.Width + 2, full.Height + 2);
            var ringPath = Theme.CreateRoundedRectPath(ring, _cornerRadius + 2);
            using var pen = new Pen(Theme.FocusRing, 2);
            g.DrawPath(pen, ringPath);
        }

        // 5) Contenido (texto + icono)
        DrawContent(g, full, foreColor);
    }

    private void DrawContent(Graphics g, Rectangle rect, Color foreColor)
    {
        string text = Text ?? "";
        Image? icon = _icon;

        if (string.IsNullOrEmpty(text) && icon == null) return;

        Color fore = Enabled ? foreColor : Theme.TextDisabled;

        // Medir texto y icono
        SizeF textSize = g.MeasureString(text, Font, rect.Width);
        int textW = (int)Math.Ceiling(textSize.Width);
        int textH = (int)Math.Ceiling(textSize.Height);
        Size iconSize = icon?.Size ?? Size.Empty;
        int gap = icon != null ? _iconTextGap : 0;

        int contentW = textW + iconSize.Width + gap;
        int contentH = Math.Max(textH, iconSize.Height);

        // Posición horizontal del bloque de contenido según TextAlign
        int baseX;
        switch (_textAlign)
        {
            case ContentAlignment.MiddleRight:
            case ContentAlignment.TopRight:
            case ContentAlignment.BottomRight:
                baseX = rect.Right - Padding.Right - contentW;
                break;
            case ContentAlignment.MiddleLeft:
            case ContentAlignment.TopLeft:
            case ContentAlignment.BottomLeft:
                baseX = rect.X + Padding.Left;
                break;
            default:
                // MiddleCenter / TopCenter / BottomCenter → centrado
                baseX = rect.X + (rect.Width - contentW) / 2;
                break;
        }

        int contentY = rect.Y + (rect.Height - contentH) / 2;

        // ¿El icono va a la derecha del texto?
        bool iconRight = _imageAlign is ContentAlignment.MiddleRight or ContentAlignment.TopRight or ContentAlignment.BottomRight;

        int textX = baseX;
        int iconX = baseX;

        if (icon != null)
        {
            if (iconRight)
            {
                textX = baseX;
                iconX = baseX + textW + gap;
            }
            else
            {
                iconX = baseX;
                textX = baseX + iconSize.Width + gap;
            }
        }

        // Dibujar icono
        if (icon != null)
        {
            int iconY = contentY + (contentH - iconSize.Height) / 2;
            var iconRect = new Rectangle(iconX, iconY, iconSize.Width, iconSize.Height);

            if (Enabled)
            {
                g.DrawImage(icon, iconRect);
            }
            else
            {
                using var attrs = new System.Drawing.Imaging.ImageAttributes();
                var cm = new System.Drawing.Imaging.ColorMatrix { Matrix33 = 0.45f };
                attrs.SetColorMatrix(cm);
                g.DrawImage(icon, iconRect, 0, 0, iconSize.Width, iconSize.Height, GraphicsUnit.Pixel, attrs);
            }
        }

        // Dibujar texto
        int textY = contentY + (contentH - textH) / 2;
        var textRect = new Rectangle(textX, textY, textW + 2, textH + 2);

        TextRenderer.DrawText(g, text, Font, textRect, fore,
            TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
    }

    // ===== INTERACCIÓN =====
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        SetState(ButtonState.Hover);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        SetState(Enabled ? ButtonState.Default : ButtonState.Disabled);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && Enabled)
        {
            Focus();
            SetState(ButtonState.Pressed);
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left || !Enabled) return;

        // Solo dispara click si el mouse sigue dentro
        if (ClientRectangle.Contains(PointToClient(MousePosition)))
        {
            SetState(ButtonState.Hover);
        }
        else
        {
            SetState(ButtonState.Default);
        }
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        if (!Enabled) return;

        // Feedback visual breve
        SetState(ButtonState.Pressed);
        Invalidate();
        Click?.Invoke(this, e);

        // Propagar DialogResult si aplica
        var form = FindForm();
        if (DialogResult != DialogResult.None && form != null)
        {
            form.DialogResult = DialogResult;
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled) return;

        if (e.KeyCode == Keys.Space)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            _spacePressed = true;
            SetState(ButtonState.Pressed);
        }
        else if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            OnClick(EventArgs.Empty);
        }
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        if (e.KeyCode == Keys.Space && _spacePressed)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            _spacePressed = false;
            if (Enabled) OnClick(EventArgs.Empty);
            SetState(ButtonState.Hover);
        }
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        SetState(Enabled ? ButtonState.Default : ButtonState.Disabled);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        Invalidate();
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }

    // ===== TAMAÑO PREFERIDO =====
    public override Size GetPreferredSize(Size proposedSize)
    {
        using var g = CreateGraphics();
        SizeF textSize = g.MeasureString(Text ?? "", Font);
        Size iconSize = _icon?.Size ?? Size.Empty;

        int width = (int)Math.Ceiling(textSize.Width) + Padding.Horizontal;
        if (_icon != null) width += iconSize.Width + _iconTextGap;
        int height = Math.Max((int)Math.Ceiling(textSize.Height), iconSize.Height) + Padding.Vertical;

        return new Size(Math.Max(width, MinimumSize.Width), Math.Max(height, MinimumSize.Height));
    }
}