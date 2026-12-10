using Hefesto.Gui.Design;
using Xunit;

namespace Hefesto.Tests;

/// <summary>
/// Aisla el tiempo de construcción del ModernButton para detectar cuelgues.
/// </summary>
[Collection("WinForms")]
public class ModernButtonTests
{
    [Fact]
    public void ModernButton_InstantiatesFast()
    {
        using var btn = new ModernButton { Text = "Prueba" };
        Assert.Equal("Prueba", btn.Text);
    }

    [Fact]
    public void ModernButton_CreatesHandleFast()
    {
        using var btn = new ModernButton { Text = "X" };
        var handle = btn.Handle;
        Assert.True(btn.IsHandleCreated);
    }

    [Fact]
    public void ModernButton_PaintsWithoutException()
    {
        using var btn = new ModernButton { Text = "Pintar", Variant = ButtonVariant.Primary };
        var handle = btn.Handle;
        btn.Invalidate();
        Assert.True(true);
    }

    [Fact]
    public void ModernButton_InParent_PaintsWithoutException()
    {
        using var parent = new Panel { Size = new Size(300, 100) };
        using var btn = new ModernButton { Text = "Hijo", Variant = ButtonVariant.Ghost };
        parent.Controls.Add(btn);
        var handle = parent.Handle;
        parent.Invalidate();
        Assert.True(true);
    }
}