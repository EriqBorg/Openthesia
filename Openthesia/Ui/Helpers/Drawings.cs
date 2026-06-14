using ImGuiNET;
using Melanchall.DryWetMidi.Interaction;
using Openthesia.Core;
using Openthesia.Enums;
using Openthesia.Settings;
using System.Numerics;

namespace Openthesia.Ui.Helpers;

public class Drawings
{
    private static float GlowIntensity => CoreSettings.NotesGlowIntensity / 100f;

    // Constants for glow metrics
    private const float BASE_SPREAD_MIN_WIDTH = 32f;
    private const float NOTE_WIDTH_SPREAD_FACTOR = 1.25f;
    private const float MAX_SPREAD_BASE_FACTOR = 0.3f;
    private const float MAX_SPREAD_INTENSITY_FACTOR = 0.7f;
    private const float SIGMA_SPREAD_FACTOR = 0.38f;
    private const float PEAK_ALPHA_INTENSITY_FACTOR = 0.1f;

    // Constants for glow rendering
    private const float GLOW_BRIGHTNESS_FACTOR = 0.2f;
    private const int GLOW_LAYERS = 20;
    private const float MIN_ALPHA_THRESHOLD = 0.004f;
    private const float ROUNDNESS_SPREAD_FACTOR = 0.4f;

    // Constants for note fill lightening (scales from 0 at min intensity to 1.0 at max)
    private const float NOTE_FILL_LIGHTEN_INTENSITY_FACTOR = 1f;

    private static void GetNoteGlowMetrics(Vector2 min, Vector2 max, out float maxSpread, out float sigma, out float peakAlpha)
    {
        var scale = FontController.DSF;
        var intensity = GlowIntensity;
        float noteWidth = max.X - min.X;
        float spreadBase = MathF.Max(BASE_SPREAD_MIN_WIDTH * scale, noteWidth * NOTE_WIDTH_SPREAD_FACTOR);

        maxSpread = spreadBase * (MAX_SPREAD_BASE_FACTOR + MAX_SPREAD_INTENSITY_FACTOR * intensity);
        sigma = maxSpread * SIGMA_SPREAD_FACTOR;
        peakAlpha = PEAK_ALPHA_INTENSITY_FACTOR * intensity;
    }

    public static void DrawNoteGlowBehind(ImDrawListPtr drawList, Vector2 min, Vector2 max, Vector3 rgb, float roundness)
    {
        if (!CoreSettings.HasNotesGlow)
            return;

        GetNoteGlowMetrics(min, max, out float maxSpread, out float sigma, out float peakAlpha);
        var bright = ImGuiUtils.LightenColor(new Vector4(rgb, 1f), GLOW_BRIGHTNESS_FACTOR);
        const int layers = GLOW_LAYERS;

        for (int i = layers; i >= 1; i--)
        {
            float spread = maxSpread * (i / (float)layers);
            float alpha = peakAlpha * MathF.Exp(-(spread * spread) / (2f * sigma * sigma));
            if (alpha < MIN_ALPHA_THRESHOLD)
                continue;

            drawList.AddRectFilled(
                min - new Vector2(spread),
                max + new Vector2(spread),
                ImGui.GetColorU32(new Vector4(bright.X, bright.Y, bright.Z, alpha)),
                roundness + spread * ROUNDNESS_SPREAD_FACTOR,
                ImDrawFlags.RoundCornersAll
            );
        }
    }

    public static void DrawNoteFilled(ImDrawListPtr drawList, Vector2 min, Vector2 max, Vector4 color, float roundness)
    {
        if (!CoreSettings.HasNotesGlow)
        {
            drawList.AddRectFilled(min, max, ImGui.GetColorU32(color), roundness, ImDrawFlags.RoundCornersAll);
            return;
        }

        var intensity = GlowIntensity;
        float lightenFactor = NOTE_FILL_LIGHTEN_INTENSITY_FACTOR * intensity;

        var luminousColor = ImGuiUtils.LightenColor(color, lightenFactor);
        luminousColor.W = color.W; // Preserve original alpha

        drawList.AddRectFilled(min, max, ImGui.GetColorU32(luminousColor), roundness, ImDrawFlags.RoundCornersAll);
    }

    public static void DrawNoteOutline(ImDrawListPtr drawList, Vector2 min, Vector2 max, float roundness)
    {
        uint color = ImGui.GetColorU32(new Vector4(Vector3.Zero, 1f) * 0.5f);
        drawList.AddRect(
            min - Vector2.One,
            max + Vector2.One,
            color,
            roundness,
            0,
            1f
        );
    }

    public static IntPtr C;
    public static IntPtr CSharp;
    public static IntPtr CSharpWhite;
    public static IntPtr SustainPedalOff;
    public static IntPtr SustainPedalOn;

    public static void RenderMatrixBackground()
    {
        var drawList = ImGui.GetWindowDrawList();
        var io = ImGui.GetIO();
        var time = ImGui.GetTime();

        var screenWidth = (int)io.DisplaySize.X;
        var screenHeight = (int)io.DisplaySize.Y;

        var random = new Random(100);

        for (int i = 0; i < 20; i++)
        {
            int baseX = random.Next(0, screenWidth);
            int startY = random.Next(0, screenHeight);
            int length = random.Next(10, 50);
            float speed = random.Next(250, 500); // pixels/sec

            float y = (startY + (float)(time * speed)) % (screenHeight + length);

            var matrixMin = new Vector2(baseX, y);
            var matrixMax = new Vector2(baseX + 20, y + length);
            var matrixRgb = new Vector3(ThemeManager.RightHandCol.X, ThemeManager.RightHandCol.Y, ThemeManager.RightHandCol.Z);

            DrawNoteGlowBehind(drawList, matrixMin, matrixMax, matrixRgb, 5f);
            DrawNoteFilled(drawList, matrixMin, matrixMax, ThemeManager.RightHandCol, 5f);
        }
    }

    public static void Tooltip(string description)
    {
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.None))
        {
            ImGui.BeginTooltip();
            ImGui.PushTextWrapPos(ImGui.GetFontSize() * 35.0f);
            ImGui.TextUnformatted(description);
            ImGui.PopTextWrapPos();
            ImGui.EndTooltip();
        }
    }

    public static void NoteTooltip(string description)
    {
        ImGui.BeginTooltip();
        ImGui.PushTextWrapPos(ImGui.GetFontSize() * 35.0f);
        ImGui.TextUnformatted(description);
        ImGui.PopTextWrapPos();
        ImGui.EndTooltip();
    }

    public static string GetNoteTextAs(TextTypes textType, Note note)
    {
        switch (textType)
        {
            case TextTypes.NoteName:
                return note.NoteName.ToString();
            case TextTypes.Velocity:
                return note.Velocity.ToString();
            case TextTypes.Octave:
                return note.Octave.ToString();
            default:
                return note.NoteName.ToString();
        }
    }
}
