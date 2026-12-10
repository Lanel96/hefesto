using Hefesto.Core;
using Hefesto.Gui.Design;

namespace Hefesto.Gui;

public class VehiculoForm : ModernForm
{
    readonly ModernTextBox _txtPlaca = new() { CharacterCasing = CharacterCasing.Upper, Label = "Placa *", Placeholder = "ABC-123" };
    readonly ModernTextBox _txtMarca = new() { Label = "Marca *", Placeholder = "Toyota" };
    readonly ModernTextBox _txtModelo = new() { Label = "Modelo *", Placeholder = "Corolla" };
    readonly ModernNumericUpDown _txtAnio = new() { Minimum = 1900, Maximum = 2030, Value = 2020, Label = "Año", Increment = 1, DecimalPlaces = 0 };
    readonly ModernTextBox _txtCliente = new() { Label = "Cliente *", Placeholder = "Juan Pérez" };
    readonly ModernTextBox _txtTel = new() { Label = "Teléfono", Placeholder = "+52 55 1234 5678" };

    public VehiculoForm(Vehiculo? v)
    {
        Text = v == null ? "Nuevo Vehículo" : $"Editar {v.Placa}";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        Padding = new Padding(Theme.Space4);
        UseCustomTitleBar = false;
        ClientSize = new Size(480, 540);
        MinimumSize = new Size(480, 540);

        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 8, Padding = new Padding(0), BackColor = Theme.Background };
        for (int i = 0; i < 6; i++) main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

        void AddRow(string label, Control c, int row)
        {
            var p = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0), BackColor = Color.Transparent };
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var lbl = new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
            c.Dock = DockStyle.Fill; c.Font = Theme.BodyM; c.Margin = new Padding(0, 2, 0, 0);
            p.Controls.Add(lbl, 0, 0); p.Controls.Add(c, 1, 0);
            main.Controls.Add(p, 0, row);
        }

        AddRow("Placa *", _txtPlaca, 0);
        AddRow("Marca *", _txtMarca, 1);
        AddRow("Modelo *", _txtModelo, 2);
        AddRow("Año", _txtAnio, 3);
        AddRow("Cliente *", _txtCliente, 4);
        AddRow("Teléfono", _txtTel, 5);

        if (v != null)
        {
            _txtPlaca.Text = v.Placa; _txtPlaca.InnerTextBox.ReadOnly = true; _txtPlaca.InnerTextBox.BackColor = Theme.Surface;
            _txtMarca.Text = v.Marca; _txtModelo.Text = v.Modelo;
            if (v.Anio.HasValue) _txtAnio.Value = v.Anio.Value;
            _txtCliente.Text = v.Cliente; _txtTel.Text = v.Telefono;
        }

        var btn = new ModernButton { Text = "💾  Guardar", Variant = ButtonVariant.Success, Dock = DockStyle.Fill, Font = Theme.HeadingS, Height = 48, Margin = new Padding(0, Theme.Space2, 0, 0) };
        btn.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(_txtPlaca.Text) || string.IsNullOrWhiteSpace(_txtMarca.Text) || string.IsNullOrWhiteSpace(_txtModelo.Text) || string.IsNullOrWhiteSpace(_txtCliente.Text))
            {
                ShowError("Placa, Marca, Modelo y Cliente son obligatorios");
                return;
            }
            Repos.UpsertVehiculo(new Vehiculo(_txtPlaca.Text.Trim().ToUpper(), _txtMarca.Text.Trim(), _txtModelo.Text.Trim(), (int)_txtAnio.Value, _txtCliente.Text.Trim(), _txtTel.Text.Trim()));
            DialogResult = DialogResult.OK;
        };
        main.Controls.Add(btn, 0, 7);

        Controls.Add(main);
    }

    private void ShowError(string msg) => MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}

public class ServicioForm : ModernForm
{
    readonly ModernTextBox _txtCodigo = new() { CharacterCasing = CharacterCasing.Upper, Label = "Código *", Placeholder = "CAMB-ACEITE" };
    readonly ModernTextBox _txtNombre = new() { Label = "Nombre *", Placeholder = "Cambio de aceite" };
    readonly ModernTextBox _txtDesc = new() { Label = "Descripción", Placeholder = "Incluye filtro y aceite sintético" };
    readonly ModernNumericUpDown _txtPrecio = new() { DecimalPlaces = 2, Maximum = 100000, Minimum = 0, Label = "Precio *", Increment = 0.01m };
    readonly ModernNumericUpDown _txtDur = new() { Maximum = 1000, Minimum = 5, Value = 60, Label = "Duración (min)", Increment = 5, DecimalPlaces = 0 };
    int _id;

    public ServicioForm(Servicio? s)
    {
        Text = s == null ? "Nuevo Servicio" : $"Editar {s.Codigo}";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        Padding = new Padding(Theme.Space4);
        UseCustomTitleBar = false;
        ClientSize = new Size(480, 500);
        MinimumSize = new Size(480, 500);
        _id = s?.Id ?? 0;

        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7, Padding = new Padding(0), BackColor = Theme.Background };
        for (int i = 0; i < 5; i++) main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

        void AddRow(string label, Control c, int row)
        {
            var p = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0), BackColor = Color.Transparent };
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var lbl = new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
            c.Dock = DockStyle.Fill; c.Font = Theme.BodyM; c.Margin = new Padding(0, 2, 0, 0);
            p.Controls.Add(lbl, 0, 0); p.Controls.Add(c, 1, 0);
            main.Controls.Add(p, 0, row);
        }

        AddRow("Código *", _txtCodigo, 0);
        AddRow("Nombre *", _txtNombre, 1);
        AddRow("Descripción", _txtDesc, 2);
        AddRow("Precio *", _txtPrecio, 3);
        AddRow("Duración (min)", _txtDur, 4);

        if (s != null) { _txtCodigo.Text = s.Codigo; _txtNombre.Text = s.Nombre; _txtDesc.Text = s.Descripcion; _txtPrecio.Value = s.Precio; _txtDur.Value = s.DuracionMin; }

        var btn = new ModernButton { Text = "💾  Guardar", Variant = ButtonVariant.Success, Dock = DockStyle.Fill, Font = Theme.HeadingS, Height = 48, Margin = new Padding(0, Theme.Space2, 0, 0) };
        btn.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(_txtCodigo.Text) || string.IsNullOrWhiteSpace(_txtNombre.Text))
            {
                ShowError("Código y Nombre requeridos");
                return;
            }
            try
            {
                Repos.SaveServicio(new Servicio(_id, _txtCodigo.Text.Trim().ToUpper(), _txtNombre.Text.Trim(), _txtDesc.Text.Trim(), _txtPrecio.Value, (int)_txtDur.Value));
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { ShowError(ex.Message); }
        };
        main.Controls.Add(btn, 0, 6);

        Controls.Add(main);
    }

    private void ShowError(string msg) => MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}

public class InventarioForm : ModernForm
{
    readonly ModernTextBox _txtCodigo = new() { CharacterCasing = CharacterCasing.Upper, Label = "Código *", Placeholder = "FILTRO-001" };
    readonly ModernTextBox _txtNombre = new() { Label = "Nombre *", Placeholder = "Filtro de aceite" };
    readonly ModernNumericUpDown _txtExist = new() { Minimum = 0, Maximum = 100000, Value = 0, Label = "Existencia *", Increment = 1, DecimalPlaces = 0 };
    readonly ModernNumericUpDown _txtPrecio = new() { DecimalPlaces = 2, Maximum = 1000000, Minimum = 0, Label = "Precio *", Increment = 0.01m };
    int _id;

    public InventarioForm(InventarioItem? it)
    {
        Text = it == null ? "Nuevo Artículo Inventario" : $"Editar {it.Codigo}";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        Padding = new Padding(Theme.Space4);
        UseCustomTitleBar = false;
        ClientSize = new Size(480, 440);
        MinimumSize = new Size(480, 440);
        _id = it?.Id ?? 0;

        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(0), BackColor = Theme.Background };
        for (int i = 0; i < 4; i++) main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

        void AddRow(string label, Control c, int row)
        {
            var p = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0), BackColor = Color.Transparent };
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var lbl = new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
            c.Dock = DockStyle.Fill; c.Font = Theme.BodyM; c.Margin = new Padding(0, 2, 0, 0);
            p.Controls.Add(lbl, 0, 0); p.Controls.Add(c, 1, 0);
            main.Controls.Add(p, 0, row);
        }

        AddRow("Código *", _txtCodigo, 0);
        AddRow("Nombre *", _txtNombre, 1);
        AddRow("Existencia *", _txtExist, 2);
        AddRow("Precio *", _txtPrecio, 3);

        if (it != null) { _txtCodigo.Text = it.Codigo; _txtNombre.Text = it.Nombre; _txtExist.Value = it.Existencia; _txtPrecio.Value = it.Precio; }

        var btn = new ModernButton { Text = "💾  Guardar", Variant = ButtonVariant.Success, Dock = DockStyle.Fill, Font = Theme.HeadingS, Height = 48, Margin = new Padding(0, Theme.Space2, 0, 0) };
        btn.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(_txtCodigo.Text) || string.IsNullOrWhiteSpace(_txtNombre.Text))
            {
                ShowError("Código y Nombre requeridos");
                return;
            }
            try
            {
                Repos.SaveInventario(new InventarioItem(_id, _txtCodigo.Text.Trim().ToUpper(), _txtNombre.Text.Trim(), (int)_txtExist.Value, _txtPrecio.Value));
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { ShowError(ex.Message); }
        };
        main.Controls.Add(btn, 0, 5);

        Controls.Add(main);
    }

    private void ShowError(string msg) => MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}

public class BuscarVehiculoForm : ModernForm
{
    public Vehiculo? Seleccionado { get; private set; }
    readonly ModernTextBox _txtPlaca = new() { CharacterCasing = CharacterCasing.Upper, Placeholder = "Ingrese placa...", Label = "Placa", Dock = DockStyle.Fill };
    readonly ModernDataGridView _dgv = new();

    public BuscarVehiculoForm(string? placaInicial = null)
    {
        Text = "🔍 Buscar Vehículo por Placa";
        ClientSize = new Size(680, 460);
        MinimumSize = new Size(680, 460);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        Padding = new Padding(Theme.Space3);

        _txtPlaca.Text = placaInicial ?? "";

        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(0) };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

        // Top: search + actions
        var top = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, Theme.Space2, 0, Theme.Space2), FlowDirection = FlowDirection.LeftToRight, WrapContents = false, AutoSize = true };
        top.Controls.Add(_txtPlaca);
        _txtPlaca.Width = 300;

        var btnBuscar = new ModernButton { Text = "🔍 Buscar", Variant = ButtonVariant.Primary, Size = new Size(110, 40), Margin = new Padding(Theme.Space2, Theme.Space2, 0, Theme.Space2), ToolTipText = "Buscar (Enter)" };
        var btnNuevo = new ModernButton { Text = "➕ Nuevo", Variant = ButtonVariant.Success, Size = new Size(110, 40), Margin = new Padding(Theme.Space2, Theme.Space2, 0, Theme.Space2) };
        btnBuscar.Click += (s, e) => Buscar();
        btnNuevo.Click += (s, e) => { using var f = new VehiculoForm(null); if (f.ShowDialog() == DialogResult.OK) Buscar(); };
        top.Controls.Add(btnBuscar); top.Controls.Add(btnNuevo);

        _dgv.Dock = DockStyle.Fill;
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

        _txtPlaca.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Buscar(); };
        if (!string.IsNullOrWhiteSpace(placaInicial)) Buscar();
    }

    void Buscar()
    {
        var filtro = _txtPlaca.Text.Trim();
        var list = string.IsNullOrWhiteSpace(filtro) ? Repos.GetVehiculos() : Repos.GetVehiculos(filtro);
        _dgv.DataSource = list.Select(v => new { v.Placa, v.Marca, v.Modelo, v.Cliente, v.Telefono }).ToList();
        if (list.Count == 0 && !string.IsNullOrWhiteSpace(filtro))
        {
            if (MessageBox.Show($"No se encontró placa '{filtro}'. ¿Desea crear un nuevo vehículo?", "No encontrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using var f = new VehiculoForm(null);
                if (f.ShowDialog() == DialogResult.OK) Buscar();
            }
        }
    }

    void Seleccionar()
    {
        if (_dgv.CurrentRow == null) return;
        var placa = _dgv.CurrentRow.Cells["Placa"].Value?.ToString();
        if (placa == null) return;
        Seleccionado = Repos.GetVehiculos(placa).FirstOrDefault(x => x.Placa == placa);
        DialogResult = DialogResult.OK;
    }
}

public class DetalleOrdenForm : ModernForm
{
    public DetalleOrdenForm(int ordenId)
    {
        Text = $"Detalle Orden #{ordenId}";
        ClientSize = new Size(850, 600);
        MinimumSize = new Size(860, 610);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.Background;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        UseCustomTitleBar = true;
        EnableRoundedCorners = true;
        Padding = new Padding(0);

        var orden = Repos.GetOrdenes().First(o => o.Id == ordenId);
        var servs = Repos.GetOrdenServicios(ordenId);
        var reps = Repos.GetRepuestos(ordenId);
        var veh = Repos.GetVehiculos(orden.Placa).FirstOrDefault();

        // Header
        var header = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Theme.Primary, Padding = new Padding(Theme.Space4) };
        header.Controls.Add(new Label { Text = $"Orden #{orden.Id}  •  {orden.Placa}  •  {veh?.Marca} {veh?.Modelo}  •  {veh?.Cliente}", ForeColor = Theme.PrimaryForeground, Font = Theme.HeadingM, Dock = DockStyle.Top, Height = 30 });
        header.Controls.Add(new Label { Text = $"Ingreso: {orden.FechaIngreso:dd/MM/yyyy HH:mm}  •  Estado: {orden.Estado}  •  Total: {orden.Total:C}  •  Obs: {orden.Observaciones}", ForeColor = Color.FromArgb(200, 220, 255), Dock = DockStyle.Bottom, Height = 24, Font = Theme.BodyS });

        // Tabs
        var tabs = new TabControl { Dock = DockStyle.Fill, Font = Theme.LabelM, ItemSize = new Size(150, 40), SizeMode = TabSizeMode.Fixed };
        tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabs.DrawItem += (s, e) =>
        {
            var tabPage = tabs.TabPages[e.Index];
            var rect = tabs.GetTabRect(e.Index);
            bool selected = e.Index == tabs.SelectedIndex;
            Color backColor = selected ? Theme.Primary : Theme.Transparent;
            Color foreColor = selected ? Theme.PrimaryForeground : Theme.TextSecondary;
            using var brush = new SolidBrush(backColor);
            e.Graphics.FillRectangle(brush, rect);
            TextRenderer.DrawText(e.Graphics, tabPage.Text, tabs.Font, rect, foreColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            if (selected)
            {
                using var pen = new Pen(Theme.PrimaryForeground, 3);
                e.Graphics.DrawLine(pen, rect.Left + 8, rect.Bottom - 2, rect.Right - 8, rect.Bottom - 2);
            }
        };

        var tabServ = new TabPage("  🔧 Servicios  ") { BackColor = Theme.Background, Padding = new Padding(Theme.Space3) };
        var dgvS = new ModernDataGridView { Dock = DockStyle.Fill };
        dgvS.DataSource = servs.Select(s => new { s.ServicioNombre, Precio = s.PrecioAplicado.ToString("C"), s.Cantidad, Subtotal = (s.PrecioAplicado * s.Cantidad).ToString("C") }).ToList();
        tabServ.Controls.Add(dgvS);

        var tabRep = new TabPage("  📦 Repuestos / Garantías  ") { BackColor = Theme.Background, Padding = new Padding(Theme.Space3) };
        var dgvR = new ModernDataGridView { Dock = DockStyle.Fill };
        dgvR.DataSource = reps.Select(r => new { r.Codigo, r.Nombre, Garantía = r.DiasGarantia + " días", Inicio = r.FechaInicio.ToString("dd/MM/yyyy"), Fin = r.FechaFin.ToString("dd/MM/yyyy"), Estado = r.EstadoGarantia }).ToList();
        dgvR.DataBindingComplete += (s, e) =>
        {
            foreach (DataGridViewRow row in dgvR.Rows)
            {
                var est = row.Cells["Estado"].Value?.ToString() ?? "";
                var (back, fore) = ThemeExtensions.GetStateColors(est);
                row.DefaultCellStyle.BackColor = back;
                row.DefaultCellStyle.ForeColor = fore;
                row.DefaultCellStyle.SelectionBackColor = Theme.Primary;
                row.DefaultCellStyle.SelectionForeColor = Theme.PrimaryForeground;
            }
        };
        tabRep.Controls.Add(dgvR);

        tabs.TabPages.Add(tabServ); tabs.TabPages.Add(tabRep);
        Controls.Add(tabs); Controls.Add(header);
    }
}

public class UsuarioForm : ModernForm
{
    readonly ModernTextBox _txtUser = new() { Label = "Usuario *", Placeholder = "usuario" };
    readonly ModernTextBox _txtPass = new() { Label = "Contraseña *", Placeholder = "••••••••", UseSystemPasswordChar = true };
    readonly ModernComboBox _cmbRol = new() { Label = "Rol", DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, Font = Theme.BodyM, CornerRadius = Theme.RadiusM };

    public UsuarioForm()
    {
        Text = "Nuevo Usuario";
        ClientSize = new Size(440, 400);
        MinimumSize = new Size(460, 440);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        Padding = new Padding(Theme.Space4);
        UseCustomTitleBar = false;

        _cmbRol.Items.AddRange(new object[] { "Admin", "Mecánico", "Cajero" });
        _cmbRol.SelectedIndex = 0;

        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(0), BackColor = Theme.Background };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

        // Usuario
        var pUser = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0), BackColor = Color.Transparent };
        pUser.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        pUser.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var lblUser = new Label { Text = "Usuario *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
        _txtUser.Dock = DockStyle.Fill; _txtUser.Margin = new Padding(0, 2, 0, 0);
        pUser.Controls.Add(lblUser, 0, 0); pUser.Controls.Add(_txtUser, 1, 0);
        main.Controls.Add(pUser, 0, 0);

        // Contraseña
        var pPass = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0), BackColor = Color.Transparent };
        pPass.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        pPass.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var lblPass = new Label { Text = "Contraseña *", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
        _txtPass.Dock = DockStyle.Fill; _txtPass.Margin = new Padding(0, 2, 0, 0);
        pPass.Controls.Add(lblPass, 0, 0); pPass.Controls.Add(_txtPass, 1, 0);
        main.Controls.Add(pPass, 0, 1);

        // Rol
        var pRol = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, Theme.Space2, 0, 0), BackColor = Color.Transparent };
        pRol.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        pRol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var lblRol = new Label { Text = "Rol", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.LabelM, ForeColor = Theme.TextSecondary };
        _cmbRol.Dock = DockStyle.Fill; _cmbRol.Margin = new Padding(0, 2, 0, 0);
        pRol.Controls.Add(lblRol, 0, 0); pRol.Controls.Add(_cmbRol, 1, 0);
        main.Controls.Add(pRol, 0, 2);

        // Info
        var lblInfo = new Label { Text = "Módulo personalizado: cada usuario tendrá su acceso al sistema", ForeColor = Theme.TextMuted, Font = Theme.CaptionItalic, AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(0, Theme.Space3, 0, 0) };
        main.Controls.Add(lblInfo, 0, 4);

        // Botón
        var btn = new ModernButton { Text = "💾  Guardar", Variant = ButtonVariant.Success, Dock = DockStyle.Fill, Font = Theme.HeadingS, Height = 48, Margin = new Padding(0, Theme.Space2, 0, 0) };
        btn.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(_txtUser.Text) || string.IsNullOrWhiteSpace(_txtPass.Text))
            {
                ShowError("Usuario y contraseña requeridos");
                return;
            }
            Repos.SaveUsuario(_txtUser.Text.Trim(), _txtPass.Text, _cmbRol.SelectedItem!.ToString()!);
            DialogResult = DialogResult.OK;
        };
        main.Controls.Add(btn, 0, 5);

        Controls.Add(main);
    }

    public UsuarioForm(string username, string rol) : this()
    {
        Text = $"Editar Usuario - {username}";
        _txtUser.Text = username; _txtUser.InnerTextBox.ReadOnly = true; _txtUser.InnerTextBox.BackColor = Theme.Surface;
        _cmbRol.SelectedItem = rol;
        // Cambiar label de contraseña
        foreach (Control c in Controls)
        {
            if (c is TableLayoutPanel tlp)
            {
                foreach (Control cc in tlp.Controls)
                {
                    if (cc is TableLayoutPanel inner && inner.Controls.Count > 0 && inner.Controls[0] is Label lbl && lbl.Text == "Contraseña *")
                    {
                        lbl.Text = "Nueva Contraseña (dejar vacío para mantener)";
                        break;
                    }
                }
            }
        }
    }

    private void ShowError(string msg) => MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}