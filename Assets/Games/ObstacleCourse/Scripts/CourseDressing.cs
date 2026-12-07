using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Redraws the course pieces as building-site objects: flat platforms as scaffold decks, sloping
/// sheets as plank ramps, blocks as crates, upright slabs as formwork panels and bars as steel girders. The original pieces stay where they are and
/// keep their colliders, they are only not drawn, so the course plays exactly as before.
/// Everything is built inside the space of the original piece. Odd-shaped timber pieces stay drawn and
/// only get trim along their edges.
/// </summary>
public class CourseDressing : GeneratedScenery
{
    private const int Boards = 0;
    private const int Steel = 1;
    private const int Stripes = 2;

    private const float WoodTile = 0.5f;
    private const float SteelTile = 0.5f;
    private const float StripeTile = 0.4f;

    [SerializeField] private MeshRenderer[] decks;
    [SerializeField] private MeshRenderer[] girders;
    [Tooltip("Flat sheets, sloping or level. Their mesh must allow reading (Read/Write).")]
    [SerializeField] private MeshRenderer[] ramps;
    [SerializeField] private MeshRenderer[] crates;
    [SerializeField] private MeshRenderer[] panels;
    [Tooltip("Odd-shaped timber pieces: drawn as they are, with trim on their edges. Needs Read/Write.")]
    [SerializeField] private MeshRenderer[] trimmed = new MeshRenderer[0];

    [SerializeField] private Material boardMaterial;
    [SerializeField] private Material steelMaterial;
    [SerializeField] private Material stripeMaterial;

    protected override void Build()
    {
        var mesh = new BoxMeshBuilder(3);
        var random = new System.Random(5); // the same course for every participant

        foreach (var deck in decks)
            if (deck != null) AddDeck(mesh, LocalBounds(deck), random);

        foreach (var girder in girders)
            if (girder != null) AddGirder(mesh, LocalBounds(girder));

        foreach (var ramp in ramps)
            if (ramp != null) AddRamps(mesh, ramp, random);

        foreach (var crate in crates)
            if (crate != null) AddCrate(mesh, LocalBounds(crate), random);

        foreach (var panel in panels)
            if (panel != null) AddPanel(mesh, LocalBounds(panel));

        foreach (var piece in trimmed)
            if (piece != null) AddTrim(mesh, piece);

        AddPart("Dressed Pieces", mesh.ToMesh(), new[] { boardMaterial, steelMaterial, stripeMaterial },
            true, true);
        ShowOriginals(false);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        ShowOriginals(true);
    }

    // Not saved with the scene, so removing this component brings the plain pieces back
    private void ShowOriginals(bool show)
    {
        foreach (var kind in new[] { decks, girders, ramps, crates, panels })
            foreach (var piece in kind)
                if (piece != null) piece.forceRenderingOff = !show;
    }

    private Bounds LocalBounds(Renderer piece) =>
        new Bounds(piece.bounds.center - transform.position, piece.bounds.size);

    // Wooden boards with gaps, a striped edge to walk up to, and a steel frame underneath
    private static void AddDeck(BoxMeshBuilder mesh, Bounds space, System.Random random)
    {
        const float rim = 0.1f;
        const float rimHeight = 0.14f;
        const float boardThickness = 0.06f;
        const float boardWidth = 0.28f;
        const float gap = 0.018f;

        Vector3 min = space.min;
        Vector3 max = space.max;
        float top = max.y;

        int count = Mathf.Max(1, Mathf.RoundToInt((space.size.z - 2f * rim) / boardWidth));
        float pitch = (space.size.z - 2f * rim) / count;

        for (int i = 0; i < count; i++)
        {
            float z = min.z + rim + i * pitch + gap / 2f;
            float sink = Range(random, 0f, 0.006f); // old boards never line up exactly
            mesh.AddBlock(new Vector3(min.x + rim, top - boardThickness - sink, z),
                new Vector3(max.x - rim, top - sink, z + pitch - gap), Boards, WoodTile,
                new Vector2(Range(random, 0f, 1f), Range(random, 0f, 1f)));
        }

        AddFrame(mesh, min, max, top - rimHeight, top, rim, Stripes, StripeTile);

        // I-shaped side girders: a thin upright plate on a wider foot. The foot stays a few millimetres
        // inside the space, where a neighbouring piece may end on exactly the same plane
        Vector3 clear = new Vector3(0.004f, 0f, 0.004f);
        AddFrame(mesh, min + clear, max - clear, min.y + 0.004f, min.y + 0.05f, 0.14f, Steel, SteelTile);
        Vector3 inset = new Vector3(0.04f, 0f, 0.04f);
        AddFrame(mesh, min + inset, max - inset, min.y + 0.05f, top - rimHeight, 0.04f, Steel, SteelTile);

        // Joists that carry the boards
        int joists = Mathf.Max(2, Mathf.RoundToInt(space.size.x / 0.75f));
        for (int i = 1; i < joists; i++)
        {
            float x = Mathf.Lerp(min.x, max.x, (float)i / joists);
            mesh.AddBlock(new Vector3(x - 0.04f, top - boardThickness - 0.14f, min.z + rim),
                new Vector3(x + 0.04f, top - boardThickness - 0.006f, max.z - rim), Steel, SteelTile);
        }
    }

    // Four bars around the edge of a rectangle
    private static void AddFrame(BoxMeshBuilder mesh, Vector3 min, Vector3 max, float bottom, float top,
        float width, int subMesh, float tile)
    {
        mesh.AddBlock(new Vector3(min.x, bottom, min.z), new Vector3(max.x, top, min.z + width), subMesh, tile);
        mesh.AddBlock(new Vector3(min.x, bottom, max.z - width), new Vector3(max.x, top, max.z), subMesh, tile);
        mesh.AddBlock(new Vector3(min.x, bottom, min.z + width), new Vector3(min.x + width, top, max.z - width), subMesh, tile);
        mesh.AddBlock(new Vector3(max.x - width, bottom, min.z + width), new Vector3(max.x, top, max.z - width), subMesh, tile);
    }

    // An I-shaped steel girder with striped sleeves along it and a plate at each end
    private static void AddGirder(BoxMeshBuilder mesh, Bounds space)
    {
        const float flange = 0.09f;
        const float plate = 0.05f;
        const float sleeve = 0.55f;
        const float spacing = 1.2f;

        bool alongX = space.size.x > space.size.z;
        Vector3 min = space.min;
        Vector3 max = space.max;
        float start = alongX ? min.x : min.z;
        float end = alongX ? max.x : max.z;
        float middle = alongX ? space.center.z : space.center.x;
        float halfWidth = (alongX ? space.size.z : space.size.x) / 2f;

        void Piece(float from, float to, float half, float bottom, float top, int subMesh, float tile)
        {
            Vector3 low = alongX ? new Vector3(from, bottom, middle - half) : new Vector3(middle - half, bottom, from);
            Vector3 high = alongX ? new Vector3(to, top, middle + half) : new Vector3(middle + half, top, to);
            mesh.AddBlock(low, high, subMesh, tile);
        }

        // The steel sits a little inside the sleeves: two surfaces on the same plane flicker
        const float recess = 0.01f;
        float inner = halfWidth - recess;
        float bottomY = min.y + recess;
        float topY = max.y - recess;

        Piece(start + plate, end - plate, inner, topY - flange, topY, Steel, SteelTile);
        Piece(start + plate, end - plate, inner, bottomY, bottomY + flange, Steel, SteelTile);
        Piece(start + plate, end - plate, halfWidth * 0.2f, bottomY + flange, topY - flange, Steel, SteelTile);

        Piece(start, start + plate, halfWidth, min.y, max.y, Steel, SteelTile);
        Piece(end - plate, end, halfWidth, min.y, max.y, Steel, SteelTile);

        // 0.33 keeps the sleeve ends clear of the column heads and ramps that reach into some girders
        for (float from = start + 0.33f; from + sleeve < end - plate; from += spacing)
            Piece(from, from + sleeve, halfWidth, min.y, max.y, Stripes, StripeTile);
    }

    // A sheet mesh is a list of four-cornered faces; each one becomes a solid plank ramp
    private void AddRamps(BoxMeshBuilder mesh, MeshRenderer sheet, System.Random random)
    {
        Mesh source = sheet.GetComponent<MeshFilter>().sharedMesh;
        Vector3[] vertices = source.vertices;
        int[] triangles = source.triangles;
        var corners = new System.Collections.Generic.List<Vector3>(4);

        for (int face = 0; face + 5 < triangles.Length; face += 6)
        {
            corners.Clear();
            for (int i = 0; i < 6; i++)
            {
                Vector3 point = sheet.transform.TransformPoint(vertices[triangles[face + i]]) - transform.position;
                if (!corners.Exists(other => (other - point).sqrMagnitude < 0.0001f)) corners.Add(point);
            }

            if (corners.Count == 4) AddRamp(mesh, corners, random);
        }
    }

    // Boards across the way you walk, a striped strip along both sides and a steel beam under each.
    // The walking surface stays where the sheet was; the thickness goes downwards
    private static void AddRamp(BoxMeshBuilder mesh, System.Collections.Generic.List<Vector3> corners,
        System.Random random)
    {
        const float thickness = 0.07f;
        const float boardLength = 0.28f;
        const float gap = 0.018f;
        const float rim = 0.08f;
        const float lift = 0.004f; // just above a platform it rests on, so the two do not flicker

        // The corner furthest from the first one is its diagonal; the other two give the two edges
        Vector3 first = corners[0];
        corners.Sort((a, b) => (a - first).sqrMagnitude.CompareTo((b - first).sqrMagnitude));
        Vector3 along = corners[1] - first;
        Vector3 across = corners[2] - first;
        Vector3 centre = (corners[0] + corners[1] + corners[2] + corners[3]) / 4f;

        // Walk up the slope; on a level sheet walk the long way
        float climbAlong = Mathf.Abs(along.y);
        float climbAcross = Mathf.Abs(across.y);
        bool level = climbAlong < 0.05f && climbAcross < 0.05f;
        if (level ? across.sqrMagnitude > along.sqrMagnitude : climbAcross > climbAlong)
            (along, across) = (across, along);

        // Square off a sheet whose sides run at a slant, keeping its two ends level
        along = Vector3.ProjectOnPlane(along, across.normalized);

        Vector3 normal = Vector3.Cross(along, across).normalized;
        if (normal.y < 0f) normal = -normal;
        Quaternion turn = Quaternion.LookRotation(along.normalized, normal);
        Vector3 right = turn * Vector3.right;
        Vector3 forward = turn * Vector3.forward;

        float length = along.magnitude;
        float width = across.magnitude;
        Vector3 surface = centre + normal * lift;

        int count = Mathf.Max(1, Mathf.RoundToInt(length / boardLength));
        float pitch = length / count;
        for (int i = 0; i < count; i++)
        {
            Vector3 middle = surface + forward * (-length / 2f + (i + 0.5f) * pitch) - normal * (thickness / 2f);
            mesh.AddTurnedBlock(middle, turn, new Vector3(width - 2f * rim, thickness, pitch - gap), Boards, WoodTile,
                new Vector2(Range(random, 0f, 1f), Range(random, 0f, 1f)));
        }

        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 edge = surface + right * (side * (width - rim) / 2f);
            mesh.AddTurnedBlock(edge - normal * (thickness / 2f), turn, new Vector3(rim, thickness, length),
                Stripes, StripeTile);
            // A little narrower than the strip, so it is not flush with the boards of a ramp next to it
            mesh.AddTurnedBlock(edge - normal * (thickness + 0.08f), turn, new Vector3(rim - 0.008f, 0.16f, length),
                Steel, SteelTile);
        }
    }

    // A stack of timber in a steel cage, with a striped top edge
    private static void AddCrate(BoxMeshBuilder mesh, Bounds space, System.Random random)
    {
        const float bar = 0.09f;
        Vector3 min = space.min;
        Vector3 max = space.max;
        Vector3 inset = new Vector3(0.04f, 0f, 0.04f);

        const int layers = 4;
        float height = space.size.y / layers;
        for (int i = 0; i < layers; i++)
            mesh.AddBlock(new Vector3(min.x + inset.x, min.y + i * height + 0.008f, min.z + inset.z),
                new Vector3(max.x - inset.x, min.y + (i + 1) * height - 0.008f, max.z - inset.z), Boards, WoodTile,
                new Vector2(Range(random, 0f, 1f), Range(random, 0f, 1f)));

        AddFrame(mesh, min, max, max.y - bar, max.y, bar, Stripes, StripeTile);
        AddFrame(mesh, min, max, min.y, min.y + bar, bar, Steel, SteelTile);

        foreach (float x in new[] { min.x, max.x - bar })
            foreach (float z in new[] { min.z, max.z - bar })
                mesh.AddBlock(new Vector3(x, min.y + bar, z), new Vector3(x + bar, max.y - bar, z + bar), Steel, SteelTile);
    }

    // An upright formwork panel: plywood in a steel frame with ribs, and a warning band at the bottom
    private static void AddPanel(BoxMeshBuilder mesh, Bounds space)
    {
        const float bar = 0.1f;
        const float band = 0.35f;

        bool thinZ = space.size.z < space.size.x;
        Vector3 min = space.min;
        Vector3 max = space.max;
        float left = thinZ ? min.x : min.z;
        float right = thinZ ? max.x : max.z;
        float front = thinZ ? min.z : min.x;
        float back = thinZ ? max.z : max.x;

        void Piece(float from, float to, float bottom, float top, float inset, int subMesh, float tile)
        {
            Vector3 low = thinZ ? new Vector3(from, bottom, front + inset) : new Vector3(front + inset, bottom, from);
            Vector3 high = thinZ ? new Vector3(to, top, back - inset) : new Vector3(back - inset, top, to);
            mesh.AddBlock(low, high, subMesh, tile);
        }

        float depth = back - front;
        Piece(left + bar, right - bar, min.y + band, max.y - bar, depth * 0.3f, Boards, WoodTile);
        Piece(left, right, min.y, min.y + band, 0f, Stripes, StripeTile);
        Piece(left, right, max.y - bar, max.y, 0f, Steel, SteelTile);
        Piece(left, left + bar, min.y + band, max.y - bar, 0f, Steel, SteelTile);
        Piece(right - bar, right, min.y + band, max.y - bar, 0f, Steel, SteelTile);

        for (float y = min.y + band + 0.9f; y < max.y - 0.4f; y += 0.9f)
            Piece(left + bar, right - bar, y, y + 0.07f, 0f, Steel, SteelTile);
    }

    // A striped strip along the top edges and steel along the others, the same finish as the rest
    private void AddTrim(BoxMeshBuilder mesh, MeshRenderer piece)
    {
        const float width = 0.07f;

        foreach (var edge in CornerEdges(piece))
        {
            Vector3 first = edge.Value[0];
            Vector3 second = edge.Value[1];
            bool top = first.y > 0.9f || second.y > 0.9f;

            (Vector3 from, Vector3 to) = edge.Key;

            // Sticks out a few millimetres so it does not flicker against the wood. Strips overlap at the
            // corners, so each direction sticks out differently, and the stripes further than the steel
            Vector3 run = to - from;
            float x = Mathf.Abs(run.x), y = Mathf.Abs(run.y), z = Mathf.Abs(run.z);
            int direction = x >= y && x >= z ? 0 : y >= z ? 1 : 2;
            float proud = (top ? 0.01f : 0.003f) + direction * 0.002f;

            Vector3 middle = (from + to) / 2f - (first + second) * (width / 2f - proud);
            mesh.AddTurnedBlock(middle, Quaternion.LookRotation(run, first),
                new Vector3(width, width, Vector3.Distance(from, to) + 2f * proud),
                top ? Stripes : Steel, top ? StripeTile : SteelTile);
        }
    }

    // The edges where two sides of a piece meet at an angle, with the direction each side faces
    private List<KeyValuePair<(Vector3, Vector3), List<Vector3>>> CornerEdges(MeshRenderer piece)
    {
        Mesh source = piece.GetComponent<MeshFilter>().sharedMesh;
        Vector3[] vertices = source.vertices;
        int[] triangles = source.triangles;
        bool mirrored = piece.transform.localToWorldMatrix.determinant < 0f;

        var edges = new Dictionary<(Vector3, Vector3), List<Vector3>>();
        var corners = new Vector3[3];

        for (int face = 0; face + 2 < triangles.Length; face += 3)
        {
            for (int i = 0; i < 3; i++)
                corners[i] = Rounded(piece.transform.TransformPoint(vertices[triangles[face + i]]) - transform.position);

            Vector3 facing = Vector3.Cross(corners[1] - corners[0], corners[2] - corners[0]).normalized;
            if (facing == Vector3.zero) continue;
            if (mirrored) facing = -facing;

            for (int i = 0; i < 3; i++)
            {
                Vector3 a = corners[i];
                Vector3 b = corners[(i + 1) % 3];
                // The same edge must give the same key from either side
                var key = a.x < b.x || a.x == b.x && (a.y < b.y || a.y == b.y && a.z < b.z) ? (a, b) : (b, a);

                if (!edges.TryGetValue(key, out var faces)) edges[key] = faces = new List<Vector3>(2);
                if (!faces.Exists(other => Vector3.Dot(other, facing) > 0.9f)) faces.Add(facing);
            }
        }

        var result = new List<KeyValuePair<(Vector3, Vector3), List<Vector3>>>();
        foreach (var edge in edges)
            if (edge.Value.Count == 2) result.Add(edge);
        return result;
    }

    // To the millimetre, so corners that belong together compare as equal
    private static Vector3 Rounded(Vector3 point) => new Vector3(Mathf.Round(point.x * 1000f) / 1000f,
        Mathf.Round(point.y * 1000f) / 1000f, Mathf.Round(point.z * 1000f) / 1000f);
}
