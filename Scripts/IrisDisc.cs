using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>
    /// Makes the irises whole and lets them move. In the files they are cut off where the lids begin; here each becomes a full disc,
    /// and the materials show it only on the white of the eye. Four blend shapes move both irises along the skin of the face.
    /// </summary>
    public static class IrisDisc
    {
        /// <summary>Left and right of the character.</summary>
        public static readonly string[] Looks = { "LookLeft", "LookRight", "LookUp", "LookDown", "LookApart" };
        static readonly Vector2[] Ways = { Vector2.left, Vector2.right, Vector2.up, Vector2.down, new Vector2(0.75f, 0.35f) };      // the last one: right eye out and up, left eye out and down
        static readonly Vector2 Reach = new Vector2(0.022f, 0.017f);      // metres at the end of the sliders
        const float Height = 0.0032f;                                     // above the skin; the white of the eye lies at 0.002, the lashes higher
        const int Corners = 32;
        static readonly float[] Rings = { 0.25f, 0.5f };

        /// <summary>The eyes with whole irises, still without the shapes that move them. The caller owns the mesh.</summary>
        public static Mesh Whole(Mesh source, int iris, Matrix4x4 toRest, HeadSurface head)
        {
            var fromRest = toRest.inverse;
            int n = source.vertexCount;
            var v = source.vertices.ToList(); var no = source.normals.ToList(); var uv = source.uv.ToList(); var weights = source.boneWeights.ToList();
            var old = source.GetTriangles(iris).Distinct().ToArray();
            var rest = source.vertices.Select(p => toRest.MultiplyPoint3x4(p)).ToArray();
            var shapes = new List<(string name, Vector3[] move, Vector3[] turn)>();
            for (int s = 0; s < source.blendShapeCount; s++)
            {
                var move = new Vector3[n]; var turn = new Vector3[n];
                source.GetBlendShapeFrameVertices(s, source.GetBlendShapeFrameCount(s) - 1, move, turn, null);
                shapes.Add((source.GetBlendShapeName(s), move, turn));
            }

            // Lids and whites lie on the face and take its roundness, also when they close; their own normals show every facet.
            var toFile = toRest.transpose;
            Vector3 Round(Vector3 p) => toFile.MultiplyVector(head.Normal(p)).normalized;
            for (int i = 0; i < n; i++) no[i] = Round(rest[i]);
            foreach (var s in shapes)
                for (int i = 0; i < n; i++)
                    s.turn[i] = s.move[i] == Vector3.zero ? Vector3.zero : Round(rest[i] + toRest.MultiplyVector(s.move[i])) - no[i];

            var spots = new List<Vector2> { Vector2.zero };      // on the picture, from its middle
            foreach (float r in Rings)
                for (int k = 0; k < Corners; k++) spots.Add(new Vector2(Mathf.Cos(2 * Mathf.PI * k / Corners), Mathf.Sin(2 * Mathf.PI * k / Corners)) * r);

            var faces = new List<int>();
            var extra = shapes.Select(_ => new List<Vector3>()).ToArray();
            foreach (bool right in new[] { false, true })
            {
                var from = old.Where(i => rest[i].x > 0 == right).ToArray();
                if (from.Length == 0) continue;
                int first = v.Count;
                var lies = Fit(from, rest, source.uv);
                foreach (var p in spots)
                {
                    v.Add(fromRest.MultiplyPoint3x4(Spot(lies, p, head)));
                    no.Add(no[from[0]]); uv.Add(p + Vector2.one * 0.5f); if (weights.Count > 0) weights.Add(weights[from[0]]);
                }
                for (int s = 0; s < shapes.Count; s++)
                {
                    var move = shapes[s].move;
                    if (from.All(i => move[i] == Vector3.zero)) { extra[s].AddRange(new Vector3[spots.Count]); continue; }
                    var moved = (Vector3[])rest.Clone();
                    foreach (int i in from) moved[i] = toRest.MultiplyPoint3x4(source.vertices[i] + move[i]);
                    var there = Fit(from, moved, source.uv);
                    for (int k = 0; k < spots.Count; k++) extra[s].Add(fromRest.MultiplyPoint3x4(Spot(there, spots[k], head)) - v[first + k]);
                }
                for (int k = 0; k < Corners; k++)
                {
                    int a = first + 1 + k, b = first + 1 + (k + 1) % Corners;
                    faces.AddRange(new[] { first, a, b, a, a + Corners, b, b, a + Corners, b + Corners });
                }
            }

            var made = new Mesh { name = source.name };
            made.SetVertices(v); made.SetNormals(no); made.SetUVs(0, uv);
            if (weights.Count > 0) { made.boneWeights = weights.ToArray(); made.bindposes = source.bindposes; }      // some eyes just hang on the head
            made.subMeshCount = source.subMeshCount;
            for (int s = 0; s < source.subMeshCount; s++) made.SetTriangles(s == iris ? faces.ToArray() : source.GetTriangles(s), s, false);
            for (int s = 0; s < shapes.Count; s++)
                made.AddBlendShapeFrame(shapes[s].name, 100, shapes[s].move.Concat(extra[s]).ToArray(), shapes[s].turn.Concat(new Vector3[extra[s].Count]).ToArray(), null);
            made.RecalculateBounds();
            return made;
        }

        /// <summary>Adds the shapes that move the irises.</summary>
        public static void AddLooks(Mesh mesh, int iris, Matrix4x4 toRest, HeadSurface head)
        {
            var fromRest = toRest.inverse;
            var v = mesh.vertices;
            var points = mesh.GetTriangles(iris).Distinct().ToArray();
            for (int s = 0; s < Looks.Length; s++)
            {
                var move = new Vector3[v.Length];
                foreach (int i in points)
                {
                    var at = toRest.MultiplyPoint3x4(v[i]);
                    var way = s == 4 && at.x < 0 ? -Ways[s] : Ways[s];
                    move[i] = fromRest.MultiplyPoint3x4(head.Roll(head.Unroll(at) + (Vector3)(way * Reach))) - v[i];
                }
                mesh.AddBlendShapeFrame(Looks[s], 100, move, null, null);
            }
        }

        /// <summary>Shows a look: x -1 to 1 = to the right or left of the character, y -1 to 1 = down or up.</summary>
        public static void Look(SkinnedMeshRenderer r, Vector2 to, float apart = -1)
        {
            var mesh = r.sharedMesh;
            for (int s = 0; s < Looks.Length; s++)
            {
                if (s == 4 && apart < 0) continue;      // stays as it is
                int i = mesh.GetBlendShapeIndex(Looks[s]);
                if (i >= 0) r.SetBlendShapeWeight(i, 100 * Mathf.Clamp01(s == 0 ? to.x : s == 1 ? -to.x : s == 2 ? to.y : s == 3 ? -to.y : apart));
            }
        }

        // The picture lies evenly on the eye: place = middle + u * across + v * down, by least squares.
        static Vector2[] Fit(int[] from, Vector3[] points, Vector2[] uv)
        {
            var m = Matrix4x4.zero; m.m33 = 1;
            Vector4 sx = Vector4.zero, sy = Vector4.zero;
            foreach (int i in from)
            {
                var q = new Vector4(1, uv[i].x - 0.5f, uv[i].y - 0.5f, 0);
                for (int r = 0; r < 3; r++) for (int c = 0; c < 3; c++) m[r, c] += q[r] * q[c];
                sx += q * points[i].x; sy += q * points[i].y;
            }
            var inverse = m.inverse;
            Vector4 x = inverse * sx, y = inverse * sy;
            return new[] { new Vector2(x.x, y.x), new Vector2(x.y, y.y), new Vector2(x.z, y.z) };
        }

        static Vector3 Spot(Vector2[] lies, Vector2 p, HeadSurface head)
        {
            var q = lies[0] + lies[1] * p.x + lies[2] * p.y;
            return head.Above(q.x, q.y, Height);
        }
    }
}
