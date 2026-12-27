using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>Room for hair in a closed helmet. Numbers: hats_sf.json "hairInside", center turned from Blender's axes (x, y, z) to (-x, z, -y).</summary>
    [Serializable]
    public struct HairRoom
    {
        public Vector3 center;                              // (0, 0.770, 0.037)
        public float side, front, back, top, bottom, n, m;  // 0.210, 0.205, 0.232, 0.240, 0.152, 2.28, 2.38
        [NonSerialized] public Vector4 from;                // hats open at the top: only what lies above this plane is cut

        /// <summary>1 on the wall, more outside.</summary>
        public float Out(Vector3 p)
        {
            if (Vector3.Dot(from, p) < from.w) return 0;
            p -= center;
            float around = Mathf.Pow(Mathf.Abs(p.x) / side, n) + Mathf.Pow(Mathf.Abs(p.z) / (p.z > 0 ? front : back), n);
            return Mathf.Pow(Mathf.Pow(around, m / n) + Mathf.Pow(Mathf.Abs(p.y) / (p.y < 0 ? bottom : top), m), 1 / m);
        }

        public Vector3 Clamp(Vector3 p) { return center + (p - center) / Mathf.Max(1, Out(p)); }
    }

    /// <summary>Cuts hair off at the inner wall of a helmet. What lies inside keeps its shape and its shading, and the cut itself is closed so nobody looks into hollow hair.</summary>
    public static class HairInside
    {
        /// <summary>A new corner on the wall, on the edge from an inside corner to an outside one.</summary>
        public struct Corner { public int inside, outside; public float t; public bool cap; }      // cap: belongs to the lid on a cut

        /// <summary>pose: from the mesh to the character in its modelled pose.</summary>
        public static Mesh Cut(Mesh full, Matrix4x4 pose, HairRoom room)
        {
            var points = full.vertices;
            for (int i = 0; i < points.Length; i++) points[i] = pose.MultiplyPoint3x4(points[i]);
            var parts = new int[full.subMeshCount][];
            for (int i = 0; i < parts.Length; i++) parts[i] = full.GetTriangles(i);

            var corners = new List<Corner>();
            var kept = Split(points, parts, room, corners);
            points = Extend(points, corners);
            int count = points.Length;

            var made = UnityEngine.Object.Instantiate(full);
            made.Clear();       // also takes the blend shapes away
            var toMesh = pose.inverse;
            var places = new Vector3[count];
            for (int i = 0; i < count; i++) places[i] = toMesh.MultiplyPoint3x4(points[i]);
            made.vertices = places;
            if (full.normals.Length > 0)
            {
                var normals = Unit(Extend(full.normals, corners));
                for (int i = 0; i < corners.Count; i++)     // lids face the wall
                    if (corners[i].cap) { int at = full.vertexCount + i; normals[at] = toMesh.MultiplyVector(points[at] - room.center).normalized; }
                made.normals = normals;
            }
            if (full.tangents.Length > 0) made.tangents = Extend(full.tangents, corners);
            if (full.uv.Length > 0) made.uv = Extend(full.uv, corners);
            if (full.colors.Length > 0) made.colors = Extend(full.colors, corners);
            if (full.boneWeights.Length > 0) { made.boneWeights = Extend(full.boneWeights, corners); made.bindposes = full.bindposes; }
            made.subMeshCount = parts.Length;
            for (int i = 0; i < parts.Length; i++) made.SetTriangles(kept[i], i, false);

            // The sliders stay: at full weight, alone or two together, the shapes may touch the wall but not cross it.
            List<Vector3[]> moves = new List<Vector3[]>(), normalMoves = new List<Vector3[]>(), tangentMoves = new List<Vector3[]>();
            for (int s = 0; s < full.blendShapeCount; s++)
                for (int f = 0; f < full.GetBlendShapeFrameCount(s); f++)
                {
                    Vector3[] d = new Vector3[full.vertexCount], dn = new Vector3[full.vertexCount], dt = new Vector3[full.vertexCount];
                    full.GetBlendShapeFrameVertices(s, f, d, dn, dt);
                    for (int i = 0; i < d.Length; i++) d[i] = pose.MultiplyVector(d[i]);
                    moves.Add(Extend(d, corners)); normalMoves.Add(Extend(dn, corners)); tangentMoves.Add(Extend(dt, corners));
                }
            Hold(points, moves, room);
            for (int s = 0, k = 0; s < full.blendShapeCount; s++)
                for (int f = 0; f < full.GetBlendShapeFrameCount(s); f++, k++)
                {
                    for (int i = 0; i < count; i++) moves[k][i] = toMesh.MultiplyVector(moves[k][i]);
                    made.AddBlendShapeFrame(full.GetBlendShapeName(s), full.GetBlendShapeFrameWeight(s, f), moves[k], normalMoves[k], tangentMoves[k]);
                }
            made.RecalculateBounds();
            return made;
        }

        /// <summary>Triangles inside stay, those outside go, those on the wall are cut there. New corners get the numbers after the old ones.</summary>
        public static List<int>[] Split(Vector3[] points, int[][] parts, HairRoom room, List<Corner> corners)
        {
            var inside = new bool[points.Length];
            for (int i = 0; i < points.Length; i++) inside[i] = room.Out(points[i]) <= 1;
            var known = new Dictionary<long, int>();
            int Wall(int i, int o)
            {
                long key = (long)i << 32 | (uint)o;
                if (known.TryGetValue(key, out int at)) return at;
                float low = 0, high = 1;
                for (int k = 0; k < 20; k++)
                {
                    float t = (low + high) / 2;
                    if (room.Out(Vector3.LerpUnclamped(points[i], points[o], t)) <= 1) low = t; else high = t;
                }
                corners.Add(new Corner { inside = i, outside = o, t = low });
                return known[key] = points.Length + corners.Count - 1;
            }
            var kept = new List<int>[parts.Length];
            var edges = new List<Edge>();
            for (int part = 0; part < parts.Length; part++)
            {
                var all = parts[part];
                var list = kept[part] = new List<int>(all.Length);
                for (int i = 0; i < all.Length; i += 3)
                {
                    int n = (inside[all[i]] ? 1 : 0) + (inside[all[i + 1]] ? 1 : 0) + (inside[all[i + 2]] ? 1 : 0);
                    if (n == 0) continue;
                    int c = 0;
                    if (n < 3) while (inside[all[i + c]] != (n == 1)) c++;      // the odd one out
                    int x = all[i + c], a = all[i + (c + 1) % 3], b = all[i + (c + 2) % 3];
                    if (n == 3) list.AddRange(new[] { x, a, b });
                    else if (n == 1) { list.AddRange(new[] { x, Wall(x, a), Wall(x, b) }); edges.Add(new Edge { from = Wall(x, b), to = Wall(x, a), part = part }); }
                    else { list.AddRange(new[] { Wall(a, x), a, b, Wall(a, x), b, Wall(b, x) }); edges.Add(new Edge { from = Wall(a, x), to = Wall(b, x), part = part }); }
                }
            }
            Close(points, edges, room, corners, kept);
            return kept;
        }

        // An edge on the wall, in the direction in which the lid runs along it.
        struct Edge { public int from, to, part; }

        // Lids on the cuts. The edges on the wall are joined to rings; a line whose ends are close to each other counts as a ring too.
        // Wide rings stay open: a flat lid would leave the wall by more than 4 mm and run through the hair.
        static void Close(Vector3[] points, List<Edge> edges, HairRoom room, List<Corner> corners, List<int>[] kept)
        {
            Vector3 Place(int i) { var c = corners[i - points.Length]; return Vector3.LerpUnclamped(points[c.inside], points[c.outside], c.t); }
            var known = new Dictionary<int, int>();
            var own = new List<int>();
            var places = new List<Vector3>();
            int Same(int i)     // one number for all corners within 0.05 mm
            {
                if (known.TryGetValue(i, out int first)) return first;
                var p = Place(i);
                int at = places.FindIndex(o => (o - p).sqrMagnitude < 2.5e-9f);
                if (at < 0) { at = own.Count; own.Add(i); places.Add(p); }
                return known[i] = own[at];
            }
            var next = new Dictionary<int, Queue<Edge>>();
            var starts = new Dictionary<int, int>();        // how many more edges leave a corner than arrive
            foreach (var edge in edges)
            {
                var e = new Edge { from = Same(edge.from), to = Same(edge.to), part = edge.part };
                if (e.from == e.to) continue;
                if (!next.TryGetValue(e.from, out var q)) next[e.from] = q = new Queue<Edge>();
                q.Enqueue(e);
                starts.TryGetValue(e.from, out int n); starts[e.from] = n + 1;
                starts.TryGetValue(e.to, out n); starts[e.to] = n - 1;
            }
            void Follow(int first)
            {
                if (next[first].Count == 0) return;
                int part = next[first].Peek().part;
                var ring = new List<int> { first };
                float length = 0;
                while (next.TryGetValue(ring[ring.Count - 1], out var q) && q.Count > 0)
                {
                    int to = q.Dequeue().to;
                    length += Vector3.Distance(Place(ring[ring.Count - 1]), Place(to));
                    ring.Add(to);
                    if (to == first) break;
                }
                float gap = Vector3.Distance(Place(first), Place(ring[ring.Count - 1]));
                if (ring[ring.Count - 1] == first) ring.RemoveAt(ring.Count - 1);
                if (ring.Count >= 3 && gap <= length / 2) Lid(ring, part);
            }
            void Lid(List<int> ring, int part)
            {
                // Seen from the middle of the room the ring is flattened around its own direction.
                var ways = ring.ConvertAll(i => (Place(i) - room.center).normalized);
                var c = Vector3.zero;
                foreach (var d in ways) c += d;
                c.Normalize();
                var u = Vector3.Cross(Mathf.Abs(c.y) < .9f ? Vector3.up : Vector3.right, c).normalized;
                var v = Vector3.Cross(c, u);
                var lid = Ears(ways.ConvertAll(d => new Vector2(Vector3.Dot(d, u), Vector3.Dot(d, v)) / (1 + Vector3.Dot(d, c))));
                for (int i = 0; i < lid.Count; i += 3)
                    if (room.Out((Place(ring[lid[i]]) + Place(ring[lid[i + 1]]) + Place(ring[lid[i + 2]])) / 3) <= .98f) return;
                if (lid.Count == 0) return;
                int start = points.Length + corners.Count;      // corners of its own, because they face another way
                foreach (int i in ring) { var k = corners[i - points.Length]; k.cap = true; corners.Add(k); }
                foreach (int i in lid) kept[part].Add(start + i);
            }
            foreach (int i in new List<int>(next.Keys)) for (int k = starts[i]; k > 0; k--) Follow(i);
            foreach (int i in new List<int>(next.Keys)) while (next[i].Count > 0) Follow(i);
        }

        // Splits a flat ring into triangles, shortest cut first. Corners in a straight line are left out. Empty if the ring runs the wrong way or crosses itself.
        static List<int> Ears(List<Vector2> ring)
        {
            const float tiny = 1e-8f;
            var found = new List<int>();
            float Turn(Vector2 a, Vector2 b, Vector2 c) { return (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x); }
            float area = 0;
            for (int i = 0; i < ring.Count; i++) { var a = ring[i]; var b = ring[(i + 1) % ring.Count]; area += (a.x * b.y - b.x * a.y) / 2; }
            if (area <= 1e-7f) return found;
            var left = new List<int>();
            for (int i = 0; i < ring.Count; i++) left.Add(i);
            while (left.Count > 2)
            {
                int n = left.Count, best = -1, flat = -1;
                float shortest = float.MaxValue;
                for (int k = 0; k < n; k++)
                {
                    Vector2 a = ring[left[(k + n - 1) % n]], b = ring[left[k]], c = ring[left[(k + 1) % n]];
                    float turn = Turn(a, b, c);
                    if (flat < 0 && Mathf.Abs(turn) <= tiny) flat = k;
                    if ((a - c).sqrMagnitude >= shortest || turn <= tiny) continue;
                    bool free = true;
                    for (int i = 2; i < n - 1 && free; i++)
                    {
                        var p = ring[left[(k + i) % n]];
                        free = !(Turn(a, b, p) > tiny && Turn(b, c, p) > tiny && Turn(c, a, p) > tiny);
                    }
                    if (free) { best = k; shortest = (a - c).sqrMagnitude; }
                }
                if (best < 0 && flat < 0) return new List<int>();
                if (best < 0) { left.RemoveAt(flat); continue; }
                found.Add(left[(best + n - 1) % n]); found.Add(left[best]); found.Add(left[(best + 1) % n]);
                left.RemoveAt(best);
            }
            return found;
        }

        /// <summary>A move that would end outside ends at the wall. Two moves that would end outside together (length and volume) get smaller.</summary>
        public static void Hold(Vector3[] points, List<Vector3[]> moves, HairRoom room)
        {
            const float wall = 1.00001f;        // 0.002 mm of play, so that rounding does not shorten moves along the wall
            var size = new float[moves.Count];
            for (int i = 0; i < points.Length; i++)
            {
                var p = points[i];
                if (room.Out(p) > 1) continue;      // no triangle uses it any more
                for (int a = 0; a < size.Length; a++) { size[a] = 1; moves[a][i] = room.Clamp(p + moves[a][i]) - p; }
                for (int a = 1; a < size.Length; a++)
                    for (int b = 0; b < a; b++)
                    {
                        var both = moves[a][i] + moves[b][i];
                        if (room.Out(p + both) <= wall) continue;
                        float low = .5f, high = 1;      // half of the sum lies between the two ends, and the room is convex
                        for (int k = 0; k < 10; k++)
                        {
                            float t = (low + high) / 2;
                            if (room.Out(p + both * t) <= wall) low = t; else high = t;
                        }
                        size[a] = Mathf.Min(size[a], low); size[b] = Mathf.Min(size[b], low);
                    }
                for (int a = 0; a < size.Length; a++) moves[a][i] *= size[a];
            }
        }

        // The values of the old corners, followed by those of the new ones.
        static T[] Extend<T>(T[] old, List<Corner> corners, Func<T, T, float, T> mix)
        {
            var all = new T[old.Length + corners.Count];
            old.CopyTo(all, 0);
            for (int i = 0; i < corners.Count; i++) all[old.Length + i] = mix(old[corners[i].inside], old[corners[i].outside], corners[i].t);
            return all;
        }

        public static Vector3[] Extend(Vector3[] old, List<Corner> corners) { return Extend(old, corners, Vector3.LerpUnclamped); }
        static Vector4[] Extend(Vector4[] old, List<Corner> corners) { return Extend(old, corners, (a, b, t) => { var v = Vector4.LerpUnclamped(a, b, t); v.w = a.w; return v; }); }
        static Vector2[] Extend(Vector2[] old, List<Corner> corners) { return Extend(old, corners, Vector2.LerpUnclamped); }
        static Color[] Extend(Color[] old, List<Corner> corners) { return Extend(old, corners, Color.LerpUnclamped); }
        static BoneWeight[] Extend(BoneWeight[] old, List<Corner> corners) { return Extend(old, corners, (a, b, t) => a); }
        static Vector3[] Unit(Vector3[] all) { for (int i = 0; i < all.Length; i++) all[i] = all[i].normalized; return all; }
    }
}
