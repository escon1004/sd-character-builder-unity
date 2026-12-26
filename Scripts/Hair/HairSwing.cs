using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>
    /// Lets hair, beards, ears and tails swing after the movements of the body. Works on the customizable character, on merged ones and on saved prefabs,
    /// after whatever motion plays. Standing upright and still, everything has exactly its modelled shape. Switch the component off to stop it.
    /// </summary>
    [DisallowMultipleComponent, DefaultExecutionOrder(100)]
    public class HairSwing : MonoBehaviour
    {
        /// <summary>How one kind of part swings.</summary>
        [Serializable]
        public struct Feel
        {
            public float spring;       // pull back to the modelled shape, 1/s²
            public float damping;      // 0 = swings for ever, 1 = comes back without swinging
            public float weight;       // how much it hangs down when the head tilts, 0 to 1
            public float limit;        // degrees each bone may turn
            public Feel(float spring, float damping, float weight, float limit) { this.spring = spring; this.damping = damping; this.weight = weight; this.limit = limit; }
        }

        /// <summary>Bones one after the other, the first one hangs on the body.</summary>
        [Serializable]
        public class Chain
        {
            public SlotId slot;
            public Transform[] bones;
            public Vector3 tip;            // end of the last bone, in its own space
            public Feel feel;
            public Vector3 down;           // of the standing character, in the space of the bone it hangs on
            public float[] room;           // for every bone end and ball: how near it may come, metres of the character

            [NonSerialized] internal Quaternion[] rest, shown;
            [NonSerialized] internal Vector3[] at, speed, offset;
            [NonSerialized] internal Quaternion[] turn;
            [NonSerialized] internal Vector3 place; [NonSerialized] internal Quaternion facing;
            [NonSerialized] internal bool running;
        }

        /// <summary>A part of the body that hair cannot enter.</summary>
        [Serializable]
        public struct Ball { public Transform bone; public Vector3 center; public float radius; }

        [SerializeField] List<Chain> chains = new List<Chain>();
        [SerializeField] List<Ball> balls = new List<Ball>();

        const float Step = 1 / 90f, Jump = 1f;      // longer ways in one frame are no movement but a new place
        const float Air = 0.3f;                     // the rest of the damping moves along with the body
        Vector3[] ballAt = Array.Empty<Vector3>();

        public IReadOnlyList<Chain> Chains => chains;

        internal void SetBalls(List<Ball> list) { balls = list; chains.Clear(); }

        internal void Remove(SlotId slot) => chains.RemoveAll(c => c.slot == slot);

        /// <summary>Call while the character stands in its modelled pose. thick = how much further away the part has to stay from the body, in metres.</summary>
        internal void Add(Chain c, float thick = 0)
        {
            float scale = Scale;
            c.down = c.bones[0].parent.InverseTransformDirection(-transform.up);
            c.room = new float[c.bones.Length * balls.Count];
            for (int i = 0; i < c.bones.Length; i++)
            {
                var end = i + 1 < c.bones.Length ? c.bones[i + 1].position : c.bones[i].TransformPoint(c.tip);
                for (int b = 0; b < balls.Count; b++)
                    c.room[i * balls.Count + b] = Mathf.Min(balls[b].radius + thick, (end - balls[b].bone.TransformPoint(balls[b].center)).magnitude / scale - 0.001f);      // never pushes the modelled shape
            }
            chains.Add(c);
        }

        float Scale => Mathf.Max(1e-5f, Mathf.Abs(transform.lossyScale.y));

        /// <summary>Back to the modelled shape, for example to be measured or saved.</summary>
        public void Rest()
        {
            foreach (var c in chains)
                if (c.rest != null && c.bones[0])
                    for (int i = 0; i < c.bones.Length; i++)
                        if (c.bones[i].localRotation == c.shown[i]) c.bones[i].localRotation = c.shown[i] = c.rest[i];
        }

        /// <summary>Hangs still at once, for example after the character was put somewhere else.</summary>
        public void Settle() { foreach (var c in chains) c.running = false; }

        void OnDisable() { Rest(); Settle(); }

        void LateUpdate() => Simulate(Time.deltaTime);

        /// <summary>One frame of swinging. Only needed where no frames run, for example to record in the editor.</summary>
        public void Simulate(float time)
        {
            if (time <= 0) return;
            float scale = Scale;
            if (ballAt.Length != balls.Count) ballAt = new Vector3[balls.Count];
            for (int b = 0; b < balls.Count; b++) if (balls[b].bone) ballAt[b] = balls[b].bone.TransformPoint(balls[b].center);
            foreach (var c in chains) if (c.bones[0]) Move(c, Mathf.Min(time, 0.1f), scale);
        }

        void Move(Chain c, float time, float scale)
        {
            int n = c.bones.Length;
            if (c.rest == null || c.rest.Length != n)
            {
                c.rest = new Quaternion[n]; c.shown = new Quaternion[n]; c.turn = new Quaternion[n];
                c.at = new Vector3[n]; c.speed = new Vector3[n]; c.offset = new Vector3[n];
                for (int i = 0; i < n; i++) c.rest[i] = c.shown[i] = c.bones[i].localRotation;
            }
            // Somebody else turned the bone since the last frame, for example a motion or a slider: swing around that.
            for (int i = 0; i < n; i++)
            {
                var now = c.bones[i].localRotation;
                if (!Same(now, c.shown[i])) c.rest[i] = now; else c.bones[i].localRotation = c.rest[i];
            }

            var parent = c.bones[0].parent;
            Vector3 place = parent.position; var facing = parent.rotation; var back = Quaternion.Inverse(facing);
            Vector3 start = back * (c.bones[0].position - place), from = c.bones[0].position;
            for (int i = 0; i < n; i++)
            {
                var end = i + 1 < n ? c.bones[i + 1].position : c.bones[i].TransformPoint(c.tip);
                c.offset[i] = back * (end - from); from = end;
                c.turn[i] = back * c.bones[i].rotation;
            }
            if (!c.running || (place - c.place).sqrMagnitude > Jump * Jump * scale * scale)
            {
                c.running = true; c.place = place; c.facing = facing;
                var p = place + facing * start;
                for (int i = 0; i < n; i++) { c.at[i] = p += facing * c.offset[i]; c.speed[i] = Vector3.zero; }
            }

            int steps = Mathf.CeilToInt(time / Step); float h = time / steps;
            float brake = 2 * c.feel.damping * Mathf.Sqrt(c.feel.spring);
            var moving = (place - c.place) / time;
            var spin = Quaternion.identity;
            for (int s = 1; s <= steps; s++)
            {
                float share = s / (float)steps;
                var q = Quaternion.Slerp(c.facing, facing, share);
                var joint = Vector3.Lerp(c.place, place, share) + q * start;
                var pull = (Vector3.down - q * c.down) * (9.81f * c.feel.weight * scale);
                var along = moving * (1 - Air);
                spin = q;
                for (int i = 0; i < n; i++)
                {
                    var aim = spin * c.offset[i];
                    var old = c.at[i];
                    var v = (c.speed[i] - along) / (1 + brake * h) + along;      // stays calm at any frame rate
                    v += (c.feel.spring * (joint + aim - old) + pull) * h;
                    var way = old + v * h - joint;
                    float length = aim.magnitude;
                    way = Within(aim / length, way.normalized, c.feel.limit * Mathf.Deg2Rad) * length;
                    for (int b = 0; b < balls.Count; b++)
                    {
                        float room = c.room[i * balls.Count + b] * scale;
                        if (room <= 0) continue;
                        var off = joint + way - ballAt[b];
                        if (off.sqrMagnitude < room * room) way = (ballAt[b] + off.normalized * room - joint).normalized * length;
                    }
                    c.at[i] = joint + way;
                    c.speed[i] = (c.at[i] - old) / h;
                    spin = Between(aim / length, way / length) * spin;
                    if (s == steps) c.shown[i] = spin;
                    joint = c.at[i];
                }
            }
            c.place = place; c.facing = facing;
            for (int i = 0; i < n; i++)
            {
                c.bones[i].rotation = c.shown[i] * c.turn[i];
                c.shown[i] = c.bones[i].localRotation;
            }
        }

        // Unity's own FromToRotation and RotateTowards jump at very small angles, which would keep hair trembling for ever.
        static Quaternion Between(Vector3 a, Vector3 b)
        {
            var side = Vector3.Cross(a, b); float w = 1 + Vector3.Dot(a, b);
            if (w < 1e-4f) return Quaternion.identity;
            float size = Mathf.Sqrt(side.sqrMagnitude + w * w);
            return new Quaternion(side.x / size, side.y / size, side.z / size, w / size);
        }

        static Vector3 Within(Vector3 aim, Vector3 way, float limit)
        {
            float along = Vector3.Dot(aim, way);
            if (along >= Mathf.Cos(limit)) return way;
            var side = way - aim * along;
            return aim * Mathf.Cos(limit) + side / Mathf.Max(1e-6f, side.magnitude) * Mathf.Sin(limit);
        }

        static bool Same(Quaternion a, Quaternion b) => Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) + Mathf.Abs(a.z - b.z) + Mathf.Abs(a.w - b.w) < 1e-5f;
    }
}
