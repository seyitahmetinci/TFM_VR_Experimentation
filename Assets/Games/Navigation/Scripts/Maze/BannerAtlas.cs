using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Draws the banners with code, so no pictures are needed: a coloured cloth with a symbol on it. All the banners of a
/// maze are drawn side by side into one texture, so they can be shown with one material and one draw call.
/// </summary>
public static class BannerAtlas
{
    public const int SymbolCount = 12;
    public const int Columns = 8;
    public const int SlotWidth = 128;
    public const int SlotHeight = 256;

    /// <summary>Colours that stay easy to tell apart in warm torch light.</summary>
    static readonly Color32[] Cloths =
    {
        new Color32(158, 28, 30, 255),   // crimson
        new Color32(36, 72, 170, 255),   // blue
        new Color32(222, 172, 30, 255),  // yellow
        new Color32(120, 52, 160, 255),  // purple
        new Color32(226, 220, 196, 255), // cream
        new Color32(30, 28, 28, 255)     // charcoal
    };

    static readonly Color32 Trim = new Color32(150, 112, 40, 255);

    public static int ColorCount => Cloths.Length;

    public static int Rows(int slotCount)
    {
        return Mathf.Max(1, Mathf.CeilToInt(slotCount / (float)Columns));
    }

    /// <summary>The part of the texture that holds the banner with the given number: x and y are the corner, z and w the size.</summary>
    public static Vector4 SlotRect(int slot, int rows)
    {
        // A pixel of margin, so the neighbouring banner does not show at the edges
        float marginU = 1f / (Columns * SlotWidth);
        float marginV = 1f / (rows * SlotHeight);
        float u = (slot % Columns) / (float)Columns;
        float v = (slot / Columns) / (float)rows;
        return new Vector4(u + marginU, v + marginV, 1f / Columns - 2f * marginU, 1f / rows - 2f * marginV);
    }

    public static Texture2D Create(IReadOnlyList<MazeLandmark> landmarks)
    {
        int rows = Rows(landmarks.Count);
        int width = Columns * SlotWidth;
        int height = rows * SlotHeight;
        var pixels = new Color32[width * height];

        for (int slot = 0; slot < landmarks.Count; slot++)
            DrawBanner(pixels, width, (slot % Columns) * SlotWidth, (slot / Columns) * SlotHeight, landmarks[slot]);

        var texture = new Texture2D(width, height, TextureFormat.RGBA32, true) { name = "Banners", wrapMode = TextureWrapMode.Clamp, anisoLevel = 4 };
        texture.SetPixels32(pixels);
        texture.Apply(true, true);
        return texture;
    }

    static void DrawBanner(Color32[] pixels, int atlasWidth, int left, int bottom, MazeLandmark landmark)
    {
        Color32 cloth = Cloths[landmark.colorIndex];
        bool lightCloth = landmark.colorIndex == 2 || landmark.colorIndex == 4;
        Color32 symbolColor = lightCloth ? new Color32(28, 24, 22, 255) : new Color32(236, 226, 196, 255);

        for (int py = 0; py < SlotHeight; py++)
        {
            for (int px = 0; px < SlotWidth; px++)
            {
                // x runs from -1 to 1 over the width, y from -2 to 2 over the height, so both have the same scale
                float x = (px + 0.5f) / SlotWidth * 2f - 1f;
                float y = ((py + 0.5f) / SlotHeight * 2f - 1f) * 2f;

                Color32 color = cloth;
                int edge = Mathf.Min(Mathf.Min(px, SlotWidth - 1 - px), Mathf.Min(py, SlotHeight - 1 - py));
                if (edge < 6 || (edge >= 11 && edge < 13))
                    color = Trim;
                else if (InsideSymbol(landmark.symbol, x / 0.7f, (y - 0.35f) / 0.7f))
                    color = symbolColor;
                else
                    color = Weave(cloth, px);

                pixels[(bottom + py) * atlasWidth + left + px] = color;
            }
        }
    }

    /// <summary>A faint stripe pattern, so the cloth does not look flat.</summary>
    static Color32 Weave(Color32 cloth, int column)
    {
        float shade = 1f + (((column * 37) % 7) - 3) * 0.012f;
        return new Color32(Shade(cloth.r, shade), Shade(cloth.g, shade), Shade(cloth.b, shade), 255);
    }

    static byte Shade(byte value, float factor)
    {
        return (byte)Mathf.Clamp(value * factor, 0f, 255f);
    }

    /// <summary>Whether a point is inside the symbol. The symbol fits into a square from -1 to 1.</summary>
    static bool InsideSymbol(int symbol, float x, float y)
    {
        float ax = Mathf.Abs(x);
        float ay = Mathf.Abs(y);
        float distance = Mathf.Sqrt(x * x + y * y);

        switch (symbol)
        {
            case 0: return distance < 0.9f;                                                     // disc
            case 1: return distance < 0.9f && distance > 0.55f;                                 // ring
            case 2: return ax + ay < 1f;                                                        // diamond
            case 3: return y > -0.8f && y < 0.9f && ax < (0.9f - y) * 0.5f;                     // triangle
            case 4: return (ax < 0.25f && ay < 0.9f) || (ay < 0.25f && ax < 0.9f);              // plus
            case 5: return Mathf.Abs(ax - ay) < 0.22f && ax < 0.9f && ay < 0.9f;                // cross
            case 6: return ax < 0.9f && (ay < 0.17f || Mathf.Abs(ay - 0.6f) < 0.17f);           // three bars
            case 7: return ax < 0.9f && Mathf.Abs(y - (0.5f - ax)) < 0.22f;                     // chevron
            case 8: return Mathf.Sqrt((ax - 0.5f) * (ax - 0.5f) + y * y) < 0.35f;               // two dots
            case 9: return distance < 0.9f && Mathf.Sqrt((x - 0.4f) * (x - 0.4f) + y * y) > 0.7f; // crescent
            case 10: return ay < 0.9f && (ax < 0.17f || Mathf.Abs(ax - 0.6f) < 0.17f);          // three upright bars
            default: return Mathf.Max(ax, ay) < 0.85f && Mathf.Max(ax, ay) > 0.5f;              // square frame
        }
    }
}
