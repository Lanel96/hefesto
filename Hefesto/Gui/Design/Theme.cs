using System.Drawing;
using System.Drawing.Drawing2D;

namespace Hefesto.Gui.Design;

/// <summary>
/// Sistema de diseño centralizado - Tokens de color, tipografía, espaciado y radios.
/// Soporta Light/Dark mode con cambio en tiempo real.
/// </summary>
public static class Theme
{
    // ===== MODO ACTUAL =====
    public static bool IsDark { get; private set; } = false;

    public static event Action? ThemeChanged;

    public static void ToggleTheme()
    {
        IsDark = !IsDark;
        RefreshTokens();
        ThemeChanged?.Invoke();
    }

    public static void SetTheme(bool dark)
    {
        if (IsDark == dark) return;
        IsDark = dark;
        RefreshTokens();
        ThemeChanged?.Invoke();
    }

    // ===== TOKENS DE COLOR (se actualizan en RefreshTokens) =====
    public static Color Background { get; private set; }
    public static Color Surface { get; private set; }
    public static Color SurfaceHover { get; private set; }
    public static Color SurfacePressed { get; private set; }
    public static Color SurfaceBorder { get; private set; }
    public static Color SurfaceBorderFocus { get; private set; }

    public static Color Primary { get; private set; }
    public static Color PrimaryHover { get; private set; }
    public static Color PrimaryPressed { get; private set; }
    public static Color PrimaryForeground { get; private set; }

    public static Color Secondary { get; private set; }
    public static Color SecondaryHover { get; private set; }
    public static Color SecondaryPressed { get; private set; }
    public static Color SecondaryForeground { get; private set; }

    public static Color Success { get; private set; }
    public static Color SuccessHover { get; private set; }
    public static Color SuccessPressed { get; private set; }
    public static Color SuccessForeground { get; private set; }

    public static Color Warning { get; private set; }
    public static Color WarningHover { get; private set; }
    public static Color WarningPressed { get; private set; }
    public static Color WarningForeground { get; private set; }

    public static Color Danger { get; private set; }
    public static Color DangerHover { get; private set; }
    public static Color DangerPressed { get; private set; }
    public static Color DangerForeground { get; private set; }

    public static Color Info { get; private set; }
    public static Color InfoHover { get; private set; }
    public static Color InfoPressed { get; private set; }
    public static Color InfoForeground { get; private set; }

    public static Color TextPrimary { get; private set; }
    public static Color TextSecondary { get; private set; }
    public static Color TextMuted { get; private set; }
    public static Color TextInverse { get; private set; }
    public static Color TextDisabled { get; private set; }

    public static Color InputBackground { get; private set; }
    public static Color InputBorder { get; private set; }
    public static Color InputBorderFocus { get; private set; }
    public static Color InputBorderError { get; private set; }
    public static Color InputPlaceholder { get; private set; }

    public static Color GridHeaderBackground { get; private set; }
    public static Color GridHeaderForeground { get; private set; }
    public static Color GridRowBackground { get; private set; }
    public static Color GridRowAlternating { get; private set; }
    public static Color GridRowHover { get; private set; }
    public static Color GridRowSelected { get; private set; }
    public static Color GridRowSelectedForeground { get; private set; }
    public static Color GridBorder { get; private set; }
    public static Color GridGridLines { get; private set; }

    public static Color CardBackground { get; private set; }
    public static Color CardBorder { get; private set; }
    public static Color CardShadow { get; private set; }

    public static Color ModalOverlay { get; private set; }

    public static Color Transparent => Color.Transparent;

    public static Color FocusRing { get; private set; }

    // Estado
    public static Color StateInfoBackground { get; private set; }
    public static Color StateInfoForeground { get; private set; }
    public static Color StateSuccessBackground { get; private set; }
    public static Color StateSuccessForeground { get; private set; }
    public static Color StateWarningBackground { get; private set; }
    public static Color StateWarningForeground { get; private set; }
    public static Color StateErrorBackground { get; private set; }
    public static Color StateErrorForeground { get; private set; }

    // ===== TIPOGRAFÍA =====
    public static Font FontFamilyBase => new("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
    public static Font FontFamilyMono => new("Cascadia Code", 9f, FontStyle.Regular, GraphicsUnit.Point);

    public static Font HeadingXL => new("Segoe UI", 22f, FontStyle.Bold, GraphicsUnit.Point);
    public static Font HeadingL => new("Segoe UI", 16f, FontStyle.Bold, GraphicsUnit.Point);
    public static Font HeadingM => new("Segoe UI", 14f, FontStyle.Bold, GraphicsUnit.Point);
    public static Font HeadingS => new("Segoe UI", 12f, FontStyle.Bold, GraphicsUnit.Point);
    public static Font HeadingXS => new("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);

    public static Font BodyL => new("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
    public static Font BodyM => new("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
    public static Font BodyS => new("Segoe UI", 8f, FontStyle.Regular, GraphicsUnit.Point);
    public static Font BodyXS => new("Segoe UI", 7f, FontStyle.Regular, GraphicsUnit.Point);

    public static Font LabelM => new("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point);
    public static Font LabelS => new("Segoe UI", 7f, FontStyle.Bold, GraphicsUnit.Point);

    public static Font ButtonM => new("Segoe UI", 9f, FontStyle.Bold, GraphicsUnit.Point);
    public static Font ButtonS => new("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point);

    public static Font CaptionM => new("Segoe UI", 8f, FontStyle.Regular, GraphicsUnit.Point);
    public static Font CaptionS => new("Segoe UI", 7f, FontStyle.Regular, GraphicsUnit.Point);
    public static Font CaptionItalic => new("Segoe UI", 7f, FontStyle.Italic, GraphicsUnit.Point);

    // ===== ESPACIADO (base 4px) =====
    public const int Space0 = 0;
    public const int Space1 = 4;
    public const int Space2 = 8;
    public const int Space3 = 12;
    public const int Space4 = 16;
    public const int Space5 = 20;
    public const int Space6 = 24;
    public const int Space8 = 32;
    public const int Space10 = 40;
    public const int Space12 = 48;
    public const int Space16 = 64;

    // ===== RADIOS =====
    public const int RadiusNone = 0;
    public const int RadiusXS = 4;
    public const int RadiusS = 6;
    public const int RadiusM = 8;
    public const int RadiusL = 12;
    public const int RadiusXL = 16;
    public const int RadiusFull = 9999;

    // ===== SOMBRAS =====
    public static readonly Padding ShadowSmall = new(0, 1, 0, 2);
    public static readonly Padding ShadowMedium = new(0, 4, 0, 8);
    public static readonly Padding ShadowLarge = new(0, 8, 0, 16);

    // ===== TRANSICIONES (simuladas via Timer) =====
    public const int TransitionFast = 100;   // ms
    public const int TransitionNormal = 200; // ms
    public const int TransitionSlow = 300;   // ms

    // ===== Z-INDEX (simulado via BringToFront) =====
    public const int ZDropdown = 100;
    public const int ZModal = 200;
    public const int ZToast = 300;
    public const int ZTooltip = 400;

    // ===== INICIALIZACIÓN =====
    static Theme()
    {
        RefreshTokens();
    }

    private static void RefreshTokens()
    {
        if (IsDark)
        {
            // ===== DARK MODE =====
            Background = Color.FromArgb(18, 18, 20);
            Surface = Color.FromArgb(28, 28, 30);
            SurfaceHover = Color.FromArgb(38, 38, 42);
            SurfacePressed = Color.FromArgb(48, 48, 52);
            SurfaceBorder = Color.FromArgb(64, 64, 70);
            SurfaceBorderFocus = Color.FromArgb(96, 165, 250);

            Primary = Color.FromArgb(59, 130, 246);        // blue-500
            PrimaryHover = Color.FromArgb(96, 165, 250);   // blue-400
            PrimaryPressed = Color.FromArgb(37, 99, 235);  // blue-600
            PrimaryForeground = Color.White;

            Secondary = Color.FromArgb(82, 82, 91);        // zinc-600
            SecondaryHover = Color.FromArgb(113, 113, 122); // zinc-500
            SecondaryPressed = Color.FromArgb(63, 63, 70);  // zinc-700
            SecondaryForeground = Color.White;

            Success = Color.FromArgb(34, 197, 94);         // green-500
            SuccessHover = Color.FromArgb(74, 222, 128);   // green-400
            SuccessPressed = Color.FromArgb(22, 163, 74);  // green-600
            SuccessForeground = Color.White;

            Warning = Color.FromArgb(234, 179, 8);         // amber-500
            WarningHover = Color.FromArgb(250, 204, 21);   // amber-400
            WarningPressed = Color.FromArgb(202, 138, 4);  // amber-600
            WarningForeground = Color.FromArgb(20, 20, 20);

            Danger = Color.FromArgb(239, 68, 68);          // red-500
            DangerHover = Color.FromArgb(248, 113, 113);   // red-400
            DangerPressed = Color.FromArgb(220, 38, 38);   // red-600
            DangerForeground = Color.White;

            Info = Color.FromArgb(6, 182, 212);            // cyan-500
            InfoHover = Color.FromArgb(34, 211, 238);      // cyan-400
            InfoPressed = Color.FromArgb(8, 145, 178);     // cyan-600
            InfoForeground = Color.FromArgb(20, 20, 20);

            TextPrimary = Color.FromArgb(250, 250, 250);   // zinc-50
            TextSecondary = Color.FromArgb(212, 212, 216); // zinc-400
            TextMuted = Color.FromArgb(161, 161, 170);     // zinc-500
            TextInverse = Color.FromArgb(18, 18, 20);      // zinc-950
            TextDisabled = Color.FromArgb(113, 113, 122);  // zinc-600

            InputBackground = Color.FromArgb(24, 24, 27);  // zinc-900
            InputBorder = Color.FromArgb(64, 64, 70);      // zinc-700
            InputBorderFocus = Color.FromArgb(96, 165, 250);
            InputBorderError = Color.FromArgb(239, 68, 68);
            InputPlaceholder = Color.FromArgb(113, 113, 122);

            GridHeaderBackground = Color.FromArgb(24, 24, 27);
            GridHeaderForeground = Color.FromArgb(212, 212, 216);
            GridRowBackground = Color.FromArgb(28, 28, 30);
            GridRowAlternating = Color.FromArgb(32, 32, 36);
            GridRowHover = Color.FromArgb(38, 38, 42);
            GridRowSelected = Color.FromArgb(59, 130, 246);
            GridRowSelectedForeground = Color.White;
            GridBorder = Color.FromArgb(64, 64, 70);
            GridGridLines = Color.FromArgb(52, 52, 58);

            CardBackground = Color.FromArgb(28, 28, 30);
            CardBorder = Color.FromArgb(64, 64, 70);
            CardShadow = Color.FromArgb(0, 0, 0);

            ModalOverlay = Color.FromArgb(0, 0, 0, 180);

            FocusRing = Color.FromArgb(96, 165, 250);

            StateInfoBackground = Color.FromArgb(14, 36, 56);
            StateInfoForeground = Color.FromArgb(125, 211, 252);
            StateSuccessBackground = Color.FromArgb(14, 46, 28);
            StateSuccessForeground = Color.FromArgb(134, 239, 172);
            StateWarningBackground = Color.FromArgb(54, 43, 6);
            StateWarningForeground = Color.FromArgb(253, 224, 71);
            StateErrorBackground = Color.FromArgb(60, 17, 17);
            StateErrorForeground = Color.FromArgb(254, 178, 178);
        }
        else
        {
            // ===== LIGHT MODE (DEFAULT) =====
            Background = Color.FromArgb(250, 250, 252);    // zinc-50
            Surface = Color.White;
            SurfaceHover = Color.FromArgb(244, 244, 245);  // zinc-100
            SurfacePressed = Color.FromArgb(228, 228, 231); // zinc-200
            SurfaceBorder = Color.FromArgb(212, 212, 216);  // zinc-300
            SurfaceBorderFocus = Color.FromArgb(59, 130, 246);

            Primary = Color.FromArgb(30, 60, 110);         // brand navy
            PrimaryHover = Color.FromArgb(45, 85, 145);
            PrimaryPressed = Color.FromArgb(25, 50, 95);
            PrimaryForeground = Color.White;

            Secondary = Color.FromArgb(82, 82, 91);        // zinc-600
            SecondaryHover = Color.FromArgb(113, 113, 122);
            SecondaryPressed = Color.FromArgb(63, 63, 70);
            SecondaryForeground = Color.White;

            Success = Color.FromArgb(0, 150, 80);          // brand green
            SuccessHover = Color.FromArgb(0, 170, 90);
            SuccessPressed = Color.FromArgb(0, 130, 70);
            SuccessForeground = Color.White;

            Warning = Color.FromArgb(200, 120, 0);         // brand amber
            WarningHover = Color.FromArgb(220, 140, 20);
            WarningPressed = Color.FromArgb(180, 100, 0);
            WarningForeground = Color.White;

            Danger = Color.FromArgb(180, 40, 40);          // brand red
            DangerHover = Color.FromArgb(200, 60, 60);
            DangerPressed = Color.FromArgb(160, 30, 30);
            DangerForeground = Color.White;

            Info = Color.FromArgb(6, 182, 212);            // cyan-500
            InfoHover = Color.FromArgb(34, 211, 238);
            InfoPressed = Color.FromArgb(8, 145, 178);
            InfoForeground = Color.White;

            TextPrimary = Color.FromArgb(18, 18, 20);      // zinc-950
            TextSecondary = Color.FromArgb(82, 82, 91);    // zinc-600
            TextMuted = Color.FromArgb(113, 113, 122);     // zinc-500
            TextInverse = Color.White;
            TextDisabled = Color.FromArgb(161, 161, 170);  // zinc-400

            InputBackground = Color.White;
            InputBorder = Color.FromArgb(212, 212, 216);   // zinc-300
            InputBorderFocus = Color.FromArgb(59, 130, 246);
            InputBorderError = Color.FromArgb(180, 40, 40);
            InputPlaceholder = Color.FromArgb(161, 161, 170);

            GridHeaderBackground = Color.FromArgb(30, 60, 110);
            GridHeaderForeground = Color.White;
            GridRowBackground = Color.White;
            GridRowAlternating = Color.FromArgb(248, 248, 248);
            GridRowHover = Color.FromArgb(235, 242, 255);
            GridRowSelected = Color.FromArgb(30, 60, 110);
            GridRowSelectedForeground = Color.White;
            GridBorder = Color.FromArgb(212, 212, 216);
            GridGridLines = Color.FromArgb(220, 220, 220);

            CardBackground = Color.White;
            CardBorder = Color.FromArgb(212, 212, 216);
            CardShadow = Color.FromArgb(0, 0, 0, 30);

            ModalOverlay = Color.FromArgb(0, 0, 0, 120);

            FocusRing = Color.FromArgb(59, 130, 246);

            StateInfoBackground = Color.FromArgb(235, 242, 255);
            StateInfoForeground = Color.FromArgb(30, 60, 110);
            StateSuccessBackground = Color.FromArgb(220, 255, 220);
            StateSuccessForeground = Color.FromArgb(0, 100, 0);
            StateWarningBackground = Color.FromArgb(255, 250, 230);
            StateWarningForeground = Color.FromArgb(150, 100, 0);
            StateErrorBackground = Color.FromArgb(255, 220, 220);
            StateErrorForeground = Color.FromArgb(150, 0, 0);
        }
    }

    // ===== HELPERS DE DIBUJO =====

    /// <summary>Dibuja un rectángulo redondeado con fondo y borde opcional.</summary>
    public static void DrawRoundedRect(Graphics g, Rectangle rect, Color backColor, Color? borderColor = null, int radius = RadiusM, int borderWidth = 1)
    {
        using var path = CreateRoundedRectPath(rect, radius);
        using var brush = new SolidBrush(backColor);
        g.FillPath(brush, path);

        if (borderColor.HasValue)
        {
            using var pen = new Pen(borderColor.Value, borderWidth);
            pen.Alignment = PenAlignment.Inset;
            g.DrawPath(pen, path);
        }
    }

    /// <summary>Crea un GraphicsPath con esquinas redondeadas.</summary>
    public static GraphicsPath CreateRoundedRectPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        if (d <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        // Asegurar que el radio no exceda la mitad del ancho/alto
        d = Math.Min(d, Math.Min(rect.Width, rect.Height));

        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <summary>Dibuja una sombra suave detrás de un control (simulada).</summary>
    public static void DrawDropShadow(Graphics g, Rectangle rect, int blurRadius = 8, int opacity = 30)
    {
        // WinForms no tiene blur real; simulamos con rectángulos semi-transparentes en capas
        Color shadowColor = Color.FromArgb(opacity, CardShadow);
        for (int i = 1; i <= blurRadius; i++)
        {
            int alpha = opacity * (blurRadius - i + 1) / blurRadius / 2;
            using var pen = new Pen(Color.FromArgb(alpha, CardShadow), 1);
            var r = new Rectangle(rect.X + i, rect.Y + i, rect.Width - i * 2, rect.Height - i);
            using var path = CreateRoundedRectPath(r, RadiusM);
            g.DrawPath(pen, path);
        }
    }

    /// <summary>Obtiene color de botón según variante y estado.</summary>
    public static (Color Back, Color Fore, Color Border) GetButtonColors(ButtonVariant variant, ButtonState state)
    {
        return (variant, state) switch
        {
            (ButtonVariant.Primary, ButtonState.Default) => (Primary, PrimaryForeground, Primary),
            (ButtonVariant.Primary, ButtonState.Hover) => (PrimaryHover, PrimaryForeground, PrimaryHover),
            (ButtonVariant.Primary, ButtonState.Pressed) => (PrimaryPressed, PrimaryForeground, PrimaryPressed),
            (ButtonVariant.Primary, ButtonState.Disabled) => (SurfaceBorder, TextDisabled, SurfaceBorder),

            (ButtonVariant.Secondary, ButtonState.Default) => (Secondary, SecondaryForeground, Secondary),
            (ButtonVariant.Secondary, ButtonState.Hover) => (SecondaryHover, SecondaryForeground, SecondaryHover),
            (ButtonVariant.Secondary, ButtonState.Pressed) => (SecondaryPressed, SecondaryForeground, SecondaryPressed),
            (ButtonVariant.Secondary, ButtonState.Disabled) => (SurfaceBorder, TextDisabled, SurfaceBorder),

            (ButtonVariant.Success, ButtonState.Default) => (Success, SuccessForeground, Success),
            (ButtonVariant.Success, ButtonState.Hover) => (SuccessHover, SuccessForeground, SuccessHover),
            (ButtonVariant.Success, ButtonState.Pressed) => (SuccessPressed, SuccessForeground, SuccessPressed),
            (ButtonVariant.Success, ButtonState.Disabled) => (SurfaceBorder, TextDisabled, SurfaceBorder),

            (ButtonVariant.Warning, ButtonState.Default) => (Warning, WarningForeground, Warning),
            (ButtonVariant.Warning, ButtonState.Hover) => (WarningHover, WarningForeground, WarningHover),
            (ButtonVariant.Warning, ButtonState.Pressed) => (WarningPressed, WarningForeground, WarningPressed),
            (ButtonVariant.Warning, ButtonState.Disabled) => (SurfaceBorder, TextDisabled, SurfaceBorder),

            (ButtonVariant.Danger, ButtonState.Default) => (Danger, DangerForeground, Danger),
            (ButtonVariant.Danger, ButtonState.Hover) => (DangerHover, DangerForeground, DangerHover),
            (ButtonVariant.Danger, ButtonState.Pressed) => (DangerPressed, DangerForeground, DangerPressed),
            (ButtonVariant.Danger, ButtonState.Disabled) => (SurfaceBorder, TextDisabled, SurfaceBorder),

            (ButtonVariant.Info, ButtonState.Default) => (Info, InfoForeground, Info),
            (ButtonVariant.Info, ButtonState.Hover) => (InfoHover, InfoForeground, InfoHover),
            (ButtonVariant.Info, ButtonState.Pressed) => (InfoPressed, InfoForeground, InfoPressed),
            (ButtonVariant.Info, ButtonState.Disabled) => (SurfaceBorder, TextDisabled, SurfaceBorder),

            (ButtonVariant.Ghost, ButtonState.Default) => (Color.Transparent, TextPrimary, Color.Transparent),
            (ButtonVariant.Ghost, ButtonState.Hover) => (SurfaceHover, TextPrimary, Color.Transparent),
            (ButtonVariant.Ghost, ButtonState.Pressed) => (SurfacePressed, TextPrimary, Color.Transparent),
            (ButtonVariant.Ghost, ButtonState.Disabled) => (Color.Transparent, TextDisabled, Color.Transparent),

            (ButtonVariant.Outline, ButtonState.Default) => (Color.Transparent, Primary, Primary),
            (ButtonVariant.Outline, ButtonState.Hover) => (Color.FromArgb(30, Primary), Primary, Primary),
            (ButtonVariant.Outline, ButtonState.Pressed) => (Color.FromArgb(50, Primary), Primary, Primary),
            (ButtonVariant.Outline, ButtonState.Disabled) => (Color.Transparent, TextDisabled, SurfaceBorder),

            _ => (Surface, TextPrimary, SurfaceBorder),
        };
    }
}

/// <summary>Variantes de botón del Design System.</summary>
public enum ButtonVariant
{
    Primary,
    Secondary,
    Success,
    Warning,
    Danger,
    Info,
    Ghost,
    Outline
}

/// <summary>Estados interactivos de un control.</summary>
public enum ButtonState
{
    Default,
    Hover,
    Pressed,
    Disabled,
    Focused
}