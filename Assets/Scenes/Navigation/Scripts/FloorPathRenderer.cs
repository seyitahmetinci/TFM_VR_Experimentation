using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Roadline guide: draws the way from the start to the exit as a smooth line just above the floor, with arrows that
/// slide along it towards the exit (so the direction is clear without any text). The arrows are made by <see cref="RoadlineArrows"/>.
/// The line follows the middle of the cells of the solution path with rounded corners. Without a maze it follows the
/// corners of the NavMesh path instead.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class FloorPathRenderer : MonoBehaviour
{
    [SerializeField] private NavigationPathManager pathManager;
    [SerializeField] MazeBuilder mazeBuilder;
    [SerializeField] private float heightOffset = 1.05f;

    [Header("Smooth curve")]
    [SerializeField, Range(0.5f, 2f)] float cornerRadius = 1.6f;
    [SerializeField, Range(4, 20)] int pointsPerCorner = 12;

    [Header("Moving arrows")]
    [Tooltip("A see-through material whose texture is a plain ramp: the arrows use the horizontal texture coordinate as their strength.")]
    [SerializeField] Material arrowMaterial;
    [SerializeField, Range(0.5f, 6f)] float arrowSpeed = 2.5f;
    [Tooltip("Metres between two groups of arrows.")]
    [SerializeField, Range(1f, 8f)] float arrowSpacing = 3f;
    [SerializeField] float arrowLift = 0.01f;

    RoadlineArrows arrows;

    void Start()
    {
        List<Vector3> points = BuildPoints();
        if (points == null || points.Count < 2)
            return;

        // Lift every point off the floor
        for (int i = 0; i < points.Count; i++)
            points[i] = new Vector3(points[i].x, heightOffset, points[i].z);

        SetLine(GetComponent<LineRenderer>(), points);

        if (arrowMaterial != null)
            arrows = new RoadlineArrows(transform, arrowMaterial, points, arrowSpacing, arrowLift);
    }

    void Update()
    {
        // The arrows move forwards: towards the exit
        arrows?.Update(Time.time, arrowSpeed);
    }

    static void SetLine(LineRenderer line, List<Vector3> points)
    {
        line.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++)
            line.SetPosition(i, points[i]);
    }

    List<Vector3> BuildPoints()
    {
        if (mazeBuilder != null && mazeBuilder.RouteCentres.Count >= 2)
            return PathSmoother.RoundCorners(mazeBuilder.RouteCentres, cornerRadius, pointsPerCorner);

        Vector3[] corners = pathManager.GetPathCorners();
        return corners == null ? null : new List<Vector3>(corners);
    }
}
