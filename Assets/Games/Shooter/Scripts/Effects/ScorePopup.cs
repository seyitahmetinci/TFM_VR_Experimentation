using TFM.Shooter;
using TMPro;
using UnityEngine;

// A "+1" that rises from the spot where a target was hit and fades out, so a hit is clearly rewarded.
// It only starts after the hit has been logged and the target is gone (it listens to the same event as the other effects),
// so it cannot change a reaction time. A miss shows nothing.
[RequireComponent(typeof(ObjetivosManager))]
public class ScorePopup : MonoBehaviour
{
    [SerializeField] private TextMeshPro label;
    [SerializeField] private float seconds = 0.9f;
    [Tooltip("How high the text rises (in metres, at the distance of the target)")]
    [SerializeField] private float riseMetres = 1.4f;
    [Tooltip("Size of the text at 13 m from the head; it grows and shrinks with the distance, so it looks the same size everywhere")]
    [SerializeField] private float sizeAt13Metres = 1f;

    private ObjetivosManager manager;
    private Vector3 startPosition;
    private float elapsed;
    private bool showing;

    private void Awake()
    {
        manager = GetComponent<ObjetivosManager>();
        if (label != null) label.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        manager.TargetDespawned += OnTargetDespawned;
    }

    private void OnDisable()
    {
        manager.TargetDespawned -= OnTargetDespawned;
        if (label != null) label.gameObject.SetActive(false);
        showing = false;
    }

    private void OnTargetDespawned(DespawnReason reason, Vector3 position)
    {
        if (reason != DespawnReason.Hit || label == null) return;

        startPosition = position;
        elapsed = 0f;
        showing = true;
        label.gameObject.SetActive(true);
        Place(0f);
    }

    private void Update()
    {
        if (!showing) return;

        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / seconds);
        Place(progress);

        if (progress >= 1f)
        {
            showing = false;
            label.gameObject.SetActive(false);
        }
    }

    // Rises quickly at first and slows down; fades out over the second half
    private void Place(float progress)
    {
        var head = Camera.main;
        if (head == null) return;

        float rise = 1f - (1f - progress) * (1f - progress);
        label.transform.position = startPosition + Vector3.up * (riseMetres * rise);

        // faces the player (the text is read from the front, so it looks away from the head)
        Vector3 away = label.transform.position - head.transform.position;
        label.transform.rotation = Quaternion.LookRotation(away, Vector3.up);

        float distance = Mathf.Max(away.magnitude, 1f);
        float pop = progress < 0.15f ? Mathf.Lerp(0.5f, 1.2f, progress / 0.15f) : Mathf.Lerp(1.2f, 1f, (progress - 0.15f) / 0.85f);
        label.transform.localScale = Vector3.one * (sizeAt13Metres * distance / 13f * pop);

        var color = label.color;
        color.a = progress < 0.5f ? 1f : 1f - (progress - 0.5f) / 0.5f;
        label.color = color;
    }
}
