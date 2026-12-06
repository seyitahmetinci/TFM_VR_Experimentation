using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The glowing frame of a menu button: dim at rest, bright while the pointer (mouse or VR ray) is on the button
/// or the keyboard has it selected. A button that cannot be pressed yet (START before both choices) fades out.
/// The fill of the button is not touched here, so the choice rows can still colour it.
/// </summary>
[RequireComponent(typeof(Selectable))]
public class HoloButtonFrame : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private Graphic frame;
    [SerializeField] private Color restColor = new Color(0.25f, 0.75f, 1f, 0.55f);
    [SerializeField] private Color litColor = new Color(0.7f, 1f, 1f, 1f);

    [Tooltip("How much of the button is visible while it cannot be pressed.")]
    [Range(0f, 1f)]
    [SerializeField] private float disabledAlpha = 0.4f;

    private Selectable selectable;
    private CanvasGroup group;
    private bool pointerOver;
    private bool selected;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        pointerOver = false;
        selected = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
        Refresh();
    }

    public void OnPointerEnter(PointerEventData eventData) { pointerOver = true; Refresh(); }
    public void OnPointerExit(PointerEventData eventData) { pointerOver = false; Refresh(); }
    public void OnSelect(BaseEventData eventData) { selected = true; Refresh(); }
    public void OnDeselect(BaseEventData eventData) { selected = false; Refresh(); }

    // Whether the button can be pressed changes from other scripts, so it is looked at every frame (cheap)
    private void Update() => Refresh();

    private void Refresh()
    {
        if (frame == null) return;

        bool canPress = selectable.IsInteractable();
        group.alpha = canPress ? 1f : disabledAlpha;
        frame.color = canPress && (pointerOver || selected) ? litColor : restColor;
    }
}
