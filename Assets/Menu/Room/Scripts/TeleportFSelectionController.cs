using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Navigation menu on pad F: choose a guide, then press START.
// START stays disabled until a guide is chosen. The maze is random and not chosen here.
public class TeleportFSelectionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button[] gameModeButtons = new Button[3];
    [SerializeField] private Button startButton;
    [SerializeField] private LoadSceneButton startLoadScene;

    [Header("Look")]
    [SerializeField] private float selectedScale = 1.12f;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new Color(0.45f, 0.85f, 1f, 1f);
    [SerializeField] private Color glowShadowColor = new Color(0.25f, 0.7f, 1f, 0.95f);
    [SerializeField] private Vector2 shadowDistance = new Vector2(3f, 3f);
    [SerializeField] private Color keyboardFocusBackgroundColor = new Color(1f, 0.92f, 0.35f, 1f);

    private ChoiceRow modeRow;
    private Graphic startGraphic;
    private Color startBaseColor;
    private GameObject lastFocused;

    private void Awake()
    {
        var style = new ChoiceStyle
        {
            selectedScale = selectedScale,
            normalColor = normalColor,
            selectedColor = selectedColor,
            focusColor = keyboardFocusBackgroundColor,
            glowColor = glowShadowColor,
            glowDistance = shadowDistance
        };
        modeRow = new ChoiceRow(gameModeButtons, style);

        for (int i = 0; i < 3; i++)
        {
            int index = i;
            gameModeButtons[i].onClick.AddListener(() => Choose(index));
        }

        startGraphic = startButton.targetGraphic;
        startBaseColor = startGraphic.color;
        startButton.onClick.AddListener(OnStartClicked);

        UpdateStartAndLinks();
    }

    private void OnEnable()
    {
        // Start the keyboard on this panel: the chosen game mode, or the first one
        var first = modeRow.ChosenIndex >= 0 ? gameModeButtons[modeRow.ChosenIndex] : gameModeButtons[0];
        EventSystem.current.SetSelectedGameObject(first.gameObject);
    }

    private void OnDisable()
    {
        // A hidden button must not stay selected, or the next Tab would move from it
        var selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        if (selected != null && selected.transform.IsChildOf(transform))
            EventSystem.current.SetSelectedGameObject(null);
    }

    private void Update()
    {
        var focused = EventSystem.current.currentSelectedGameObject;
        if (focused == lastFocused) return;

        lastFocused = focused;
        modeRow.SetFocus(focused);
        startGraphic.color = focused == startButton.gameObject ? keyboardFocusBackgroundColor : startBaseColor;
    }

    private void Choose(int index)
    {
        modeRow.Choose(index);
        UpdateStartAndLinks();
    }

    private void UpdateStartAndLinks()
    {
        startButton.interactable = modeRow.ChosenIndex >= 0;
        SetNavigationLinks();
    }

    // Tab and Down go forward through the game modes and START (START only when it is enabled).
    // Shift+Tab and Up go back.
    private void SetNavigationLinks()
    {
        var order = new List<Selectable>();
        order.AddRange(gameModeButtons);
        if (startButton.interactable) order.Add(startButton);

        for (int i = 0; i < order.Count; i++)
        {
            var navigation = new Navigation { mode = Navigation.Mode.Explicit };
            navigation.selectOnUp = order[(i - 1 + order.Count) % order.Count];
            navigation.selectOnDown = order[(i + 1) % order.Count];
            order[i].navigation = navigation;
        }
    }

    private void OnStartClicked()
    {
        if (modeRow.ChosenIndex < 0) return;

        NavigationLobbyPrefs.Save(modeRow.ChosenIndex);
        startLoadScene.LoadScene();
    }
}
