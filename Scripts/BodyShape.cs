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
        public struct Settings { public float shoulders, chest, waist, hips, muscle; }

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

        /// <summary>Lays the picture with the shade of the muscles over the skin: front in its left half, back in the right one.</summary>
        public void MapMuscles()
        {
            var uv = new Vector2[rest.Length];
            for (int i = 0; i < uv.Length; i++)
            {
                // Left and right share one half of the picture, so faces between front and back only cross its white middle.
                float across = Mathf.Min(Mathf.Abs(rest[i].x) / 0.86f, 0.49f) * 0.5f;
                uv[i] = new Vector2(rest[i].z >= Middle ? 0.25f + across : 0.75f - across, Mathf.Clamp((rest[i].y - 0.35f) / 0.36f, 0.01f, 0.99f));
            }
            mesh.uv = uv;
        }

        // Where worn-out clothes tear: middle, half size, side (0 front, 1 back, 2 top of the arms). The same list is in SDWorn.hlsl.
        static readonly (float x, float y, float w, float h, int side)[] Tears =
        {
            (0.058f, 0.235f, 0.034f, 0.022f, 0), (-0.064f, 0.318f, 0.028f, 0.013f, 0), (-0.056f, 0.165f, 0.030f, 0.016f, 0), (0.066f, 0.130f, 0.020f, 0.010f, 0),
            (0.062f, 0.500f, 0.034f, 0.016f, 0), (-0.105f, 0.030f, 0.030f, 0.018f, 2), (0.185f, 0.030f, 0.032f, 0.015f, 2), (-0.215f, 0.030f, 0.026f, 0.013f, 2),
            (-0.045f, 0.565f, 0.036f, 0.014f, 1), (0.060f, 0.285f, 0.030f, 0.014f, 1), (-0.060f, 0.200f, 0.028f, 0.015f, 1), (0.040f, 0.490f, 0.026f, 0.011f, 1),
            (-0.160f, 0.600f, 0.026f, 0.012f, 1),
        };
        const float Sleeve = 0.105f, Frayed = 0.055f;
        static bool OnArm(Vector3 p) => Mathf.Abs(p.x) > Sleeve && p.y > 0.52f;

        /// <summary>Ends of a garment in the modelled pose: how low it reaches, and how far out its sleeves (0 = none).</summary>
        public (float low, float sleeve) Ends()
        {
            float low = float.MaxValue, sleeve = 0;
            foreach (var p in rest)
                if (OnArm(p)) sleeve = Mathf.Max(sleeve, Mathf.Abs(p.x)); else low = Mathf.Min(low, p.y);
            return (low, sleeve < Sleeve + 0.02f ? 0 : sleeve);
        }

        /// <summary>Writes into the mesh where the cloth lies on the body, for SDWorn.hlsl. Without tears it only gets dirty.</summary>
        public void MarkCloth(bool tears)
        {
            var (low, sleeve) = Ends();
            var at = new List<Vector4>(rest.Length);
            foreach (var p in rest) at.Add(new Vector4(p.x, p.y, p.z, !tears ? 10 : !OnArm(p) ? p.y - low : sleeve > 0 ? sleeve - Mathf.Abs(p.x) : 1));
            mesh.SetUVs(3, at);
        }

        /// <summary>True where a hole or frayed hem of worn-out clothes may show this place of the skin.</summary>
        public static bool Bared(Vector3 p, (float low, float sleeve) ends)
        {
            const float more = 0.022f;
            if (OnArm(p) ? ends.sleeve > 0 && Mathf.Abs(p.x) > ends.sleeve - Frayed : p.y < ends.low + Frayed + 0.01f) return true;
            foreach (var t in Tears)
            {
                if (t.side == 0 ? p.z < Middle - 0.01f || OnArm(p) : t.side == 1 ? p.z > Middle + 0.01f : p.y < 0.59f) continue;
                if (Mathf.Abs(p.x - t.x) < t.w + more && Mathf.Abs((t.side == 2 ? p.z : p.y) - t.y) < t.h + t.w * 0.5f + more) return true;
            }
            return false;
        }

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

        /// <summary>Shoes under trousers: what is above the hem goes towards the middle of the leg, so that no face crossing the hem sticks out. Call Apply afterwards.</summary>
        public void PullIn(bool[] inside, float by)
        {
            tuckIn = null;
            foreach (int side in new[] { -1, 1 })
            {
                var own = new List<int>();
                for (int i = 0; i < rest.Length; i++) if (inside[i] && rest[i].x * side > 0) own.Add(i);
                if (own.Count == 0) continue;
                var box = new Bounds(rest[own[0]], Vector3.zero);
                foreach (int i in own) box.Encapsulate(rest[i]);
                tuckIn ??= new Vector3[rest.Length];
                foreach (int i in own) tuckIn[i] = Vector3.ClampMagnitude(new Vector3(box.center.x - rest[i].x, 0, box.center.z - rest[i].z), by);
            }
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
                if (sunk != null && sunk[i]) p -= normals[i] * (0.003f + 0.005f * k.muscle);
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
            if (k.muscle > 0) Muscles(ref p, k.muscle, side, depth);
            return p;
        }

        // By nroc0407 for the Godot version.
        static void Muscles(ref Vector3 p, float k, float side, float depth)
        {
            float outward = Mathf.Sign(p.x);
            float front = Step(0.015f, 0.045f, depth), back = Step(-0.010f, -0.040f, depth);
            // Flat, square chest with a cleft in the middle.
            float chestHeight = Step(0.540f, 0.556f, p.y) * (1 - Step(0.605f, 0.625f, p.y));
            float chest = Step(0.007f, 0.018f, side) * (1 - Step(0.078f, 0.106f, side)) * chestHeight;
            p.z += k * front * (0.014f * chest - 0.004f * (1 - Step(0.002f, 0.014f, side)) * chestHeight);
            // Belly: three rows of two, with a line down the middle.
            float rows = 0;
            for (int i = 0; i < 3; i++) { float d = (p.y - (0.525f - 0.026f * i)) / 0.011f; rows += Mathf.Exp(-d * d); }
            float belly = Step(0.005f, 0.015f, side) * (1 - Step(0.036f, 0.052f, side)) * rows;
            float line = (1 - Step(0.002f, 0.010f, side)) * Step(0.455f, 0.470f, p.y) * (1 - Step(0.530f, 0.545f, p.y));
            p.z += k * front * (0.0075f * belly - 0.0035f * line);
            // Slope from the neck to the shoulders, and a thicker neck.
            p.y += k * 0.013f * Step(0.018f, 0.042f, side) * (1 - Step(0.095f, 0.135f, side)) * Bump(p.y, 0.598f, 0.630f, 0.665f);
            float neck = Step(0, 0.02f, side) * (1 - Step(0.025f, 0.048f, side)) * Step(0.622f, 0.642f, p.y) * (1 - Step(0.675f, 0.695f, p.y));
            p.x += outward * k * 0.007f * neck;
            // Wide upper back.
            float wide = Step(0.052f, 0.088f, side) * (1 - Step(0.118f, 0.145f, side)) * Bump(p.y, 0.505f, 0.568f, 0.618f);
            p.x += outward * k * 0.013f * wide;
            p.z -= k * back * 0.011f * wide;
            // Shoulder, upper arm and forearm grow around their middle.
            if (side <= 0.105f || side >= 0.320f || p.y <= 0.545f || p.y >= 0.665f) return;
            var around = new Vector2(p.y - 0.602f, p.z - 0.032f).normalized;
            float shoulder = Bump(side, 0.105f, 0.155f, 0.215f);
            float grow = k * (0.014f * shoulder + 0.010f * Bump(side, 0.165f, 0.218f, 0.275f) + 0.005f * Bump(side, 0.245f, 0.278f, 0.315f));
            p.y += around.x * grow + k * 0.004f * shoulder;
            p.z += around.y * grow;
        }

        // Also falls when from is above to.
        static float Step(float from, float to, float x) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(from, to, x));

        // 0 at both ends, 1 at the peak, no kinks.
        static float Bump(float y, float from, float peak, float to) =>
            y < peak ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(from, peak, y)) : Mathf.SmoothStep(0, 1, Mathf.InverseLerp(to, peak, y));
    }
}
