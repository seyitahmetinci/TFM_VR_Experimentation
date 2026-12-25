using System;
using UnityEngine;
using TMPro;

public class StopwatchScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI hatsText; // The count of correct hats

    private float elapsedSeconds;

    public static StopwatchScore Instance; // Single instance, used by other scripts

    // Announced every time the number of correct hats is shown, so the board can react to it
    public event Action<int> HatsChanged;

    private void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        elapsedSeconds += Time.deltaTime;
        int minutes = Mathf.FloorToInt(elapsedSeconds / 60F);
        int seconds = Mathf.FloorToInt(elapsedSeconds % 60F);
        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void ShowCorrectHats(int count)
    {
        if (hatsText != null)
        {
            hatsText.text = $"{count}/5";
        }

        HatsChanged?.Invoke(count);
    }
}
