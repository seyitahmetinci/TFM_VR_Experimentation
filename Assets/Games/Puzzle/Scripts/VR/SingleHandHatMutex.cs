using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// The player holds one hat at a time, in VR as on Desktop. A clue only makes sense for the hat in the hand,
/// so with two hats there would be one clue and no way to tell which hat it belongs to.
/// Attach once per hand and assign every interactor on that hand (direct + ray).
/// While any interactor of any hand is holding a hat, every other interactor has allowSelect = false,
/// so no second hat can be picked up, with either hand. Hover/visuals remain untouched.
/// (The name is from when the lock was per hand only.)
/// </summary>
public class SingleHandHatMutex : MonoBehaviour
{
    // Every hand's lock, so that a hat in one hand also locks the other hand
    static readonly List<SingleHandHatMutex> allHands = new List<SingleHandHatMutex>();

    [SerializeField] List<UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor> interactors = new List<UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor>();

    void OnEnable()
    {
        allHands.Add(this);

        foreach (var interactor in interactors)
        {
            if (interactor == null) continue;
            interactor.selectEntered.AddListener(OnSelect);
            interactor.selectExited.AddListener(OnRelease);
        }

        UpdateLocks();
    }

    void OnDisable()
    {
        allHands.Remove(this);

        foreach (var interactor in interactors)
        {
            if (interactor == null) continue;
            interactor.selectEntered.RemoveListener(OnSelect);
            interactor.selectExited.RemoveListener(OnRelease);
            interactor.allowSelect = true;
        }

        UpdateLocks();
    }

    void OnSelect(SelectEnterEventArgs _)
    {
        UpdateLocks();
    }

    void OnRelease(SelectExitEventArgs _)
    {
        UpdateLocks();
    }

    static void UpdateLocks()
    {
        bool playerHoldingHat = AnyHandHoldingHat();

        foreach (var hand in allHands)
        {
            foreach (var interactor in hand.interactors)
            {
                if (interactor == null) continue;

                // The one currently holding a hat must stay enabled so it keeps control.
                // All the others are disabled while the player has a hat.
                interactor.allowSelect = IsHoldingHat(interactor) || !playerHoldingHat;
            }
        }
    }

    static bool AnyHandHoldingHat()
    {
        foreach (var hand in allHands)
        {
            foreach (var interactor in hand.interactors)
            {
                if (IsHoldingHat(interactor))
                    return true;
            }
        }
        return false;
    }

    static bool IsHoldingHat(UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor interactor)
    {
        if (interactor == null || !interactor.hasSelection)
            return false;

        foreach (var selected in interactor.interactablesSelected)
        {
            if (selected != null && IsHat(selected))
                return true;
        }

        return false;
    }

    static bool IsHat(UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable interactable)
    {
        if (interactable == null)
            return false;

        var t = interactable.transform;
        if (t == null)
            return false;

        return t.CompareTag("Hat");
    }
}
