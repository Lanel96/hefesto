using Hefesto.Core;
using Hefesto.Gui.Design;
using System.Drawing.Drawing2D;

namespace Hefesto.Gui;

/// <summary>
/// Ventana principal con AppShellLayout moderno:
/// sidebar de navegación + header de página + contenido.
/// Proporciones consistentes (sin tabs horizontales anchos).
/// </summary>
public class MainForm : ModernForm
{
    // ===== SHELL =====
    readonly AppShellLayout _shell = new();

    // ===== GRIDS (contenido de cada página) =====
    readonly ModernDataGridView _dgvOrdenes = new();
    readonly ModernDataGridView _dgvVeh = new();
    readonly ModernDataGridView _dgvServ = new();
    readonly ModernDataGridView _dgvInv = new();
    readonly ModernDataGridView _dgvBit = new();
    readonly ModernDataGridView _dgvUsers = new();

    // ===== FILTROS (viven en el header de cada página) =====
    readonly ModernTextBox _txtFiltroOrden = new() { Placeholder = "Buscar por placa o estado...", Label = "Filtro" };
    readonly ModernTextBox _txtFiltroVeh = new() { Placeholder = "Buscar placa, marca, cliente...", Label = "Filtro" };
    readonly ModernTextBox _txtFiltroServ = new() { Placeholder = "Buscar código o nombre...", Label = "Filtro" };
    readonly ModernTextBox _txtFiltroInv = new() { Placeholder = "Buscar código o nombre...", Label = "Filtro" };
    readonly ModernTextBox _txtFiltroBit = new() { Placeholder = "Buscar repuesto...", Label = "Filtro" };

    readonly Label _lblRuta = new() { AutoSize = true, Font = Theme.BodyS };

    // ===== BOTÓN TEMA (en title bar) =====
    readonly ModernButton _btnThemeToggle = new() { Text = "🌙", Variant = ButtonVariant.Ghost, Size = new Size(44, 44), ToolTipText = "Cambiar tema (Ctrl+T)" };

    // Constantes de proporción
    const int FilterWidth = 260;
    const int ButtonWidth = 140;
    const int ButtonHeight = 40;

    public MainForm()
    {
        Text = "Hefesto - Sistema Taller Mecánico";
        // Ventana dimensionada (no maximizada) para proporción correcta;
        // si la pantalla es pequeña, se ajusta al área de trabajo disponible.
        var screen = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1400, 900);
        int w = Math.Min(1400, (int)(screen.Width * 0.92));
        int h = Math.Min(900, (int)(screen.Height * 0.92));
        ClientSize = new Size(w, h);
        MinimumSize = new Size(1024, 640);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = Theme.BodyM;
        UseCustomTitleBar = true;
        EnableRoundedCorners = true;
        EnableMicaBackdrop = true;
        Padding = new Padding(0);

        KeyPreview = true;
        KeyDown += (s, e) => { if (e.Control && e.KeyCode == Keys.T) { e.Handled = true; ToggleTheme(); } };

        BuildShell();
        ConfigureGrids();
        CustomizeTitleBar();

        Shown += async (s, e) =>
        {
            SafeLoad(LoadOrdenes, "Órdenes");
            SafeLoad(LoadVehiculos, "Vehículos");
            SafeLoad(LoadServicios, "Servicios");
            SafeLoad(LoadInventario, "Inventario");
            SafeLoad(LoadBitacora, "Bitácora");
            SafeLoad(LoadUsuarios, "Usuarios");
            await CheckUpdatesAsync(true);
        };
    }

    // ===== CONSTRUCCIÓN DEL SHELL =====
    private void BuildShell()
    {
        _shell.Dock = DockStyle.Fill;
        _shell.AddNavItem("Órdenes", "📋", CreateOrdenesPage());
        _shell.AddNavItem("Vehículos", "🚗", CreateVehiculosPage());
        _shell.AddNavItem("Servicios", "🔧", CreateServiciosPage());
        _shell.AddNavItem("Inventario", "📦", CreateInventarioPage());
        _shell.AddNavItem("Bitácora", "📜", CreateBitacoraPage());
        _shell.AddNavItem("Usuarios", "👥", CreateUsuariosPage());
        _shell.AddNavItem("Configuración", "⚙", CreateConfigPage());

        // Subtítulos descriptivos
        _shell.SetSubtitle(0, "Gestión de órdenes de trabajo");
        _shell.SetSubtitle(1, "Vehículos registrados en el taller");
        _shell.SetSubtitle(2, "Catálogo de servicios ofrecidos");
        _shell.SetSubtitle(3, "Control de repuestos y existencias");
        _shell.SetSubtitle(4, "Historial de garantías");
        _shell.SetSubtitle(5, "Usuarios y roles del sistema");
        _shell.SetSubtitle(6, "Base de datos y actualizaciones");

        // Acciones por página (header)
        _shell.SetHeaderActions(0,
            _txtFiltroOrden,
            ActionButton("Nueva Orden", ButtonVariant.Success, () => { using var f = new OrdenForm(); if (f.ShowDialog() == DialogResult.OK) LoadOrdenes(); }),
            ActionButton("Ver Detalle", ButtonVariant.Primary, VerDetalle),
            ActionButton("Estado", ButtonVariant.Warning, CambiarEstado),
            ActionButton("Eliminar", ButtonVariant.Danger, EliminarOrden));

        _shell.SetHeaderActions(1,
            _txtFiltroVeh,
            ActionButton("Nuevo", ButtonVariant.Success, () => { using var f = new VehiculoForm(null); if (f.ShowDialog() == DialogResult.OK) LoadVehiculos(); }),
            ActionButton("Editar", ButtonVariant.Primary, () => { if (_dgvVeh.CurrentRow == null) { ShowInfo("Seleccione un vehículo para editar"); return; } EditarVehiculo(); }),
            ActionButton("Eliminar", ButtonVariant.Danger, () => EliminarSelected(_dgvVeh, "Placa", "vehículo", Repos.DeleteVehiculo, LoadVehiculos)));

        _shell.SetHeaderActions(2,
            _txtFiltroServ,
            ActionButton("Nuevo", ButtonVariant.Success, () => { using var f = new ServicioForm(null); if (f.ShowDialog() == DialogResult.OK) LoadServicios(); }),
            ActionButton("Editar", ButtonVariant.Primary, () => { if (_dgvServ.CurrentRow == null) { ShowInfo("Seleccione un servicio para editar"); return; } EditarServicio(); }),
            ActionButton("Eliminar", ButtonVariant.Danger, () => EliminarSelected(_dgvServ, "Id", "servicio", id => Repos.DeleteServicio(Convert.ToInt32(id)), LoadServicios)));

        _shell.SetHeaderActions(3,
            _txtFiltroInv,
            ActionButton("Nuevo", ButtonVariant.Success, () => { using var f = new InventarioForm(null); if (f.ShowDialog() == DialogResult.OK) LoadInventario(); }),
            ActionButton("Editar", ButtonVariant.Primary, () => { if (_dgvInv.CurrentRow == null) { ShowInfo("Seleccione un artículo para editar"); return; } EditarInventario(); }),
            ActionButton("Eliminar", ButtonVariant.Danger, () => EliminarSelected(_dgvInv, "Id", "artículo", id => Repos.DeleteInventario(Convert.ToInt32(id)), LoadInventario)));

        _shell.SetHeaderActions(4,
            _txtFiltroBit,
            ActionButton("Actualizar", ButtonVariant.Primary, () => LoadBitacora()));

        _shell.SetHeaderActions(5,
            ActionButton("Nuevo Usuario", ButtonVariant.Success, AgregarUsuario),
            ActionButton("Editar", ButtonVariant.Primary, () =>
            {
                if (_dgvUsers.CurrentRow == null) return;
                int id = Convert.ToInt32(_dgvUsers.CurrentRow.Cells["Id"].Value);
                var u = Repos.GetUsuarios().FirstOrDefault(x => x.Id == id);
                if (u != null) { using var f = new UsuarioForm(u.Username, u.Rol); if (f.ShowDialog() == DialogResult.OK) LoadUsuarios(); }
            }),
            ActionButton("Eliminar", ButtonVariant.Danger, () =>
            {
                if (_dgvUsers.CurrentRow == null) return;
                int id = Convert.ToInt32(_dgvUsers.CurrentRow.Cells["Id"].Value);
                if (Confirm($"¿Eliminar usuario #{id}?")) { Repos.DeleteUsuario(id); LoadUsuarios(); }
            }));

        // Filtros
        _txtFiltroOrden.TextChanged += (s, e) => LoadOrdenes();
        _txtFiltroVeh.TextChanged += (s, e) => LoadVehiculos();
        _txtFiltroServ.TextChanged += (s, e) => LoadServicios();
        _txtFiltroInv.TextChanged += (s, e) => LoadInventario();
        _txtFiltroBit.TextChanged += (s, e) => LoadBitacora();

        // Navegación
        _shell.NavigationChanged += (s, idx) =>
        {
            switch (idx)
            {
                case 0: SafeLoad(LoadOrdenes, "Órdenes"); break;
                case 1: SafeLoad(LoadVehiculos, "Vehículos"); break;
                case 2: SafeLoad(LoadServicios, "Servicios"); break;
                case 3: SafeLoad(LoadInventario, "Inventario"); break;
                case 4: SafeLoad(LoadBitacora, "Bitácora"); break;
                case 5: SafeLoad(LoadUsuarios, "Usuarios"); break;
            }
        };

        Controls.Add(_shell);
    }

    // ===== PÁGINAS (cada una = card con grid) =====
    private Control CreateOrdenesPage()
    {
        var grid = WrapInCard(_dgvOrdenes, "Historial de órdenes", "Todas las órdenes registradas");
        _dgvOrdenes.DoubleClick += (s, e) => VerDetalle();
        return grid;
    }

    private Control CreateVehiculosPage()
    {
        var grid = WrapInCard(_dgvVeh, "Flota registrada", "Vehículos de clientes del taller");
        _dgvVeh.DoubleClick += (s, e) => EditarVehiculo();
        return grid;
    }

    private Control CreateServiciosPage()
    {
        var grid = WrapInCard(_dgvServ, "Servicios disponibles", "Catálogo con precios y duración");
        _dgvServ.DoubleClick += (s, e) => EditarServicio();
        return grid;
    }

    private Control CreateInventarioPage()
    {
        var grid = WrapInCard(_dgvInv, "Existencias", "Repuestos en almacén");
        _dgvInv.DoubleClick += (s, e) => EditarInventario();
        return grid;
    }

    private Control CreateBitacoraPage()
    {
        var grid = WrapInCard(_dgvBit, "Garantías activas y vencidas", "Verde = activa  •  Rojo = vencida");
        return grid;
    }

    private Control CreateUsuariosPage()
    {
        var grid = WrapInCard(_dgvUsers, "Cuentas del sistema", "Administradores, mecánicos y cajeros");
        return grid;
    }

    private Control CreateConfigPage()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background, Padding = new Padding(Theme.Space6), AutoScroll = true };

        var card = new StructuredCard
        {
            Dock = DockStyle.Top,
            Title = "Base de Datos",
            Subtitle = "Ubicación y respaldo del archivo hefesto.db"
        };

        _lblRuta.Text = $"Ubicación actual: {Db.DbPath}";
        _lblRuta.Font = Theme.BodyM;
        _lblRuta.ForeColor = Theme.TextSecondary;
        _lblRuta.Dock = DockStyle.Top;
        _lblRuta.Height = 24;
        _lblRuta.AutoSize = false;

        var btnBackup = ActionButton("Cambiar / Respaldar DB", ButtonVariant.Primary, CambiarDb);
        btnBackup.Width = 240;

        var versionLabel = new Label
        {
            Text = $"Versión: v{Updater.CurrentVersion}  |  Repo: {Updater.Repo}  |  SQLite embebido",
            Font = Theme.CaptionS,
            ForeColor = Theme.TextMuted,
            Dock = DockStyle.Top,
            Height = 24,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Color.Transparent };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        content.Controls.Add(_lblRuta, 0, 0);
        content.Controls.Add(btnBackup, 1, 0);
        content.Controls.Add(versionLabel, 0, 1);
        content.SetColumnSpan(versionLabel, 2);

        card.SetContent(content);
        panel.Controls.Add(card);

        // Card de tema
        var themeCard = new StructuredCard
        {
            Dock = DockStyle.Top,
            Title = "Apariencia",
            Subtitle = "Personaliza la interfaz",
            Margin = new Padding(0, Theme.Space4, 0, 0)
        };
        var btnTheme = ActionButton(Theme.IsDark ? "☀️ Modo claro" : "🌙 Modo oscuro", ButtonVariant.Secondary, ToggleTheme);
        btnTheme.Width = 200;
        var themeHint = new Label
        {
            Text = "Atajo: Ctrl + T",
            Font = Theme.CaptionS,
            ForeColor = Theme.TextMuted,
            AutoSize = true,
            Dock = DockStyle.Left,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(Theme.Space3, 0, 0, 0)
        };
        var themeRow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false, BackColor = Color.Transparent };
        themeRow.Controls.Add(btnTheme); themeRow.Controls.Add(themeHint);
        themeCard.SetContent(themeRow);
        panel.Controls.Add(themeCard);

        return panel;
    }

    /// <summary>Envuelve un grid en una card con título.</summary>
    private Control WrapInCard(ModernDataGridView grid, string title, string subtitle)
    {
        var page = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background, Padding = new Padding(Theme.Space6) };
        var card = new StructuredCard
        {
            Dock = DockStyle.Fill,
            Title = title,
            Subtitle = subtitle
        };
        grid.Dock = DockStyle.Fill;
        card.SetContent(grid);
        page.Controls.Add(card);
        return page;
    }

    // ===== BOTONES DE HEADER =====
    private ModernButton ActionButton(string text, ButtonVariant variant, Action action)
    {
        var btn = new ModernButton
        {
            Text = text,
            Variant = variant,
            Size = new Size(ButtonWidth, ButtonHeight),
            MinimumSize = new Size(90, 36),
            Margin = new Padding(0, 0, Theme.Space2, 0),
            Font = Theme.ButtonS
        };
        btn.Click += (s, e) => { try { action(); } catch (Exception ex) { ShowError($"Error: {ex.Message}"); } };
        return btn;
    }

    private void CustomizeTitleBar()
    {
        // El título se aplica directamente si la barra ya existe
        if (_titleLabel != null)
        {
            _titleLabel.Text = "  Hefesto  •  Taller Mecánico";
            _titleLabel.Font = Theme.HeadingXS;
        }

        // Etiqueta de versión (a la izquierda de los botones de ventana)
        var versionLabel = new Label
        {
            Text = $"v{Updater.CurrentVersion}",
            Font = Theme.CaptionS,
            ForeColor = Theme.TextMuted,
            AutoSize = true,
            Margin = new Padding(0, 0, Theme.Space2, 0),
            TextAlign = ContentAlignment.MiddleCenter
        };

        _btnThemeToggle.Click += (s, e) => ToggleTheme();

        // AddTitleBarControl encola si la barra aún no existe (se crea al crear el handle)
        AddTitleBarControl(versionLabel, order: 1);
        AddTitleBarControl(_btnThemeToggle, order: 0);

        // El texto del título también debe aplicarse cuando la barra se cree después
        TitleBarReady += (s, e) =>
        {
            if (_titleLabel != null)
            {
                _titleLabel.Text = "  Hefesto  •  Taller Mecánico";
                _titleLabel.Font = Theme.HeadingXS;
            }
        };
    }

    private void ConfigureGrids()
    {
        var grids = new[] { _dgvOrdenes, _dgvVeh, _dgvServ, _dgvInv, _dgvBit, _dgvUsers };
        foreach (var g in grids)
        {
            g.ShowRowHover = true;
            g.ShowRowStripes = true;
            g.RowHeight = 42;
            g.HeaderHeight = 44;
            g.EnableSmoothScroll = true;
        }
        // Los filtros con ancho proporcional
        var filters = new[] { _txtFiltroOrden, _txtFiltroVeh, _txtFiltroServ, _txtFiltroInv, _txtFiltroBit };
        foreach (var f in filters)
        {
            f.Width = FilterWidth;
            f.Height = 40;
            f.Margin = new Padding(0, 0, Theme.Space2, 0);
        }
    }

    // ===== HELPERS UI =====
    private void ShowInfo(string message) => MessageBox.Show(message, "Hefesto", MessageBoxButtons.OK, MessageBoxIcon.Information);
    private void ShowError(string message) => MessageBox.Show(message, "Hefesto - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    private bool Confirm(string message) => MessageBox.Show(message, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private void EliminarSelected(ModernDataGridView grid, string idColumn, string entityName, Action<string> deleteAction, Action reloadAction)
    {
        if (grid.CurrentRow == null) return;
        var id = grid.CurrentRow.Cells[idColumn].Value?.ToString();
        if (id == null) return;
        if (Confirm($"¿Eliminar {entityName} {id}?"))
        {
            try { deleteAction(id); reloadAction(); }
            catch (Exception ex) { ShowError(ex.Message); }
        }
    }

    // ===== CARGA DE DATOS =====
    void SafeLoad(Action act, string name)
    {
        try { act(); }
        catch (Exception ex)
        {
            ShowError($"Error cargando {name}:\n{ex.Message}");
            try { File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hefesto.log"), $"[{DateTime.Now}] SafeLoad {name} FAIL: {ex}{Environment.NewLine}"); } catch { }
        }
    }

    void LoadOrdenes()
    {
        var data = Repos.GetOrdenes(_txtFiltroOrden.Text);
        _dgvOrdenes.DataSource = data.Select(o => new
        {
            o.Id,
            o.Placa,
            Fecha_Ingreso = o.FechaIngreso.ToString("dd/MM/yyyy HH:mm"),
            Fecha_Entrega = o.FechaEntrega?.ToString("dd/MM/yyyy") ?? "—",
            o.Estado,
            Total = o.Total.ToString("C"),
            o.Observaciones
        }).ToList();

        if (_dgvOrdenes.IsHandleCreated)
        {
            try
            {
                _dgvOrdenes.SetColumnFillWeights(
                    ("Id", 8, 50, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Placa", 15, 100, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Fecha_Ingreso", 18, 140, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Fecha_Entrega", 15, 110, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Estado", 14, 110, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Total", 12, 90, DataGridViewContentAlignment.MiddleRight, null),
                    ("Observaciones", 18, 150, DataGridViewContentAlignment.MiddleLeft, null));

                _dgvOrdenes.ApplyConditionalFormat("Estado", val =>
                {
                    var (back, fore) = ThemeExtensions.GetStateColors(val?.ToString() ?? "");
                    return (back, fore);
                });
            }
            catch { }
        }
    }

    void LoadVehiculos()
    {
        _dgvVeh.DataSource = Repos.GetVehiculos(_txtFiltroVeh.Text).Select(v => new
        {
            v.Placa,
            v.Marca,
            v.Modelo,
            Año = v.Anio?.ToString() ?? "—",
            v.Cliente,
            v.Telefono
        }).ToList();

        if (_dgvVeh.IsHandleCreated)
        {
            try
            {
                _dgvVeh.SetColumnFillWeights(
                    ("Placa", 15, 90, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Marca", 18, 100, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Modelo", 20, 120, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Año", 10, 60, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Cliente", 20, 140, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Telefono", 17, 110, DataGridViewContentAlignment.MiddleCenter, null));
            }
            catch { }
        }
    }

    void LoadServicios()
    {
        var data = Repos.GetServicios(_txtFiltroServ.Text).Select(s => new
        {
            s.Id,
            s.Codigo,
            s.Nombre,
            s.Descripcion,
            Precio = s.Precio.ToString("C"),
            Duración = s.DuracionMin + " min"
        }).ToList();

        _dgvServ.DataSource = data;

        if (_dgvServ.IsHandleCreated)
        {
            try
            {
                _dgvServ.SetColumnFillWeights(
                    ("Id", 8, 50, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Codigo", 15, 85, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Nombre", 25, 120, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Descripcion", 27, 150, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Precio", 12, 80, DataGridViewContentAlignment.MiddleRight, null),
                    ("Duración", 13, 85, DataGridViewContentAlignment.MiddleCenter, null));
            }
            catch { }
        }

        _dgvServ.BackgroundColor = (data.Count == 0 && string.IsNullOrWhiteSpace(_txtFiltroServ.Text))
            ? Theme.StateWarningBackground : Theme.GridRowBackground;
    }

    void LoadInventario()
    {
        var data = Repos.GetInventario(_txtFiltroInv.Text).Select(x => new
        {
            x.Id,
            x.Codigo,
            x.Nombre,
            x.Existencia,
            Precio = x.Precio.ToString("C")
        }).ToList();

        _dgvInv.DataSource = data;

        if (_dgvInv.IsHandleCreated)
        {
            try
            {
                _dgvInv.SetColumnFillWeights(
                    ("Id", 8, 50, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Codigo", 20, 90, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Nombre", 35, 140, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Existencia", 17, 85, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Precio", 20, 90, DataGridViewContentAlignment.MiddleRight, null));
            }
            catch { }
        }

        _dgvInv.BackgroundColor = (data.Count == 0 && string.IsNullOrWhiteSpace(_txtFiltroInv.Text))
            ? Theme.StateWarningBackground : Theme.GridRowBackground;
    }

    void EditarInventario()
    {
        if (_dgvInv.CurrentRow == null) return;
        int id = Convert.ToInt32(_dgvInv.CurrentRow.Cells["Id"].Value);
        var it = Repos.GetInventario().FirstOrDefault(x => x.Id == id);
        using var f = new InventarioForm(it);
        if (f.ShowDialog() == DialogResult.OK) LoadInventario();
    }

    void LoadBitacora()
    {
        var reps = Repos.GetAllRepuestos(_txtFiltroBit.Text);
        var data = reps.Select(r => new
        {
            r.OrdenId,
            r.Codigo,
            r.Nombre,
            Garantía = r.DiasGarantia + " días",
            Inicio = r.FechaInicio.ToString("dd/MM/yyyy"),
            Fin = r.FechaFin.ToString("dd/MM/yyyy"),
            Estado = r.EstadoGarantia
        }).ToList();

        _dgvBit.DataSource = data;

        if (_dgvBit.IsHandleCreated)
        {
            try
            {
                _dgvBit.SetColumnFillWeights(
                    ("OrdenId", 10, 65, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Codigo", 14, 80, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Nombre", 20, 110, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Garantía", 13, 90, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Inicio", 13, 85, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Fin", 13, 85, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Estado", 17, 130, DataGridViewContentAlignment.MiddleCenter, null));
            }
            catch { }
        }

        _dgvBit.DataBindingComplete -= BitacoraRowColors;
        _dgvBit.DataBindingComplete += BitacoraRowColors;
    }

    private void BitacoraRowColors(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (DataGridViewRow row in _dgvBit.Rows)
        {
            var estado = row.Cells["Estado"].Value?.ToString() ?? "";
            var (back, fore) = ThemeExtensions.GetStateColors(estado);
            row.DefaultCellStyle.BackColor = back;
            row.DefaultCellStyle.ForeColor = fore;
            row.DefaultCellStyle.SelectionBackColor = Theme.Primary;
            row.DefaultCellStyle.SelectionForeColor = Theme.PrimaryForeground;
        }
    }

    void LoadUsuarios()
    {
        _dgvUsers.DataSource = Repos.GetUsuarios().Select(u => new { u.Id, u.Username, u.Rol }).ToList();
        if (_dgvUsers.IsHandleCreated)
        {
            try
            {
                _dgvUsers.SetColumnFillWeights(
                    ("Id", 10, 60, DataGridViewContentAlignment.MiddleCenter, null),
                    ("Username", 45, 150, DataGridViewContentAlignment.MiddleLeft, null),
                    ("Rol", 45, 120, DataGridViewContentAlignment.MiddleCenter, null));
            }
            catch { }
        }
    }

    // ===== ACCIONES =====
    void VerDetalle()
    {
        if (_dgvOrdenes.CurrentRow == null) return;
        int id = Convert.ToInt32(_dgvOrdenes.CurrentRow.Cells["Id"].Value);
        using var f = new DetalleOrdenForm(id);
        f.ShowDialog();
        LoadOrdenes(); LoadBitacora();
    }

    void CambiarEstado()
    {
        if (_dgvOrdenes.CurrentRow == null) return;
        int id = Convert.ToInt32(_dgvOrdenes.CurrentRow.Cells["Id"].Value);
        string cur = _dgvOrdenes.CurrentRow.Cells["Estado"].Value!.ToString()!;
        using var f = new EstadoForm(id, cur);
        if (f.ShowDialog() == DialogResult.OK) LoadOrdenes();
    }

    void EliminarOrden()
    {
        if (_dgvOrdenes.CurrentRow == null) return;
        int id = Convert.ToInt32(_dgvOrdenes.CurrentRow.Cells["Id"].Value);
        if (Confirm($"¿Eliminar orden #{id}? Se borrarán servicios y garantías asociadas."))
        {
            Repos.DeleteOrden(id);
            LoadOrdenes(); LoadBitacora();
        }
    }

    void EditarVehiculo()
    {
        string? placa = _dgvVeh.CurrentRow?.Cells["Placa"].Value?.ToString();
        Vehiculo? v = null;
        if (placa != null) v = Repos.GetVehiculos(placa).FirstOrDefault(x => x.Placa == placa);
        using var f = new VehiculoForm(v);
        if (f.ShowDialog() == DialogResult.OK) LoadVehiculos();
    }

    void EditarServicio()
    {
        Servicio? s = null;
        if (_dgvServ.CurrentRow != null)
        {
            int id = Convert.ToInt32(_dgvServ.CurrentRow.Cells["Id"].Value);
            s = Repos.GetServicios().FirstOrDefault(x => x.Id == id);
        }
        using var f = new ServicioForm(s);
        if (f.ShowDialog() == DialogResult.OK) LoadServicios();
    }

    void AgregarUsuario()
    {
        using var f = new UsuarioForm(); if (f.ShowDialog() == DialogResult.OK) LoadUsuarios();
    }

    async Task CheckUpdatesAsync(bool silent)
    {
        try
        {
            var (hasUpdate, latest, url, notes) = await Updater.CheckAsync();
            if (hasUpdate && !string.IsNullOrEmpty(url))
            {
                var res = MessageBox.Show($"Nueva versión disponible: v{latest}\nActual: v{Updater.CurrentVersion}\n\nNotas:\n{notes}\n\n¿Descargar e instalar ahora?", "Hefesto - Actualización", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (res == DialogResult.Yes)
                {
                    await DownloadAndInstallUpdate(url, latest);
                }
            }
            else if (!silent)
            {
                if (Updater.Repo.Contains("TU_USUARIO"))
                    ShowError($"Actualizador no configurado.\nEdita Hefesto/Gui/Updater.cs y pon tu repo GitHub.\n\nVersión actual: v{Updater.CurrentVersion}");
                else
                    ShowInfo($"Estás al día. Versión actual: v{Updater.CurrentVersion}\nÚltima en GitHub: v{latest}");
            }
        }
        catch (Exception ex) { if (!silent) ShowError("Error verificando actualización:\n" + ex.Message); }
    }

    private async Task DownloadAndInstallUpdate(string url, string version)
    {
        var progressForm = new ModernForm
        {
            Text = "Actualización",
            ClientSize = new Size(440, 140),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            ControlBox = false,
            Padding = new Padding(Theme.Space6)
        };

        var lbl = new Label { Text = $"Descargando v{version}...", Font = Theme.BodyM, ForeColor = Theme.TextPrimary, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
        var bar = new ProgressBar { Style = ProgressBarStyle.Continuous, Minimum = 0, Maximum = 100, Value = 0, Dock = DockStyle.Bottom, Height = 10 };
        bar.ForeColor = Theme.Primary;

        progressForm.Controls.Add(lbl);
        progressForm.Controls.Add(bar);

        progressForm.Shown += async (s, e) =>
        {
            try
            {
                await Updater.DownloadAndInstallAsync(url, version, new Progress<int>(v => { if (bar.IsHandleCreated) bar.SafeInvoke(() => bar.Value = v); }));
            }
            catch (Exception ex) { ShowError("Error descargando: " + ex.Message); progressForm.Close(); }
        };
        progressForm.ShowDialog();
    }

    void CambiarDb()
    {
        using var sfd = new SaveFileDialog { Filter = "Base Hefesto (*.db)|*.db", FileName = Path.GetFileName(Db.DbPath), Title = "Nueva ubicación (se copiará la base actual)" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        try
        {
            File.Copy(Db.DbPath, sfd.FileName, true);
            var cfg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string toStore = sfd.FileName;
            try { var abs = Path.GetFullPath(sfd.FileName); var baseFull = Path.GetFullPath(baseDir); if (abs.StartsWith(baseFull, StringComparison.OrdinalIgnoreCase)) toStore = Path.GetRelativePath(baseFull, abs); } catch { }
            File.WriteAllText(cfg, System.Text.Json.JsonSerializer.Serialize(new { DbPath = toStore }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
            ShowInfo($"Base copiada a:\n{sfd.FileName}\n\nReinicie la aplicación para usar la nueva ubicación.");
            _lblRuta.Text = $"Ubicación actual: {Db.DbPath}  →  Nueva: {sfd.FileName} (reinicie)";
        }
        catch (Exception ex) { ShowError(ex.Message); }
    }

    private void ToggleTheme()
    {
        Theme.SetTheme(!Theme.IsDark);
        _btnThemeToggle.Text = Theme.IsDark ? "☀️" : "🌙";
        _btnThemeToggle.ToolTipText = Theme.IsDark ? "Cambiar a modo claro (Ctrl+T)" : "Cambiar a modo oscuro (Ctrl+T)";
        Invalidate();
    }
}

// ===== FORMULARIO AUXILIAR: CAMBIAR ESTADO =====

public class EstadoForm : ModernForm
{
    public EstadoForm(int id, string actual)
    {
        Text = $"Cambiar Estado - Orden #{id}";
        ClientSize = new Size(420, 320);
        MinimumSize = new Size(420, 320);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        Padding = new Padding(Theme.Space6);
        UseCustomTitleBar = false;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, BackColor = Theme.Background };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var lblEstado = SectionLabel("Estado");
        var cmb = new ModernComboBox { Dock = DockStyle.Fill, Height = 44, Font = Theme.BodyL };
        cmb.Items.AddRange(new[] { "Abierta", "En Proceso", "Finalizada", "Entregada", "Cancelada" });
        cmb.SelectedItem = actual;

        var lblFecha = SectionLabel("Fecha entrega (si aplica)");
        var dtp = new DateTimePicker
        {
            Dock = DockStyle.Fill,
            Height = 44,
            Format = DateTimePickerFormat.Short,
            Value = DateTime.Now,
            Font = Theme.BodyL
        };

        layout.Controls.Add(lblEstado, 0, 0);
        layout.Controls.Add(cmb, 0, 1);
        layout.Controls.Add(lblFecha, 0, 2);
        layout.Controls.Add(dtp, 0, 3);

        var btn = new ModernButton
        {
            Text = "💾  Guardar",
            Variant = ButtonVariant.Success,
            Dock = DockStyle.Bottom,
            Height = 48,
            Font = Theme.ButtonM
        };
        btn.Click += (s, e) =>
        {
            Repos.UpdateOrdenEstado(id, cmb.SelectedItem!.ToString()!,
                cmb.SelectedItem!.ToString() == "Entregada" || cmb.SelectedItem!.ToString() == "Finalizada"
                    ? dtp.Value : null);
            DialogResult = DialogResult.OK;
        };

        var root = new Panel { Dock = DockStyle.Fill };
        root.Controls.Add(layout);
        root.Controls.Add(btn);
        Controls.Add(root);
    }

    internal static Label SectionLabel(string text) => new()
    {
        Text = text,
        Font = Theme.LabelM,
        ForeColor = Theme.TextSecondary,
        AutoSize = true,
        Dock = DockStyle.Bottom,
        Margin = new Padding(0, 0, 0, Theme.Space1)
    };
}