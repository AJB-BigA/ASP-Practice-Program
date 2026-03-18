using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

public class PipeGenerator : MonoBehaviour
{
    [Header("Path Settings")]
    public int knotCount = 20;
    public float segmentLength = 5f;
    public float maxWander = 3f;

    [Header("Pipe Settings")]
    public float outerRadius = 2f;
    public float innerRadius = 1.5f;
    public int sides = 16;
    public int segmentsPerUnit = 4;

    public int straightKnots = 3;

    SplineContainer splineContainer;

    void Start()
    {
        splineContainer = GetComponent<SplineContainer>();
        GeneratePath();
        GenerateMesh();
    }

void GeneratePath()
{
    var spline = splineContainer.Spline;
    spline.Clear();

    float3 currentPos = float3.zero;

    for (int i = 0; i < knotCount; i++)
    {
        spline.Add(new BezierKnot(currentPos), TangentMode.AutoSmooth);

        if (i < straightKnots)
        {
            // Straight section — only move forward
            currentPos += new float3(0, 0, segmentLength);
        }
        else
        {
            // Random section
            currentPos += new float3(
                UnityEngine.Random.Range(-maxWander, maxWander),
                UnityEngine.Random.Range(-maxWander, maxWander),
                segmentLength
            );
        }
    }
}

    void GenerateMesh()
    {
        // Same mesh generation logic from HollowSplinePipe
        var spline = splineContainer.Spline;
        float length = spline.GetLength();
        int segments = Mathf.Max(1, Mathf.RoundToInt(length * segmentsPerUnit));

        var vertices = new System.Collections.Generic.List<Vector3>();
        var normals = new System.Collections.Generic.List<Vector3>();
        var uvs = new System.Collections.Generic.List<Vector2>();
        var triangles = new System.Collections.Generic.List<int>();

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

                vertices.Add((Vector3)(float3)pos + worldDir * outerRadius);
                normals.Add(worldDir);
                float distanceAlongSpline = t * length;
                uvs.Add(new Vector2((float)side / sides, distanceAlongSpline));

                vertices.Add((Vector3)(float3)pos + worldDir * innerRadius);
                normals.Add(-worldDir);
                uvs.Add(new Vector2((float)side / sides, distanceAlongSpline));
            }
        }

        int vertsPerRing = (sides + 1) * 2;

        for (int seg = 0; seg < segments; seg++)
        {
            for (int side = 0; side < sides; side++)
            {
                int current = seg * vertsPerRing + side * 2;
                int next = current + vertsPerRing;

                triangles.Add(current); triangles.Add(next); triangles.Add(current + 2);
                triangles.Add(current + 2); triangles.Add(next); triangles.Add(next + 2);

                triangles.Add(current + 1); triangles.Add(current + 3); triangles.Add(next + 1);
                triangles.Add(next + 1); triangles.Add(current + 3); triangles.Add(next + 3);
            }
        }

        AddEndCap(triangles, 0, sides, false);
        AddEndCap(triangles, segments * vertsPerRing, sides, true);

        Mesh mesh = new Mesh();
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;

        MeshCollider col = GetComponent<MeshCollider>();
        if (col == null)
            col = gameObject.AddComponent<MeshCollider>();
        col.sharedMesh = mesh;
    }

    void AddEndCap(System.Collections.Generic.List<int> tris, int ringStart, int sides, bool flip)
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