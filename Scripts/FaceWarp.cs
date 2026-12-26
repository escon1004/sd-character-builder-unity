using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>The front of the head as a radius for every direction and height, in the character's rest space.</summary>
    public class HeadSurface
    {
        const int Columns = 160, Rows = 120;
        const float MaxAngle = 1.9f;
        readonly float[] radius = new float[Columns * Rows];
        readonly float bottom, top;
        public readonly float centerZ, scale;

        public HeadSurface(Mesh mesh, Matrix4x4 toRest)
        {
            var v = mesh.vertices;
            var b = new Bounds(toRest.MultiplyPoint3x4(v[0]), Vector3.zero);
            for (int i = 0; i < v.Length; i++) { v[i] = toRest.MultiplyPoint3x4(v[i]); b.Encapsulate(v[i]); }
            bottom = b.min.y; top = b.max.y; centerZ = b.center.z; scale = b.extents.x;

            for (int i = 0; i < v.Length; i++)
            {
                float x = v[i].x, z = v[i].z - centerZ;
                v[i] = new Vector3(Column(Mathf.Atan2(x, z)), Row(v[i].y), Mathf.Sqrt(x * x + z * z));
            }
            var t = mesh.triangles;
            for (int i = 0; i < t.Length; i += 3) Fill(v[t[i]], v[t[i + 1]], v[t[i + 2]]);
            // Cells no triangle reached (the poles) take the value next to them, towards the middle.
            for (int r = Rows / 2; r < Rows; r++) for (int c = 0; c < Columns; c++) if (radius[r * Columns + c] == 0) radius[r * Columns + c] = radius[(r - 1) * Columns + c];
            for (int r = Rows / 2; r >= 0; r--) for (int c = 0; c < Columns; c++) if (radius[r * Columns + c] == 0) radius[r * Columns + c] = radius[(r + 1) * Columns + c];
        }

        static float Column(float angle) => (angle / MaxAngle * 0.5f + 0.5f) * (Columns - 1);
        float Row(float y) => (y - bottom) / (top - bottom) * (Rows - 1);

        void Fill(Vector3 a, Vector3 b, Vector3 c)
        {
            float area = (b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y);
            float x0 = Mathf.Min(a.x, b.x, c.x), x1 = Mathf.Max(a.x, b.x, c.x);
            if (Mathf.Abs(area) < 1e-6f || x1 - x0 > Columns * 0.5f) return;      // edge-on, or wraps round the back
            for (int y = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.y, b.y, c.y))); y <= Mathf.Min(Rows - 1, Mathf.FloorToInt(Mathf.Max(a.y, b.y, c.y))); y++)
                for (int x = Mathf.Max(0, Mathf.CeilToInt(x0)); x <= Mathf.Min(Columns - 1, Mathf.FloorToInt(x1)); x++)
                {
                    float u = ((x - a.x) * (c.y - a.y) - (c.x - a.x) * (y - a.y)) / area;
                    float w = ((b.x - a.x) * (y - a.y) - (x - a.x) * (b.y - a.y)) / area;
                    if (u < -1e-3f || w < -1e-3f || u + w > 1.001f) continue;
                    int i = y * Columns + x;
                    radius[i] = Mathf.Max(radius[i], a.z + u * (b.z - a.z) + w * (c.z - a.z));
                }
        }

        float Radius(float angle, float y)
        {
            float c = Mathf.Clamp(Column(angle), 0, Columns - 1.001f), r = Mathf.Clamp(Row(y), 0, Rows - 1.001f);
            int ci = (int)c, ri = (int)r, i = ri * Columns + ci;
            c -= ci; r -= ri;
            return Mathf.Lerp(Mathf.Lerp(radius[i], radius[i + 1], c), Mathf.Lerp(radius[i + Columns], radius[i + Columns + 1], c), r);
        }

        /// <summary>x = distance round the face, y = height, z = distance above the skin.</summary>
        public Vector3 Unroll(Vector3 p)
        {
            float x = p.x, z = p.z - centerZ, angle = Mathf.Atan2(x, z);
            return new Vector3(angle * scale, p.y, Mathf.Sqrt(x * x + z * z) - Radius(angle, p.y));
        }

        public Vector3 Roll(Vector3 q)
        {
            float angle = q.x / scale, r = Radius(angle, q.y) + q.z;
            return new Vector3(Mathf.Sin(angle) * r, q.y, Mathf.Cos(angle) * r + centerZ);
        }

        /// <summary>Which way the skin faces near a point, without its small dents.</summary>
        public Vector3 Normal(Vector3 p)
        {
            const float Step = 0.035f;
            var q = Unroll(p);
            var across = Roll(q + Vector3.right * Step) - Roll(q - Vector3.right * Step);
            var up = Roll(q + Vector3.up * Step) - Roll(q - Vector3.up * Step);
            return Vector3.Cross(across, up).normalized;
        }

        /// <summary>The point of the face at this width and height, lifted above the skin.</summary>
        public Vector3 Above(float x, float y, float height)
        {
            float z = scale;
            for (int i = 0; i < 5; i++)
            {
                float r = Radius(Mathf.Atan2(x, z), y) + height;
                z = Mathf.Sqrt(Mathf.Max(0, r * r - x * x));
            }
            return new Vector3(x, y, z + centerZ);
        }
    }

    /// <summary>
    /// Moves, turns and resizes the left and right half of a face part along the skin.
    /// Expressions are carried along, so they keep working on the changed shape.
    /// </summary>
    public class FaceWarp
    {
        /// <summary>Metres, degrees and factors. Angle and lid lift the outer end, spacing moves outwards. Lid tilts only the upper lash line.</summary>
        public struct Settings { public float up, spacing, angle, lid, length, thickness, arch; }

        class Side { public Vector2 center; public float slope, half, halfHeight; public float[] curve, lidLine; public float sign; }
        const int LidSteps = 32;

        readonly Mesh source;
        readonly HeadSurface head;
        readonly Matrix4x4 toRest, fromRest;
        readonly bool line;
        readonly int whole;               // submesh of a whole iris, see IrisDisc; -1 = it is cut off at the lids
        readonly Vector3[] flat;
        readonly bool[] right, iris, white;
        readonly Side[] sides;
        readonly List<Vector3[]> shapes = new List<Vector3[]>();

        /// <param name="line">True for eyebrows: thickness and arch then follow the middle line of the stroke.</param>
        /// <param name="irisMesh">Submesh of the iris, -1 = none. It stays round when the upper lash line tilts.</param>
        /// <param name="whiteMesh">Submesh of the eye white, whose upper edge is the lid.</param>
        /// <param name="wholeIris">The irises are full discs that show only on the white; they get the shapes that move them.</param>
        public FaceWarp(Mesh source, Matrix4x4 toRest, HeadSurface head, bool line, int irisMesh = -1, int whiteMesh = -1, bool wholeIris = false)
        {
            whole = wholeIris ? irisMesh : -1;
            this.source = source; this.head = head; this.toRest = toRest; this.line = line;
            fromRest = toRest.inverse;
            var v = source.vertices;
            int n = v.Length;
            flat = new Vector3[n]; right = new bool[n];
            for (int i = 0; i < n; i++) { flat[i] = head.Unroll(toRest.MultiplyPoint3x4(v[i])); right[i] = flat[i].x > 0; }
            iris = new bool[n]; white = new bool[n];
            if (irisMesh >= 0 && whiteMesh >= 0)
            {
                foreach (int i in source.GetTriangles(irisMesh)) iris[i] = true;
                foreach (int i in source.GetTriangles(whiteMesh)) white[i] = true;
            }
            sides = new[] { Measure(false), Measure(true) };
            var dn = new Vector3[n]; var dt = new Vector3[n];
            for (int s = 0; s < source.blendShapeCount; s++)
            {
                var d = new Vector3[n];
                source.GetBlendShapeFrameVertices(s, source.GetBlendShapeFrameCount(s) - 1, d, dn, dt);
                for (int i = 0; i < n; i++) d[i] = d[i] == Vector3.zero ? flat[i] : head.Unroll(toRest.MultiplyPoint3x4(v[i] + d[i]));
                shapes.Add(d);
            }
        }

        Side Measure(bool isRight)
        {
            Vector2 min = Vector2.one * 9, max = -min;
            for (int i = 0; i < flat.Length; i++)
                if (right[i] == isRight && !iris[i]) { min = Vector2.Min(min, flat[i]); max = Vector2.Max(max, flat[i]); }
            var s = new Side { center = (min + max) / 2, half = Mathf.Max(1e-4f, (max.x - min.x) / 2), halfHeight = Mathf.Max(1e-4f, (max.y - min.y) / 2), sign = isRight ? 1 : -1, curve = new float[4] };
            if (line) s.curve = FitCubic(s, isRight);
            s.slope = s.curve[1];
            s.lidLine = LidLine(s, isRight);
            return s;
        }

        // Height of the upper edge of the eye white at even steps from one corner to the other:
        // the upper hull of its points, so a coarse mesh gives a smooth line too.
        float[] LidLine(Side s, bool isRight)
        {
            var points = new List<Vector2>();
            for (int i = 0; i < flat.Length; i++)
                if (white[i] && right[i] == isRight) points.Add((Vector2)flat[i] - s.center);
            if (points.Count < 2) return null;
            points.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
            var hull = new List<Vector2>();
            foreach (var p in points)
            {
                while (hull.Count > 1 && Turn(hull[hull.Count - 2], hull[hull.Count - 1], p) >= 0) hull.RemoveAt(hull.Count - 1);
                hull.Add(p);
            }
            var top = new float[LidSteps];
            for (int k = 0, h = 0; k < LidSteps; k++)
            {
                float x = (k / (LidSteps - 1f) * 2 - 1) * s.half;
                while (h < hull.Count - 2 && hull[h + 1].x < x) h++;
                top[k] = Mathf.Lerp(hull[h].y, hull[h + 1].y, Mathf.InverseLerp(hull[h].x, hull[h + 1].x, x));
            }
            return top;
        }

        static float Turn(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

        // The lid comes down over the iris; where it goes up, only an iris edge cut by the lid follows it.
        static float IrisHeight(float x, float y, Side s, Settings k)
        {
            float at = Mathf.Clamp((x / s.half * 0.5f + 0.5f) * (LidSteps - 1), 0, LidSteps - 1.001f);
            float lid = Mathf.Lerp(s.lidLine[(int)at], s.lidLine[(int)at + 1], at - (int)at) * k.thickness;
            float shift = s.sign * x * k.lid;
            y *= k.thickness;
            if (shift <= 0) return Mathf.Min(y, lid + shift);
            return y + shift * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(lid - 0.007f, lid - 0.001f, y));
        }

        // Least squares: height = c0 + c1 t + c2 t² + c3 t³, t from -1 to 1 along the stroke.
        float[] FitCubic(Side s, bool isRight)
        {
            var a = new double[4, 5];
            for (int i = 0; i < flat.Length; i++)
            {
                if (right[i] != isRight) continue;
                double t = (flat[i].x - s.center.x) / s.half, h = flat[i].y - s.center.y;
                var p = new[] { 1, t, t * t, t * t * t };
                for (int r = 0; r < 4; r++) { for (int c = 0; c < 4; c++) a[r, c] += p[r] * p[c]; a[r, 4] += p[r] * h; }
            }
            for (int r = 0; r < 4; r++) a[r, r] += 1e-9;
            for (int k = 0; k < 4; k++)
                for (int r = 0; r < 4; r++)
                {
                    if (r == k) continue;
                    double f = a[r, k] / a[k, k];
                    for (int c = k; c < 5; c++) a[r, c] -= f * a[k, c];
                }
            var x = new float[4];
            for (int r = 0; r < 4; r++) x[r] = (float)(a[r, 4] / a[r, r]);
            return x;
        }

        Vector3 Move(Vector3 q, Side s, Settings k, float sin, float cos, bool round)
        {
            float x = q.x - s.center.x, y = q.y - s.center.y;
            if (line)
            {
                float t = Mathf.Clamp(x / s.half, -1.2f, 1.2f);
                float straight = s.curve[0] + s.slope * t, bend = (s.curve[2] + s.curve[3] * t) * t * t;
                y = straight + bend * k.arch + (y - straight - bend) * k.thickness;
            }
            else if (round && whole >= 0) y *= k.thickness;      // the white cuts it off
            else if (round && k.lid != 0 && s.lidLine != null) y = IrisHeight(x, y, s, k);
            else
            {
                // The lower lid stays, the upper lash line tilts fully; white and iris in between follow, so no gap opens.
                float w = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-0.9f, 0.35f, y / s.halfHeight));
                y = y * k.thickness + s.sign * x * k.lid * w;
            }
            x *= k.length;
            return new Vector3(s.center.x + s.sign * k.spacing + x * cos - s.sign * y * sin,
                               s.center.y + k.up + s.sign * x * sin + y * cos, q.z);
        }

        /// <summary>A new mesh; the caller owns it.</summary>
        public Mesh Create(Settings k)
        {
            float sin = Mathf.Sin(k.angle * Mathf.Deg2Rad), cos = Mathf.Cos(k.angle * Mathf.Deg2Rad);
            int n = flat.Length;
            var v = new Vector3[n];
            for (int i = 0; i < n; i++) v[i] = fromRest.MultiplyPoint3x4(head.Roll(Move(flat[i], sides[right[i] ? 1 : 0], k, sin, cos, iris[i])));
            var m = Object.Instantiate(source);
            m.name = source.name;
            m.vertices = v;
            m.ClearBlendShapes();
            for (int s = 0; s < shapes.Count; s++)
            {
                // A closed eye is a single line; it keeps its modelled angle.
                string shape = source.GetBlendShapeName(s);
                var e = k;
                if (shape.EndsWith("Blink") || shape.EndsWith("><")) e.lid = 0;
                var d = new Vector3[n];
                for (int i = 0; i < n; i++)
                    if (e.lid != k.lid || shapes[s][i] != flat[i]) d[i] = fromRest.MultiplyPoint3x4(head.Roll(Move(shapes[s][i], sides[right[i] ? 1 : 0], e, sin, cos, iris[i]))) - v[i];
                m.AddBlendShapeFrame(shape, 100, d, null, null);
            }
            if (whole >= 0) IrisDisc.AddLooks(m, whole, toRest, head);
            m.RecalculateBounds();
            return m;
        }
    }
}
