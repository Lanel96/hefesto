using Hefesto.Core;
using Hefesto.Gui.Design;
using System.Drawing.Drawing2D;

namespace Hefesto.Gui;

/// <summary>
/// Pantalla de inicio de sesión con diseño split-screen:
/// panel de marca (gradiente) a la izquierda + formulario a la derecha.
/// </summary>
public class LoginForm : ModernForm
{
    readonly ModernTextBox _txtUser = new() { Placeholder = "tu.usuario", Label = "Usuario" };
    readonly ModernTextBox _txtPass = new() { Placeholder = "••••••••", Label = "Contraseña", UseSystemPasswordChar = true };
    readonly Label _lblError = new()
    {
        ForeColor = Theme.StateErrorForeground,
        Font = Theme.LabelS,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleCenter,
        Visible = false,
        Height = 26,
        Dock = DockStyle.Top
    };
    readonly ModernButton _btnEnter = new();
    readonly ModernButton _btnTogglePass = new();

    // Proporciones
    const int BrandWidth = 400;
    const int FormWidth = 520;

    public LoginForm()
    {
        Text = "Hefesto - Iniciar Sesión";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        UseCustomTitleBar = false;
        Padding = new Padding(0);
        ClientSize = new Size(BrandWidth + FormWidth, 620);
        MinimumSize = new Size(BrandWidth + FormWidth, 620);
        BackColor = Theme.Surface;

        var brand = BuildBrandPanel();
        var form = BuildFormPanel();

        // Ensamblar: marca a la izquierda, formulario ocupa el resto
        Controls.Add(form);
        Controls.Add(brand);

        AcceptButton = _btnEnter;
        _txtPass.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) DoLogin(); };
        _txtUser.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) _txtPass.FocusInput(); };
        _txtUser.Text = "admin";
        _txtPass.Text = "";
        Shown += (s, e) => _txtPass.FocusInput();
    }

    // ===== PANEL DE MARCA (izquierda) =====
    private Panel BuildBrandPanel()
    {
        var panel = new Panel
        {
            Width = BrandWidth,
            Dock = DockStyle.Left,
            BackColor = Theme.Primary,
            Padding = new Padding(Theme.Space10, Theme.Space12, Theme.Space10, Theme.Space12)
        };

        // Gradiente vertical sutil
        panel.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new LinearGradientBrush(
                panel.ClientRectangle,
                Theme.PrimaryPressed,
                Theme.Primary,
                LinearGradientMode.Vertical);
            g.FillRectangle(brush, panel.ClientRectangle);

            // Acento decorativo: círculo grande translúcido
            using var accent = new SolidBrush(Color.FromArgb(18, 255, 255, 255));
            g.FillEllipse(accent, -120, panel.Height - 220, 340, 340);
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));  // Logo
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));  // Nombre
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));  // Tagline
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Espacio
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));  // Versión

        layout.Controls.Add(BuildLogo(), 0, 0);
        layout.Controls.Add(BuildBrandTitle(), 0, 1);
        layout.Controls.Add(BuildTagline(), 0, 2);
        layout.Controls.Add(BuildFeatures(), 0, 3);
        layout.Controls.Add(BuildVersion(), 0, 4);

        panel.Controls.Add(layout);
        return panel;
    }

    private Control BuildLogo()
    {
        var host = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var badge = new Panel { Size = new Size(72, 72), BackColor = Color.Transparent, Location = new Point(0, 0) };
        badge.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // Círculo con borde translúcido
            using var fill = new SolidBrush(Color.FromArgb(38, 255, 255, 255));
            g.FillEllipse(fill, 0, 0, badge.Width - 1, badge.Height - 1);
            using var pen = new Pen(Color.FromArgb(70, 255, 255, 255), 2);
            g.DrawEllipse(pen, 1, 1, badge.Width - 3, badge.Height - 3);
        };
        var icon = new Label
        {
            Text = "⚙",
            Font = new Font("Segoe UI", 30),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };
        badge.Controls.Add(icon);
        host.Resize += (s, e) => badge.Location = new Point(0, (host.Height - badge.Height) / 2);
        host.Controls.Add(badge);
        return host;
    }

    private Control BuildBrandTitle()
    {
        return new Label
        {
            Text = "HEFESTO",
            Font = new Font("Segoe UI", 27, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent
        };
    }

    private Control BuildTagline()
    {
        return new Label
        {
            Text = "Gestión integral para\ntalleres mecánicos",
            Font = new Font("Segoe UI", 11),
            ForeColor = Color.FromArgb(200, 215, 245),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            BackColor = Color.Transparent
        };
    }

    private Control BuildFeatures()
    {
        // Altura fija: 3 filas de 30px = 90px (más predecible que AutoSize + Dock)
        var host = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 90,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };
        for (int i = 0; i < 3; i++)
        {
            host.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        }

        var texts = new[]
        {
            "Órdenes de trabajo y estado en tiempo real",
            "Inventario, repuestos y garantías",
            "Control de usuarios por roles"
        };

        for (int i = 0; i < texts.Length; i++)
        {
            var row = new Label
            {
                Text = $"     {texts[i]}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(225, 232, 250),
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            row.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                // Check circle pequeño
                using var fill = new SolidBrush(Color.FromArgb(60, 255, 255, 255));
                g.FillEllipse(fill, 0, 8, 14, 14);
                using var pen = new Pen(Color.FromArgb(255, 255, 210), 1.6f);
                g.DrawLine(pen, 3.5f, 15.5f, 6f, 18f);
                g.DrawLine(pen, 6f, 18f, 10.5f, 12f);
            };
            host.Controls.Add(row, 0, i);
        }
        return host;
    }

    private Control BuildVersion()
    {
        return new Label
        {
            Text = $"v{Updater.CurrentVersion}   •   SQLite embebido   •   100% offline",
            Font = new Font("Segoe UI", 7.5F),
            ForeColor = Color.FromArgb(160, 180, 215),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent
        };
    }

    // ===== PANEL DE FORMULARIO (derecha) =====
    private Panel BuildFormPanel()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Surface,
            Padding = new Padding(Theme.Space10, Theme.Space10, Theme.Space10, Theme.Space10)
        };

        // Filas: espaciador superior flexible (centra el bloque), contenido, hint fijo abajo
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 8,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 0: aire superior (centra)
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));  // 1: Saludo
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));  // 2: Instrucción
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));  // 3: Usuario
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));  // 4: Contraseña
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));  // 5: Error
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));  // 6: Botón
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));  // 7: Hint

        layout.Controls.Add(BuildGreeting(), 0, 1);
        layout.Controls.Add(BuildInstruction(), 0, 2);

        _txtUser.Dock = DockStyle.Top;
        _txtUser.Height = 60;
        _txtUser.Margin = new Padding(0);
        _txtUser.Font = Theme.BodyM;
        layout.Controls.Add(_txtUser, 0, 3);

        layout.Controls.Add(BuildPasswordRow(), 0, 4);

        _lblError.Dock = DockStyle.Fill;
        layout.Controls.Add(_lblError, 0, 5);

        _btnEnter.Text = "ENTRAR";
        _btnEnter.Variant = ButtonVariant.Primary;
        _btnEnter.Dock = DockStyle.Top;
        _btnEnter.Height = 44;
        _btnEnter.Margin = new Padding(0);
        _btnEnter.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        _btnEnter.Padding = new Padding(0, 6, 0, 6);
        _btnEnter.Cursor = Cursors.Hand;
        _btnEnter.Click += (s, e) => DoLogin();
        layout.Controls.Add(_btnEnter, 0, 6);

        layout.Controls.Add(BuildHint(), 0, 7);
        panel.Controls.Add(layout);
        return panel;
    }

    private Control BuildGreeting()
    {
        return new Label
        {
            Text = "Bienvenido de nuevo",
            Font = new Font("Segoe UI", 21, FontStyle.Bold),
            ForeColor = Theme.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent
        };
    }

    private Control BuildInstruction()
    {
        return new Label
        {
            Text = "Ingresa tus credenciales para continuar",
            Font = Theme.BodyM,
            ForeColor = Theme.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent
        };
    }

    private Control BuildPasswordRow()
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48));

        _txtPass.Dock = DockStyle.Top;
        _txtPass.Height = 60;
        _txtPass.Margin = new Padding(0, 0, Theme.Space2, 0);
        _txtPass.Font = Theme.BodyM;

        // Botón mostrar/ocultar contraseña
        _btnTogglePass.Text = "👁";
        _btnTogglePass.Variant = ButtonVariant.Ghost;
        _btnTogglePass.Dock = DockStyle.Bottom;
        _btnTogglePass.Height = 40;
        _btnTogglePass.Margin = new Padding(0, 0, 0, 0);
        _btnTogglePass.ToolTipText = "Mostrar u ocultar contraseña";
        _btnTogglePass.Font = new Font("Segoe UI", 12);
        _btnTogglePass.Click += (s, e) =>
        {
            _txtPass.UseSystemPasswordChar = !_txtPass.UseSystemPasswordChar;
            _btnTogglePass.Text = _txtPass.UseSystemPasswordChar ? "👁" : "🙈";
            _txtPass.FocusInput();
        };

        row.Controls.Add(_txtPass, 0, 0);
        row.Controls.Add(_btnTogglePass, 1, 0);
        return row;
    }

    private Control BuildHint()
    {
        var host = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            ColumnCount = 1,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0),
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink
        };
        var box = new Label
        {
            Text = "Acceso por defecto:   admin   /   admin123",
            Font = Theme.CaptionM,
            ForeColor = Theme.TextSecondary,
            Dock = DockStyle.Fill,
            Height = 34,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Theme.SurfaceHover
        };
        host.Controls.Add(box, 0, 0);
        return host;
    }

    void DoLogin()
    {
        _lblError.Visible = false;
        var user = _txtUser.Text.Trim();
        var pass = _txtPass.Text;

        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
        {
            _lblError.Text = "Ingresa usuario y contraseña";
            _lblError.Visible = true;
            return;
        }

        try
        {
            if (Repos.Validate(user, pass))
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                _lblError.Text = "Usuario o contraseña incorrectos";
                _lblError.Visible = true;
                _txtPass.SelectAll();
                _txtPass.FocusInput();
            }
        }
        catch (Exception ex)
        {
            _lblError.Text = $"Error: {ex.Message}";
            _lblError.Visible = true;
            MessageBox.Show($"Error al validar login:\n{ex.Message}\n\nRuta DB: {Db.DbPath}\n\nSQLite ya está incluido (no requiere instalación). Verifique permisos de escritura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}