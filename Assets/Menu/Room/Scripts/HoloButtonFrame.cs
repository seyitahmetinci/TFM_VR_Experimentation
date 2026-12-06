using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The glowing frame of a menu button: dim at rest, bright while the pointer (mouse or VR ray) is on the button
/// or the keyboard has it selected. A button that cannot be pressed yet (START before both choices) fades out.
/// While lit, a light layer over the button also brightens the whole button. The fill of the button itself is not
/// touched here, so the choice rows can still colour it.
/// </summary>
[RequireComponent(typeof(Selectable))]
public class HoloButtonFrame : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, IPointerClickHandler, ISubmitHandler
{
    [SerializeField] private Graphic frame;
    [SerializeField] private Color restColor = new Color(0.25f, 0.75f, 1f, 0.55f);
    [SerializeField] private Color litColor = new Color(0.7f, 1f, 1f, 1f);

    [Tooltip("The light layer laid over the button while it is lit, so the whole button changes and not only the border.")]
    [SerializeField] private Color litFillColor = new Color(0.7f, 0.9f, 1f, 0.3f);

    [Tooltip("How much of the button is visible while it cannot be pressed.")]
    [Range(0f, 1f)]
    [SerializeField] private float disabledAlpha = 0.4f;

    private Selectable selectable;
    private CanvasGroup group;
    private Image litFill;
    private bool pointerOver;
    private bool selected;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        litFill = CreateLitFill();
    }

    // A copy of the button's own fill, kept clear until the button is lit. It is a separate layer
    // because other scripts (ChoiceRow) colour the fill of the button itself.
    private Image CreateLitFill()
    {
        var buttonFill = GetComponent<Image>();
        if (buttonFill == null) return null;

        var layer = new GameObject("LitFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        layer.transform.SetParent(transform, false);
        layer.transform.SetAsFirstSibling();

        var rect = (RectTransform)layer.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var image = layer.GetComponent<Image>();
        image.sprite = buttonFill.sprite;
        image.type = buttonFill.type;
        image.pixelsPerUnitMultiplier = buttonFill.pixelsPerUnitMultiplier;
        image.raycastTarget = false;
        image.color = Color.clear;
        return image;
    }

    private void OnEnable()
    {
        pointerOver = false;
        selected = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
        Refresh();
    }

    public void OnPointerEnter(PointerEventData eventData) { pointerOver = true; Refresh(); PlayHoverSound(); }
    public void OnPointerExit(PointerEventData eventData) { pointerOver = false; Refresh(); }
    public void OnSelect(BaseEventData eventData) { selected = true; Refresh(); PlayHoverSound(); }
    public void OnDeselect(BaseEventData eventData) { selected = false; Refresh(); }

    // Pressing with the mouse or the VR ray, or with Enter / Space on the keyboard
    public void OnPointerClick(PointerEventData eventData) => PlayClickSound();
    public void OnSubmit(BaseEventData eventData) => PlayClickSound();

    // A button that cannot be pressed yet stays silent
    private void PlayHoverSound()
    {
        if (selectable.IsInteractable() && MenuSounds.Instance != null) MenuSounds.Instance.PlayHover();
    }

    private void PlayClickSound()
    {
        if (selectable.IsInteractable() && MenuSounds.Instance != null) MenuSounds.Instance.PlayClick();
    }

    // Whether the button can be pressed changes from other scripts, so it is looked at every frame (cheap)
    private void Update() => Refresh();

    private void Refresh()
    {
        if (frame == null) return;

        bool canPress = selectable.IsInteractable();
        bool lit = canPress && (pointerOver || selected);

        group.alpha = canPress ? 1f : disabledAlpha;
        frame.color = lit ? litColor : restColor;
        if (litFill != null) litFill.color = lit ? litFillColor : Color.clear;
    }
}
