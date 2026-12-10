using Hefesto.Gui.Design;
using ButtonState = Hefesto.Gui.Design.ButtonState;
using Xunit;

namespace Hefesto.Tests;

/// <summary>
/// Pruebas del Design System - Theme tokens y consistencia visual.
/// Verifican que el rediseño mantiene proporciones y colores coherentes.
/// </summary>
[Collection("WinForms")]
public class ThemeTests
{
    [Fact]
    public void Theme_StartsInLightMode()
    {
        Theme.SetTheme(false);
        Assert.False(Theme.IsDark);
    }

    [Fact]
    public void Theme_Toggle_SwitchesBetweenLightAndDark()
    {
        Theme.SetTheme(false);
        var lightBg = Theme.Background;

        Theme.ToggleTheme();
        Assert.True(Theme.IsDark);
        var darkBg = Theme.Background;

        Assert.NotEqual(lightBg, darkBg);

        Theme.ToggleTheme();
        Assert.False(Theme.IsDark);
        Assert.Equal(lightBg, Theme.Background);
    }

    [Fact]
    public void Theme_DarkMode_HasValidColors()
    {
        Theme.SetTheme(true);

        // Verificar colores opacos (no transparentes) en superficies clave
        Assert.True(Theme.Background.A == 255, "Background debe ser opaco");
        Assert.True(Theme.Surface.A == 255, "Surface debe ser opaco");
        Assert.True(Theme.TextPrimary.A == 255, "TextPrimary debe ser opaco");
        Assert.True(Theme.Primary.A == 255, "Primary debe ser opaco");

        Theme.SetTheme(false);
    }

    [Fact]
    public void Theme_LightMode_HasValidColors()
    {
        Theme.SetTheme(false);

        Assert.True(Theme.Background.A == 255, "Background debe ser opaco");
        Assert.True(Theme.Surface.A == 255, "Surface debe ser opaco");
        Assert.True(Theme.TextPrimary.A == 255, "TextPrimary debe ser opaco");
        Assert.True(Theme.Primary.A == 255, "Primary debe ser opaco");
    }

    [Fact]
    public void Theme_BorderColors_NeverTransparent()
    {
        // REGLA CRÍTICA: los colores de borde nunca deben ser transparentes
        Theme.SetTheme(false);
        Assert.True(Theme.Primary.A == 255);
        Assert.True(Theme.Danger.A == 255);
        Assert.True(Theme.Success.A == 255);

        Theme.SetTheme(true);
        Assert.True(Theme.Primary.A == 255);
        Assert.True(Theme.Danger.A == 255);
        Assert.True(Theme.Success.A == 255);

        Theme.SetTheme(false);
    }

    [Fact]
    public void Theme_Spacing_IsProportional()
    {
        // Sistema de espaciado base 4px
        Assert.Equal(4, Theme.Space1);
        Assert.Equal(8, Theme.Space2);
        Assert.Equal(12, Theme.Space3);
        Assert.Equal(16, Theme.Space4);
        Assert.Equal(24, Theme.Space6);
        Assert.Equal(32, Theme.Space8);
    }

    [Fact]
    public void Theme_Radii_AreConsistent()
    {
        Assert.Equal(4, Theme.RadiusXS);
        Assert.Equal(6, Theme.RadiusS);
        Assert.Equal(8, Theme.RadiusM);
        Assert.Equal(12, Theme.RadiusL);
    }

    [Fact]
    public void Theme_Fonts_AreNotNull()
    {
        Assert.NotNull(Theme.FontFamilyBase);
        Assert.NotNull(Theme.HeadingL);
        Assert.NotNull(Theme.HeadingM);
        Assert.NotNull(Theme.BodyM);
        Assert.NotNull(Theme.ButtonM);
    }

    [Fact]
    public void GetButtonColors_Ghost_UsesOpaqueColors()
    {
        Theme.SetTheme(false);

        var (back, fore, border) = Theme.GetButtonColors(ButtonVariant.Ghost, ButtonState.Default);

        // Ghost no debe tener colores transparentes en border/fore
        Assert.True(fore.A == 255, "Ghost Foreground debe ser opaco");

        var hover = Theme.GetButtonColors(ButtonVariant.Ghost, ButtonState.Hover);
        Assert.True(hover.Fore.A == 255, "Ghost Hover Foreground debe ser opaco");
    }

    [Fact]
    public void GetButtonColors_AllVariants_ReturnOpaqueForeground()
    {
        Theme.SetTheme(false);

        var variants = new[]
        {
            ButtonVariant.Primary, ButtonVariant.Secondary, ButtonVariant.Success,
            ButtonVariant.Warning, ButtonVariant.Danger, ButtonVariant.Info,
            ButtonVariant.Ghost, ButtonVariant.Outline
        };

        foreach (var variant in variants)
        {
            var (_, fore, _) = Theme.GetButtonColors(variant, ButtonState.Default);
            Assert.True(fore.A == 255, $"{variant} debe tener foreground opaco");
        }
    }
}