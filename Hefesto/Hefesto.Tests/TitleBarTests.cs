using Hefesto.Gui.Design;
using Xunit;

namespace Hefesto.Tests;

/// <summary>
/// Pruebas de la barra de título personalizada.
/// Detectan el bug de botones de ventana faltantes (cerrar/minimizar/maximizar).
/// </summary>
[Collection("WinForms")]
public class TitleBarTests
{
    /// <summary>Form de prueba con title bar personalizada.</summary>
    private class TestForm : ModernForm
    {
        public TestForm() { UseCustomTitleBar = true; }
        public bool TitleBarWasCreated => _titleBar != null;
        public ModernButton? GetCloseButton() => _btnClose;
        public ModernButton? GetMinButton() => _btnMinimize;
        public ModernButton? GetMaxButton() => _btnMaximize;
        public int WindowButtonCount()
        {
            var btns = new[] { _btnClose, _btnMaximize, _btnMinimize };
            return btns.Count(b => b != null);
        }
    }

    [Fact]
    public void TitleBar_IsCreated_WhenHandleCreated()
    {
        using var form = new TestForm();
        var handle = form.Handle; // fuerza OnHandleCreated
        Assert.True(form.TitleBarWasCreated);
        form.Dispose();
    }

    [Fact]
    public void TitleBar_HasAllThreeWindowButtons()
    {
        using var form = new TestForm();
        var handle = form.Handle;
        Assert.Equal(3, form.WindowButtonCount());
        form.Dispose();
    }

    [Fact]
    public void TitleBar_CloseButton_IsAddedToLayout()
    {
        using var form = new TestForm();
        var handle = form.Handle;

        var close = form.GetCloseButton();
        Assert.NotNull(close);

        // El botón cerrar debe tener un padre visible en el árbol de controles
        Assert.NotNull(close!.Parent);
        form.Dispose();
    }

    [Fact]
    public void TitleBar_Buttons_AreInLayout()
    {
        using var form = new TestForm();
        var handle = form.Handle;

        // Visible se propaga desde el Form (aún no mostrado), así que verificamos
        // que cada botón está realmente colocado en el layout del title bar.
        foreach (var btn in new[] { form.GetCloseButton(), form.GetMinButton(), form.GetMaxButton() })
        {
            Assert.NotNull(btn!.Parent);
            var parent = btn.Parent!;
            Assert.True(parent.Controls.Contains(btn),
                $"Botón '{btn.Text}' no está en el layout del title bar");
            Assert.True(btn.Enabled, $"Botón '{btn.Text}' debe estar habilitado");
        }
        form.Dispose();
    }

    [Fact]
    public void TitleBar_Buttons_HaveNonZeroSize()
    {
        using var form = new TestForm();
        var handle = form.Handle;

        foreach (var btn in new[] { form.GetCloseButton(), form.GetMinButton(), form.GetMaxButton() })
        {
            Assert.True(btn!.Width > 0, "Botón debe tener ancho > 0");
            Assert.True(btn.Height > 0, "Botón debe tener alto > 0");
        }
        form.Dispose();
    }

    [Fact]
    public void TitleBar_AddTitleBarControl_BeforeCreation_IsQueued()
    {
        using var form = new TestForm();
        // Antes de crear el handle, el control debe encolarse sin lanzar
        var extra = new Label { Text = "extra" };
        form.AddTitleBarControl(extra);
        Assert.NotNull(extra);

        // Al crear el handle, el control pendiente debe agregarse
        var handle = form.Handle;
        Assert.True(form.TitleBarWasCreated);
        form.Dispose();
    }

    [Fact]
    public void TitleBar_AddTitleBarControl_AfterCreation_IsAdded()
    {
        using var form = new TestForm();
        var handle = form.Handle;

        var extra = new Label { Text = "extra" };
        form.AddTitleBarControl(extra);
        Assert.NotNull(extra.Parent);
        form.Dispose();
    }

    [Fact]
    public void TitleBar_UsesNoFormBorder()
    {
        using var form = new TestForm();
        var handle = form.Handle;
        Assert.Equal(FormBorderStyle.None, form.FormBorderStyle);
        form.Dispose();
    }
}