using Hefesto.Gui;
using Hefesto.Gui.Design;
using Xunit;

namespace Hefesto.Tests;

/// <summary>
/// Pruebas de proporciones y consistencia del layout.
/// Verifican que el rediseño mantiene relaciones visuales correctas.
/// </summary>
[Collection("WinForms")]
public class LayoutTests
{
    [Fact]
    public void AppShellLayout_DefaultProportions_AreCorrect()
    {
        using var shell = new AppShellLayout();

        // Proporciones estándar
        Assert.Equal(220, AppShellLayout.SidebarWidthExpanded);
        Assert.Equal(64, AppShellLayout.SidebarWidthCollapsed);
        Assert.Equal(72, AppShellLayout.HeaderHeight);   // título (30) + subtítulo (20) + margen
        Assert.Equal(24, AppShellLayout.ContentPadding);
    }

    [Fact]
    public void AppShellLayout_HeaderHasRoomForTitleAndSubtitle()
    {
        // El header debe albergar título (30px) + subtítulo (20px) sin solape
        Assert.True(AppShellLayout.HeaderHeight >= 50, "Header muy bajo para título+subtítulo");
    }

    [Fact]
    public void AppShellLayout_NavButtons_DoNotOverflowSidebar()
    {
        using var shell = new AppShellLayout();
        shell.Size = new Size(1200, 700);
        var handle = shell.Handle; // forzar layout

        shell.AddNavItem("Página uno", "📋", new Panel());
        shell.AddNavItem("Página dos", "🚗", new Panel());
        shell.AddNavItem("Página tres", "🔧", new Panel());

        // Ningún botón debe exceder el ancho del sidebar
        var maxAllowed = AppShellLayout.SidebarWidthExpanded;
        foreach (Control c in shell.Controls)
        {
            if (c is Panel p)
            {
                foreach (Control inner in p.Controls)
                {
                    if (inner is TableLayoutPanel tlp)
                    {
                        foreach (Control b in tlp.Controls)
                        {
                            Assert.True(b.Width <= maxAllowed,
                                $"Botón de nav desborda el sidebar: {b.Width}px > {maxAllowed}px");
                        }
                    }
                }
            }
        }
    }

    [Fact]
    public void AppShellLayout_AddNavItem_CreatesPages()
    {
        using var shell = new AppShellLayout();
        using var page1 = new Panel();
        using var page2 = new Panel();
        using var page3 = new Panel();

        shell.AddNavItem("Página 1", "📋", page1);
        shell.AddNavItem("Página 2", "🚗", page2);
        shell.AddNavItem("Página 3", "🔧", page3);

        // Primer item debe estar seleccionado por defecto
        Assert.Equal(0, shell.SelectedIndex);
        Assert.Same(page1, shell.SelectedPage);
    }

    [Fact]
    public void AppShellLayout_SelectPage_ChangesContent()
    {
        using var shell = new AppShellLayout();
        using var page1 = new Panel();
        using var page2 = new Panel();

        shell.AddNavItem("Órdenes", "📋", page1);
        shell.AddNavItem("Vehículos", "🚗", page2);

        shell.SelectPage(1);

        Assert.Equal(1, shell.SelectedIndex);
        Assert.Same(page2, shell.SelectedPage);
    }

    [Fact]
    public void AppShellLayout_SidebarToggle_UpdatesState()
    {
        using var shell = new AppShellLayout();

        Assert.False(shell.SidebarCollapsed);
        shell.SidebarCollapsed = true;
        Assert.True(shell.SidebarCollapsed);
        shell.SidebarCollapsed = false;
        Assert.False(shell.SidebarCollapsed);
    }

    [Fact]
    public void Theme_FontScale_IsHierarchical()
    {
        // Jerarquía tipográfica: XL > L > M > S
        Assert.True(Theme.HeadingXL.Size > Theme.HeadingL.Size);
        Assert.True(Theme.HeadingL.Size > Theme.HeadingM.Size);
        Assert.True(Theme.HeadingM.Size > Theme.HeadingS.Size);
        Assert.True(Theme.HeadingS.Size > Theme.BodyM.Size);
        Assert.True(Theme.BodyM.Size > Theme.BodyS.Size);
    }

    [Fact]
    public void Theme_Spacing_IsProgressive()
    {
        // Espaciado progresivo (cada step es mayor que el anterior)
        Assert.True(Theme.Space1 < Theme.Space2);
        Assert.True(Theme.Space2 < Theme.Space3);
        Assert.True(Theme.Space3 < Theme.Space4);
        Assert.True(Theme.Space4 < Theme.Space6);
        Assert.True(Theme.Space6 < Theme.Space8);
    }

    [Fact]
    public void Theme_DarkAndLight_BothHaveCompleteTokenSets()
    {
        var variants = new[] { false, true };
        foreach (var dark in variants)
        {
            Theme.SetTheme(dark);

            // Todos los tokens deben estar inicializados (no ser el default de Color)
            Assert.True(Theme.Background != default, $"Background ({dark})");
            Assert.True(Theme.Surface != default, $"Surface ({dark})");
            Assert.True(Theme.Primary != default, $"Primary ({dark})");
            Assert.True(Theme.TextPrimary != default, $"TextPrimary ({dark})");
            Assert.True(Theme.InputBackground != default, $"InputBackground ({dark})");
        }
        Theme.SetTheme(false);
    }

    [Fact]
    public void ButtonVariant_AllValues_AreDistinct()
    {
        var values = Enum.GetValues<ButtonVariant>();
        Assert.Equal(8, values.Length); // Primary..Outline
    }

    [Fact]
    public void StructuredCard_TitleAndSubtitle_DoNotOverlap()
    {
        // Regresión: antes título y subtítulo compartían el header con Dock=Top
        // y podían solaparse. Ahora deben estar en filas distintas.
        using var card = new StructuredCard { Title = "Título de prueba", Subtitle = "Subtítulo de prueba" };
        var handle = card.Handle; // forzar layout

        var labels = card.HeaderPanel.Controls.OfType<Label>().ToList();
        Assert.Equal(2, labels.Count);

        var title = labels.First(l => l.Text == "Título de prueba");
        var subtitle = labels.First(l => l.Text == "Subtítulo de prueba");

        // Posiciones verticales: el título debe estar estrictamente arriba del subtítulo
        Assert.True(title.Bottom <= subtitle.Top + 1,
            $"Título ({title.Bottom}) y subtítulo ({subtitle.Top}) se solapan");
    }

    [Fact]
    public void StructuredCard_Content_FillsCard()
    {
        using var card = new StructuredCard();
        card.Size = new Size(600, 400);
        var handle = card.Handle;

        using var grid = new ModernDataGridView { Dock = DockStyle.Fill };
        card.SetContent(grid);
        Assert.Same(grid, card.ContentPanel.Controls[0]);
        Assert.True(grid.Width > 0 && grid.Height > 0);
    }

    [Fact]
    public void MainForm_OpensInSizedWindow_NotMaximized()
    {
        // Regresión: abrir maximizado hacía ver la UI "estirada".
        Theme.SetTheme(false);
        using var form = new MainForm();
        var handle = form.Handle;

        Assert.NotEqual(FormWindowState.Maximized, form.WindowState);
        Assert.True(form.Width >= 1024, $"Ancho inicial demasiado pequeño: {form.Width}");
        Assert.True(form.Height >= 640, $"Alto inicial demasiado pequeño: {form.Height}");
    }
}