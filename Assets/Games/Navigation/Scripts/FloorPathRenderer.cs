using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Roadline guide: draws the way from the start to the exit as a smooth line just above the floor, with arrows that
/// slide along it towards the exit (so the direction is clear without any text).
/// The line follows the middle of the cells of the solution path with rounded corners. Without a maze it follows the
/// corners of the NavMesh path instead.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class FloorPathRenderer : MonoBehaviour
{
    public NavigationPathManager pathManager;
    [SerializeField] MazeBuilder mazeBuilder;
    public float heightOffset = 1.05f;

    [Header("Smooth curve")]
    [SerializeField, Range(0.5f, 2f)] float cornerRadius = 1.6f;
    [SerializeField, Range(4, 20)] int pointsPerCorner = 12;

    [Header("Moving arrows")]
    [Tooltip("A second, wider line on top of this one. Its material shows one arrow (with a fading trail) per texture tile.")]
    [SerializeField] LineRenderer arrowLine;
    [SerializeField, Range(0.5f, 6f)] float arrowSpeed = 2.5f;
    [Tooltip("Metres between two arrows. It must be the length of one tile of the arrow texture.")]
    [SerializeField, Range(1f, 8f)] float arrowSpacing = 3f;
    [SerializeField] float arrowLift = 0.01f;

    Material arrowMaterial;

    void Start()
    {
        List<Vector3> points = BuildPoints();
        if (points == null || points.Count < 2)
            return;

        // Lift every point off the floor
        for (int i = 0; i < points.Count; i++)
            points[i] = new Vector3(points[i].x, heightOffset, points[i].z);

        SetLine(GetComponent<LineRenderer>(), points, 0f);

        if (arrowLine == null)
            return;

        SetLine(arrowLine, points, arrowLift);
        arrowMaterial = arrowLine.material; // our own copy, so the offset of the asset is never changed
        arrowMaterial.mainTextureScale = new Vector2(1f / arrowSpacing, 1f);
    }

    void Update()
    {
        if (arrowMaterial == null)
            return;

        // The texture moves backwards, so the arrows move forwards: towards the exit
        float offset = -Time.time * arrowSpeed / arrowSpacing;
        arrowMaterial.mainTextureOffset = new Vector2(offset - Mathf.Floor(offset), 0f);
    }

    static void SetLine(LineRenderer line, List<Vector3> points, float lift)
    {
        line.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++)
            line.SetPosition(i, points[i] + Vector3.up * lift);
    }

    List<Vector3> BuildPoints()
    {
        if (mazeBuilder != null && mazeBuilder.RouteCentres.Count >= 2)
            return PathSmoother.RoundCorners(mazeBuilder.RouteCentres, cornerRadius, pointsPerCorner);

        Vector3[] corners = pathManager.GetPathCorners();
        return corners == null ? null : new List<Vector3>(corners);
    }
}
