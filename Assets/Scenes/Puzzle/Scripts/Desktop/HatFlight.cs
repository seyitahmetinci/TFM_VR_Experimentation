using TFM.Puzzle;
using UnityEngine;

// A hat moving from where it was to a target, smoothly. It remembers where the movement began; the target is given
// every time, because it can move while the hat travels (the hand follows the camera, and the player keeps turning).
// How long it takes and how it eases is EasedProgress (plain C#, with tests).
public class HatFlight
{
    private readonly EasedProgress progress = new EasedProgress();
    private Vector3 startPosition;
    private Quaternion startRotation;

    public bool IsDone => progress.IsDone;

    // The position can be in any space, as long as the target given to Evaluate is in the same one
    public void Begin(Vector3 position, Quaternion rotation, float seconds)
    {
        startPosition = position;
        startRotation = rotation;
        progress.Restart(seconds);
    }

    public void Advance(float deltaSeconds)
    {
        progress.Advance(deltaSeconds);
    }

    public void Evaluate(Vector3 targetPosition, Quaternion targetRotation, out Vector3 position, out Quaternion rotation)
    {
        float eased = progress.Eased;

        position = Vector3.Lerp(startPosition, targetPosition, eased);
        rotation = Quaternion.Slerp(startRotation, targetRotation, eased);
    }
}
