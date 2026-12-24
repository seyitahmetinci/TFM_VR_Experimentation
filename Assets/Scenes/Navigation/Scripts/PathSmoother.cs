using System.Collections.Generic;
using UnityEngine;

/// <summary>Turns a route made of straight pieces into a smooth curve by rounding every corner.</summary>
public static class PathSmoother
{
    /// <summary>
    /// The same route with every corner replaced by a curve of about <paramref name="radius"/> metres.
    /// Points in the middle of a straight piece are dropped. A curve never takes more than half of a straight piece,
    /// so two corners next to each other still fit. The curve ends exactly where the route ends.
    /// </summary>
    public static List<Vector3> RoundCorners(IReadOnlyList<Vector3> route, float radius, int pointsPerCorner)
    {
        List<Vector3> corners = KeepOnlyCorners(route);
        var smooth = new List<Vector3> { corners[0] };

        for (int i = 1; i < corners.Count - 1; i++)
        {
            Vector3 before = corners[i - 1];
            Vector3 corner = corners[i];
            Vector3 after = corners[i + 1];

            float reach = Mathf.Min(radius, Vector3.Distance(before, corner) * 0.5f, Vector3.Distance(corner, after) * 0.5f);
            Vector3 curveStart = corner + (before - corner).normalized * reach;
            Vector3 curveEnd = corner + (after - corner).normalized * reach;

            // A quadratic curve that leaves the first piece smoothly and joins the second one smoothly
            for (int step = 0; step <= pointsPerCorner; step++)
            {
                float t = step / (float)pointsPerCorner;
                smooth.Add(Vector3.Lerp(Vector3.Lerp(curveStart, corner, t), Vector3.Lerp(corner, curveEnd, t), t));
            }
        }

        smooth.Add(corners[corners.Count - 1]);
        return smooth;
    }

    static List<Vector3> KeepOnlyCorners(IReadOnlyList<Vector3> route)
    {
        var corners = new List<Vector3> { route[0] };
        for (int i = 1; i < route.Count - 1; i++)
        {
            Vector3 comingIn = (route[i] - route[i - 1]).normalized;
            Vector3 goingOut = (route[i + 1] - route[i]).normalized;
            if (Vector3.Dot(comingIn, goingOut) < 0.999f)
                corners.Add(route[i]);
        }

        corners.Add(route[route.Count - 1]);
        return corners;
    }
}
