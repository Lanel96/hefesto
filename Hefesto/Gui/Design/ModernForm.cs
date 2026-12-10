using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using Hefesto.Gui.Design;

namespace Hefesto.Gui.Design;

/// <summary>
/// Form base moderno con soporte para:
/// - Esquinas redondeadas (Windows 11+)
/// - Tema oscuro/claro
/// - Barra de título personalizada operativa (minimizar / maximizar / cerrar)
/// - Mica backdrop
/// - Animación de entrada
/// </summary>
public class ModernForm : Form
{
    // ===== PROPIEDADES =====
    private bool _useCustomTitleBar = false;
    private bool _enableRoundedCorners = true;
    private bool _enableMicaBackdrop = false;
    private int _cornerRadius = 12;
    private bool _titleBarReady = false;

    protected Panel? _titleBar;
    protected Panel? _titleBarLeft = null;
    protected ModernButton? _btnClose;
    protected ModernButton? _btnMaximize;
    protected ModernButton? _btnMinimize;
    protected Label? _titleLabel;
    protected PictureBox? _iconBox;

    // Controles pendientes de agregar al title bar (se añaden antes de que exista)
    private readonly List<(Control Control, int Order)> _pendingTitleBarControls = new();

    /// <summary>Se dispara cuando la barra de título personalizada está lista.</summary>
    public event EventHandler? TitleBarReady;

    [Category("Design"), DefaultValue(false)]
    public bool UseCustomTitleBar
    {
        get => _useCustomTitleBar;
        set
        {
            if (_useCustomTitleBar == value) return;
            _useCustomTitleBar = value;
            if (IsHandleCreated) RecreateHandle();
        }
    }

    [Category("Design"), DefaultValue(true)]
    public bool EnableRoundedCorners
    {
        get => _enableRoundedCorners;
        set { _enableRoundedCorners = value; UpdateRoundedCorners(); }
    }

    [Category("Design"), DefaultValue(false)]
    public bool EnableMicaBackdrop
    {
        get => _enableMicaBackdrop;
        set { _enableMicaBackdrop = value; ApplyMicaBackdrop(); }
    }

    [Category("Design"), DefaultValue(12)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = Math.Max(0, value); UpdateRoundedCorners(); }
    }

    // ===== CONSTRUCTOR =====
    public ModernForm()
    {
        Font = Theme.BodyM;
        BackColor = Theme.Background;
        ForeColor = Theme.TextPrimary;
        MinimumSize = new Size(400, 300);
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        DoubleBuffered = true;

        ApplyTheme();

        Theme.ThemeChanged += OnThemeChanged;
        HandleCreated += OnHandleCreated;
        HandleDestroyed += (s, e) => Theme.ThemeChanged -= OnThemeChanged;
        Resize += (s, e) => UpdateRoundedCorners();
    }

    // ===== TEMA =====
    private void OnThemeChanged()
    {
        if (!IsHandleCreated || IsDisposed) return;
        try { BeginInvoke(() => ApplyTheme()); } catch { }
    }

    private void ApplyTheme()
    {
        BackColor = Theme.Background;
        ForeColor = Theme.TextPrimary;

        if (_titleBar != null)
        {
            _titleBar.BackColor = Theme.Surface;
            if (_titleLabel != null) _titleLabel.ForeColor = Theme.TextPrimary;
            if (_btnClose != null) _btnClose.Variant = ButtonVariant.Ghost;
            if (_btnMaximize != null) _btnMaximize.Variant = ButtonVariant.Ghost;
            if (_btnMinimize != null) _btnMinimize.Variant = ButtonVariant.Ghost;
        }

        Invalidate();
    }

    // ===== HANDLE & VENTANA NATIVA =====
    private void OnHandleCreated(object? sender, EventArgs e)
    {
        if (_useCustomTitleBar)
        {
            CreateCustomTitleBar();
            ApplyMicaBackdrop();
            UpdateRoundedCorners();
        }
        else
        {
            UpdateRoundedCorners();
            ApplyMicaBackdrop();
        }
    }

    // ===== BARRA DE TÍTULO PERSONALIZADA =====
    private void CreateCustomTitleBar()
    {
        if (_titleBar != null && _titleBarReady) return;

        FormBorderStyle = FormBorderStyle.None;
        Padding = new Padding(0);

        _titleBar = new Panel
        {
            Height = 48,
            Dock = DockStyle.Top,
            BackColor = Theme.Surface,
            Padding = new Padding(Theme.Space3, 0, Theme.Space1, 0)
        };

        // Línea inferior divisoria
        _titleBar.Paint += (s, e) =>
        {
            using var pen = new Pen(Theme.SurfaceBorder, 1);
            e.Graphics.DrawLine(pen, 0, _titleBar.Height - 1, _titleBar.Width, _titleBar.Height - 1);
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36));   // Icono
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));   // Título
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // Extras del usuario
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44));   // Minimizar
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44));   // Maximizar
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56));   // Cerrar

        // Icono
        _iconBox = new PictureBox
        {
            Size = new Size(22, 22),
            SizeMode = PictureBoxSizeMode.Zoom,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 13, 0, 13),
            BackColor = Color.Transparent
        };
        if (Icon != null) _iconBox.Image = Icon.ToBitmap();

        // Título
        _titleLabel = new Label
        {
            Text = Text,
            Font = Theme.HeadingXS,
            ForeColor = Theme.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
            AutoEllipsis = true,
            Padding = new Padding(Theme.Space2, 0, 0, 0)
        };

        // Botones de ventana (orden: min, max, close — close a la derecha)
        _btnMinimize = CreateWindowButton("─", () => WindowState = FormWindowState.Minimized);
        _btnMaximize = CreateWindowButton("□", ToggleMaximize);
        _btnClose = CreateWindowButton("✕", () => Close(), ButtonVariant.Ghost);
        // El botón cerrar se resalta en rojo al pasar el mouse
        _btnClose.MouseEnter += (s, e) => { _btnClose.Variant = ButtonVariant.Danger; };
        _btnClose.MouseLeave += (s, e) => { _btnClose.Variant = ButtonVariant.Ghost; };

        layout.Controls.Add(_iconBox, 0, 0);
        layout.Controls.Add(_titleLabel, 1, 0);
        // Columna 2 queda libre para extras del usuario
        layout.Controls.Add(new Panel { Dock = DockStyle.Fill, Width = 0, BackColor = Color.Transparent }, 2, 0);
        layout.Controls.Add(_btnMinimize, 3, 0);
        layout.Controls.Add(_btnMaximize, 4, 0);
        layout.Controls.Add(_btnClose, 5, 0);

        _titleBar.Controls.Add(layout);
        Controls.Add(_titleBar);
        Controls.SetChildIndex(_titleBar, 0);

        // Zona izquierda arrastrable (icono + título)
        _titleLabel.MouseDown += DragWindow;
        _iconBox.MouseDown += DragWindow;
        _titleBar.MouseDown += DragWindow;
        _titleBar.DoubleClick += (s, e) => ToggleMaximize();
        _titleLabel.DoubleClick += (s, e) => ToggleMaximize();

        // Agregar controles pendientes
        foreach (var (control, order) in _pendingTitleBarControls)
        {
            control.Dock = DockStyle.Right;
            layout.Controls.Add(control, 2, 0);
            layout.Controls.SetChildIndex(control, 0);
        }
        _pendingTitleBarControls.Clear();

        _titleBarReady = true;
        TitleBarReady?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Agrega un control a la barra de título (antes de los botones de ventana).
    /// Si la barra aún no existe, se encola y se agrega al crearse.
    /// </summary>
    public void AddTitleBarControl(Control control, int order = 0)
    {
        if (control == null) return;
        if (_titleBar != null && _titleBarReady)
        {
            control.Dock = DockStyle.Right;
            control.Margin = new Padding(0, 0, Theme.Space2, 0);
            _titleBar!.Controls[0].Controls.Add(control);
            _titleBar!.Controls[0].Controls.SetChildIndex(control, 0);
        }
        else
        {
            _pendingTitleBarControls.Add((control, order));
        }
    }

    private ModernButton CreateWindowButton(string text, Action onClick, ButtonVariant variant = ButtonVariant.Ghost)
    {
        var btn = new ModernButton
        {
            Text = text,
            Variant = variant,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(0),
            Font = new Font("Segoe UI", 11),
            CornerRadius = 0,
            TabStop = false
        };
        btn.Click += (s, e) => onClick();
        return btn;
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
    }

    private void ToggleMaximize()
    {
        WindowState = WindowState == FormWindowState.Maximized
            ? FormWindowState.Normal
            : FormWindowState.Maximized;
        if (_btnMaximize != null) _btnMaximize.Text = WindowState == FormWindowState.Maximized ? "❐" : "□";
        UpdateRoundedCorners();
    }

    // ===== ESQUINAS REDONDEADAS (DWM) =====
    private void UpdateRoundedCorners()
    {
        if (!_enableRoundedCorners || !IsHandleCreated) return;
        if (Environment.OSVersion.Version.Build < 22000) return;

        try
        {
            int preference = _cornerRadius > 8 ? 2 : 3;
            if (WindowState == FormWindowState.Maximized) preference = 0;
            DwmSetWindowAttribute(Handle, 33, ref preference, sizeof(int));
        }
        catch { }
    }

    // ===== MICA BACKDROP =====
    private void ApplyMicaBackdrop()
    {
        if (!_enableMicaBackdrop || !IsHandleCreated) return;
        if (Environment.OSVersion.Version.Build < 22621) return;

        try
        {
            int backdropType = Theme.IsDark ? 3 : 2;
            DwmSetWindowAttribute(Handle, 38, ref backdropType, sizeof(int));
        }
        catch { }
    }

    // ===== ANIMACIÓN DE ENTRADA =====
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        AnimateEntrance();
    }

    private void AnimateEntrance()
    {
        Opacity = 0;
        var timer = new System.Windows.Forms.Timer { Interval = 16 };
        float progress = 0f;
        timer.Tick += (s, e) =>
        {
            progress += 0.12f;
            Opacity = Math.Min(1f, progress * progress);
            if (Opacity >= 1f)
            {
                timer.Stop();
                timer.Dispose();
            }
        };
        timer.Start();
    }

    // ===== OVERRIDES =====
    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        if (_titleLabel != null) _titleLabel.Text = Text;
    }

    protected override void OnBackColorChanged(EventArgs e)
    {
        base.OnBackColorChanged(e);
        if (!_useCustomTitleBar) Invalidate();
    }

    // ===== PINVOKE =====
    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HT_CAPTION = 0x2;

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
}