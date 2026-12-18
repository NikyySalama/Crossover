using UnityEngine;
using System.Collections.Generic;

/// <summary>A closed, extruded chevron with rounded corners and a beveled dark rim.</summary>
internal static class GroundArrowMesh
{
    // Counterclockwise in XZ. The notch at index 2 makes this polygon concave.
    private static readonly Vector2[] Outline =
    {
        new Vector2(-0.45f, -0.12f), new Vector2(-0.32f, -0.26f),
        new Vector2(0f, 0.07f), new Vector2(0.32f, -0.26f),
        new Vector2(0.45f, -0.12f), new Vector2(0f, 0.34f)
    };

    public static void Build(Mesh mesh, float borderWidth, float cornerRounding)
    {
        var inset = new Vector2[Outline.Length];
        float width = Mathf.Clamp(borderWidth, 0.005f, 0.05f);

        for (int i = 0; i < Outline.Length; i++)
        {
            Vector2 incoming = (Outline[i] - Outline[(i + Outline.Length - 1) % Outline.Length]).normalized;
            Vector2 outgoing = (Outline[(i + 1) % Outline.Length] - Outline[i]).normalized;
            Vector2 previousNormal = new Vector2(-incoming.y, incoming.x);
            Vector2 nextNormal = new Vector2(-outgoing.y, outgoing.x);
            inset[i] = Outline[i] + (previousNormal + nextNormal) *
                (width / (1f + Vector2.Dot(previousNormal, nextNormal)));
        }

        Vector2[] outer = RoundCorners(Outline, cornerRounding);
        Vector2[] inner = RoundCorners(inset, cornerRounding);
        int count = outer.Length;
        // Local Y runs from 0 (base) to 1 (top); the controller sets thickness in world units.
        const float shoulderHeight = 0.88f;
        int sideStart = count * 5;
        int bottomStart = count * 9;
        int topIndexCount = count * 6 + (count - 2) * 3;
        int bottomIndexStart = topIndexCount + count * 6;
        var vertices = new Vector3[count * 10];
        var normals = new Vector3[vertices.Length];
        var colors = new Color32[vertices.Length];
        var triangles = new int[count * 12 + (count - 2) * 6];

        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;
            int start = i * 4;
            vertices[start] = AtHeight(outer[i], shoulderHeight);
            vertices[start + 1] = AtHeight(outer[next], shoulderHeight);
            vertices[start + 2] = AtHeight(inner[next], 1f);
            vertices[start + 3] = AtHeight(inner[i], 1f);
            Vector3 rimNormal = Vector3.Cross(vertices[start + 2] - vertices[start],
                vertices[start + 1] - vertices[start]).normalized;
            for (int corner = 0; corner < 4; corner++)
            {
                normals[start + corner] = rimNormal;
                colors[start + corner] = new Color32(0, 0, 0, 255);
            }
            int triangle = i * 6;
            triangles[triangle] = start;
            triangles[triangle + 1] = start + 2;
            triangles[triangle + 2] = start + 1;
            triangles[triangle + 3] = start;
            triangles[triangle + 4] = start + 3;
            triangles[triangle + 5] = start + 2;

            int face = count * 4 + i;
            vertices[face] = AtHeight(inner[i], 1f);
            normals[face] = Vector3.up;
            colors[face] = new Color32(255, 255, 255, 255);

            int side = sideStart + i * 4;
            vertices[side] = AtHeight(outer[i], shoulderHeight);
            vertices[side + 1] = AtHeight(outer[next], shoulderHeight);
            vertices[side + 2] = AtHeight(outer[next], 0f);
            vertices[side + 3] = AtHeight(outer[i], 0f);
            Vector2 edge = outer[next] - outer[i];
            Vector3 sideNormal = new Vector3(edge.y, 0f, -edge.x).normalized;
            for (int corner = 0; corner < 4; corner++)
            {
                normals[side + corner] = sideNormal;
                colors[side + corner] = new Color32(255, 255, 255, 255);
            }
            int sideTriangle = topIndexCount + i * 6;
            triangles[sideTriangle] = side;
            triangles[sideTriangle + 1] = side + 1;
            triangles[sideTriangle + 2] = side + 2;
            triangles[sideTriangle + 3] = side;
            triangles[sideTriangle + 4] = side + 2;
            triangles[sideTriangle + 5] = side + 3;

            vertices[bottomStart + i] = AtHeight(outer[i], 0f);
            normals[bottomStart + i] = Vector3.down;
            colors[bottomStart + i] = new Color32(255, 255, 255, 255);
        }

        // Ear clipping preserves the concave notch even when the corners gain curve segments.
        int[] faceTriangles = Triangulate(inner);
        for (int i = 0; i < faceTriangles.Length; i++)
            triangles[count * 6 + i] = count * 4 + faceTriangles[i];

        int[] bottomTriangles = Triangulate(outer);
        for (int i = 0; i < bottomTriangles.Length; i += 3)
        {
            triangles[bottomIndexStart + i] = bottomStart + bottomTriangles[i];
            triangles[bottomIndexStart + i + 1] = bottomStart + bottomTriangles[i + 2];
            triangles[bottomIndexStart + i + 2] = bottomStart + bottomTriangles[i + 1];
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.normals = normals;
        // A constant mask per triangle selects either the flat fill or the dark border.
        mesh.colors32 = colors;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
    }

    private static Vector2[] RoundCorners(Vector2[] polygon, float rounding)
    {
        if (rounding <= 0f) return polygon;
        const int segments = 4;
        var rounded = new Vector2[polygon.Length * (segments + 1)];
        for (int i = 0; i < polygon.Length; i++)
        {
            Vector2 corner = polygon[i];
            Vector2 incoming = corner - polygon[(i + polygon.Length - 1) % polygon.Length];
            Vector2 outgoing = polygon[(i + 1) % polygon.Length] - corner;
            float trim = Mathf.Min(rounding, Mathf.Min(incoming.magnitude, outgoing.magnitude) * 0.4f);
            Vector2 start = corner - incoming.normalized * trim;
            Vector2 end = corner + outgoing.normalized * trim;
            for (int step = 0; step <= segments; step++)
            {
                float t = (float)step / segments;
                rounded[i * (segments + 1) + step] = (1f - t) * (1f - t) * start +
                    2f * (1f - t) * t * corner + t * t * end;
            }
        }
        return rounded;
    }

    private static int[] Triangulate(Vector2[] polygon)
    {
        var remaining = new List<int>(polygon.Length);
        var triangles = new List<int>((polygon.Length - 2) * 3);
        for (int i = 0; i < polygon.Length; i++) remaining.Add(i);
        while (remaining.Count > 3)
        {
            bool clipped = false;
            for (int i = 0; i < remaining.Count; i++)
            {
                int a = remaining[(i + remaining.Count - 1) % remaining.Count];
                int b = remaining[i];
                int c = remaining[(i + 1) % remaining.Count];
                if (Cross(polygon[b] - polygon[a], polygon[c] - polygon[b]) <= 0.0000001f) continue;
                bool occupied = false;
                foreach (int index in remaining)
                {
                    if (index == a || index == b || index == c) continue;
                    Vector2 p = polygon[index];
                    if (Cross(polygon[b] - polygon[a], p - polygon[a]) >= -0.0000001f &&
                        Cross(polygon[c] - polygon[b], p - polygon[b]) >= -0.0000001f &&
                        Cross(polygon[a] - polygon[c], p - polygon[c]) >= -0.0000001f)
                    { occupied = true; break; }
                }
                if (occupied) continue;
                triangles.Add(a); triangles.Add(c); triangles.Add(b);
                remaining.RemoveAt(i);
                clipped = true;
                break;
            }
            if (!clipped) throw new System.InvalidOperationException("Ground arrow polygon could not be triangulated.");
        }
        triangles.Add(remaining[0]); triangles.Add(remaining[2]); triangles.Add(remaining[1]);
        return triangles.ToArray();
    }

    private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

    private static Vector3 AtHeight(Vector2 point, float height) => new Vector3(point.x, height, point.y);
}
