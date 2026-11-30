using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using HomeFitPlanner.Core.Models;

namespace HomeFitPlanner.UI.Controls;

public static class UITheme
{
    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    // THEME 1 (Default) — Neon Volt: Pitch Black · Electric Purple · Chartreuse
    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    public static readonly Color Background   = Color.FromArgb(7,   7,  11);    // Near-black base
    public static readonly Color SidebarBg    = Color.FromArgb(9,   9,  15);    // Sidebar deep dark
    public static readonly Color SidebarHover = Color.FromArgb(21, 22,  36);    // Dark hover surface
    public static readonly Color SidebarActive = Color.FromArgb(204, 255, 0);   // Neon Volt #CCFF00
    public static readonly Color SidebarText  = Color.FromArgb(123, 126, 153);  // Muted slate-purple
    public static readonly Color CardBg       = Color.FromArgb(17,  18,  32);   // Card deep slate
    public static readonly Color CardBorder   = Color.FromArgb(36,  38,  64);   // Purple-tinted border
    public static readonly Color TextMain     = Color.FromArgb(226, 232, 240);  // Slate-200
    public static readonly Color TextMuted    = Color.FromArgb(123, 126, 153);  // Muted
    public static readonly Color Primary      = Color.FromArgb(204, 255, 0);    // Neon Volt (chartreuse)
    public static readonly Color PrimaryHover = Color.FromArgb(216, 255, 51);   // Neon Volt Hover
    public static readonly Color Secondary    = Color.FromArgb(91,  46, 255);   // Electric Purple
    public static readonly Color Success      = Color.FromArgb(204, 255, 0);    // Neon Volt accent
    public static readonly Color Warning      = Color.FromArgb(245, 158,  11);  // Amber
    public static readonly Color Danger       = Color.FromArgb(239,  68,  68);  // Rose

    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    // THEME 2 — Burgundy Rose: Deep Burgundy · Blush Pink · Chartreuse
    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    public static readonly Color Th2_Background   = Color.FromArgb(13,   6,   8);
    public static readonly Color Th2_SidebarBg    = Color.FromArgb(15,   7,   9);
    public static readonly Color Th2_CardBg       = Color.FromArgb(26,  13,  17);
    public static readonly Color Th2_CardBorder   = Color.FromArgb(61,  26,  34);
    public static readonly Color Th2_Primary      = Color.FromArgb(232,   0,  58);  // Vivid Burgundy-Crimson
    public static readonly Color Th2_Secondary    = Color.FromArgb(232, 117, 154);  // Blush Pink
    public static readonly Color Th2_TextMuted    = Color.FromArgb(149, 120, 128);

    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    // THEME 3 — Raspberry Blanc: Raspberry Pink · Mellow White · Pastel Turquoise
    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    public static readonly Color Th3_Background   = Color.FromArgb(12,   6,   8);
    public static readonly Color Th3_SidebarBg    = Color.FromArgb(14,   7,   9);
    public static readonly Color Th3_CardBg       = Color.FromArgb(26,  16,  22);
    public static readonly Color Th3_CardBorder   = Color.FromArgb(58,  26,  38);
    public static readonly Color Th3_Primary      = Color.FromArgb(232,  24,  90);  // Raspberry Pink
    public static readonly Color Th3_Secondary    = Color.FromArgb( 94, 207, 204);  // Pastel Turquoise
    public static readonly Color Th3_TextMain     = Color.FromArgb(248, 240, 244);  // Mellow White
    public static readonly Color Th3_TextMuted    = Color.FromArgb(160, 120, 136);

    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    // THEME 4 — Dusk: Dusty Purple · Charcoal · Gold
    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    public static readonly Color Th4_Background   = Color.FromArgb(10,   9,  14);
    public static readonly Color Th4_SidebarBg    = Color.FromArgb(13,  12,  18);
    public static readonly Color Th4_CardBg       = Color.FromArgb(26,  23,  36);  // Dusty purple card
    public static readonly Color Th4_CardBorder   = Color.FromArgb(46,  40,  64);
    public static readonly Color Th4_Primary      = Color.FromArgb(212, 175,  55);  // Metallic Gold
    public static readonly Color Th4_Secondary    = Color.FromArgb(123,  94, 167);  // Dusty Purple
    public static readonly Color Th4_TextMuted    = Color.FromArgb(126, 120, 138);

    // Day Colors
    public static readonly Color StrengthDay = Color.FromArgb( 59, 130, 246);   // Blue
    public static readonly Color CardioDay   = Color.FromArgb(249, 115,  22);   // Orange
    public static readonly Color MixedDay    = Color.FromArgb( 91,  46, 255);   // Electric Purple
    public static readonly Color RestDay     = Color.FromArgb(100, 116, 139);   // Slate

    // Fonts
    public static readonly Font HeaderFont   = new("Segoe UI", 16, FontStyle.Bold);
    public static readonly Font TitleFont    = new("Segoe UI", 12, FontStyle.Bold);
    public static readonly Font SubtitleFont = new("Segoe UI", 10, FontStyle.Bold);
    public static readonly Font BodyFont     = new("Segoe UI",  9.5f, FontStyle.Regular);
    public static readonly Font SmallFont    = new("Segoe UI",  8.5f, FontStyle.Regular);
    public static readonly Font MetricFont   = new("Segoe UI", 20, FontStyle.Bold);

    public static Color GetDayColor(DayFocusType type)
    {
        return type switch
        {
            DayFocusType.Strength => StrengthDay,
            DayFocusType.Cardio   => CardioDay,
            DayFocusType.Mixed    => MixedDay,
            _                     => RestDay
        };
    }

    public static Panel CreateCard(int x, int y, int width, int height)
    {
        var panel = new Panel
        {
            Location  = new Point(x, y),
            Size      = new Size(width, height),
            BackColor = CardBg,
            BorderStyle = BorderStyle.FixedSingle
        };
        return panel;
    }

    public static Button CreatePrimaryButton(string text, int x, int y, int width = 140, int height = 36)
    {
        var btn = new Button
        {
            Text      = text,
            Location  = new Point(x, y),
            Size      = new Size(width, height),
            BackColor = Primary,
            ForeColor = Color.Black,
            FlatStyle = FlatStyle.Flat,
            Font      = SubtitleFont,
            Cursor    = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    public static Button CreateSecondaryButton(string text, int x, int y, int width = 120, int height = 36)
    {
        var btn = new Button
        {
            Text      = text,
            Location  = new Point(x, y),
            Size      = new Size(width, height),
            BackColor = Color.FromArgb(21, 22, 36),
            ForeColor = TextMain,
            FlatStyle = FlatStyle.Flat,
            Font      = SubtitleFont,
            Cursor    = Cursors.Hand
        };
        btn.FlatAppearance.BorderColor = CardBorder;
        return btn;
    }
}

