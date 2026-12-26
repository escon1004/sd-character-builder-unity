using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>
    /// Finds the bones that let a part swing, and gives bones to hair that was modelled without: one chain for every clump of hanging hair,
    /// weighted softly by direction and height so that neighbouring strands never tear apart. All measures are metres of the standing character.
    /// </summary>
    public static class HairBones
    {
        static readonly HairSwing.Feel
            Fringe = new HairSwing.Feel(420, 0.4f, 0.15f, 7),
            Locks = new HairSwing.Feel(200, 0.3f, 0.5f, 22),
            Long = new HairSwing.Feel(150, 0.35f, 0.5f, 24),
            Tied = new HairSwing.Feel(130, 0.35f, 0.6f, 32),
            Tuft = new HairSwing.Feel(300, 0.22f, 0.2f, 18),
            Beard = new HairSwing.Feel(170, 0.45f, 0.4f, 16),
            Ear = new HairSwing.Feel(450, 0.25f, 0.1f, 10),
            Tail = new HairSwing.Feel(110, 0.6f, 0.15f, 20);

        static HairSwing.Feel? FeelOf(SlotId slot)
        {
            switch (slot)
            {
                case SlotId.HairFront: return Fringe;
                case SlotId.HairSide: return Locks;
                case SlotId.HairBack: return Long;
                case SlotId.HairTail: case SlotId.HairTie: return Tied;      // the same, so that a ribbon stays on its hair
                case SlotId.HairExtra: return Tuft;
                case SlotId.Mustache: case SlotId.Beard: return Beard;      // only long ones bring bones
                case SlotId.EarSide: case SlotId.EarTop: return Ear;
                case SlotId.Tail: return Tail;
                default: return null;
            }
        }

        public static bool Swings(SlotId slot) => FeelOf(slot) != null;

        /// <summary>Head and trunk, for the character standing in its modelled pose.</summary>
        internal static List<HairSwing.Ball> Balls(Transform root, Dictionary<string, Transform> bones)
        {
            var list = new List<HairSwing.Ball>();
            void Add(string bone, Vector3 at, float radius)
            {
                if (bones.TryGetValue(bone, out var b)) list.Add(new HairSwing.Ball { bone = b, center = b.InverseTransformPoint(root.TransformPoint(at)), radius = radius });
            }
            Add("Head", new Vector3(0, 0.805f, 0.033f), 0.168f);
            Add("UpperChest", new Vector3(0, 0.565f, 0.035f), 0.085f);
            Add("Spine", new Vector3(0, 0.475f, 0.045f), 0.085f);
            Add("Hips", new Vector3(0, 0.40f, 0.045f), 0.10f);
            return list;
        }

        /// <summary>The chains a part brought along: its own bones below those of the body.</summary>
        internal static List<HairSwing.Chain> Own(SlotId slot, SkinnedMeshRenderer r, Dictionary<string, Transform> body)
        {
            var made = new List<HairSwing.Chain>();
            var own = new HashSet<Transform>(r.bones.Where(b => b && !(body.TryGetValue(b.name, out var t) && t == b)));
            foreach (var first in own.Where(b => !own.Contains(b.parent)))
            {
                var open = new Queue<Transform>(); open.Enqueue(first);
                while (open.Count > 0)
                {
                    var bones = new List<Transform>();
                    for (var b = open.Dequeue(); b;)
                    {
                        bones.Add(b);
                        Transform next = null;
                        foreach (Transform child in b) if (own.Contains(child)) { if (!next) next = child; else open.Enqueue(child); }
                        b = next;
                    }
                    var last = bones[bones.Count - 1];
                    var tip = bones.Count > 1 ? last.InverseTransformPoint(last.position * 2 - bones[bones.Count - 2].position) : FarEnd(r, last);
                    if (last.TransformVector(tip).magnitude < 1e-4f * r.transform.root.lossyScale.y) continue;
                    made.Add(new HairSwing.Chain { slot = slot, bones = bones.ToArray(), tip = tip, feel = FeelOf(slot).Value });
                }
            }
            return made;
        }

        // For a part with a single bone: the middle of what it moves lies half way.
        static Vector3 FarEnd(SkinnedMeshRenderer r, Transform bone)
        {
            int at = System.Array.IndexOf(r.bones, bone);
            var bind = r.sharedMesh.bindposes[at]; var v = r.sharedMesh.vertices; var w = r.sharedMesh.boneWeights;
            var sum = Vector3.zero; int n = 0;
            for (int i = 0; i < v.Length; i++)
                if (w[i].boneIndex0 == at && w[i].weight0 > 0.5f) { sum += bind.MultiplyPoint3x4(v[i]); n++; }
            return n == 0 ? Vector3.zero : sum / n * 2;
        }

        class Clump { public float angle, top, low; public Vector3[] joints; public Transform[] bones; public int first; }

        /// <summary>
        /// Gives bones to hair without any. Returns the new mesh, null when the hair is too short to swing. The caller owns mesh and bones.
        /// </summary>
        /// <param name="toRest">From the mesh to the standing character.</param>
        /// <param name="restToWorld">From the standing character to where the head is now.</param>
        internal static Mesh Make(SlotId slot, SkinnedMeshRenderer r, Mesh source, Matrix4x4 toRest, Matrix4x4 restToWorld, Transform head, List<GameObject> made, List<HairSwing.Chain> chains)
        {
            var points = source.vertices.Select(p => toRest.MultiplyPoint3x4(p)).ToArray();
            var clumps = Clumps(slot, points);
            if (clumps.Count == 0) return null;

            var weights = source.boneWeights; var binds = source.bindposes.ToList(); var bones = r.bones.ToList();
            int headAt = bones.IndexOf(head);
            if (weights.Length == 0) { weights = Enumerable.Repeat(new BoneWeight { weight0 = 1 }, points.Length).ToArray(); binds.Clear(); bones.Clear(); headAt = -1; }
            if (headAt < 0) { headAt = bones.Count; bones.Add(head); binds.Add(head.worldToLocalMatrix * restToWorld * toRest); }

            for (int k = 0; k < clumps.Count; k++)
            {
                var c = clumps[k];
                c.first = bones.Count; c.bones = new Transform[c.joints.Length - 1];
                for (int i = 0; i < c.bones.Length; i++)
                {
                    var b = new GameObject(slot + "_" + (k + 1).ToString("00") + "_" + (i + 1)).transform;
                    b.SetParent(i == 0 ? head : c.bones[i - 1], false);
                    b.SetPositionAndRotation(restToWorld.MultiplyPoint3x4(c.joints[i]), restToWorld.rotation);
                    if (i == 0) made.Add(b.gameObject);
                    c.bones[i] = b; bones.Add(b);
                    binds.Add(b.worldToLocalMatrix * restToWorld * toRest);
                }
                var last = c.bones[c.bones.Length - 1];
                chains.Add(new HairSwing.Chain { slot = slot, bones = c.bones, tip = last.InverseTransformPoint(restToWorld.MultiplyPoint3x4(c.joints[c.joints.Length - 1])), feel = FeelOf(slot).Value });
            }

            var share = new Dictionary<int, float>();
            for (int i = 0; i < points.Length; i++)
            {
                if (weights[i].boneIndex0 != headAt && weights.Length == source.boneWeights.Length && weights[i].weight0 > 0.5f) continue;      // moves with something else
                share.Clear();
                float angle = Angle(points[i], slot);
                int b = clumps.FindIndex(c => c.angle >= angle);
                int right = b < 0 ? clumps.Count - 1 : b, left = b < 0 ? right : Mathf.Max(0, b - 1);
                float mix = left == right ? 1 : Mathf.SmoothStep(0, 1, Mathf.InverseLerp(clumps[left].angle, clumps[right].angle, angle));
                float free = slot == SlotId.HairTail ? Loose(points[i]) : 1;
                if (free < 1) share[headAt] = 1 - free;
                Hang(clumps[left], points[i].y, (1 - mix) * free); Hang(clumps[right], points[i].y, mix * free);
                var top = share.Where(s => s.Value > 0.002f).OrderByDescending(s => s.Value).Take(4).ToArray();
                float sum = top.Sum(s => s.Value);
                var w = new BoneWeight { boneIndex0 = top[0].Key, weight0 = top[0].Value / sum };
                if (top.Length > 1) { w.boneIndex1 = top[1].Key; w.weight1 = top[1].Value / sum; }
                if (top.Length > 2) { w.boneIndex2 = top[2].Key; w.weight2 = top[2].Value / sum; }
                if (top.Length > 3) { w.boneIndex3 = top[3].Key; w.weight3 = top[3].Value / sum; }
                weights[i] = w;
            }

            // The first bone takes over from the head along its length, each further one from the one before.
            void Hang(Clump c, float y, float amount)
            {
                if (amount <= 0) return;
                int n = c.bones.Length;
                float t = Mathf.Clamp((c.top - y) / (c.top - c.low) * n, 0, n - 0.001f);
                int j = (int)t; float f = Mathf.SmoothStep(0, 1, t - j);
                int above = j == 0 ? headAt : c.first + j - 1;
                share.TryGetValue(above, out var a); share[above] = a + amount * (1 - f);
                share.TryGetValue(c.first + j, out var d); share[c.first + j] = d + amount * f;
            }

            var mesh = Object.Instantiate(source);
            mesh.name = source.name;
            mesh.boneWeights = weights; mesh.bindposes = binds.ToArray();
            r.sharedMesh = mesh; r.bones = bones.ToArray();
            if (!r.rootBone) r.rootBone = head;
            return mesh;
        }

        static readonly Vector2 Middle = new Vector2(0, 0.033f);      // of the head, seen from above

        // Seen from above, -180 to 180. The jump lies where the part has no hair: 0 is the face for the fringe and the back of the head for the rest.
        static float Angle(Vector3 p, SlotId slot) => Mathf.Atan2(p.x - Middle.x, (p.z - Middle.y) * (slot == SlotId.HairFront ? 1 : -1)) * Mathf.Rad2Deg;

        // How far from the head: 0 = lies on it, 1 = hangs free.
        static float Loose(Vector3 p) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.19f, 0.225f, (p - new Vector3(0, 0.805f, 0.033f)).magnitude));

        static List<Clump> Clumps(SlotId slot, Vector3[] points)
        {
            var list = new List<Clump>();
            switch (slot)
            {
                case SlotId.HairBack:
                    Fan(-100, 100, 5, 0.74f, 0.13f, 0.18f);
                    break;
                case SlotId.HairTail:
                case SlotId.HairSide:
                {
                    var loose = slot == SlotId.HairSide ? points : points.Where(p => Loose(p) > 0.5f).ToArray();
                    if (loose.Length < 9) break;
                    float top = slot == SlotId.HairSide ? 0.80f : loose.Max(p => p.y) - 0.03f;
                    var sides = new[] { loose.Where(p => p.x < -0.03f && p.y < top).ToArray(), loose.Where(p => p.x > 0.03f && p.y < top).ToArray() };
                    // One tail behind the head, or one on each side.
                    if (slot == SlotId.HairTail && loose.Count(p => Mathf.Abs(p.x) < 0.03f) > loose.Length / 5) sides = new[] { loose.Where(p => p.y < top).ToArray() };
                    foreach (var s in sides) if (s.Length > 8) One(s, Angle(Mean(s), slot), top, slot == SlotId.HairSide ? 0.10f : top - 0.56f, 0.16f);      // buns end higher and stay as they are
                    break;
                }
                case SlotId.HairFront:
                    // From one ear over the face to the other.
                    foreach (var (from, to) in new[] { (-110f, -65f), (-65f, -35f), (-35f, -12f), (-12f, 12f), (12f, 35f), (35f, 65f), (65f, 110f) })
                    {
                        var s = points.Where(p => p.y < 0.87f && Angle(p, slot) >= from && Angle(p, slot) < to).ToArray();
                        if (s.Length > 4) One(s, (from + to) / 2, 0.87f, 0.06f, 1);
                    }
                    break;
            }
            return list.OrderBy(c => c.angle).ToList();

            void Fan(float from, float to, int count, float top, float least, float joint)
            {
                var hanging = points.Where(p => p.y < top).ToArray();
                if (hanging.Length < 9) return;
                from = Mathf.Max(from, hanging.Min(p => Angle(p, slot))); to = Mathf.Min(to, hanging.Max(p => Angle(p, slot)));
                float wide = (to - from) / count;
                for (int k = 0; k < count; k++)
                {
                    float a = from + wide * (k + 0.5f);
                    var s = hanging.Where(p => Mathf.Abs(Angle(p, slot) - a) < wide * 0.75f).ToArray();
                    if (s.Length > 4) One(s, a, top, least, joint);
                }
            }

            void One(Vector3[] s, float angle, float top, float least, float joint)
            {
                float low = s.Min(p => p.y);
                if (top - low < least) return;
                int n = top - low > joint * 1.5f ? 3 : top - low > joint * 0.6f ? 2 : 1;
                var c = new Clump { angle = angle, top = top, low = low, joints = new Vector3[n + 1] };
                float band = (top - low) / n;
                for (int i = 0; i <= n; i++)
                {
                    float y = top - band * i;
                    var near = s.Where(p => Mathf.Abs(p.y - y) < band * 0.5f).ToArray();
                    var m = Mean(near.Length > 0 ? near : s);
                    c.joints[i] = new Vector3(m.x, y, m.z);
                }
                list.Add(c);
            }
        }

        static Vector3 Mean(Vector3[] s) => s.Aggregate(Vector3.zero, (a, b) => a + b) / s.Length;
    }
}
