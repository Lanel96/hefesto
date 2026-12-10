using System.Drawing;
using System.Windows.Forms;

namespace Hefesto.Gui.Design;

/// <summary>
/// Extensiones y helpers para aplicar el tema fácilmente a controles estándar.
/// </summary>
public static class ThemeExtensions
{
    /// <summary>
    /// Invoca una acción en el hilo del control de forma segura.
    /// No lanza si el control no tiene handle o está disposed (caso tests/setup).
    /// </summary>
    public static void SafeInvoke(this Control control, Action action)
    {
        if (control is null || control.IsDisposed) return;
        if (!control.IsHandleCreated)
        {
            try { action(); } catch { }
            return;
        }
        try { control.BeginInvoke(action); } catch { }
    }

    /// <summary>Aplica estilo moderno a un DataGridView estándar.</summary>
    public static void ApplyModernStyle(this DataGridView dgv, bool showStripes = true)
    {
        dgv.EnableHeadersVisualStyles = false;
        dgv.BorderStyle = BorderStyle.None;
        dgv.GridColor = Theme.GridGridLines;
        dgv.BackgroundColor = Theme.GridRowBackground;
        dgv.RowHeadersVisible = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.ReadOnly = true;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.ColumnHeadersHeight = 40;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgv.RowTemplate.Height = 38;

        // Encabezados
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Theme.GridHeaderBackground;
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Theme.GridHeaderForeground;
        dgv.ColumnHeadersDefaultCellStyle.Font = Theme.LabelM;
        dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 4, 12, 4);
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

        // Filas
        dgv.DefaultCellStyle.BackColor = Theme.GridRowBackground;
        dgv.DefaultCellStyle.ForeColor = Theme.TextPrimary;
        dgv.DefaultCellStyle.Font = Theme.BodyM;
        dgv.DefaultCellStyle.SelectionBackColor = Theme.GridRowSelected;
        dgv.DefaultCellStyle.SelectionForeColor = Theme.GridRowSelectedForeground;
        dgv.DefaultCellStyle.Padding = new Padding(12, 4, 12, 4);
        dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

        dgv.AlternatingRowsDefaultCellStyle.BackColor = showStripes ? Theme.GridRowAlternating : Theme.GridRowBackground;
        dgv.AlternatingRowsDefaultCellStyle.ForeColor = Theme.TextPrimary;
        dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.GridRowSelected;
        dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Theme.GridRowSelectedForeground;

        // Eventos para hover
        int hoveredRow = -1;
        dgv.CellMouseEnter += (s, e) => { if (e.RowIndex >= 0) { hoveredRow = e.RowIndex; dgv.InvalidateRow(e.RowIndex); } };
        dgv.CellMouseLeave += (s, e) => { if (e.RowIndex >= 0) { hoveredRow = -1; dgv.InvalidateRow(e.RowIndex); } };
        dgv.MouseLeave += (s, e) => hoveredRow = -1;

        dgv.RowPrePaint += (s, e) =>
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            if (row.Selected) return;

            Color backColor;
            if (e.RowIndex == hoveredRow)
                backColor = Theme.GridRowHover;
            else if (showStripes && e.RowIndex % 2 == 1)
                backColor = Theme.GridRowAlternating;
            else
                backColor = Theme.GridRowBackground;

            using var brush = new SolidBrush(backColor);
            var rowBounds = dgv.GetRowDisplayRectangle(e.RowIndex, false);
            e.Graphics.FillRectangle(brush, rowBounds);

            using var pen = new Pen(Theme.GridGridLines, 1);
            e.Graphics.DrawLine(pen, rowBounds.Left, rowBounds.Bottom - 1, rowBounds.Right, rowBounds.Bottom - 1);

            e.Handled = true;
        };

        dgv.RowPostPaint += (s, e) =>
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            if (!row.Selected) return;

            var rowBounds = dgv.GetRowDisplayRectangle(e.RowIndex, false);
            using var brush = new SolidBrush(Theme.Primary);
            e.Graphics.FillRectangle(brush, rowBounds.Left, rowBounds.Top, 4, rowBounds.Height);
        };

        Theme.ThemeChanged += () => dgv.SafeInvoke(() => dgv.ApplyModernStyle(showStripes));
    }

    /// <summary>Aplica estilo moderno a un Button estándar.</summary>
    public static void ApplyModernStyle(this Button btn, ButtonVariant variant = ButtonVariant.Primary)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
        btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
        btn.BackColor = Color.Transparent;
        btn.Cursor = Cursors.Hand;
        btn.Font = Theme.ButtonM;
        btn.AutoSize = false;

        var currentState = ButtonState.Default;

        void UpdateColors()
        {
            var colors = Theme.GetButtonColors(variant, currentState);
            btn.FlatAppearance.BorderColor = colors.Border;
            btn.ForeColor = colors.Fore;
            btn.Invalidate();
        }

        btn.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var rect = btn.ClientRectangle;
            rect.Inflate(-1, -1);

            var colors = Theme.GetButtonColors(variant, currentState);
            Color backColor = colors.Back;

            using var path = Theme.CreateRoundedRectPath(rect, Theme.RadiusM);
            using var brush = new SolidBrush(backColor);
            g.FillPath(brush, path);

            if (variant == ButtonVariant.Outline)
            {
                using var pen = new Pen(colors.Border, 2);
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;
                g.DrawPath(pen, path);
            }

            // Texto + icono (si hay)
            TextRenderer.DrawText(g, btn.Text, btn.Font, rect, colors.Fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        };

        btn.MouseEnter += (s, e) => { currentState = ButtonState.Hover; UpdateColors(); };
        btn.MouseLeave += (s, e) => { currentState = btn.Enabled ? ButtonState.Default : ButtonState.Disabled; UpdateColors(); };
        btn.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { currentState = ButtonState.Pressed; UpdateColors(); } };
        btn.MouseUp += (s, e) => { if (e.Button == MouseButtons.Left) { currentState = btn.ClientRectangle.Contains(btn.PointToClient(Cursor.Position)) ? ButtonState.Hover : ButtonState.Default; UpdateColors(); } };
        btn.EnabledChanged += (s, e) => { currentState = btn.Enabled ? ButtonState.Default : ButtonState.Disabled; UpdateColors(); };

        Theme.ThemeChanged += () => btn.SafeInvoke(UpdateColors);
        UpdateColors();
    }

    /// <summary>Aplica estilo moderno a un TextBox estándar.</summary>
    public static void ApplyModernStyle(this TextBox txt, string? placeholder = null)
    {
        txt.BorderStyle = BorderStyle.FixedSingle;
        txt.Font = Theme.BodyM;
        txt.BackColor = Theme.InputBackground;
        txt.ForeColor = Theme.TextPrimary;

        if (placeholder != null)
        {
            txt.PlaceholderText = placeholder;
        }

        txt.Enter += (s, e) => { txt.BackColor = Theme.InputBackground; };
        txt.Leave += (s, e) => { txt.BackColor = Theme.InputBackground; };

        Theme.ThemeChanged += () => txt.SafeInvoke(() =>
        {
            txt.BackColor = Theme.InputBackground;
            txt.ForeColor = Theme.TextPrimary;
        });
    }

    /// <summary>Aplica estilo moderno a un ComboBox estándar.</summary>
    public static void ApplyModernStyle(this ComboBox cmb)
    {
        cmb.FlatStyle = FlatStyle.Flat;
        cmb.BackColor = Theme.InputBackground;
        cmb.ForeColor = Theme.TextPrimary;
        cmb.Font = Theme.BodyM;
        cmb.DrawMode = DrawMode.OwnerDrawFixed;
        cmb.DropDownStyle = ComboBoxStyle.DropDownList;

        cmb.DrawItem += (s, e) =>
        {
            if (e.Index < 0) return;
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var rect = e.Bounds;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color backColor = selected ? Theme.Primary : Theme.Surface;
            Color foreColor = selected ? Theme.PrimaryForeground : Theme.TextPrimary;

            using var brush = new SolidBrush(backColor);
            g.FillRectangle(brush, rect);

            string text = cmb.GetItemText(cmb.Items[e.Index]);
            TextRenderer.DrawText(g, text, cmb.Font, rect, foreColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            e.DrawFocusRectangle();
        };

        Theme.ThemeChanged += () => cmb.SafeInvoke(() =>
        {
            cmb.BackColor = Theme.InputBackground;
            cmb.ForeColor = Theme.TextPrimary;
            cmb.Invalidate();
        });
    }

    /// <summary>Aplica estilo moderno a un Panel usado como card.</summary>
    public static void ApplyCardStyle(this Panel panel, bool showShadow = true)
    {
        panel.BackColor = Theme.CardBackground;
        panel.Padding = new Padding(Theme.Space4);
        panel.Margin = new Padding(Theme.Space2);

        panel.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var rect = panel.ClientRectangle;
            rect.Inflate(-1, -1);

            if (showShadow)
            {
                // Sombra simple
                for (int i = 1; i <= 4; i++)
                {
                    int alpha = 15 * (5 - i) / 4;
                    using var pen = new Pen(Color.FromArgb(alpha, Theme.CardShadow), 1);
                    var r = new Rectangle(rect.X + i, rect.Y + i, rect.Width - i * 2, rect.Height - i);
                    using var path = Theme.CreateRoundedRectPath(r, Theme.RadiusL);
                    g.DrawPath(pen, path);
                }
            }

            using var brush = new SolidBrush(Theme.CardBackground);
            using var path2 = Theme.CreateRoundedRectPath(rect, Theme.RadiusL);
            g.FillPath(brush, path2);

            using var pen2 = new Pen(Theme.CardBorder, 1);
            pen2.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;
            g.DrawPath(pen2, path2);
        };

        Theme.ThemeChanged += () => panel.SafeInvoke(() => panel.Invalidate());
    }

    /// <summary>Aplica estilo a un Form estándar.</summary>
    public static void ApplyModernStyle(this Form form)
    {
        form.BackColor = Theme.Background;
        form.ForeColor = Theme.TextPrimary;
        form.Font = Theme.BodyM;

        Theme.ThemeChanged += () => form.SafeInvoke(() =>
        {
            form.BackColor = Theme.Background;
            form.ForeColor = Theme.TextPrimary;
        });
    }

    /// <summary>Obtiene colores de estado para formateo condicional.</summary>
    public static (Color Back, Color Fore) GetStateColors(string state) => state switch
    {
        "EN GARANTÍA" => (Theme.StateSuccessBackground, Theme.StateSuccessForeground),
        "GARANTÍA VENCIDA" => (Theme.StateErrorBackground, Theme.StateErrorForeground),
        "VENCIDA" => (Theme.StateErrorBackground, Theme.StateErrorForeground),
        "Abierta" => (Theme.StateInfoBackground, Theme.StateInfoForeground),
        "En Proceso" => (Theme.StateWarningBackground, Theme.StateWarningForeground),
        "Finalizada" => (Theme.StateSuccessBackground, Theme.StateSuccessForeground),
        "Entregada" => (Theme.StateSuccessBackground, Theme.StateSuccessForeground),
        "Cancelada" => (Theme.StateErrorBackground, Theme.StateErrorForeground),
        _ => (Theme.Surface, Theme.TextPrimary)
    };
}