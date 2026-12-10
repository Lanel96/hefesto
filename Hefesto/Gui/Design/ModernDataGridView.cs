using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Hefesto.Gui.Design;

namespace Hefesto.Gui.Design;

/// <summary>
/// DataGridView moderno con tema, hover rows, selección mejorada, y renderizado personalizado.
/// </summary>
[ToolboxItem(true)]
public class ModernDataGridView : DataGridView
{
    // ===== PROPIEDADES =====
    private bool _showRowHover = true;
    private bool _showRowStripes = true;
    private int _rowHeight = 38;
    private int _headerHeight = 40;
    private bool _enableSmoothScroll = true;

    [Category("Design"), DefaultValue(true)]
    public bool ShowRowHover
    {
        get => _showRowHover;
        set { _showRowHover = value; Invalidate(); }
    }

    [Category("Design"), DefaultValue(true)]
    public bool ShowRowStripes
    {
        get => _showRowStripes;
        set { _showRowStripes = value; Invalidate(); }
    }

    [Category("Design"), DefaultValue(38)]
    public int RowHeight
    {
        get => _rowHeight;
        set { _rowHeight = Math.Max(24, value); RowTemplate.Height = _rowHeight; Invalidate(); }
    }

    [Category("Design"), DefaultValue(40)]
    public int HeaderHeight
    {
        get => _headerHeight;
        set { _headerHeight = Math.Max(28, value); ColumnHeadersHeight = _headerHeight; ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing; Invalidate(); }
    }

    [Category("Design"), DefaultValue(true)]
    public bool EnableSmoothScroll
    {
        get => _enableSmoothScroll;
        set { _enableSmoothScroll = value; }
    }

    // ===== ESTADO INTERNO =====
    private int _hoveredRowIndex = -1;
    private readonly System.Windows.Forms.Timer _scrollTimer = new() { Interval = 16 };

    // ===== CONSTRUCTOR =====
    public ModernDataGridView()
    {
        // Configuración base moderna
        EnableHeadersVisualStyles = false;
        BorderStyle = BorderStyle.None;
        GridColor = Theme.GridGridLines;
        BackgroundColor = Theme.GridRowBackground;
        RowHeadersVisible = false;
        AllowUserToAddRows = false;
        AllowUserToResizeRows = false;
        AllowUserToOrderColumns = true;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        MultiSelect = false;
        ReadOnly = true;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        ScrollBars = ScrollBars.Both;

        // Tamaños
        RowTemplate.Height = _rowHeight;
        ColumnHeadersHeight = _headerHeight;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        // Doble buffer
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;

        // Eventos
        CellMouseEnter += (s, e) => { if (e.RowIndex >= 0 && _showRowHover) { _hoveredRowIndex = e.RowIndex; InvalidateRow(e.RowIndex); } };
        CellMouseLeave += (s, e) => { if (e.RowIndex >= 0 && _showRowHover) { _hoveredRowIndex = -1; InvalidateRow(e.RowIndex); } };
        MouseLeave += (s, e) => { _hoveredRowIndex = -1; };
        Scroll += (s, e) => _hoveredRowIndex = -1;
        RowPrePaint += OnRowPrePaint;
        RowPostPaint += OnRowPostPaint;
        CellPainting += OnCellPainting;
        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle();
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
        // Colores base
        BackgroundColor = Theme.GridRowBackground;
        GridColor = Theme.GridGridLines;
        BorderStyle = BorderStyle.None;

        // Encabezados
        EnableHeadersVisualStyles = false;
        ColumnHeadersDefaultCellStyle.BackColor = Theme.GridHeaderBackground;
        ColumnHeadersDefaultCellStyle.ForeColor = Theme.GridHeaderForeground;
        ColumnHeadersDefaultCellStyle.Font = Theme.LabelM;
        ColumnHeadersDefaultCellStyle.Padding = new Padding(Theme.Space3, Theme.Space1, Theme.Space3, Theme.Space1);
        ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        ColumnHeadersHeight = _headerHeight;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        // Filas
        DefaultCellStyle.BackColor = Theme.GridRowBackground;
        DefaultCellStyle.ForeColor = Theme.TextPrimary;
        DefaultCellStyle.Font = Theme.BodyM;
        DefaultCellStyle.SelectionBackColor = Theme.GridRowSelected;
        DefaultCellStyle.SelectionForeColor = Theme.GridRowSelectedForeground;
        DefaultCellStyle.Padding = new Padding(Theme.Space3, Theme.Space1, Theme.Space3, Theme.Space1);
        DefaultCellStyle.WrapMode = DataGridViewTriState.False;

        AlternatingRowsDefaultCellStyle.BackColor = _showRowStripes ? Theme.GridRowAlternating : Theme.GridRowBackground;
        AlternatingRowsDefaultCellStyle.ForeColor = Theme.TextPrimary;
        AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.GridRowSelected;
        AlternatingRowsDefaultCellStyle.SelectionForeColor = Theme.GridRowSelectedForeground;

        // Scrollbars (WinForms no permite estilizar fácilmente, pero al menos colores)
        // Se requiere owner-draw o librería externa para scrollbars custom completos

        Invalidate();
    }

    // ===== RENDERIZADO PERSONALIZADO DE FILAS =====
    private void OnRowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = Rows[e.RowIndex];
        bool isSelected = row.Selected;
        bool isHovered = _showRowHover && e.RowIndex == _hoveredRowIndex && !isSelected;

        if (isSelected) return; // Dejar que el paint por defecto maneje selección

        // Color de fondo personalizado para hover y stripes
        Color backColor;
        if (isHovered)
        {
            backColor = Theme.GridRowHover;
        }
        else if (_showRowStripes && e.RowIndex % 2 == 1)
        {
            backColor = Theme.GridRowAlternating;
        }
        else
        {
            backColor = Theme.GridRowBackground;
        }

        // Aplicar a todas las celdas de la fila
        using var brush = new SolidBrush(backColor);
        var rowBounds = GetRowDisplayRectangle(e.RowIndex, false);
        e.Graphics.FillRectangle(brush, rowBounds);

        // Línea divisoria inferior sutil
        using var pen = new Pen(Theme.GridGridLines, 1);
        e.Graphics.DrawLine(pen, rowBounds.Left, rowBounds.Bottom - 1, rowBounds.Right, rowBounds.Bottom - 1);

        e.Handled = true;
    }

    private void OnRowPostPaint(object? sender, DataGridViewRowPostPaintEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = Rows[e.RowIndex];
        if (!row.Selected) return;

        // Dibujar indicador de selección a la izquierda (barra vertical)
        var rowBounds = GetRowDisplayRectangle(e.RowIndex, false);
        using var brush = new SolidBrush(Theme.Primary);
        int indicatorWidth = 4;
        e.Graphics.FillRectangle(brush, rowBounds.Left, rowBounds.Top, indicatorWidth, rowBounds.Height);
    }

    private void OnCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0) return; // Solo encabezados y filas de datos

        // Evitar paint por defecto para celdas seleccionadas (lo manejamos en RowPrePaint/PostPaint)
        if (Rows[e.RowIndex].Selected)
        {
            e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Background);
            e.Handled = true;
            return;
        }

        // Para celdas no seleccionadas, paint normal pero con nuestro fondo
        if (e.PaintParts.HasFlag(DataGridViewPaintParts.Background))
        {
            bool isHovered = _showRowHover && e.RowIndex == _hoveredRowIndex;
            Color backColor = isHovered ? Theme.GridRowHover :
                              (_showRowStripes && e.RowIndex % 2 == 1) ? Theme.GridRowAlternating :
                              Theme.GridRowBackground;

            using var brush = new SolidBrush(backColor);
            e.Graphics.FillRectangle(brush, e.CellBounds);
            e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Background);
            e.Handled = true;
        }
    }

    // ===== HELPERS =====
    public void SetColumnWidths(params (string ColumnName, int Width, DataGridViewContentAlignment? Alignment, string? Format)[] columns)
    {
        foreach (var (name, width, alignment, format) in columns)
        {
            if (Columns[name] is DataGridViewColumn col)
            {
                col.Width = width;
                col.MinimumWidth = width;
                col.FillWeight = 0; // Fixed width
                if (alignment.HasValue) col.DefaultCellStyle.Alignment = alignment.Value;
                if (format != null) col.DefaultCellStyle.Format = format;
            }
        }
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
    }

    public void SetColumnFillWeights(params (string ColumnName, float Weight, int? MinWidth, DataGridViewContentAlignment? Alignment, string? Format)[] columns)
    {
        foreach (var (name, weight, minWidth, alignment, format) in columns)
        {
            if (Columns[name] is DataGridViewColumn col)
            {
                col.FillWeight = weight;
                if (minWidth.HasValue) col.MinimumWidth = minWidth.Value;
                if (alignment.HasValue) col.DefaultCellStyle.Alignment = alignment.Value;
                if (format != null) col.DefaultCellStyle.Format = format;
            }
        }
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    // Método para aplicar formato condicional a una columna (ej. estado de garantía)
    public void ApplyConditionalFormat(string columnName, Func<object?, (Color Back, Color Fore)> formatter)
    {
        if (Columns[columnName] is not DataGridViewColumn col) return;

        col.DefaultCellStyle.Format = "";
        CellFormatting -= ConditionalFormatHandler;
        CellFormatting += ConditionalFormatHandler;

        void ConditionalFormatHandler(object? s, DataGridViewCellFormattingEventArgs args)
        {
            if (args.ColumnIndex == col.Index && args.RowIndex >= 0)
            {
                var (back, fore) = formatter(args.Value);
                args.CellStyle.BackColor = back;
                args.CellStyle.ForeColor = fore;
                args.CellStyle.SelectionBackColor = back;
                args.CellStyle.SelectionForeColor = fore;
            }
        }
    }
}