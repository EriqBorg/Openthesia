using ImGuiNET;
using Openthesia.Core;
using System.Numerics;

namespace Openthesia.Ui.Helpers;

public static class ImGuiUtils
{
    public static Vector2 FixedSize(Vector2 size)
    {
        return size * FontController.DSF;
    }

    public static void Spacing(int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            ImGui.Spacing();
        }
    }
    /// <summary>
    /// Darkens a color by the specified factor.
    /// </summary>
    /// <param name="color">The original color to darken.</param>
    /// <param name="factor">The amount to darken by (0.0 = no change, 1.0 = completely black). 
    /// This represents the darkness amount, not the final multiplier values.</param>
    /// <returns>The darkened color with the alpha channel preserved.</returns>
    public static Vector4 DarkenColor(Vector4 color, float factor)
    {
        var multiplier = 1 - factor;
        return new Vector4(
            color.X * multiplier,
            color.Y * multiplier,
            color.Z * multiplier,
            color.W  // Preserve alpha
        );
    }

    /// <summary>
    /// Lightens a color by blending it toward white.
    /// </summary>
    public static Vector4 LightenColor(Vector4 color, float factor)
    {
        return new Vector4(
            color.X + (1f - color.X) * factor,
            color.Y + (1f - color.Y) * factor,
            color.Z + (1f - color.Z) * factor,
            color.W
        );
    }

    /// <summary>
    /// Notes Glow slider with a centered label drawn inside the track.
    /// </summary>
    public static bool NotesGlowSlider(ref int intensity, float width = 0, ImGuiSliderFlags flags = ImGuiSliderFlags.NoInput, string label = "Notes Glow")
    {
        if (width > 0)
            ImGui.SetNextItemWidth(width);

        bool changed = ImGui.SliderInt("##NotesGlow", ref intensity, 0, 100, "", flags);

        var frameMin = ImGui.GetItemRectMin();
        var frameMax = ImGui.GetItemRectMax();
        var textSize = ImGui.CalcTextSize(label);
        var textPos = new Vector2(
            frameMin.X + (frameMax.X - frameMin.X - textSize.X) * 0.5f,
            frameMin.Y + (frameMax.Y - frameMin.Y - textSize.Y) * 0.5f);
        ImGui.GetWindowDrawList().AddText(textPos, ImGui.GetColorU32(new Vector4(1f, 1f, 1f, 0.55f)), label);

        return changed;
    }
}
