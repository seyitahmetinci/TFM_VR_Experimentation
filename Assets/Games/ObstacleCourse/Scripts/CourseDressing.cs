using UnityEngine;

/// <summary>
/// Redraws some course pieces as building-site objects: flat platforms as scaffold decks, and bars
/// across the path as steel girders with warning stripes. The original pieces stay where they are and
/// keep their colliders, they are only not drawn, so the course plays exactly as before.
/// Everything is built inside the space of the original piece.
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
        foreach (var piece in decks)
            if (piece != null) piece.forceRenderingOff = !show;

        foreach (var piece in girders)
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

        // I-shaped side girders: a thin upright plate on a wider foot
        AddFrame(mesh, min, max, min.y, min.y + 0.05f, 0.14f, Steel, SteelTile);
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

        Piece(start, end, halfWidth, max.y - flange, max.y, Steel, SteelTile);
        Piece(start, end, halfWidth, min.y, min.y + flange, Steel, SteelTile);
        Piece(start, end, halfWidth * 0.2f, min.y + flange, max.y - flange, Steel, SteelTile);

        Piece(start, start + plate, halfWidth, min.y, max.y, Steel, SteelTile);
        Piece(end - plate, end, halfWidth, min.y, max.y, Steel, SteelTile);

        for (float from = start + 0.35f; from + sleeve < end - plate; from += spacing)
            Piece(from, from + sleeve, halfWidth, min.y, max.y, Stripes, StripeTile);
    }
}
