using UnityEngine;

/// <summary>
/// The building site the course belongs to: a steel column under each platform, a tower crane past the
/// finish that holds up the timer board. Both reach down into the mist. Scenery only (see GeneratedScenery).
/// </summary>
[ExecuteAlways]
public class ConstructionSite : GeneratedScenery
{
    [Tooltip("Gives the depth the columns and the crane reach down to.")]
    [SerializeField] private CityBelow city;

    [Header("Materials")]
    [SerializeField] private Material steelMaterial;
    [SerializeField] private Material craneMaterial;
    [SerializeField] private Material concreteMaterial;
    [SerializeField] private Material glassMaterial;

    [Header("Columns")]
    [Tooltip("One column under each point. Y is where the column meets the underside of the platform.")]
    [SerializeField] private Vector3[] supports =
    {
        new Vector3(0.3f, -0.34f, -2.5f), new Vector3(0.3f, -0.34f, 0.6f),
        new Vector3(-6.3f, 1.62f, -2.4f),
        new Vector3(-11.3f, 1.62f, -2.4f), new Vector3(-11.3f, 1.62f, 2.6f),
        new Vector3(-15.75f, 3.64f, -0.9f), new Vector3(-15.75f, 3.64f, 4.1f),
        new Vector3(-21.8f, 4.66f, 0.2f),
        new Vector3(-20.75f, 5.14f, -3.4f), new Vector3(-20.75f, 5.14f, 4.6f),
        new Vector3(-25.5f, 4.64f, -0.9f), new Vector3(-24.8f, 4.64f, 4.1f),
        new Vector3(-32.3f, 7.13f, -0.4f), new Vector3(-32.3f, 7.13f, 3.6f),
        new Vector3(-39.8f, 8.64f, -0.9f), new Vector3(-44.8f, 8.64f, -0.9f)
    };

    [Header("Crane")]
    [Tooltip("Where the mast stands (x and z).")]
    [SerializeField] private Vector2 cranePosition = new Vector2(-30f, 26f);
    [Tooltip("Height of the arm above the start of the course.")]
    [SerializeField] private float craneHeight = 27f;
    [Tooltip("Length of the arm, which points towards the course.")]
    [SerializeField] private float armLength = 18f;
    [Tooltip("Hung from the crane. The mast must have the same x, because the arm only reaches along z.")]
    [SerializeField] private RectTransform hangingBoard;

    // The course materials expect two texture units per metre, like the course model
    private const float CourseTile = 0.5f;

    private const float JointSpacing = 6f;
    private const float JointPlate = 0.08f;
    private const float TieSpacing = 18f;
    private const float TieReach = 7.5f;
    private const float MastWidth = 2f;
    private const float MastSegment = 4f;

    private float Ground => -city.Depth;

    protected override void Build()
    {
        if (city == null || steelMaterial == null || craneMaterial == null || concreteMaterial == null ||
            glassMaterial == null) return;

        BuildColumns();
        BuildCrane();
    }

    // ---------- Columns ----------

    private void BuildColumns()
    {
        const int steel = 0;
        var mesh = new BoxMeshBuilder(1);

        foreach (var top in supports)
        {
            // An I-shaped steel column: two flat sides and a thin middle. They stop under the head
            // plate, because two surfaces on the same plane flicker
            float head = top.y - JointPlate;
            AddSteel(mesh, top, new Vector2(0f, -0.16f), new Vector2(0.4f, 0.08f), Ground, head, steel);
            AddSteel(mesh, top, new Vector2(0f, 0.16f), new Vector2(0.4f, 0.08f), Ground, head, steel);
            AddSteel(mesh, top, Vector2.zero, new Vector2(0.08f, 0.24f), Ground, head, steel);

            // Plates at regular distances help the eye to judge how far down the column goes
            for (float y = top.y; y > Ground; y -= JointSpacing)
                AddSteel(mesh, top, Vector2.zero, new Vector2(0.5f, 0.5f), y - JointPlate, y, steel);
        }

        BuildTies(mesh, steel);
        AddPart("Columns", mesh.ToMesh(), new[] { steelMaterial }, true);
    }

    private static void AddSteel(BoxMeshBuilder mesh, Vector3 column, Vector2 offset, Vector2 size,
        float bottom, float top, int subMesh)
    {
        var min = new Vector3(column.x + offset.x - size.x / 2f, bottom, column.z + offset.y - size.y / 2f);
        var max = new Vector3(column.x + offset.x + size.x / 2f, top, column.z + offset.y + size.y / 2f);
        mesh.AddBox(min, max, subMesh, subMesh, CourseTile, 0f, CourseTile);
    }

    // Level and diagonal bars between columns that stand close to each other, well below the course
    private void BuildTies(BoxMeshBuilder mesh, int steel)
    {
        for (int i = 0; i < supports.Length; i++)
        for (int j = i + 1; j < supports.Length; j++)
        {
            var a = new Vector3(supports[i].x, 0f, supports[i].z);
            var b = new Vector3(supports[j].x, 0f, supports[j].z);
            if (Vector3.Distance(a, b) > TieReach) continue;

            for (float y = -TieSpacing; y > Ground + 2f; y -= TieSpacing)
            {
                mesh.AddBeam(a + Vector3.up * y, b + Vector3.up * y, 0.18f, steel, CourseTile);
                mesh.AddBeam(a + Vector3.up * y, b + Vector3.up * Mathf.Max(y - TieSpacing, Ground),
                    0.1f, steel, CourseTile);
            }
        }
    }

    // ---------- Crane ----------

    private void BuildCrane()
    {
        const int paint = 0, steel = 1, concrete = 2, glass = 3;
        var mesh = new BoxMeshBuilder(4);

        var foot = new Vector3(cranePosition.x, Ground, cranePosition.y);
        var head = new Vector3(cranePosition.x, craneHeight, cranePosition.y);

        BuildMast(mesh, foot, head, paint);

        // Turning platform and cabin, with the window facing the course
        AddBoxAt(mesh, head + new Vector3(0f, 0.2f, 0f), new Vector3(2.6f, 0.4f, 2.6f), paint);
        AddBoxAt(mesh, head + new Vector3(1.7f, -0.7f, -0.4f), new Vector3(1.4f, 1.8f, 1.8f), paint);
        AddBoxAt(mesh, head + new Vector3(1.7f, -0.5f, -1.34f), new Vector3(1.2f, 1.1f, 0.08f), glass);

        var armStart = head + Vector3.up * 0.6f;
        var armEnd = armStart + Vector3.back * armLength;
        var tailEnd = armStart + Vector3.forward * (armLength * 0.5f);
        var peak = armStart + Vector3.up * 5f;

        BuildArm(mesh, armStart, armEnd, paint);
        BuildArm(mesh, armStart, tailEnd, paint);
        AddBoxAt(mesh, tailEnd + new Vector3(0f, -0.5f, -1.2f), new Vector3(2f, 1.4f, 2.2f), concrete);

        // The peak and the cables that hold both arms
        mesh.AddBeam(armStart, peak, 0.35f, paint, CourseTile);
        mesh.AddBeam(peak, armEnd + new Vector3(0f, 1f, armLength * 0.2f), 0.1f, steel, CourseTile);
        mesh.AddBeam(peak, tailEnd + Vector3.up * 0.2f, 0.1f, steel, CourseTile);

        if (hangingBoard != null) BuildBoardHanger(mesh, armStart, paint, steel);

        AddPart("Crane", mesh.ToMesh(),
            new[] { craneMaterial, steelMaterial, concreteMaterial, glassMaterial }, true);
    }

    // A square lattice tower: four posts with a level and a diagonal bar on every side of every segment
    private static void BuildMast(BoxMeshBuilder mesh, Vector3 foot, Vector3 head, int paint)
    {
        float h = MastWidth / 2f;
        var corners = new[]
        {
            new Vector3(-h, 0f, -h), new Vector3(h, 0f, -h), new Vector3(h, 0f, h), new Vector3(-h, 0f, h)
        };

        foreach (var corner in corners)
            mesh.AddBeam(foot + corner, head + corner, 0.22f, paint, CourseTile);

        bool leftToRight = true;
        for (float y = head.y; y > foot.y; y -= MastSegment)
        {
            var level = new Vector3(head.x, y, head.z);
            var below = new Vector3(head.x, Mathf.Max(y - MastSegment, foot.y), head.z);

            for (int i = 0; i < 4; i++)
            {
                var a = corners[i];
                var b = corners[(i + 1) % 4];
                mesh.AddBeam(level + a, level + b, 0.12f, paint, CourseTile);
                mesh.AddBeam(level + (leftToRight ? a : b), below + (leftToRight ? b : a), 0.1f, paint, CourseTile);
            }

            leftToRight = !leftToRight;
        }
    }

    // A triangular lattice arm: two lower rails, one upper rail and zigzag bars between them
    private static void BuildArm(BoxMeshBuilder mesh, Vector3 from, Vector3 to, int paint)
    {
        var side = Vector3.right * 0.6f;
        var rise = Vector3.up * 1f;

        mesh.AddBeam(from - side, to - side, 0.16f, paint, CourseTile);
        mesh.AddBeam(from + side, to + side, 0.16f, paint, CourseTile);
        mesh.AddBeam(from + rise, to + rise, 0.16f, paint, CourseTile);

        int segments = Mathf.Max(1, Mathf.RoundToInt(Vector3.Distance(from, to) / 2f));
        for (int i = 0; i < segments; i++)
        {
            var near = Vector3.Lerp(from, to, (float)i / segments);
            var far = Vector3.Lerp(from, to, (i + 1f) / segments);
            var middle = (near + far) / 2f + rise;

            foreach (var offset in new[] { -side, side })
            {
                mesh.AddBeam(near + offset, middle, 0.09f, paint, CourseTile);
                mesh.AddBeam(middle, far + offset, 0.09f, paint, CourseTile);
            }

            mesh.AddBeam(far - side, far + side, 0.09f, paint, CourseTile);
        }
    }

    // The frame behind the board and what holds it. All of it stays still, so only the digits change
    private void BuildBoardHanger(BoxMeshBuilder mesh, Vector3 armStart, int paint, int steel)
    {
        var corners = new Vector3[4]; // bottom left, top left, top right, bottom right
        hangingBoard.GetWorldCorners(corners);
        for (int i = 0; i < 4; i++) corners[i] = transform.InverseTransformPoint(corners[i]);

        Vector3 centre = (corners[0] + corners[2]) / 2f;
        Vector3 topMiddle = (corners[1] + corners[2]) / 2f;
        var trolley = new Vector3(armStart.x, armStart.y, centre.z);
        Vector3 hook = topMiddle + Vector3.up * 2f;

        // Just behind the board, so the two never share a surface
        var frame = new Vector3(Vector3.Distance(corners[1], corners[2]) + 0.4f,
            Vector3.Distance(corners[0], corners[1]) + 0.4f, 0.3f);
        Quaternion facing = Quaternion.Inverse(transform.rotation) * hangingBoard.rotation;
        mesh.AddTurnedBlock(centre + facing * Vector3.forward * 0.25f, facing, frame, paint, CourseTile);

        AddBoxAt(mesh, trolley + Vector3.down * 0.25f, new Vector3(1.4f, 0.4f, 1f), paint);
        mesh.AddBeam(trolley, hook, 0.1f, steel, CourseTile);
        AddBoxAt(mesh, hook, new Vector3(0.5f, 0.7f, 0.3f), paint);
        mesh.AddBeam(hook, Vector3.Lerp(corners[1], corners[2], 0.15f), 0.08f, steel, CourseTile);
        mesh.AddBeam(hook, Vector3.Lerp(corners[1], corners[2], 0.85f), 0.08f, steel, CourseTile);
    }

    private static void AddBoxAt(BoxMeshBuilder mesh, Vector3 centre, Vector3 size, int subMesh) =>
        mesh.AddBox(centre - size / 2f, centre + size / 2f, subMesh, subMesh, CourseTile, 0f, CourseTile);
}
