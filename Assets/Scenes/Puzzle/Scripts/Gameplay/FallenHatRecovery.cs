using System.Collections.Generic;
using TFM.Puzzle;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// A hat that falls on the floor cannot always be reached (a hand has to go all the way down, or it lands out of reach).
// When a hat nobody is holding, and that is not on a stand, has lain on the floor for a while, it goes back to where it started.
// Works the same in VR and on Desktop. It does not write anything to the Puzzle log.
public class FallenHatRecovery : MonoBehaviour
{
    [Tooltip("A hat lower than this height (in metres, in the world) is on the floor.")]
    [SerializeField] private float lowestOkHeight = 0.5f;
    [Tooltip("Seconds on the floor before the hat goes back to where it started.")]
    [SerializeField] private float secondsBeforeReturn = 2f;

    private class TrackedHat
    {
        public XRGrabInteractable grab;
        public Rigidbody body;
        public Transform startParent;
        public Vector3 startPosition;
        public Quaternion startRotation;
        public FallenHatRule rule;
    }

    private readonly List<TrackedHat> hats = new List<TrackedHat>();
    private HatStandTrigger[] stands;

    void Start()
    {
        stands = FindObjectsByType<HatStandTrigger>(FindObjectsInactive.Include);

        foreach (var grab in FindObjectsByType<XRGrabInteractable>(FindObjectsInactive.Include))
        {
            if (!grab.CompareTag("Hat")) continue;

            hats.Add(new TrackedHat
            {
                grab = grab,
                body = grab.GetComponent<Rigidbody>(),
                startParent = grab.transform.parent,
                startPosition = grab.transform.position,
                startRotation = grab.transform.rotation,
                rule = new FallenHatRule(lowestOkHeight, secondsBeforeReturn)
            });
        }
    }

    void Update()
    {
        foreach (var hat in hats)
        {
            if (hat.grab == null) continue;

            bool shouldReturn = hat.rule.ShouldReturn(
                hat.grab.transform.position.y,
                IsHeld(hat),
                IsOnAStand(hat.grab.gameObject),
                Time.deltaTime);

            if (shouldReturn)
                SendBack(hat);
        }
    }

    // In VR the toolkit holds the hat; on Desktop the grabber carries it as a child of the hold point
    static bool IsHeld(TrackedHat hat)
    {
        return hat.grab.isSelected || hat.grab.transform.parent != hat.startParent;
    }

    bool IsOnAStand(GameObject hat)
    {
        foreach (var stand in stands)
        {
            if (stand.HoldsHat(hat))
                return true;
        }

        return false;
    }

    // The same as the check button does for a loose hat
    static void SendBack(TrackedHat hat)
    {
        if (hat.body != null)
        {
            hat.body.linearVelocity = Vector3.zero;
            hat.body.angularVelocity = Vector3.zero;
        }

        hat.grab.transform.SetPositionAndRotation(hat.startPosition, hat.startRotation);

        Debug.Log($"[FallenHatRecovery] Hat '{hat.grab.name}' lay on the floor and went back to where it started.");
    }
}
