using UnityEngine;
using System.Collections.Generic;

namespace ThreeDLazors
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class WireframeGenerator : MonoBehaviour
    {
        private const float LineWidth = 0.04f;

        private void Awake()
        {
            GenerateWireframe();
        }

        private void GenerateWireframe()
        {
            var edges = BuildEdgeList();
            var mesh = BuildCombinedMesh(edges);
            GetComponent<MeshFilter>().mesh = mesh;
        }

        private List<(Vector3 start, Vector3 end)> BuildEdgeList()
        {
            var edges = new List<(Vector3, Vector3)>();
            int size = GridManager.GridSize;
            float half = size * 0.5f; // 2.5, 线框中心为原点

            for (int y = 0; y <= size; y++)
                for (int z = 0; z <= size; z++)
                    edges.Add((new Vector3(-half, y - half, z - half),
                               new Vector3(half, y - half, z - half)));

            for (int x = 0; x <= size; x++)
                for (int z = 0; z <= size; z++)
                    edges.Add((new Vector3(x - half, -half, z - half),
                               new Vector3(x - half, half, z - half)));

            for (int x = 0; x <= size; x++)
                for (int y = 0; y <= size; y++)
                    edges.Add((new Vector3(x - half, y - half, -half),
                               new Vector3(x - half, y - half, half)));

            return edges;
        }

        private Mesh BuildCombinedMesh(List<(Vector3 start, Vector3 end)> edges)
        {
            var verts = new List<Vector3>();
            var tris = new List<int>();
            var normals = new List<Vector3>();

            foreach (var (start, end) in edges)
            {
                Vector3 dir = (end - start).normalized;
                float length = Vector3.Distance(start, end);

                // 找到两个垂直方向
                Vector3 p1, p2;
                if (Mathf.Abs(dir.x) < 0.9f)
                    p1 = Vector3.Cross(dir, Vector3.right).normalized * LineWidth * 0.5f;
                else
                    p1 = Vector3.Cross(dir, Vector3.up).normalized * LineWidth * 0.5f;
                p2 = Vector3.Cross(dir, p1).normalized * LineWidth * 0.5f;

                int baseVert = verts.Count;

                // 8 个顶点：起始面 4 个 + 结束面 4 个
                verts.Add(start + p1 + p2);
                verts.Add(start + p1 - p2);
                verts.Add(start - p1 + p2);
                verts.Add(start - p1 - p2);
                verts.Add(end + p1 + p2);
                verts.Add(end + p1 - p2);
                verts.Add(end - p1 + p2);
                verts.Add(end - p1 - p2);

                Vector3 normal = p1.normalized;
                for (int i = 0; i < 8; i++) normals.Add(normal);

                // 4 个侧面 + 2 个端面
                // 侧面 0: verts 0,1,5,4 (+p1 方向)
                AddQuad(tris, baseVert, 0, 1, 5, 4);
                // 侧面 1: verts 2,3,7,6 (-p1 方向)
                AddQuad(tris, baseVert, 3, 2, 6, 7);
                // 侧面 2: verts 0,2,6,4 (+p2 方向)
                AddQuad(tris, baseVert, 0, 2, 6, 4);
                // 侧面 3: verts 1,3,7,5 (-p2 方向)
                AddQuad(tris, baseVert, 3, 1, 5, 7);
                // 端面 start: verts 0,2,3,1
                AddQuad(tris, baseVert, 1, 3, 2, 0);
                // 端面 end: verts 4,5,7,6
                AddQuad(tris, baseVert, 4, 5, 7, 6);
            }

            var mesh = new Mesh { name = "Wireframe" };
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.SetNormals(normals);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddQuad(List<int> tris, int baseVert, int a, int b, int c, int d)
        {
            tris.Add(baseVert + a);
            tris.Add(baseVert + b);
            tris.Add(baseVert + c);
            tris.Add(baseVert + a);
            tris.Add(baseVert + c);
            tris.Add(baseVert + d);
        }
    }
}
