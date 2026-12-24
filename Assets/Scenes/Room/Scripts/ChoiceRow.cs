using UnityEngine;
using UnityEngine.UI;

// One row of choice buttons (game mode or maze). Remembers which button is chosen.
public class ChoiceRow
{
    private readonly Button[] buttons;
    private readonly Graphic[] graphics;
    private readonly Shadow[] glows;
    private readonly Vector3[] baseScales;
    private readonly ChoiceStyle style;

    private GameObject focused;

    public int ChosenIndex { get; private set; } = -1;

    public ChoiceRow(Button[] buttons, ChoiceStyle style)
    {
        this.buttons = buttons;
        this.style = style;

        graphics = new Graphic[buttons.Length];
        glows = new Shadow[buttons.Length];
        baseScales = new Vector3[buttons.Length];

        for (int i = 0; i < buttons.Length; i++)
        {
            graphics[i] = buttons[i].targetGraphic;
            glows[i] = GetOrAddGlow(buttons[i].gameObject);
            baseScales[i] = buttons[i].transform.localScale;
        }

        Show();
    }

    public void Choose(int index)
    {
        ChosenIndex = index;
        Show();
    }

    // The button that has keyboard focus (or any other object, or null if none of this row)
    public void SetFocus(GameObject focusedObject)
    {
        focused = focusedObject;
        Show();
    }

    private void Show()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            bool chosen = i == ChosenIndex;
            bool hasFocus = buttons[i].gameObject == focused;

            buttons[i].transform.localScale = chosen ? baseScales[i] * style.selectedScale : baseScales[i];
            graphics[i].color = ColorFor(chosen, hasFocus);

            // A chosen button keeps its glow; focus on it only changes the glow colour
            glows[i].enabled = chosen;
            glows[i].effectColor = hasFocus ? style.focusColor : style.glowColor;
        }
    }

    // A chosen button never changes its fill, so a click cannot make it look unchosen.
    // Focus shows as a yellow fill on the others.
    private Color ColorFor(bool chosen, bool hasFocus)
    {
        if (chosen) return style.selectedColor;
        if (hasFocus) return style.focusColor;
        return style.normalColor;
    }

    // An outline (a shadow in all four directions) glows evenly around the button
    private Shadow GetOrAddGlow(GameObject button)
    {
        var glow = button.GetComponent<Shadow>();
        if (glow == null)
            glow = button.AddComponent<UnityEngine.UI.Outline>();

        glow.effectColor = style.glowColor;
        glow.effectDistance = style.glowDistance;
        glow.useGraphicAlpha = true;
        return glow;
    }
}
