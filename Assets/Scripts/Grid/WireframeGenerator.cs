using UnityEngine;
using System.Collections.Generic;

namespace ThreeDLazors
{
    public class WireframeGenerator : MonoBehaviour
    {
        private const float LineWidth = 0.04f;

        public enum FaceID
        {
            X0, // x = -half (左面)
            X1, // x = +half (右面)
            Y0, // y = -half (底面)
            Y1, // y = +half (顶面)
            Z0, // z = -half (后面)
            Z1  // z = +half (前面)
        }

        // 四个旋转状态 (Y轴 0°/90°/180°/270°) 分别对应可见的本地面
        private static readonly FaceID[][] StateFaces =
        {
            new[] { FaceID.X0, FaceID.Y0, FaceID.Z0 }, // State 0: 0°
            new[] { FaceID.X1, FaceID.Y0, FaceID.Z0 }, // State 1: 90° (E)
            new[] { FaceID.X1, FaceID.Y0, FaceID.Z1 }, // State 2: 180°
            new[] { FaceID.X0, FaceID.Y0, FaceID.Z1 }, // State 3: 270° (Q)
        };

        private readonly Dictionary<FaceID, Material> faceMaterials = new();

        public int CurrentState { get; private set; }

        private void Awake()
        {
            GenerateAllFaces();
        }

        private void Start()
        {
            ApplyStateVisibility(0);
        }

        /// <summary>设置某个面的透明度 (0 = 完全透明, 1 = 不透明)</summary>
        public void SetFaceAlpha(FaceID face, float alpha)
        {
            if (faceMaterials.TryGetValue(face, out var mat))
            {
                Color c = mat.color;
                c.a = alpha;
                mat.color = c;
            }
        }

        /// <summary>获取从当前状态切换到新状态时的渐变面</summary>
        public (FaceID fadeOut, FaceID fadeIn, FaceID stay1, FaceID stay2) GetTransition(int newState)
        {
            var oldFaces = StateFaces[CurrentState];
            var newFaces = StateFaces[newState];

            FaceID fadeOut = FaceID.X0, fadeIn = FaceID.X0, stay1 = FaceID.X0, stay2 = FaceID.X0;
            int stayIdx = 0;

            foreach (var f in oldFaces)
            {
                if (!ContainsFace(newFaces, f))
                    fadeOut = f;
                else if (stayIdx == 0) { stay1 = f; stayIdx++; }
                else { stay2 = f; stayIdx++; }
            }
            foreach (var f in newFaces)
            {
                if (!ContainsFace(oldFaces, f))
                    fadeIn = f;
            }

            return (fadeOut, fadeIn, stay1, stay2);
        }

        public void SetCurrentState(int state)
        {
            CurrentState = state;
        }

        private void ApplyStateVisibility(int state)
        {
            var visible = StateFaces[state];
            foreach (FaceID face in System.Enum.GetValues(typeof(FaceID)))
            {
                SetFaceAlpha(face, ContainsFace(visible, face) ? 1f : 0f);
            }
        }

        private static bool ContainsFace(FaceID[] faces, FaceID target)
        {
            foreach (var f in faces)
                if (f == target) return true;
            return false;
        }

        private void GenerateAllFaces()
        {
            int size = GridManager.GridSize;
            float half = size * 0.5f;

            foreach (FaceID face in System.Enum.GetValues(typeof(FaceID)))
            {
                var edges = BuildFaceEdges(face, size, half);
                if (edges.Count == 0) continue;

                var mesh = BuildCombinedMesh(edges);

                var child = new GameObject(face.ToString());
                child.transform.SetParent(transform);
                child.transform.localPosition = Vector3.zero;
                child.transform.localRotation = Quaternion.identity;

                var mf = child.AddComponent<MeshFilter>();
                mf.mesh = mesh;

                var mr = child.AddComponent<MeshRenderer>();
                var mat = CreateTransparentMaterial();
                mr.material = mat;

                faceMaterials[face] = mat;
            }
        }

        private static List<(Vector3 start, Vector3 end)> BuildFaceEdges(FaceID face, int size, float half)
        {
            var edges = new List<(Vector3, Vector3)>();

            switch (face)
            {
                case FaceID.X0:
                    for (int z = 0; z <= size; z++)
                        edges.Add((new Vector3(-half, -half, z - half),
                                   new Vector3(-half, half, z - half)));
                    for (int y = 0; y <= size; y++)
                        edges.Add((new Vector3(-half, y - half, -half),
                                   new Vector3(-half, y - half, half)));
                    break;

                case FaceID.X1:
                    for (int z = 0; z <= size; z++)
                        edges.Add((new Vector3(half, -half, z - half),
                                   new Vector3(half, half, z - half)));
                    for (int y = 0; y <= size; y++)
                        edges.Add((new Vector3(half, y - half, -half),
                                   new Vector3(half, y - half, half)));
                    break;

                case FaceID.Y0:
                    for (int z = 0; z <= size; z++)
                        edges.Add((new Vector3(-half, -half, z - half),
                                   new Vector3(half, -half, z - half)));
                    for (int x = 0; x <= size; x++)
                        edges.Add((new Vector3(x - half, -half, -half),
                                   new Vector3(x - half, -half, half)));
                    break;

                case FaceID.Y1:
                    for (int z = 0; z <= size; z++)
                        edges.Add((new Vector3(-half, half, z - half),
                                   new Vector3(half, half, z - half)));
                    for (int x = 0; x <= size; x++)
                        edges.Add((new Vector3(x - half, half, -half),
                                   new Vector3(x - half, half, half)));
                    break;

                case FaceID.Z0:
                    for (int y = 0; y <= size; y++)
                        edges.Add((new Vector3(-half, y - half, -half),
                                   new Vector3(half, y - half, -half)));
                    for (int x = 0; x <= size; x++)
                        edges.Add((new Vector3(x - half, -half, -half),
                                   new Vector3(x - half, half, -half)));
                    break;

                case FaceID.Z1:
                    for (int y = 0; y <= size; y++)
                        edges.Add((new Vector3(-half, y - half, half),
                                   new Vector3(half, y - half, half)));
                    for (int x = 0; x <= size; x++)
                        edges.Add((new Vector3(x - half, -half, half),
                                   new Vector3(x - half, half, half)));
                    break;
            }

            return edges;
        }

        private static Material CreateTransparentMaterial()
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");

            var mat = new Material(shader);
            mat.color = Color.white;

            // URP 透明表面
            mat.SetFloat("_Surface", 1.0f);
            // 确保 alpha 混合生效
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.renderQueue = 3000;

            return mat;
        }

        private Mesh BuildCombinedMesh(List<(Vector3 start, Vector3 end)> edges)
        {
            var verts = new List<Vector3>();
            var tris = new List<int>();
            var normals = new List<Vector3>();

            foreach (var (start, end) in edges)
            {
                Vector3 dir = (end - start).normalized;

                Vector3 p1, p2;
                if (Mathf.Abs(dir.x) < 0.9f)
                    p1 = Vector3.Cross(dir, Vector3.right).normalized * LineWidth * 0.5f;
                else
                    p1 = Vector3.Cross(dir, Vector3.up).normalized * LineWidth * 0.5f;
                p2 = Vector3.Cross(dir, p1).normalized * LineWidth * 0.5f;

                int baseVert = verts.Count;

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

                AddQuad(tris, baseVert, 0, 1, 5, 4);
                AddQuad(tris, baseVert, 3, 2, 6, 7);
                AddQuad(tris, baseVert, 0, 2, 6, 4);
                AddQuad(tris, baseVert, 3, 1, 5, 7);
                AddQuad(tris, baseVert, 1, 3, 2, 0);
                AddQuad(tris, baseVert, 4, 5, 7, 6);
            }

            var mesh = new Mesh { name = "FaceWireframe" };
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
