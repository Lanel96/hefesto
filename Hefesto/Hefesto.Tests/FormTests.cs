using Hefesto.Gui;
using Hefesto.Gui.Design;
using Xunit;

namespace Hefesto.Tests;

/// <summary>
/// Pruebas de instanciación de formularios.
/// Detectan excepciones en constructores (como los errores de Transparent que tuvimos).
/// </summary>
[Collection("WinForms")]
public class FormTests : IDisposable
{
    [Fact]
    public void MainForm_Constructor_DoesNotThrow()
    {
        Theme.SetTheme(false);
        using var form = new MainForm();
        Assert.NotNull(form);
        Assert.Equal("Hefesto - Sistema Taller Mecánico", form.Text);
    }

    [Fact]
    public void MainForm_Constructor_DarkMode_DoesNotThrow()
    {
        Theme.SetTheme(true);
        using var form = new MainForm();
        Assert.NotNull(form);
        Theme.SetTheme(false);
    }

    [Fact]
    public void LoginForm_Constructor_DoesNotThrow()
    {
        Theme.SetTheme(false);
        using var form = new LoginForm();
        Assert.NotNull(form);
        Assert.Equal("Hefesto - Iniciar Sesión", form.Text);
    }

    [Fact]
    public void LoginForm_HasSplitScreen_WithBrandAndFormPanels()
    {
        Theme.SetTheme(false);
        using var form = new LoginForm();
        var handle = form.Handle;

        // Debe haber al menos 2 paneles: marca (izquierda) + formulario
        var panels = form.Controls.OfType<Panel>().ToList();
        Assert.True(panels.Count >= 2, "Login debe tener panel de marca + panel de formulario");

        // El panel de marca debe estar a la izquierda y ser angosto
        var brand = panels.FirstOrDefault(p => p.Dock == DockStyle.Left);
        Assert.True(brand != null, "Debe existir el panel de marca anclado a la izquierda");

        // El panel de formulario debe ocupar el resto
        var formPanel = panels.FirstOrDefault(p => p.Dock == DockStyle.Fill);
        Assert.True(formPanel != null, "Debe existir el panel de formulario con Dock=Fill");
    }

    [Fact]
    public void LoginForm_IsWiderThanTall_SplitLayout()
    {
        using var form = new LoginForm();
        // Split screen: ancho > alto
        Assert.True(form.Width > form.Height,
            $"Layout split requiere ancho ({form.Width}) > alto ({form.Height})");
    }

    [Fact]
    public void LoginForm_HasPasswordToggleButton()
    {
        using var form = new LoginForm();
        var handle = form.Handle;

        // Búsqueda recursiva: el toggle está anidado dentro de la fila de contraseña
        var buttons = new List<ModernButton>();
        void Walk(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is ModernButton mb) buttons.Add(mb);
                else Walk(c);
            }
        }
        Walk(form);

        // Botón entrar + botón mostrar/ocultar contraseña
        Assert.True(buttons.Count >= 2, $"Debe haber botón ENTRAR y botón de ojo (encontrados: {buttons.Count})");
        Assert.Contains(buttons, b => b.Text.Contains("👁"));
    }

    [Fact]
    public void LoginForm_DarkMode_DoesNotThrow()
    {
        Theme.SetTheme(true);
        using var form = new LoginForm();
        var handle = form.Handle;
        Assert.True(true);
        Theme.SetTheme(false);
    }

    [Fact]
    public void EstadoForm_Constructor_DoesNotThrow()
    {
        Theme.SetTheme(false);
        using var form = new EstadoForm(1, "Abierta");
        Assert.NotNull(form);
    }

    [Fact]
    public void OrdenForm_Constructor_DoesNotThrow()
    {
        Theme.SetTheme(false);
        using var form = new OrdenForm();
        Assert.NotNull(form);
    }

    [Fact]
    public void VehiculoForm_NewMode_DoesNotThrow()
    {
        Theme.SetTheme(false);
        using var form = new VehiculoForm(null);
        Assert.NotNull(form);
        Assert.Equal("Nuevo Vehículo", form.Text);
    }

    [Fact]
    public void ServicioForm_NewMode_DoesNotThrow()
    {
        Theme.SetTheme(false);
        using var form = new ServicioForm(null);
        Assert.NotNull(form);
        Assert.Equal("Nuevo Servicio", form.Text);
    }

    [Fact]
    public void InventarioForm_NewMode_DoesNotThrow()
    {
        Theme.SetTheme(false);
        using var form = new InventarioForm(null);
        Assert.NotNull(form);
    }

    [Fact]
    public void UsuarioForm_NewMode_DoesNotThrow()
    {
        Theme.SetTheme(false);
        using var form = new UsuarioForm();
        Assert.NotNull(form);
    }

    [Fact]
    public void BuscarVehiculoForm_DoesNotThrow()
    {
        Theme.SetTheme(false);
        // null evita buscar en DB al construir (la DB no existe en tests)
        using var form = new BuscarVehiculoForm(null);
        Assert.NotNull(form);
    }

    [Fact]
    public void BuscarServicioForm_DoesNotThrow()
    {
        Theme.SetTheme(false);
        using var form = new BuscarServicioForm(new List<Hefesto.Core.Servicio>());
        Assert.NotNull(form);
    }

    [Fact]
    public void BuscarInventarioForm_DoesNotThrow()
    {
        Theme.SetTheme(false);
        using var form = new BuscarInventarioForm(new List<Hefesto.Core.InventarioItem>());
        Assert.NotNull(form);
    }

    [Fact]
    public void ConceptoForm_DoesNotThrow()
    {
        Theme.SetTheme(false);
        using var form = new ConceptoForm(TipoConcepto.Servicio, new List<Hefesto.Core.Servicio>(), new List<Hefesto.Core.InventarioItem>());
        Assert.NotNull(form);
    }

    [Fact]
    public void AllForms_themeChange_whileOpen_doesNotThrow()
    {
        Theme.SetTheme(false);
        using var main = new MainForm();
        var handle = main.Handle; // forzar creación

        Theme.SetTheme(true);
        Theme.SetTheme(false);
        Assert.True(true);
    }

    public void Dispose() => Theme.SetTheme(false);
}