using System.Windows.Forms;
using Hefesto.Core;
using Hefesto.Gui.Design;

namespace Hefesto.Gui;

public enum TipoConcepto { Servicio, Repuesto, Manual }

public class ConceptoOrden
{
    public TipoConcepto Tipo { get; set; }
    public string TipoStr => Tipo == TipoConcepto.Servicio ? "Servicio" : Tipo == TipoConcepto.Repuesto ? "Repuesto" : "Manual";
    public string TipoIcon => Tipo == TipoConcepto.Servicio ? "🔧" : Tipo == TipoConcepto.Repuesto ? "📦" : "✏️";
    public int? ServicioId { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
    public int Cantidad { get; set; } = 1;
    public int DiasGarantia { get; set; } = 0;
    public DateTime FechaInicio { get; set; } = DateTime.Now;
    public string GarantiaStr => DiasGarantia > 0 ? $"{DiasGarantia} días" : "—";
}

public class OrdenForm : ModernForm
{
    readonly ToolTip _toolTip = new();
    readonly ModernComboBox _cmbPlaca = new() { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Dock = DockStyle.Fill, Font = Theme.BodyM, CornerRadius = Theme.RadiusM };
    readonly ModernTextBox _txtCliente = new() { Label = "Cliente", Placeholder = "Cliente • Marca Modelo", ReadOnly = true };
    readonly ModernDataGridView _dgvConceptos = new();
    readonly Label _lblTotal = new() { Font = Theme.HeadingM, ForeColor = Theme.Success, AutoSize = true, TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill, Text = "Total: $0.00" };
    readonly ModernTextBox _txtObs = new() { Placeholder = "Observaciones de la orden (máx 200 caracteres)...", MaxLength = 200, Multiline = false };

    readonly List<ConceptoOrden> _conceptos = new();
    List<Servicio> _catalogoServicios = new();
    List<InventarioItem> _catalogoInventario = new();
    readonly Label _lblObsHint = new() { Text = "0/200", Dock = DockStyle.Bottom, Height = 18, Font = Theme.CaptionS, ForeColor = Theme.TextMuted, TextAlign = ContentAlignment.MiddleRight };

    public OrdenForm()
    {
        Text = "➕ Nueva Orden de Trabajo";
        StartPosition = FormStartPosition.CenterParent;
        Font = Theme.BodyM;
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        MinimumSize = new Size(1000, 720);
        ClientSize = new Size(1100, 780);
        UseCustomTitleBar = true;
        EnableRoundedCorners = true;
        EnableMicaBackdrop = true;
        Padding = new Padding(0);

        // Layout principal
        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(Theme.Space4),
            BackColor = Theme.Background
        };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));   // Vehicle selector
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));   // Toolbar
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // Grid
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));   // Total bar
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));   // Observaciones
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));   // Botones

        // ===== ROW 0: VEHICLE SELECTOR =====
        var pVehicle = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Padding = new Padding(Theme.Space3), Margin = new Padding(0, 0, 0, Theme.Space2) };
        pVehicle.Paint += (s, e) => { using var pen = new Pen(Theme.SurfaceBorder, 1); e.Graphics.DrawLine(pen, 0, pVehicle.Height - 1, pVehicle.Width, pVehicle.Height - 1); };

        var lblVehicle = new Label { Text = "VEHÍCULO", Dock = DockStyle.Top, Height = 22, Font = Theme.LabelS, ForeColor = Theme.TextMuted, Padding = new Padding(0, 0, 0, 4) };
        var tblVehicle = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Padding = new Padding(0), Margin = new Padding(0) };
        tblVehicle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        tblVehicle.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50));
        tblVehicle.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        tblVehicle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

        _cmbPlaca.Margin = new Padding(0, 0, Theme.Space2, 0);
        _cmbPlaca.SelectedIndexChanged += (s, e) => ActualizarCliente();

        var btnBuscarVeh = new ModernButton { Text = "🔍", Variant = ButtonVariant.Warning, Dock = DockStyle.Fill, Margin = new Padding(0, 0, Theme.Space2, 0), Font = new Font("Segoe UI", 11, FontStyle.Bold), Size = new Size(44, 44), ToolTipText = "Buscar vehículo (F2)" };
        btnBuscarVeh.Click += (s, e) => BuscarVehiculo();

        var btnNuevoVeh = new ModernButton { Text = "+ Nuevo", Variant = ButtonVariant.Primary, Dock = DockStyle.Fill, Margin = new Padding(0, 0, Theme.Space2, 0), Font = Theme.ButtonS, ToolTipText = "Registrar nuevo vehículo (F3)" };
        btnNuevoVeh.Click += (s, e) => { using var f = new VehiculoForm(null); if (f.ShowDialog() == DialogResult.OK) CargarVehiculos(); };

        _txtCliente.Dock = DockStyle.Fill;
        _txtCliente.Margin = new Padding(0);
        _txtCliente.Font = Theme.BodyM;
        _txtCliente.InnerTextBox.ReadOnly = true;
        _txtCliente.InnerTextBox.BackColor = Theme.Surface;
        _txtCliente.InnerTextBox.TabStop = false;

        tblVehicle.Controls.Add(_cmbPlaca, 0, 0);
        tblVehicle.Controls.Add(btnBuscarVeh, 1, 0);
        tblVehicle.Controls.Add(btnNuevoVeh, 2, 0);
        tblVehicle.Controls.Add(_txtCliente, 3, 0);
        pVehicle.Controls.Add(tblVehicle);
        pVehicle.Controls.Add(lblVehicle);

        // ===== ROW 1: TOOLBAR =====
        var pToolbar = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, Theme.Space2, 0, Theme.Space2) };
        var tblToolbar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1, Padding = new Padding(0), Margin = new Padding(0) };
        tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));

        var btnAddServicio = CreateToolbarButton("🔧  Servicio", ButtonVariant.Primary, "Agregar servicio desde catálogo (F4)", () => AgregarConcepto(TipoConcepto.Servicio));
        var btnAddRepuesto = CreateToolbarButton("📦  Repuesto", ButtonVariant.Warning, "Agregar repuesto desde inventario (F5)", () => AgregarConcepto(TipoConcepto.Repuesto));
        var btnAddManual = CreateToolbarButton("✏️  Manual", ButtonVariant.Secondary, "Agregar concepto manual (F6)", () => AgregarConcepto(TipoConcepto.Manual));

        var txtFiltro = new ModernTextBox { Placeholder = "🔍  Filtrar conceptos...", Dock = DockStyle.Fill, Margin = new Padding(Theme.Space2, Theme.Space2, Theme.Space2, Theme.Space2), Font = Theme.BodyM };
        txtFiltro.TextChanged += (s, e) => FiltrarConceptos(txtFiltro.Text);

        var btnQuitar = new ModernButton { Text = "🗑  Quitar", Variant = ButtonVariant.Danger, Dock = DockStyle.Fill, Margin = new Padding(Theme.Space2, Theme.Space2, Theme.Space2, Theme.Space2), Font = Theme.ButtonS, ToolTipText = "Quitar concepto seleccionado (Supr)" };
        btnQuitar.Click += (s, e) => QuitarConcepto();

        var btnDuplicar = new ModernButton { Text = "📋  Duplicar", Variant = ButtonVariant.Ghost, Dock = DockStyle.Fill, Margin = new Padding(Theme.Space2, Theme.Space2, 0, Theme.Space2), Font = Theme.ButtonS, ToolTipText = "Duplicar concepto seleccionado" };
        btnDuplicar.Click += (s, e) => DuplicarConcepto();

        tblToolbar.Controls.Add(btnAddServicio, 0, 0);
        tblToolbar.Controls.Add(btnAddRepuesto, 1, 0);
        tblToolbar.Controls.Add(txtFiltro, 2, 0);
        tblToolbar.Controls.Add(btnQuitar, 3, 0);
        tblToolbar.Controls.Add(btnDuplicar, 4, 0);
        pToolbar.Controls.Add(tblToolbar);

        // ===== ROW 2: CONCEPTOS GRID =====
        var pGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0), Margin = new Padding(0) };
        ConfigurarGridConceptos();
        _dgvConceptos.Dock = DockStyle.Fill;
        _dgvConceptos.DoubleClick += (s, e) => EditarConcepto();
        _dgvConceptos.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Delete) { e.Handled = true; QuitarConcepto(); }
            else if (e.KeyCode == Keys.Enter) { e.Handled = true; e.SuppressKeyPress = true; EditarConcepto(); }
            else if (e.KeyCode == Keys.F4) { e.Handled = true; AgregarConcepto(TipoConcepto.Servicio); }
            else if (e.KeyCode == Keys.F5) { e.Handled = true; AgregarConcepto(TipoConcepto.Repuesto); }
            else if (e.KeyCode == Keys.F6) { e.Handled = true; AgregarConcepto(TipoConcepto.Manual); }
            else if (e.KeyCode == Keys.F2) { e.Handled = true; BuscarVehiculo(); }
            else if (e.KeyCode == Keys.F3) { e.Handled = true; using var f = new VehiculoForm(null); if (f.ShowDialog() == DialogResult.OK) CargarVehiculos(); }
        };
        pGrid.Controls.Add(_dgvConceptos);

        // ===== ROW 3: TOTAL BAR =====
        var pTotalBar = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Padding = new Padding(Theme.Space4, 0, Theme.Space4, 0) };
        pTotalBar.Paint += (s, e) => { using var pen = new Pen(Theme.SurfaceBorder, 1); e.Graphics.DrawLine(pen, 0, 0, pTotalBar.Width, 0); };
        _lblTotal.Text = "Total: $0.00";
        pTotalBar.Controls.Add(_lblTotal);

        // ===== ROW 4: OBSERVACIONES =====
        var pObsRow = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Padding = new Padding(Theme.Space3, Theme.Space2, Theme.Space3, Theme.Space2), Margin = new Padding(0, Theme.Space2, 0, 0) };
        var pObsLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.Transparent };
        pObsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        pObsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var lblObs = new Label { Text = "OBSERVACIONES", Dock = DockStyle.Top, Height = 20, Font = Theme.LabelS, ForeColor = Theme.TextMuted };
        var pObsWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, Theme.Space2, 0), BackColor = Color.Transparent };
        _txtObs.Dock = DockStyle.Fill;
        _txtObs.Margin = new Padding(0, Theme.Space1, 0, 0);
        _txtObs.Font = Theme.BodyM;
        _txtObs.TextChanged += (s, e) => _lblObsHint.Text = $"{_txtObs.Text.Length}/200";
        pObsWrap.Controls.Add(_txtObs); pObsWrap.Controls.Add(_lblObsHint); pObsWrap.Controls.Add(lblObs);
        pObsLayout.Controls.Add(lblObs, 0, 0);
        pObsLayout.Controls.Add(pObsWrap, 0, 1);
        pObsRow.Controls.Add(pObsLayout);

        // ===== ROW 5: BOTONES =====
        var pBtnsRow = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background, Padding = new Padding(Theme.Space4, Theme.Space2, Theme.Space4, Theme.Space4) };
        var pBtns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Color.Transparent };
        pBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        pBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
        pBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));

        var pBtnsInner = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(0), Margin = new Padding(0) };
        pBtnsInner.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        pBtnsInner.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        var btnGuardar = new ModernButton { Text = "💾  GUARDAR ORDEN", Variant = ButtonVariant.Success, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11, FontStyle.Bold), Margin = new Padding(0, 0, 0, Theme.Space2) };
        var btnCancel = new ModernButton { Text = "Cancelar", Variant = ButtonVariant.Ghost, Dock = DockStyle.Fill, Font = Theme.ButtonM, Margin = new Padding(0, Theme.Space2, 0, 0) };
        btnGuardar.Click += (s, e) => Guardar();
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

        pBtnsInner.Controls.Add(btnGuardar, 0, 0);
        pBtnsInner.Controls.Add(btnCancel, 0, 1);

        pBtns.Controls.Add(new Panel { Dock = DockStyle.Fill }, 0, 0);
        pBtns.Controls.Add(new Panel { Dock = DockStyle.Fill }, 1, 0);
        pBtns.Controls.Add(pBtnsInner, 2, 0);
        pBtnsRow.Controls.Add(pBtns);

        // Agregar todo al layout principal
        main.Controls.Add(pVehicle, 0, 0);
        main.Controls.Add(pToolbar, 0, 1);
        main.Controls.Add(pGrid, 0, 2);
        main.Controls.Add(pTotalBar, 0, 3);
        main.Controls.Add(pObsRow, 0, 4);
        main.Controls.Add(pBtnsRow, 0, 5);

        Controls.Add(main);
        KeyPreview = true;
        KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel; };

        CargarVehiculos();
        CargarCatalogos();
    }

    private ModernButton CreateToolbarButton(string text, ButtonVariant variant, string tooltip, Action onClick)
    {
        var btn = new ModernButton
        {
            Text = text,
            Variant = variant,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, Theme.Space2, Theme.Space2, Theme.Space2),
            Font = Theme.ButtonM
        };
        btn.ToolTipText = tooltip;
        btn.Click += (s, e) => onClick();
        return btn;
    }

    void ConfigurarGridConceptos()
    {
        _dgvConceptos.Columns.Clear();
        _dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tipo", HeaderText = "Tipo", DataPropertyName = "TipoIcon", FillWeight = 7, ReadOnly = true });
        _dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Codigo", HeaderText = "Código", DataPropertyName = "Codigo", FillWeight = 12, ReadOnly = true });
        _dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nombre", HeaderText = "Concepto / Descripción", DataPropertyName = "Nombre", FillWeight = 38, ReadOnly = true });
        _dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Precio", HeaderText = "Precio Unit.", DataPropertyName = "PrecioStr", FillWeight = 12, ReadOnly = true, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "C" } });
        _dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cant", HeaderText = "Cant.", DataPropertyName = "Cantidad", FillWeight = 7, ReadOnly = true, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        _dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Subtotal", HeaderText = "Subtotal", DataPropertyName = "SubtotalStr", FillWeight = 12, ReadOnly = true, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "C", Font = new Font("Segoe UI", 9, FontStyle.Bold) } });
        _dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Garantia", HeaderText = "Garantía", DataPropertyName = "GarantiaStr", FillWeight = 12, ReadOnly = true, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });

        _dgvConceptos.CellFormatting += (s, e) =>
        {
            if (e.RowIndex >= 0 && e.RowIndex < _conceptos.Count)
            {
                var c = _conceptos[e.RowIndex];
                if (e.ColumnIndex == 0) { e.Value = c.Tipo == TipoConcepto.Servicio ? "🔧" : c.Tipo == TipoConcepto.Repuesto ? "📦" : "✏️"; }
                else if (e.ColumnIndex == 3) { e.Value = c.Precio.ToString("C"); e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
                else if (e.ColumnIndex == 5) { e.Value = (c.Precio * c.Cantidad).ToString("C"); e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold); }
                else if (e.ColumnIndex == 6)
                {
                    if (c.Tipo == TipoConcepto.Repuesto && c.DiasGarantia > 0)
                    {
                        var venc = c.FechaInicio.AddDays(c.DiasGarantia);
                        var dias = (venc.Date - DateTime.Now.Date).Days;
                        e.Value = dias > 0 ? $"{c.DiasGarantia} días ({dias} restantes)" : $"{c.DiasGarantia} días (VENCIDA)";
                        e.CellStyle.ForeColor = dias > 0 ? Theme.Success : Theme.Danger;
                    }
                    else e.Value = "—";
                }
                else e.Value = e.Value ?? "";
            }
        };

        _dgvConceptos.RowPrePaint += (s, e) =>
        {
            if (e.RowIndex >= 0 && e.RowIndex < _conceptos.Count)
            {
                var c = _conceptos[e.RowIndex];
                if (c.Tipo == TipoConcepto.Servicio) _dgvConceptos.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 242, 255);
                else if (c.Tipo == TipoConcepto.Repuesto) _dgvConceptos.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 230);
                else _dgvConceptos.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            }
        };
    }

    void CargarVehiculos()
    {
        var vehs = Repos.GetVehiculos();
        _cmbPlaca.DataSource = vehs; _cmbPlaca.DisplayMember = "Placa"; _cmbPlaca.ValueMember = "Placa";
        if (vehs.Count > 0) _cmbPlaca.SelectedIndex = 0;
        ActualizarCliente();
    }

    void ActualizarCliente()
    {
        if (_cmbPlaca.SelectedItem is Vehiculo v) _txtCliente.Text = $"{v.Cliente}  •  {v.Marca} {v.Modelo}";
    }

    void CargarCatalogos()
    {
        _catalogoServicios = Repos.GetServicios();
        _catalogoInventario = Repos.GetInventario();
        RefreshGrid();
    }

    void FiltrarConceptos(string filtro)
    {
        if (string.IsNullOrWhiteSpace(filtro)) { RefreshGrid(); return; }
        var f = filtro.ToLower();
        var filtered = _conceptos.Where(c =>
            c.Codigo.ToLower().Contains(f) ||
            c.Nombre.ToLower().Contains(f) ||
            c.TipoStr.ToLower().Contains(f)
        ).ToList();
        _dgvConceptos.DataSource = filtered.Select(c => new { c.TipoIcon, c.Codigo, c.Nombre, PrecioStr = c.Precio.ToString("C"), c.Cantidad, SubtotalStr = (c.Precio * c.Cantidad).ToString("C"), c.GarantiaStr }).ToList();
    }

    void RefreshGrid()
    {
        _dgvConceptos.DataSource = _conceptos.Select(c => new { c.TipoIcon, c.Codigo, c.Nombre, PrecioStr = c.Precio.ToString("C"), c.Cantidad, SubtotalStr = (c.Precio * c.Cantidad).ToString("C"), c.GarantiaStr }).ToList();
        ActualizarTotal();
    }

    void ActualizarTotal()
    {
        var total = _conceptos.Sum(c => c.Precio * c.Cantidad);
        _lblTotal.Text = $"Total: {total:C}";
    }

    void AgregarConcepto(TipoConcepto tipo)
    {
        using var dlg = new ConceptoForm(tipo, _catalogoServicios, _catalogoInventario);
        if (dlg.ShowDialog() == DialogResult.OK && dlg.Concepto != null)
        {
            _conceptos.Add(dlg.Concepto);
            RefreshGrid();
        }
    }

    void EditarConcepto()
    {
        if (_dgvConceptos.CurrentRow == null) return;
        int idx = _dgvConceptos.CurrentRow.Index;
        if (idx < 0 || idx >= _conceptos.Count) return;

        var concepto = _conceptos[idx];
        using var dlg = new ConceptoForm(concepto.Tipo, _catalogoServicios, _catalogoInventario, concepto);
        if (dlg.ShowDialog() == DialogResult.OK && dlg.Concepto != null)
        {
            _conceptos[idx] = dlg.Concepto;
            RefreshGrid();
        }
    }

    void QuitarConcepto()
    {
        if (_dgvConceptos.CurrentRow == null) return;
        int idx = _dgvConceptos.CurrentRow.Index;
        if (idx >= 0 && idx < _conceptos.Count)
        {
            _conceptos.RemoveAt(idx);
            RefreshGrid();
        }
    }

    void DuplicarConcepto()
    {
        if (_dgvConceptos.CurrentRow == null) return;
        int idx = _dgvConceptos.CurrentRow.Index;
        if (idx >= 0 && idx < _conceptos.Count)
        {
            var original = _conceptos[idx];
            var copia = new ConceptoOrden
            {
                Tipo = original.Tipo,
                ServicioId = original.ServicioId,
                Codigo = original.Codigo,
                Nombre = original.Nombre,
                Precio = original.Precio,
                Cantidad = original.Cantidad,
                DiasGarantia = original.DiasGarantia,
                FechaInicio = DateTime.Now
            };
            _conceptos.Insert(idx + 1, copia);
            RefreshGrid();
        }
    }

    void BuscarVehiculo()
    {
        var placaActual = _cmbPlaca.Text?.Trim();
        using var f = new BuscarVehiculoForm(placaActual);
        if (f.ShowDialog() == DialogResult.OK && f.Seleccionado != null)
        {
            var vehs = Repos.GetVehiculos();
            _cmbPlaca.DataSource = vehs;
            _cmbPlaca.DisplayMember = "Placa";
            _cmbPlaca.ValueMember = "Placa";
            _cmbPlaca.SelectedItem = vehs.FirstOrDefault(x => x.Placa == f.Seleccionado.Placa);
            ActualizarCliente();
        }
    }

    void Guardar()
    {
        if (_cmbPlaca.SelectedItem == null) { ShowError("Seleccione un vehículo"); return; }
        if (_conceptos.Count == 0) { ShowError("Agregue al menos un concepto (servicio o repuesto)"); return; }

        var placa = ((Vehiculo)_cmbPlaca.SelectedItem).Placa;
        var orden = new Orden(0, placa, DateTime.Now, null, "Abierta", _txtObs.Text, 0);

        var servs = _conceptos
            .Where(c => c.Tipo == TipoConcepto.Servicio && c.ServicioId.HasValue)
            .Select(c => (c.ServicioId!.Value, c.Nombre, c.Precio, c.Cantidad))
            .ToList();

        var reps = _conceptos
            .Where(c => c.Tipo == TipoConcepto.Repuesto || c.Tipo == TipoConcepto.Manual)
            .Select(c => (c.Codigo, c.Nombre, c.DiasGarantia, c.FechaInicio))
            .ToList();

        Repos.CreateOrden(orden, servs, reps);
        ShowSuccess("Orden creada correctamente");
        DialogResult = DialogResult.OK;
    }

    private void ShowError(string msg) => MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    private void ShowSuccess(string msg) => MessageBox.Show(msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
}

// ===== CONCEPTO FORM MODERNO =====

public class ConceptoForm : ModernForm
{
    readonly ToolTip _toolTip = new();
    public ConceptoOrden? Concepto { get; private set; }
    readonly TipoConcepto _tipo;
    readonly List<Servicio> _servicios;
    readonly List<InventarioItem> _inventario;
    readonly ConceptoOrden? _editando;

    readonly ModernComboBox _cmbTipo = new() { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Dock = DockStyle.Fill, Font = Theme.BodyM, CornerRadius = Theme.RadiusM };
    readonly ModernTextBox _txtCodigo = new() { CharacterCasing = CharacterCasing.Upper, Label = "Código *", Placeholder = "Código" };
    readonly ModernTextBox _txtNombre = new() { Label = "Nombre *", Placeholder = "Nombre / Descripción" };
    readonly ModernNumericUpDown _txtPrecio = new() { DecimalPlaces = 2, Maximum = 1000000, Minimum = 0, Label = "Precio *", Increment = 0.01m };
    readonly ModernNumericUpDown _txtCantidad = new() { Minimum = 1, Maximum = 1000, Value = 1, Label = "Cantidad *", Increment = 1, DecimalPlaces = 0 };
    readonly ModernNumericUpDown _txtDiasGarantia = new() { Minimum = 0, Maximum = 3650, Value = 90, Label = "Garantía (días)", Increment = 1, DecimalPlaces = 0 };
    readonly DateTimePicker _dtpInicio = new() { Format = DateTimePickerFormat.Short, Font = Theme.BodyM, Height = 44 };
    readonly ModernButton _btnBuscarCatalogo = new() { Text = "🔍", Variant = ButtonVariant.Warning, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), Size = new Size(44, 44), ToolTipText = "Buscar en catálogo (F2)" };

    public ConceptoForm(TipoConcepto tipo, List<Servicio> servicios, List<InventarioItem> inventario, ConceptoOrden? editando = null)
    {
        _tipo = tipo;
        _servicios = servicios;
        _inventario = inventario;
        _editando = editando;

        Text = editando == null ? "Agregar Concepto" : "Editar Concepto";
        ClientSize = new Size(560, 580);
        MinimumSize = new Size(560, 580);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        Padding = new Padding(Theme.Space4);
        UseCustomTitleBar = false;

        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 9, Padding = new Padding(0), BackColor = Theme.Background };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56)); // Tipo (solo nuevo)
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56)); // Código + Buscar
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56)); // Nombre
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56)); // Precio
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56)); // Cantidad
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56)); // Garantía
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Spacer
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 60)); // Botones

        // Tipo selector (solo si es nuevo)
        if (editando == null)
        {
            var pTipo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0) };
            pTipo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            pTipo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var lblTipo = new Label { Text = "TIPO *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
            _cmbTipo.Items.AddRange(new object[] { "🔧  Servicio", "📦  Repuesto", "✏️  Manual" });
            _cmbTipo.SelectedIndex = tipo == TipoConcepto.Servicio ? 0 : tipo == TipoConcepto.Repuesto ? 1 : 2;
            _cmbTipo.SelectedIndexChanged += (s, e) => ActualizarCamposPorTipo();
            pTipo.Controls.Add(lblTipo, 0, 0);
            pTipo.Controls.Add(_cmbTipo, 1, 0);
            main.Controls.Add(pTipo, 0, 0);
        }
        else
        {
            var pHidden = new Panel { Dock = DockStyle.Fill, Height = 0, Visible = false };
            main.Controls.Add(pHidden, 0, 0);
        }

        // Código + Buscar
        var pCodigo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0) };
        pCodigo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        pCodigo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pCodigo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52));
        var lblCod = new Label { Text = "CÓDIGO *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
        _btnBuscarCatalogo.TabStop = false;
        _btnBuscarCatalogo.Click += (s, e) => BuscarEnCatalogo();
        pCodigo.Controls.Add(lblCod, 0, 0);
        pCodigo.Controls.Add(_txtCodigo, 1, 0);
        pCodigo.Controls.Add(_btnBuscarCatalogo, 2, 0);
        main.Controls.Add(pCodigo, 0, editando == null ? 1 : 0);

        // Nombre
        var pNombre = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0) };
        pNombre.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        pNombre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var lblNom = new Label { Text = "NOMBRE *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
        pNombre.Controls.Add(lblNom, 0, 0);
        pNombre.Controls.Add(_txtNombre, 1, 0);
        main.Controls.Add(pNombre, 0, editando == null ? 2 : 1);

        // Precio
        var pPrecio = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0) };
        pPrecio.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        pPrecio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var lblPre = new Label { Text = "PRECIO *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
        pPrecio.Controls.Add(lblPre, 0, 0);
        pPrecio.Controls.Add(_txtPrecio, 1, 0);
        main.Controls.Add(pPrecio, 0, editando == null ? 3 : 2);

        // Cantidad
        var pCant = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0) };
        pCant.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        pCant.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var lblCant = new Label { Text = "CANTIDAD *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
        pCant.Controls.Add(lblCant, 0, 0);
        pCant.Controls.Add(_txtCantidad, 1, 0);
        main.Controls.Add(pCant, 0, editando == null ? 4 : 3);

        // Garantía (solo repuestos)
        var pGarantia = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0) };
        pGarantia.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        pGarantia.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        pGarantia.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50));
        pGarantia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var lblGar = new Label { Text = "GARANTÍA", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
        var lblDias = new Label { Text = "Días:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = Theme.BodyS, ForeColor = Theme.TextMuted };
        _dtpInicio.Dock = DockStyle.Fill;
        _dtpInicio.Margin = new Padding(0, Theme.Space2, 0, 0);
        pGarantia.Controls.Add(lblGar, 0, 0);
        pGarantia.Controls.Add(_txtDiasGarantia, 1, 0);
        pGarantia.Controls.Add(lblDias, 2, 0);
        pGarantia.Controls.Add(_dtpInicio, 3, 0);
        main.Controls.Add(pGarantia, 0, editando == null ? 5 : 4);

        // Botones
        var pBtns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0) };
        pBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        pBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var btnGuardar = new ModernButton { Text = editando == null ? "➕  AGREGAR" : "💾  GUARDAR", Variant = ButtonVariant.Success, Dock = DockStyle.Fill, Font = Theme.HeadingS, Height = 48, Margin = new Padding(0, 0, Theme.Space2, 0) };
        var btnCancel = new ModernButton { Text = "Cancelar", Variant = ButtonVariant.Ghost, Dock = DockStyle.Fill, Font = Theme.ButtonM, Height = 48, Margin = new Padding(Theme.Space2, 0, 0, 0) };
        btnGuardar.Click += (s, e) => ValidarYGuardar();
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
        pBtns.Controls.Add(btnGuardar, 0, 0);
        pBtns.Controls.Add(btnCancel, 1, 0);
        main.Controls.Add(pBtns, 0, editando == null ? 7 : 6);

        Controls.Add(main);

        _txtCodigo.InnerTextBox.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true; e.SuppressKeyPress = true;
                BuscarPorCodigoDirecto();
            }
        };

        if (editando != null)
        {
            CargarDatosEdicion(editando);
            ActualizarCamposPorTipo();
        }
        else
        {
            ActualizarCamposPorTipo();
        }

        _txtCodigo.InnerTextBox.Focus();
    }

    void ActualizarCamposPorTipo()
    {
        int tipoIdx = _editando == null ? _cmbTipo.SelectedIndex : (int)_tipo;
        bool esServicio = tipoIdx == 0;
        bool esRepuesto = tipoIdx == 1;
        bool esManual = tipoIdx == 2;

        _txtCodigo.InnerTextBox.ReadOnly = false;
        _txtNombre.InnerTextBox.ReadOnly = false;
        _txtPrecio.InnerNumeric.ReadOnly = false;
        _txtDiasGarantia.InnerNumeric.Enabled = esRepuesto;
        _dtpInicio.Enabled = esRepuesto;
        _btnBuscarCatalogo.Visible = esServicio || esRepuesto;
        _btnBuscarCatalogo.Enabled = esServicio || esRepuesto;

        if (esServicio)
        {
            _txtCodigo.Placeholder = "Código de servicio (ej: CAMB-ACEITE)";
            _txtNombre.Placeholder = "Nombre del servicio";
            _toolTip.SetToolTip(_btnBuscarCatalogo, "Buscar en catálogo de servicios (F2)");
        }
        else if (esRepuesto)
        {
            _txtCodigo.Placeholder = "Código de inventario (ej: FILTRO-001)";
            _txtNombre.Placeholder = "Nombre del repuesto";
            _toolTip.SetToolTip(_btnBuscarCatalogo, "Buscar en inventario (F2)");
            if (_editando == null) _txtDiasGarantia.Value = 90;
        }
        else
        {
            _txtCodigo.Placeholder = "Código interno (opcional)";
            _txtNombre.Placeholder = "Descripción libre";
            _btnBuscarCatalogo.Visible = false;
            _txtDiasGarantia.Value = 0;
        }
    }

    void BuscarEnCatalogo()
    {
        int tipoIdx = _editando == null ? _cmbTipo.SelectedIndex : (int)_tipo;
        bool esServicio = tipoIdx == 0;

        if (esServicio)
        {
            using var dlg = new BuscarServicioForm(_servicios);
            if (dlg.ShowDialog() == DialogResult.OK && dlg.Seleccionado != null)
            {
                var s = dlg.Seleccionado;
                _txtCodigo.Text = s.Codigo;
                _txtNombre.Text = s.Nombre;
                _txtPrecio.Value = s.Precio;
                _txtCantidad.InnerNumeric.Focus();
            }
        }
        else
        {
            using var dlg = new BuscarInventarioForm(_inventario);
            if (dlg.ShowDialog() == DialogResult.OK && dlg.Seleccionado != null)
            {
                var i = dlg.Seleccionado;
                _txtCodigo.Text = i.Codigo;
                _txtNombre.Text = i.Nombre;
                _txtPrecio.Value = i.Precio;
                _txtCantidad.InnerNumeric.Focus();
            }
        }
    }

    void BuscarPorCodigoDirecto()
    {
        int tipoIdx = _editando == null ? _cmbTipo.SelectedIndex : (int)_tipo;
        var codigo = _txtCodigo.Text.Trim().ToUpper();

        if (tipoIdx == 0) // Servicio
        {
            var s = _servicios.FirstOrDefault(x => x.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
            if (s != null)
            {
                _txtNombre.Text = s.Nombre;
                _txtPrecio.Value = s.Precio;
                _txtCantidad.InnerNumeric.Focus();
            }
        }
        else if (tipoIdx == 1) // Repuesto
        {
            var i = _inventario.FirstOrDefault(x => x.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
            if (i != null)
            {
                _txtNombre.Text = i.Nombre;
                _txtPrecio.Value = i.Precio;
                _txtCantidad.InnerNumeric.Focus();
            }
        }
    }

    void CargarDatosEdicion(ConceptoOrden c)
    {
        _txtCodigo.Text = c.Codigo;
        _txtNombre.Text = c.Nombre;
        _txtPrecio.Value = c.Precio;
        _txtCantidad.Value = c.Cantidad;
        _txtDiasGarantia.Value = c.DiasGarantia;
        _dtpInicio.Value = c.FechaInicio;
    }

    void ValidarYGuardar()
    {
        int tipoIdx = _editando == null ? _cmbTipo.SelectedIndex : (int)_tipo;
        var tipo = tipoIdx == 0 ? TipoConcepto.Servicio : tipoIdx == 1 ? TipoConcepto.Repuesto : TipoConcepto.Manual;

        if (tipo != TipoConcepto.Manual && string.IsNullOrWhiteSpace(_txtCodigo.Text))
        {
            ShowError("El código es obligatorio"); _txtCodigo.InnerTextBox.Focus(); return;
        }
        if (string.IsNullOrWhiteSpace(_txtNombre.Text))
        {
            ShowError("El nombre es obligatorio"); _txtNombre.InnerTextBox.Focus(); return;
        }
        if (_txtPrecio.Value < 0)
        {
            ShowError("El precio no puede ser negativo"); _txtPrecio.InnerNumeric.Focus(); return;
        }

        Concepto = new ConceptoOrden
        {
            Tipo = tipo,
            ServicioId = tipo == TipoConcepto.Servicio ? _servicios.FirstOrDefault(x => x.Codigo.Equals(_txtCodigo.Text.Trim(), StringComparison.OrdinalIgnoreCase))?.Id : null,
            Codigo = _txtCodigo.Text.Trim().ToUpper(),
            Nombre = _txtNombre.Text.Trim(),
            Precio = _txtPrecio.Value,
            Cantidad = (int)_txtCantidad.Value,
            DiasGarantia = tipo == TipoConcepto.Repuesto ? (int)_txtDiasGarantia.Value : 0,
            FechaInicio = _dtpInicio.Value.Date
        };

        DialogResult = DialogResult.OK;
    }

    private void ShowError(string msg) => MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}

// ===== BUSCAR SERVICIO FORM MODERNO =====

public class BuscarServicioForm : ModernForm
{
    public Servicio? Seleccionado { get; private set; }
    readonly List<Servicio> _servicios;
    readonly ModernTextBox _txtFiltro = new() { Placeholder = "Buscar por código o nombre...", Dock = DockStyle.Fill, Font = Theme.BodyL };
    readonly ModernDataGridView _dgv = new();

    public BuscarServicioForm(List<Servicio> servicios)
    {
        _servicios = servicios;
        Text = "🔍 Buscar Servicio";
        ClientSize = new Size(700, 500);
        MinimumSize = new Size(700, 500);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        Padding = new Padding(Theme.Space3);

        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(0) };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

        var top = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, Theme.Space2, 0, Theme.Space2) };
        top.Controls.Add(_txtFiltro);
        _txtFiltro.TextChanged += (s, e) => Buscar();

        _dgv.Dock = DockStyle.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Codigo", HeaderText = "Código", DataPropertyName = "Codigo", FillWeight = 20 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nombre", HeaderText = "Nombre", DataPropertyName = "Nombre", FillWeight = 40 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Descripcion", HeaderText = "Descripción", DataPropertyName = "Descripcion", FillWeight = 25 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Precio", HeaderText = "Precio", DataPropertyName = "Precio", FillWeight = 15, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "C" } });
        _dgv.DoubleClick += (s, e) => Seleccionar();

        var bottom = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, Theme.Space2, 0, 0) };
        var btnSel = new ModernButton { Text = "Seleccionar", Variant = ButtonVariant.Primary, Dock = DockStyle.Right, Width = 140, Font = Theme.ButtonM, Height = 40 };
        var btnCancel = new ModernButton { Text = "Cancelar", Variant = ButtonVariant.Ghost, Dock = DockStyle.Right, Width = 110, Font = Theme.ButtonM, Height = 40, Margin = new Padding(0, 0, Theme.Space2, 0) };
        btnSel.Click += (s, e) => Seleccionar();
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
        bottom.Controls.Add(btnSel); bottom.Controls.Add(btnCancel);

        main.Controls.Add(top, 0, 0);
        main.Controls.Add(_dgv, 0, 1);
        main.Controls.Add(bottom, 0, 2);
        Controls.Add(main);

        _txtFiltro.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Seleccionar(); else if (e.KeyCode == Keys.Down) _dgv.Focus(); };
        _dgv.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Seleccionar(); };

        Buscar();
    }

    void Buscar()
    {
        var f = _txtFiltro.Text.Trim().ToLower();
        var list = string.IsNullOrWhiteSpace(f)
            ? _servicios
            : _servicios.Where(x => x.Codigo.ToLower().Contains(f) || x.Nombre.ToLower().Contains(f) || (x.Descripcion?.ToLower().Contains(f) ?? false)).ToList();
        _dgv.DataSource = list.Select(s => new { s.Codigo, s.Nombre, s.Descripcion, Precio = s.Precio.ToString("C") }).ToList();
    }

    void Seleccionar()
    {
        if (_dgv.CurrentRow == null) return;
        var cod = _dgv.CurrentRow.Cells["Codigo"].Value?.ToString();
        if (cod == null) return;
        Seleccionado = _servicios.FirstOrDefault(x => x.Codigo == cod);
        DialogResult = DialogResult.OK;
    }
}

// ===== BUSCAR INVENTARIO FORM MODERNO =====

public class BuscarInventarioForm : ModernForm
{
    public InventarioItem? Seleccionado { get; private set; }
    readonly List<InventarioItem> _inventario;
    readonly ModernTextBox _txtFiltro = new() { Placeholder = "Buscar por código o nombre...", Dock = DockStyle.Fill, Font = Theme.BodyL };
    readonly ModernDataGridView _dgv = new();

    public BuscarInventarioForm(List<InventarioItem> inventario)
    {
        _inventario = inventario;
        Text = "🔍 Buscar Repuesto en Inventario";
        ClientSize = new Size(700, 500);
        MinimumSize = new Size(700, 500);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        Padding = new Padding(Theme.Space3);

        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(0) };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

        var top = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, Theme.Space2, 0, Theme.Space2) };
        top.Controls.Add(_txtFiltro);
        _txtFiltro.TextChanged += (s, e) => Buscar();

        _dgv.Dock = DockStyle.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Codigo", HeaderText = "Código", DataPropertyName = "Codigo", FillWeight = 20 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nombre", HeaderText = "Nombre", DataPropertyName = "Nombre", FillWeight = 40 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Existencia", HeaderText = "Stock", DataPropertyName = "Existencia", FillWeight = 12, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Precio", HeaderText = "Precio", DataPropertyName = "Precio", FillWeight = 15, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "C" } });
        _dgv.DoubleClick += (s, e) => Seleccionar();

        var bottom = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, Theme.Space2, 0, 0) };
        var btnSel = new ModernButton { Text = "Seleccionar", Variant = ButtonVariant.Primary, Dock = DockStyle.Right, Width = 140, Font = Theme.ButtonM, Height = 40 };
        var btnCancel = new ModernButton { Text = "Cancelar", Variant = ButtonVariant.Ghost, Dock = DockStyle.Right, Width = 110, Font = Theme.ButtonM, Height = 40, Margin = new Padding(0, 0, Theme.Space2, 0) };
        btnSel.Click += (s, e) => Seleccionar();
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
        bottom.Controls.Add(btnSel); bottom.Controls.Add(btnCancel);

        main.Controls.Add(top, 0, 0);
        main.Controls.Add(_dgv, 0, 1);
        main.Controls.Add(bottom, 0, 2);
        Controls.Add(main);

        _txtFiltro.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Seleccionar(); else if (e.KeyCode == Keys.Down) _dgv.Focus(); };
        _dgv.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Seleccionar(); };

        Buscar();
    }

    void Buscar()
    {
        var f = _txtFiltro.Text.Trim().ToLower();
        var list = string.IsNullOrWhiteSpace(f)
            ? _inventario
            : _inventario.Where(x => x.Codigo.ToLower().Contains(f) || x.Nombre.ToLower().Contains(f)).ToList();
        _dgv.DataSource = list.Select(i => new { i.Codigo, i.Nombre, i.Existencia, Precio = i.Precio.ToString("C") }).ToList();
    }

    void Seleccionar()
    {
        if (_dgv.CurrentRow == null) return;
        var cod = _dgv.CurrentRow.Cells["Codigo"].Value?.ToString();
        if (cod == null) return;
        Seleccionado = _inventario.FirstOrDefault(x => x.Codigo == cod);
        DialogResult = DialogResult.OK;
    }
}