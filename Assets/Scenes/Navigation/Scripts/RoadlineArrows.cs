using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The moving arrows of the Roadline guide. Every arrow is its own flat chevron, placed by its distance along the path and
/// turned to the direction of the path at that spot, so the arrows keep their shape in the curves (an arrow painted on a
/// wide ribbon is squeezed and stretched there). The arrows come in groups of four that fade out behind the leading one.
/// All chevrons share one mesh that is updated every frame.
/// </summary>
public class RoadlineArrows
{
    // One chevron, in metres: x runs forwards along the path, y to the side. Only the upper arm is listed; the lower arm is its mirror image.
    static readonly Vector2[] UpperArm =
    {
        new Vector2(0.516f, 0f), new Vector2(0.516f, 0.048f), new Vector2(0.037f, 0.35f),
        new Vector2(0f, 0.35f), new Vector2(0f, 0.25f), new Vector2(0.397f, 0f),
    };

    const float ChevronLength = 0.516f;

    // Each group is a leading chevron with three fainter ones behind it: where each starts in the group and how strong it is
    static readonly float[] ChevronStart = { 0.359f, 0.909f, 1.458f, 2.008f };
    static readonly float[] ChevronStrength = { 0.12f, 0.32f, 0.6f, 1f };

    const int VerticesPerChevron = 12;      // two arms of six corners
    const int TrianglesPerArm = 4;
    const float FadeLength = 0.5f;          // arrows fade in and out over this many metres at both ends of the path
    const float DirectionReach = 0.15f;     // the direction is measured over this distance before and after the arrow

    readonly Transform root;
    readonly Mesh mesh;
    readonly Vector3[] path;
    readonly float[] distanceAt;            // the length of the path from its start up to each point
    readonly float length;
    readonly float spacing;
    readonly float lift;
    readonly int groupCount;

    readonly Vector3[] vertices;
    readonly Vector2[] uvs;

    public RoadlineArrows(Transform parent, Material material, IList<Vector3> worldPoints, float spacing, float lift)
    {
        this.spacing = spacing;
        this.lift = lift;

        path = new Vector3[worldPoints.Count];
        distanceAt = new float[worldPoints.Count];
        for (int i = 0; i < path.Length; i++)
        {
            path[i] = worldPoints[i];
            if (i > 0)
                distanceAt[i] = distanceAt[i - 1] + Vector3.Distance(path[i - 1], path[i]);
        }
        length = distanceAt[path.Length - 1];

        groupCount = Mathf.CeilToInt(length / spacing) + 2;
        int chevronCount = groupCount * ChevronStart.Length;
        vertices = new Vector3[chevronCount * VerticesPerChevron];
        uvs = new Vector2[vertices.Length];

        mesh = new Mesh { name = "RoadlineArrows" };
        mesh.MarkDynamic();
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = BuildTriangles(chevronCount);

        var arrows = new GameObject("Roadline arrows");
        root = arrows.transform;
        root.SetParent(parent, false);
        arrows.AddComponent<MeshFilter>().sharedMesh = mesh;

        var meshRenderer = arrows.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
        meshRenderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        meshRenderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
    }

    /// <summary>Moves the arrows to where they are at this time. <paramref name="speed"/> is in metres per second.</summary>
    public void Update(float time, float speed)
    {
        // The vertices are made in world space; the arrows sit on a child of the renderer, which may be rotated
        Matrix4x4 worldToLocal = root.worldToLocalMatrix;
        float phase = Mathf.Repeat(time * speed, spacing);
        int chevron = 0;

        for (int group = 0; group < groupCount; group++)
        {
            float groupStart = (group - 1) * spacing + phase;
            for (int k = 0; k < ChevronStart.Length; k++)
            {
                float centre = groupStart + ChevronStart[k] + ChevronLength / 2f;
                WriteChevron(chevron++, centre, ChevronStrength[k], worldToLocal);
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.RecalculateBounds(); // otherwise the box stays as it was when the mesh was empty and the arrows are never drawn
    }

    void WriteChevron(int index, float centre, float strength, Matrix4x4 worldToLocal)
    {
        int first = index * VerticesPerChevron;

        // How visible it is: not at all outside the path, and fading in and out at both ends
        float edge = Mathf.Min(centre, length - centre);
        float alpha = strength * Mathf.SmoothStep(0f, 1f, edge / FadeLength);

        if (edge <= 0f)
        {
            // Not on the path: all corners in one point, so nothing is drawn
            Vector3 hidden = worldToLocal.MultiplyPoint3x4(path[0]);
            for (int i = 0; i < VerticesPerChevron; i++)
            {
                vertices[first + i] = hidden;
                uvs[first + i] = Vector2.zero;
            }
            return;
        }

        Vector3 position = PointAt(centre);
        Vector3 forward = PointAt(centre + DirectionReach) - PointAt(centre - DirectionReach);
        forward.y = 0f;
        forward = forward.sqrMagnitude > 1e-8f ? forward.normalized : Vector3.forward;
        Vector3 side = Vector3.Cross(Vector3.up, forward);
        position.y += lift;

        for (int arm = 0; arm < 2; arm++)
        {
            float mirror = arm == 0 ? 1f : -1f;
            for (int i = 0; i < UpperArm.Length; i++)
            {
                Vector2 corner = UpperArm[i];
                Vector3 world = position + forward * (corner.x - ChevronLength / 2f) + side * (corner.y * mirror);
                vertices[first + arm * UpperArm.Length + i] = worldToLocal.MultiplyPoint3x4(world);

                // The material shows its texture's see-through value along the horizontal axis (a plain ramp),
                // so the horizontal texture coordinate is the strength of this arrow
                uvs[first + arm * UpperArm.Length + i] = new Vector2(alpha, 0.5f);
            }
        }
    }

    /// <summary>The point on the path at this distance from its start.</summary>
    Vector3 PointAt(float distance)
    {
        distance = Mathf.Clamp(distance, 0f, length);

        int next = Array.BinarySearch(distanceAt, distance);
        if (next < 0)
            next = ~next;
        next = Mathf.Clamp(next, 1, path.Length - 1);

        float segment = distanceAt[next] - distanceAt[next - 1];
        float along = segment > 1e-6f ? (distance - distanceAt[next - 1]) / segment : 0f;
        return Vector3.Lerp(path[next - 1], path[next], along);
    }

    /// <summary>Every arm is a fan of triangles round its first corner.</summary>
    static int[] BuildTriangles(int chevronCount)
    {
        var triangles = new int[chevronCount * 2 * TrianglesPerArm * 3];
        int write = 0;
        for (int chevron = 0; chevron < chevronCount; chevron++)
        {
            for (int arm = 0; arm < 2; arm++)
            {
                int first = chevron * VerticesPerChevron + arm * UpperArm.Length;
                for (int t = 1; t <= TrianglesPerArm; t++)
                {
                    triangles[write++] = first;
                    triangles[write++] = first + t;
                    triangles[write++] = first + t + 1;
                }
            }
        }
        return triangles;
    }
}
