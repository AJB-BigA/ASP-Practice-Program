using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class HollowSplinePipe : MonoBehaviour
{
    [SerializeField] SplineContainer splineContainer;
    [SerializeField] float outerRadius = 1f;
    [SerializeField] float innerRadius = 0.8f;
    [SerializeField] int sides = 16;
    [SerializeField] int segmentsPerUnit = 4;

    void Start() => GenerateMesh();

    void GenerateMesh()
    {
        var spline = splineContainer.Spline;
        float length = spline.GetLength();
        int segments = Mathf.Max(1, Mathf.RoundToInt(length * segmentsPerUnit));

        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();

        // Generate rings along the spline
        for (int seg = 0; seg <= segments; seg++)
        {
            float t = (float)seg / segments;
            SplineUtility.Evaluate(spline, t, out float3 pos, out float3 tangent, out float3 up);

            Quaternion rot = Quaternion.LookRotation(tangent, up);

            for (int side = 0; side <= sides; side++)
            {
                float angle = (float)side / sides * Mathf.PI * 2f;
                Vector3 localDir = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);
                Vector3 worldDir = rot * localDir;

                // Outer vertex
                vertices.Add((Vector3)(float3)pos + worldDir * outerRadius);
                normals.Add(worldDir);
                uvs.Add(new Vector2((float)side / sides, t));

                // Inner vertex
                vertices.Add((Vector3)(float3)pos + worldDir * innerRadius);
                normals.Add(-worldDir);
                uvs.Add(new Vector2((float)side / sides, t));
            }
        }

        int vertsPerRing = (sides + 1) * 2;

        // Build outer and inner wall triangles
        for (int seg = 0; seg < segments; seg++)
        {
            for (int side = 0; side < sides; side++)
            {
                int current = seg * vertsPerRing + side * 2;
                int next = current + vertsPerRing;

                // Outer wall
                triangles.Add(current);
                triangles.Add(next);
                triangles.Add(current + 2);
                triangles.Add(current + 2);
                triangles.Add(next);
                triangles.Add(next + 2);

                // Inner wall (reversed winding)
                triangles.Add(current + 1);
                triangles.Add(current + 3);
                triangles.Add(next + 1);
                triangles.Add(next + 1);
                triangles.Add(current + 3);
                triangles.Add(next + 3);
            }
        }

        // Cap ends (connect inner to outer ring)
        AddEndCap(triangles, 0, vertsPerRing, sides, false);
        AddEndCap(triangles, segments * vertsPerRing, vertsPerRing, sides, true);

        Mesh mesh = new Mesh();
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }

    void AddEndCap(List<int> tris, int ringStart, int vertsPerRing, int sides, bool flip)
    {
        for (int side = 0; side < sides; side++)
        {
            int outer = ringStart + side * 2;
            int inner = outer + 1;
            int outerNext = outer + 2;
            int innerNext = inner + 2;

            if (flip)
            {
                tris.Add(outer); tris.Add(outerNext); tris.Add(inner);
                tris.Add(inner); tris.Add(outerNext); tris.Add(innerNext);
            }
            else
            {
                tris.Add(outer); tris.Add(inner); tris.Add(outerNext);
                tris.Add(inner); tris.Add(innerNext); tris.Add(outerNext);
            }
        }
    }
}