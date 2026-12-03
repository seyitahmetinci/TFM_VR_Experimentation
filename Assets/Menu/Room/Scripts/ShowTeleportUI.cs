using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

// Shows the menu of this teleport pad while the player stands on it
public class ShowTeleportUI : MonoBehaviour
{
    [SerializeField] private GameObject ownPanel;
    [SerializeField] private GameObject[] allPanels;
    [Tooltip("VR: where the menu hangs, in front of this pad.")]
    [SerializeField] private Transform menuAnchor;

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other)) return;

        foreach (var panel in allPanels)
            panel.SetActive(false);

        ownPanel.GetComponent<PadMenuPlacement>().Place(menuAnchor);
        ownPanel.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsPlayer(other))
            ownPanel.SetActive(false);
    }

    private static bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player") || other.GetComponent<XRController>();
    }
}
