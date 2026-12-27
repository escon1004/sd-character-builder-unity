using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>Puts hair under a hat: what lies above the hat's edge goes, the rest is drawn in so that it comes out from under the rim.</summary>
    public static class HatFit
    {
        const float Room = 0.003f;      // between the hair and the inside of the hat
        const float Lip = 0.008f;       // the hat reaches this far down below its edge plane
        const float Fall = 0.045f;      // this much further down the hair is back in its own shape ...
        const float Reach = 1.2f;       // ... or, if it sticks out further than that, this many times as far down as out
        const float Lean = 0.5f;        // inside, above the edge, the hair is drawn in further by this much of its height: hats get narrower
        const float Slack = 0.0015f;    // an edge that would have to bend more than this is halved ...
        const float Shortest = 0.006f;  // ... unless it is this short

        /// <summary>Distance from the middle of the hat to the inside of its rim, all the way round.</summary>
        /// <param name="pose">From the mesh to the character in its modelled pose, where plane and middle are given.</param>
        public static float[] Rim(Mesh hat, Matrix4x4 pose, Vector4 plane, Vector3 middle)
        {
            var frame = new Frame(plane, middle);
            var rim = new float[72];
            for (int i = 0; i < rim.Length; i++) rim[i] = float.MaxValue;
            var points = hat.vertices;
            for (int i = 0; i < points.Length; i++) points[i] = pose.MultiplyPoint3x4(points[i]);
            var faces = hat.triangles;
            for (int step = 0; step < 3; step++)
            {
                float level = 0.001f + 0.004f * step;
                for (int i = 0; i < faces.Length; i += 3)
                {
                    // where the face crosses this level
                    Vector3 from = default, to = default;
                    int hits = 0;
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 a = points[faces[i + k]], b = points[faces[i + (k + 1) % 3]];
                        float ha = frame.Height(a) - level, hb = frame.Height(b) - level;
                        if (ha > 0 == hb > 0) continue;
                        from = to;
                        to = Vector3.Lerp(a, b, ha / (ha - hb));
                        hits++;
                    }
                    if (hits != 2) continue;
                    for (int k = 0; k <= 40; k++)
                    {
                        var p = frame.Flat(Vector3.Lerp(from, to, k / 40f));
                        int d = Mathf.Min(rim.Length - 1, (int)(frame.Turn(p) * rim.Length));
                        rim[d] = Mathf.Min(rim[d], p.magnitude);
                    }
                }
            }
            return rim;
        }

        /// <summary>How far the hat reaches below its edge plane, all the way round (for hats that come down over the ears), or above it (for hats that are open at the top).</summary>
        /// <param name="rim">From Rim. Only what lies this far out counts, because straps and buckles hang down further inside.</param>
        public static float[] Lips(Mesh hat, float[] rim, Matrix4x4 pose, Vector4 plane, Vector3 middle, bool above = false)
        {
            var frame = new Frame(plane, middle);
            var lips = new float[72];
            for (int i = 0; i < lips.Length; i++) lips[i] = Lip;
            var points = hat.vertices;
            for (int i = 0; i < points.Length; i++) points[i] = pose.MultiplyPoint3x4(points[i]);
            var faces = hat.triangles;
            for (int i = 0; i < faces.Length; i++)
            {
                Vector3 a = points[faces[i]], b = points[faces[i % 3 == 2 ? i - 2 : i + 1]];
                for (int k = 0; k <= 40; k++)
                {
                    var p = Vector3.Lerp(a, b, k / 40f);
                    var flat = frame.Flat(p);
                    int d = Mathf.Min(lips.Length - 1, (int)(frame.Turn(flat) * lips.Length));
                    if (flat.magnitude >= rim[d] * 0.98f) lips[d] = Mathf.Max(lips[d], Room + (above ? frame.Height(p) : -frame.Height(p)));
                }
            }
            return lips;
        }

        /// <summary>A copy of a hair mesh for wearing under the hat, sliders included.</summary>
        /// <param name="tops">Only for hats that are open at the top, such as a crown or a strap: hair above the edge stays, and beyond the top of the hat it is back in its own shape too.</param>
        public static Mesh Tuck(Mesh hair, Matrix4x4 pose, Vector4 plane, Vector3 middle, float[] rim, float[] lips = null, float[] tops = null)
        {
            var cut = new Cut { frame = new Frame(plane, middle), rim = rim, lips = lips, tops = tops, at = new List<Vector3>(hair.vertices) };
            int old = cut.at.Count;
            for (int i = 0; i < old; i++)
            {
                cut.at[i] = pose.MultiplyPoint3x4(cut.at[i]);
                cut.way.Add(cut.Way(cut.at[i]));
            }
            var parts = new List<int>[hair.subMeshCount];
            for (int part = 0; part < parts.Length; part++) parts[part] = cut.Faces(hair.GetTriangles(part));

            var own = new float[cut.at.Count];
            for (int i = 0; i < own.Length; i++) own[i] = cut.Own(cut.at[i], cut.Beyond(cut.at[i]));
            var back = pose.inverse;
            var points = cut.Filled(hair.vertices, (a, b) => (a + b) / 2);
            for (int i = 0; i < points.Length; i++)
                if (cut.way[i] != Vector3.zero) points[i] = back.MultiplyPoint3x4(cut.at[i] + cut.way[i]);

            var made = new Mesh { name = hair.name, indexFormat = points.Length > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : hair.indexFormat };
            made.vertices = points;
            if (hair.normals.Length == old) made.normals = cut.Filled(hair.normals, (a, b) => (a + b).normalized);
            if (hair.tangents.Length == old) made.tangents = cut.Filled(hair.tangents, (a, b) => (a + b) / 2);
            if (hair.uv.Length == old) made.uv = cut.Filled(hair.uv, (a, b) => (a + b) / 2);
            if (hair.colors32.Length == old) made.colors32 = cut.Filled(hair.colors32, (a, b) => Color32.Lerp(a, b, 0.5f));
            if (hair.boneWeights.Length == old) made.boneWeights = cut.Filled(hair.boneWeights, Mix);
            made.bindposes = hair.bindposes;
            made.subMeshCount = parts.Length;
            for (int part = 0; part < parts.Length; part++) made.SetTriangles(parts[part], part, false);
            Vector3[] dv = new Vector3[old], dn = new Vector3[old], dt = new Vector3[old];
            for (int shape = 0; shape < hair.blendShapeCount; shape++)
                for (int k = 0; k < hair.GetBlendShapeFrameCount(shape); k++)
                {
                    hair.GetBlendShapeFrameVertices(shape, k, dv, dn, dt);
                    made.AddBlendShapeFrame(hair.GetBlendShapeName(shape), hair.GetBlendShapeFrameWeight(shape, k), cut.Held(dv, own), cut.Held(dn, own), cut.Held(dt, own));
                }
            made.bounds = hair.bounds;
            return made;
        }

        // The points of a hair mesh, how each one moves, and the new points where the hair has to bend.
        class Cut
        {
            public Frame frame;
            public float[] rim, lips, tops;
            public List<Vector3> at;                                    // where the points are
            public readonly List<Vector3> way = new List<Vector3>();    // how far each one moves
            readonly List<Vector2Int> halves = new List<Vector2Int>();  // the two points that every new point lies between
            readonly List<bool> straight = new List<bool>();            // a new point that stays on the line between those two
            readonly Dictionary<Vector2Int, int> between = new Dictionary<Vector2Int, int>();
            readonly HashSet<Vector2Int> taut = new HashSet<Vector2Int>();  // parts of an edge that does not bend

            // How far a point sticks out beyond the inside of the hat.
            public float Beyond(Vector3 p)
            {
                var flat = frame.Flat(p);
                float most = Around(rim, flat);
                return flat.magnitude + Room + (tops == null ? Lean * Mathf.Max(0, frame.Height(p)) : 0) - most;
            }

            float Around(float[] all, Vector3 flat)
            {
                float turn = frame.Turn(flat) * all.Length - 0.5f;
                int d = Mathf.FloorToInt(turn);
                return Mathf.Lerp(all[(d + all.Length) % all.Length], all[(d + 1) % all.Length], turn - d);
            }

            // How much of its own shape and of its sliders the hair keeps: nothing at the rim, everything further down.
            public float Own(Vector3 p, float beyond)
            {
                float away = -frame.Height(p);
                var held = lips;
                if (tops != null && away < 0) { away = -away; held = tops; }
                return Mathf.SmoothStep(0, 1, (away - (held == null ? Lip : Around(held, frame.Flat(p)))) / Mathf.Max(Fall, beyond * Reach));
            }

            // How a point beyond the rim comes in: all the way at the rim and less and less below it.
            public Vector3 Way(Vector3 p)
            {
                float beyond = Beyond(p);
                if (beyond <= 0) return Vector3.zero;
                var flat = frame.Flat(p);
                return flat * (beyond * (Own(p, beyond) - 1) / flat.magnitude);
            }

            static Vector2Int Edge(int a, int b) => new Vector2Int(Mathf.Min(a, b), Mathf.Max(a, b));

            bool Bends(int a, int b)
            {
                if (Vector3.Distance(at[a], at[b]) < Shortest || taut.Contains(Edge(a, b))) return false;
                for (float t = 0.25f; t < 0.8f; t += 0.25f)
                    if ((Way(Vector3.Lerp(at[a], at[b], t)) - Vector3.Lerp(way[a], way[b], t)).sqrMagnitude > Slack * Slack) return true;
                return false;
            }

            int Halfway(int a, int b)
            {
                var edge = Edge(a, b);
                if (between.TryGetValue(edge, out int m)) return m;
                bool bends = Bends(a, b);
                between[edge] = m = at.Count;
                at.Add((at[a] + at[b]) / 2);
                way.Add(bends ? Way(at[m]) : (way[a] + way[b]) / 2);
                halves.Add(edge);
                straight.Add(!bends);
                if (!bends) { taut.Add(Edge(a, m)); taut.Add(Edge(m, b)); }
                return m;
            }

            /// <summary>The faces that stay, halved along their longest edge as long as one of their edges has to bend.</summary>
            public List<int> Faces(int[] all)
            {
                var kept = new List<int>(all.Length);
                var todo = new Stack<Vector3Int>();
                int left = all.Length * 2 + 3000;     // the longest edge gets shorter with every step, so this is never used up; it only makes sure
                for (int i = all.Length - 3; i >= 0; i -= 3) todo.Push(new Vector3Int(all[i], all[i + 1], all[i + 2]));
                while (todo.Count > 0)
                {
                    var f = todo.Pop();
                    if (tops == null && frame.Height(at[f.x]) > 0 && frame.Height(at[f.y]) > 0 && frame.Height(at[f.z]) > 0) continue;
                    if (left > 0 && (Bends(f.x, f.y) || Bends(f.y, f.z) || Bends(f.z, f.x)))
                    {
                        left--;
                        float xy = Vector3.Distance(at[f.x], at[f.y]), yz = Vector3.Distance(at[f.y], at[f.z]), zx = Vector3.Distance(at[f.z], at[f.x]);
                        if (yz >= xy && yz >= zx) f = new Vector3Int(f.y, f.z, f.x);
                        else if (zx >= xy) f = new Vector3Int(f.z, f.x, f.y);
                        int m = Halfway(f.x, f.y);
                        todo.Push(new Vector3Int(m, f.y, f.z));
                        todo.Push(new Vector3Int(f.x, m, f.z));
                    }
                    else { kept.Add(f.x); kept.Add(f.y); kept.Add(f.z); }
                }
                return kept;
            }

            /// <summary>The values of the old points, followed by those of the new ones.</summary>
            public T[] Filled<T>(T[] old, System.Func<T, T, T> mix)
            {
                var all = new T[old.Length + halves.Count];
                old.CopyTo(all, 0);
                for (int i = 0; i < halves.Count; i++) all[old.Length + i] = mix(all[halves[i].x], all[halves[i].y]);
                return all;
            }

            /// <summary>What a slider still moves: nothing where the hat holds the hair.</summary>
            public Vector3[] Held(Vector3[] moves, float[] own)
            {
                var all = Filled(moves, (a, b) => (a + b) / 2);
                for (int i = 0; i < all.Length; i++)
                {
                    int n = i - moves.Length;
                    all[i] = n >= 0 && straight[n] ? (all[halves[n].x] + all[halves[n].y]) / 2 : all[i] * own[i];
                }
                return all;
            }
        }

        static BoneWeight Mix(BoneWeight a, BoneWeight b)
        {
            var sum = new Dictionary<int, float>();
            void Add(int bone, float w) { if (w > 0) sum[bone] = (sum.TryGetValue(bone, out float had) ? had : 0) + w / 2; }
            Add(a.boneIndex0, a.weight0); Add(a.boneIndex1, a.weight1); Add(a.boneIndex2, a.weight2); Add(a.boneIndex3, a.weight3);
            Add(b.boneIndex0, b.weight0); Add(b.boneIndex1, b.weight1); Add(b.boneIndex2, b.weight2); Add(b.boneIndex3, b.weight3);
            var most = new List<KeyValuePair<int, float>>(sum);
            most.Sort((x, y) => y.Value.CompareTo(x.Value));
            while (most.Count < 4) most.Add(new KeyValuePair<int, float>(0, 0));
            float all = most[0].Value + most[1].Value + most[2].Value + most[3].Value;
            if (all <= 0) return a;
            return new BoneWeight
            {
                boneIndex0 = most[0].Key, weight0 = most[0].Value / all, boneIndex1 = most[1].Key, weight1 = most[1].Value / all,
                boneIndex2 = most[2].Key, weight2 = most[2].Value / all, boneIndex3 = most[3].Key, weight3 = most[3].Value / all
            };
        }

        // The edge plane of a hat with the middle of the hat on it.
        struct Frame
        {
            readonly Vector3 up, right, front, middle;

            public Frame(Vector4 plane, Vector3 inside)
            {
                up = plane;
                middle = inside + up * (plane.w - Vector3.Dot(up, inside));
                right = Vector3.Cross(Vector3.forward, up).normalized;
                front = Vector3.Cross(up, right);
            }

            public float Height(Vector3 p) => Vector3.Dot(p - middle, up);
            public Vector3 Flat(Vector3 p) => p - middle - up * Height(p);
            public float Turn(Vector3 flat) => Mathf.Repeat(Mathf.Atan2(Vector3.Dot(flat, front), Vector3.Dot(flat, right)) / (2 * Mathf.PI), 1);
        }
    }
}
