using System.ComponentModel;
using System.Drawing.Drawing2D;
using Hefesto.Gui.Design;

namespace Hefesto.Gui.Design;

/// <summary>
/// Layout contenedor tipo "App Shell" moderno:
/// Sidebar de navegación (colapsable) + Área de contenido con Header + Page.
/// Reemplaza el TabControl horizontal por navegación vertical proporcional.
/// </summary>
[ToolboxItem(true)]
public class AppShellLayout : Panel
{
    // ===== CONSTANTES DE PROPORCIÓN =====
    public const int SidebarWidthExpanded = 220;
    public const int SidebarWidthCollapsed = 64;
    public const int HeaderHeight = 72;
    public const int ContentPadding = 24;

    // ===== COMPONENTES =====
    private readonly Panel _sidebar = new() { Dock = DockStyle.Left, Width = SidebarWidthExpanded, BackColor = Theme.Primary };
    private readonly Panel _sidebarInner = new() { Dock = DockStyle.Fill, BackColor = Color.Transparent };
    private readonly Panel _contentArea = new() { Dock = DockStyle.Fill, BackColor = Color.Transparent };
    private readonly Panel _pageHeader = new() { Dock = DockStyle.Top, Height = HeaderHeight, BackColor = Color.Transparent };
    private readonly Panel _pageContent = new() { Dock = DockStyle.Fill, BackColor = Color.Transparent };
    private readonly TableLayoutPanel _navTable = new()
    {
        Dock = DockStyle.Top,
        ColumnCount = 1,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        BackColor = Color.Transparent,
        Padding = new Padding(Theme.Space2, 0, Theme.Space2, 0),
        Margin = new Padding(0)
    };
    private readonly Label _brandLabel = new();

    // ===== ESTADO =====
    private bool _sidebarCollapsed = false;
    private readonly List<NavItem> _items = new();
    private int _selectedIndex = -1;
    private System.Windows.Forms.Timer? _animTimer;

    // ===== PROPIEDADES =====
    [Category("Design"), DefaultValue(false)]
    public bool SidebarCollapsed
    {
        get => _sidebarCollapsed;
        set { _sidebarCollapsed = value; UpdateSidebarWidth(); }
    }

    [Category("Design"), DefaultValue(true)]
    public bool ShowSidebar
    {
        get => _sidebar.Visible;
        set { _sidebar.Visible = value; }
    }

    // ===== EVENTOS =====
    public event EventHandler<int>? NavigationChanged;

    // ===== CONSTRUCTOR =====
    public AppShellLayout()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Padding = new Padding(0);
        Margin = new Padding(0);

        // Sidebar: Dock=Left con ancho animado; inner ocupa todo con Fill
        _sidebar.Width = SidebarWidthExpanded;
        _sidebar.Padding = new Padding(0);
        _sidebar.BackColor = Theme.Primary;

        // Brand
        var brandPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = Color.Transparent,
            Padding = new Padding(Theme.Space4, Theme.Space3, Theme.Space4, Theme.Space3)
        };
        _brandLabel.Text = "⚙  HEFESTO";
        _brandLabel.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        _brandLabel.ForeColor = Theme.PrimaryForeground;
        _brandLabel.AutoSize = true;
        _brandLabel.Dock = DockStyle.Fill;
        _brandLabel.TextAlign = ContentAlignment.MiddleLeft;
        brandPanel.Controls.Add(_brandLabel);

        // Nav (tabla: los botones se estiran al ancho disponible automáticamente)
        _navTable.RowStyles.Clear();
        _navTable.ColumnStyles.Clear();
        _navTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Botón colapsar
        var btnCollapse = new ModernButton
        {
            Text = "◀",
            Variant = ButtonVariant.Ghost,
            Dock = DockStyle.Bottom,
            Height = 40,
            Margin = new Padding(Theme.Space2, Theme.Space1, Theme.Space2, Theme.Space4),
            ToolTipText = "Colapsar menú"
        };
        btnCollapse.Click += (s, e) => SidebarCollapsed = !SidebarCollapsed;

        _sidebarInner.Controls.Add(_navTable);
        _sidebarInner.Controls.Add(brandPanel);
        _sidebarInner.Controls.Add(btnCollapse);
        _sidebar.Controls.Add(_sidebarInner);

        // Header + contenido
        _contentArea.Controls.Add(_pageContent);
        _contentArea.Controls.Add(_pageHeader);

        Controls.Add(_contentArea);
        Controls.Add(_sidebar);

        // Al cambiar tamaño, reajustar ancho de botones
        _navTable.Resize += (s, e) => FitNavButtons();
        _sidebarInner.Resize += (s, e) => FitNavButtons();

        Theme.ThemeChanged += () =>
        {
            if (!IsHandleCreated || IsDisposed) return;
            try
            {
                BeginInvoke(() =>
                {
                    _sidebar.BackColor = Theme.Primary;
                    _brandLabel.ForeColor = Theme.PrimaryForeground;
                });
            }
            catch { }
        };
    }

    // ===== API PÚBLICA =====

    /// <summary>Agrega un item de navegación con su página.</summary>
    public void AddNavItem(string text, string icon, Control page)
    {
        var item = new NavItem { Text = text, Icon = icon, Page = page, Index = _items.Count };

        var btn = new ModernButton
        {
            Text = _sidebarCollapsed ? icon : $"   {icon}    {text}",
            Variant = ButtonVariant.Ghost,
            Dock = DockStyle.Fill,
            Height = 46,
            Margin = new Padding(0, 1, 0, 1),
            Padding = new Padding(Theme.Space4, 8, Theme.Space4, 8),
            Font = new Font("Segoe UI", 9.5F),
            TabStop = false
        };
        btn.Click += (s, e) => SelectPage(item.Index);

        item.Button = btn;
        _items.Add(item);

        // Fila en la tabla (altura fija, ancho 100%)
        _navTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        _navTable.Controls.Add(btn, 0, _items.Count - 1);
        _navTable.RowCount = _items.Count;

        // Seleccionar el primero automáticamente
        if (_selectedIndex < 0) SelectPage(0);
    }

    /// <summary>Selecciona una página por índice.</summary>
    public void SelectPage(int index)
    {
        if (index < 0 || index >= _items.Count) return;
        _selectedIndex = index;

        for (int i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            if (item.Button != null)
            {
                item.Button.SelectedAppearance = i == index;
                item.Button.Variant = ButtonVariant.Ghost;
                item.Button.Invalidate();
            }
        }

        _pageContent.Controls.Clear();
        if (_items[index].Page != null)
        {
            _items[index].Page!.Dock = DockStyle.Fill;
            _pageContent.Controls.Add(_items[index].Page!);
        }

        UpdatePageHeader(_items[index]);
        NavigationChanged?.Invoke(this, index);
    }

    /// <summary>Acciones del header de una página.</summary>
    public void SetHeaderActions(int index, params Control[] actions)
    {
        if (index < 0 || index >= _items.Count) return;
        _items[index].HeaderActions.Clear();
        _items[index].HeaderActions.AddRange(actions);
        if (_selectedIndex == index) UpdatePageHeader(_items[index]);
    }

    /// <summary>Subtítulo del header.</summary>
    public void SetSubtitle(int index, string subtitle)
    {
        if (index < 0 || index >= _items.Count) return;
        _items[index].Subtitle = subtitle;
        if (_selectedIndex == index) UpdatePageHeader(_items[index]);
    }

    public Control? SelectedPage => _selectedIndex >= 0 && _selectedIndex < _items.Count ? _items[_selectedIndex].Page : null;
    public int SelectedIndex => _selectedIndex;
    public int GetSelectedIndex() => _selectedIndex;

    // ===== HEADER DE PÁGINA (layout explícito: título/subtítulo arriba, acciones a la derecha) =====
    private void UpdatePageHeader(NavItem item)
    {
        _pageHeader.Controls.Clear();

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        // Izquierda: título + subtítulo en filas separadas (sin solape)
        var titleBox = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };
        titleBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        titleBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

        var title = new Label
        {
            Text = item.Text,
            Font = Theme.HeadingL,
            ForeColor = Theme.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            BackColor = Color.Transparent
        };
        var subtitle = new Label
        {
            Text = item.Subtitle ?? "",
            Font = Theme.CaptionM,
            ForeColor = Theme.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            BackColor = Color.Transparent
        };

        titleBox.Controls.Add(title, 0, 0);
        titleBox.Controls.Add(subtitle, 0, 1);

        // Derecha: acciones alineadas a la derecha, sin desbordarse
        var actionsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };
        // Alineación vertical centrada dentro del header
        actionsPanel.Anchor = AnchorStyles.Right;

        foreach (var action in item.HeaderActions)
        {
            if (action == null) continue;
            action.Margin = new Padding(0, 0, Theme.Space2, 0);
            action.Anchor = AnchorStyles.Right;
            actionsPanel.Controls.Add(action);
        }

        root.Controls.Add(titleBox, 0, 0);
        root.Controls.Add(actionsPanel, 1, 0);
        _pageHeader.Controls.Add(root);
    }

    // ===== AJUSTE DE BOTONES AL ANCHO =====
    private void FitNavButtons()
    {
        // Con TableLayoutPanel los botones ya se estiran; solo actualizar texto
        foreach (var item in _items)
        {
            if (item.Button == null) continue;
            var txt = _sidebarCollapsed ? item.Icon : $"   {item.Icon}    {item.Text}";
            if (item.Button.Text != txt) item.Button.Text = txt;
        }

        // Brand: solo ícono cuando está colapsado
        var brand = _sidebarCollapsed ? "⚙" : "⚙  HEFESTO";
        if (_brandLabel.Text != brand) _brandLabel.Text = brand;
    }

    // ===== ANIMACIÓN SIDEBAR =====
    private void UpdateSidebarWidth()
    {
        int targetWidth = _sidebarCollapsed ? SidebarWidthCollapsed : SidebarWidthExpanded;

        _animTimer?.Stop();
        _animTimer?.Dispose();
        _animTimer = new System.Windows.Forms.Timer { Interval = 16 };
        int startWidth = _sidebar.Width;
        float progress = 0f;

        _animTimer.Tick += (s, e) =>
        {
            progress += 0.16f;
            if (progress >= 1f) { progress = 1f; _animTimer.Stop(); }
            float eased = 1f - (1f - progress) * (1f - progress);
            _sidebar.Width = (int)(startWidth + (targetWidth - startWidth) * eased);
            FitNavButtons();
        };
        _animTimer.Start();
        _sidebar.Invalidate();
    }
}

/// <summary>Modelo de item de navegación.</summary>
internal class NavItem
{
    public string Text { get; set; } = "";
    public string Icon { get; set; } = "";
    public string? Subtitle { get; set; }
    public Control? Page { get; set; }
    public int Index { get; set; }
    public ModernButton? Button { get; set; }
    public List<Control> HeaderActions { get; } = new();
}