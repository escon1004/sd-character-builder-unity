using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>
    /// Changes the build of the torso without touching the file: makes a mesh of its own from the skin or a garment.
    /// Both move by the same rule, so clothes follow the body. Joints (shoulders, ankles) are moved by CharacterCustomizer.
    /// </summary>
    public class BodyShape
    {
        /// <summary>All values: 0 = as modelled.</summary>
        public struct Settings { public float shoulders, chest, waist, hips; }

        const float Middle = 0.045f;           // depth of the spine
        static readonly Vector2 Joint = new Vector2(0.057f, 0.611f);      // upper arm

        readonly Vector3[] rest, normals;      // character space, modelled pose
        readonly int[][] triangles;
        readonly Matrix4x4 fromRest;

        public readonly Mesh mesh;

        /// <param name="toRest">From the mesh to the character standing in its modelled pose.</param>
        public BodyShape(Mesh source, Matrix4x4 toRest)
        {
            fromRest = toRest.inverse;
            rest = System.Array.ConvertAll(source.vertices, v => toRest.MultiplyPoint3x4(v));
            normals = System.Array.ConvertAll(source.normals, n => toRest.MultiplyVector(n).normalized);
            triangles = new int[source.subMeshCount][];
            for (int s = 0; s < triangles.Length; s++) triangles[s] = source.GetTriangles(s);
            mesh = Object.Instantiate(source);
            mesh.name = source.name;
        }

        /// <summary>Leaves out the skin under clothes: every triangle whose corners are all marked.</summary>
        public void Hide(bool[] covered)
        {
            for (int s = 0; s < triangles.Length; s++)
            {
                var t = triangles[s];
                var kept = new List<int>(t.Length);
                for (int i = 0; i < t.Length; i += 3)
                    if (!(covered[t[i]] && covered[t[i + 1]] && covered[t[i + 2]])) { kept.Add(t[i]); kept.Add(t[i + 1]); kept.Add(t[i + 2]); }
                mesh.SetTriangles(kept, s);
            }
        }

        /// <summary>Skin this high goes in a little so that it stays inside the shaft of a shoe when the foot turns. 0 = nothing.</summary>
        public float tuckAt;

        bool[] sunk;

        /// <summary>Skin under the basic clothes goes in a little, so that it stays under their edge when arms and legs move.</summary>
        /// <returns>True if that changes anything: call Apply then.</returns>
        public bool Sink(bool[] under)
        {
            bool same = sunk != null && System.Linq.Enumerable.SequenceEqual(sunk, under);
            sunk = under;
            return !same;
        }

        /// <summary>Clothes this high go in a little to stay behind the waistband of trousers or a skirt. 0 = nothing.</summary>
        public float waistAt;

        /// <summary>Height of the waistband the hem is tucked into, 0 = worn outside.</summary>
        public float TuckedInto { get; private set; }
        Vector3[] tuckIn;

        /// <summary>Puts the hem inside trousers or a skirt whose upper edge is this high, close to the skin. 0 = back outside. Call Apply afterwards.</summary>
        public void TuckInto(float top, BodyShape skin)
        {
            TuckedInto = top;
            tuckIn = top > 0 ? new Vector3[rest.Length] : null;
            var gone = new bool[rest.Length];
            if (top > 0)
            {
                // Only the torso counts, not the hands.
                var torso = new List<int>();
                for (int j = 0; j < skin.rest.Length; j++)
                    if (skin.rest[j].y > top - 0.064f && skin.rest[j].y < top + 0.076f && Mathf.Abs(skin.rest[j].x) < 0.17f) torso.Add(j);
                for (int i = 0; i < rest.Length; i++)
                {
                    var p = rest[i];
                    gone[i] = p.y < top - 0.02f;
                    float k = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(top + 0.002f, top + 0.032f, p.y));
                    if (k <= 0 || torso.Count == 0) continue;
                    int near = torso[0];
                    foreach (int j in torso) if ((skin.rest[j] - p).sqrMagnitude < (skin.rest[near] - p).sqrMagnitude) near = j;
                    var n = skin.normals[near];
                    tuckIn[i] = -n * (Mathf.Max(0, Vector3.Dot(p - skin.rest[near], n) - 0.003f) * k);
                }
            }
            Hide(gone);
        }

        /// <summary>Where a vertex is in the modelled pose, before any change of build.</summary>
        public Vector3 RestPoint(int i) => rest[i];

        public int VertexCount => rest.Length;

        public void Apply(Settings k)
        {
            int count = rest.Length;
            var v = new Vector3[count]; var n = new Vector3[count];
            const float e = 0.001f;
            for (int i = 0; i < count; i++)
            {
                var p = rest[i];
                if (tuckAt > 0) p -= normals[i] * (0.006f * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(tuckAt + 0.012f, tuckAt + 0.05f, p.y))));
                if (sunk != null && sunk[i]) p -= normals[i] * 0.003f;
                if (waistAt > 0) p -= normals[i] * (0.005f * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(waistAt + 0.004f, waistAt + 0.022f, p.y))));
                if (tuckIn != null) p += tuckIn[i];
                var q = Move(p, k);
                n[i] = normals[i];
                if (p.y > 0.2f && p.y < 0.70f)
                {
                    // The surface turns with the slope of the movement.
                    Vector3 x = (Move(p + new Vector3(e, 0, 0), k) - q) / e, y = (Move(p + new Vector3(0, e, 0), k) - q) / e, z = (Move(p + new Vector3(0, 0, e), k) - q) / e;
                    n[i] = Vector3.Cross(y, z) * n[i].x + Vector3.Cross(z, x) * n[i].y + Vector3.Cross(x, y) * n[i].z;
                }
                v[i] = fromRest.MultiplyPoint3x4(q);
                n[i] = fromRest.MultiplyVector(n[i].normalized).normalized;
            }
            mesh.vertices = v; mesh.normals = n;
            mesh.RecalculateBounds();
        }

        static Vector3 Move(Vector3 p, Settings k)
        {
            float side = Mathf.Abs(p.x);
            float hips = k.hips * Bump(p.y, 0.21f, 0.39f, 0.50f);
            float waist = k.waist * Bump(p.y, 0.42f, 0.505f, 0.585f) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.085f, 0.12f, side)));
            float depth = p.z - Middle;

            p.x = p.x * (1 + hips + waist) + Mathf.Sign(p.x) * k.shoulders * Mathf.SmoothStep(0, 1, side / Joint.x) * Bump(p.y, 0.49f, 0.60f, 0.72f);
            float scale = 1 + hips * 0.5f + waist * 0.4f;
            if (k.chest < 0 && depth > 0)
                scale += k.chest * Bump(p.y, 0.44f, 0.565f, 0.635f) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.06f, 0.10f, side)));
            p.z = Middle + depth * scale;
            if (k.chest > 0 && depth > 0)
            {
                float a = (side - 0.036f) / 0.032f, b = (p.y - 0.55f) / 0.034f;
                p.z += k.chest * Mathf.Exp(-a * a - b * b) * Mathf.SmoothStep(0, 1, depth / 0.05f);
            }
            return p;
        }

        // 0 at both ends, 1 at the peak, no kinks.
        static float Bump(float y, float from, float peak, float to) =>
            y < peak ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(from, peak, y)) : Mathf.SmoothStep(0, 1, Mathf.InverseLerp(to, peak, y));
    }
}
