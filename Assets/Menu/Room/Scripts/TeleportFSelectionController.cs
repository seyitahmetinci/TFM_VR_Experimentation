using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Navigation menu on pad F: choosing a guide starts the game at once. The maze is random and not chosen here.
public class TeleportFSelectionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button[] gameModeButtons = new Button[3];
    [SerializeField] private LoadSceneButton gameLoader;

    [Header("Look")]
    [SerializeField] private float selectedScale = 1.12f;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new Color(0.45f, 0.85f, 1f, 1f);
    [SerializeField] private Color glowShadowColor = new Color(0.25f, 0.7f, 1f, 0.95f);
    [SerializeField] private Vector2 shadowDistance = new Vector2(3f, 3f);
    [SerializeField] private Color keyboardFocusBackgroundColor = new Color(1f, 0.92f, 0.35f, 1f);

    private ChoiceRow modeRow;
    private GameObject lastFocused;
    private bool starting;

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

        for (int i = 0; i < gameModeButtons.Length; i++)
        {
            int index = i;
            gameModeButtons[i].onClick.AddListener(() => StartGame(index));
        }

        SetNavigationLinks();
    }

    private void OnEnable()
    {
        // Start the keyboard on this panel: on the first game mode
        EventSystem.current.SetSelectedGameObject(gameModeButtons[0].gameObject);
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
    }

    // Tab and Down go forward through the game modes, Shift+Tab and Up go back.
    private void SetNavigationLinks()
    {
        var order = new List<Selectable>(gameModeButtons);

        for (int i = 0; i < order.Count; i++)
        {
            var navigation = new Navigation { mode = Navigation.Mode.Explicit };
            navigation.selectOnUp = order[(i - 1 + order.Count) % order.Count];
            navigation.selectOnDown = order[(i + 1) % order.Count];
            order[i].navigation = navigation;
        }
    }

    private void StartGame(int index)
    {
        // A second click while the scene loads must not load it twice
        if (starting) return;
        starting = true;

        modeRow.Choose(index);
        NavigationLobbyPrefs.Save(index);
        gameLoader.LoadScene();
    }
}
