using UnityEngine;

/// <summary>Roadline guide: draws the path from the start to the exit as a line just above the floor.</summary>
[RequireComponent(typeof(LineRenderer))]
public class FloorPathRenderer : MonoBehaviour
{
    public NavigationPathManager pathManager;
    public float heightOffset = 1.05f;

    void Start()
    {
        Vector3[] corners = pathManager.GetPathCorners();
        if (corners == null || corners.Length < 2)
            return;

        // The line goes straight from corner to corner; lift every point off the floor
        for (int i = 0; i < corners.Length; i++)
            corners[i].y = heightOffset;

        var line = GetComponent<LineRenderer>();
        line.positionCount = corners.Length;
        line.SetPositions(corners);
    }
}
