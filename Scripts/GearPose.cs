using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>
    /// Holds a weapon, bag or other item on a hand, the back or the waist and moves it there.
    /// Items are plain meshes without a skeleton: the origin is the point that is held, Y up and Z to the front.
    /// How it lies in the slot by itself is set per module: gearMove and gearTurn.
    /// </summary>
    public class GearPose
    {
        public const string MoveX = "Gear_X", MoveY = "Gear_Y", MoveZ = "Gear_Z", Tilt = "Gear_Tilt", Roll = "Gear_Roll", Turn = "Gear_Turn", Size = "Gear_Size";
        const float Reach = 0.15f, Degrees = 180f, Largest = 2.5f;       // metres, degrees and times the size at the end of the sliders

        /// <summary>One finger joint that closes around the item.</summary>
        class Joint { public Transform bone; public Quaternion open, closed; }

        // Degrees for the first, middle and last joint.
        static readonly float[] Finger = { 70, 85, 45 }, Thumb = { 35, 30, 30 };

        /// <summary>A holding point fixed to one bone. Read while the character stands in its modelled pose.</summary>
        public class Place
        {
            public Transform bone;
            Vector3 position, scale, right, up, front;
            Quaternion rotation;
            readonly List<Joint> joints = new List<Joint>();

            public Place(Transform root, Transform bone, Vector3 point, float hang)
            {
                this.bone = bone;
                // Directions count for hanging arms: up stays up when the hand is down.
                var frame = root.rotation * Quaternion.AngleAxis(hang, Vector3.forward);
                position = bone.InverseTransformPoint(root.TransformPoint(point));
                rotation = Quaternion.Inverse(bone.rotation) * frame;
                Vector3 Axis(Vector3 a) => bone.InverseTransformVector(frame * a * root.lossyScale.y);
                right = Axis(Vector3.right); up = Axis(Vector3.up); front = Axis(Vector3.forward);
                if (hang != 0) foreach (var t in bone.GetComponentsInChildren<Transform>()) AddJoint(root, t, hang < 0 ? 1 : -1);
                scale = Vector3.one * (root.lossyScale.y / bone.lossyScale.y);
            }

            // The palms face down in the modelled pose: fingers close downward, the thumb folds down across them.
            void AddJoint(Transform root, Transform t, float side)
            {
                int part = t.name.EndsWith("Proximal") ? 0 : t.name.EndsWith("Intermediate") ? 1 : t.name.EndsWith("Distal") ? 2 : -1;
                if (part < 0) return;
                bool thumb = t.name.Contains("Thumb");
                var axis = Quaternion.Inverse(t.rotation) * root.rotation * (thumb ? new Vector3(1, -0.5f * side, 0.3f * side).normalized : Vector3.forward * side);
                joints.Add(new Joint { bone = t, open = t.localRotation, closed = t.localRotation * Quaternion.AngleAxis((thumb ? Thumb : Finger)[part], axis) });
            }

            /// <summary>Hands only: closes the fist or opens it again.</summary>
            public void Grip(bool closed) { foreach (var j in joints) if (j.bone) j.bone.localRotation = closed ? j.closed : j.open; }

            /// <summary>The middle of the palm now.</summary>
            public Vector3 Point => bone.TransformPoint(position);

            public void Put(Transform t, Vector3 move, Quaternion turn, float size)
            {
                t.localPosition = position + right * move.x + up * move.y + front * move.z;
                t.localRotation = rotation * turn;
                t.localScale = scale * size;
            }
        }

        public static bool Is(SlotId slot) => slot == SlotId.HandLeft || slot == SlotId.HandRight || slot == SlotId.Back || slot == SlotId.Waist;

        /// <summary>Points of the modelled pose in metres: both palms, the middle of the back and the left hip.</summary>
        public static Dictionary<SlotId, Place> Places(Transform root, Dictionary<string, Transform> bones, float armAngle)
        {
            var list = new Dictionary<SlotId, Place>();
            void Add(SlotId slot, string bone, Vector3 point, float hang) { if (bones.TryGetValue(bone, out var b)) list[slot] = new Place(root, b, point, hang); }
            Add(SlotId.HandLeft, "Left_Hand", new Vector3(-0.348f, 0.588f, 0.03f), -armAngle);
            Add(SlotId.HandRight, "Right_Hand", new Vector3(0.348f, 0.588f, 0.03f), armAngle);
            Add(SlotId.Back, "Chest", new Vector3(0, 0.53f, -0.02f), 0);
            Add(SlotId.Waist, "Hips", new Vector3(-0.14f, 0.42f, 0.05f), 0);
            return list;
        }

        const string HolderName = "Gear_";
        /// <summary>The objects items hang on, also on a copy of the character.</summary>
        public static bool IsHolder(Transform t) => t.name.StartsWith(HolderName) && System.Enum.TryParse(t.name.Substring(HolderName.Length), out SlotId slot) && Is(slot);

        public readonly Transform holder;
        readonly Place place;
        readonly Vector3 restMove;
        readonly Quaternion restTurn;

        public GearPose(SlotId slot, Place place, Vector3 move, Quaternion turn)
        {
            this.place = place; restMove = move; restTurn = turn;
            holder = new GameObject(HolderName + slot).transform;
            holder.SetParent(place.bone, false);
            Apply(Vector3.zero, Vector3.zero, 0);
            Close();
        }

        /// <summary>Closes the hand around the item.</summary>
        public void Close() => place.Grip(true);

        /// <summary>Opens the hand again when the item is taken off.</summary>
        public void Release() => place.Grip(false);

        /// <summary>
        /// Every value runs from -1 to 1. Move: right as seen from the front, up, forward.
        /// Angles: tilt to the front, lean to the right as seen from the front, turn around the upright axis.
        /// Size grows from the point that is held.
        /// </summary>
        public void Apply(Vector3 move, Vector3 angles, float size)
        {
            if (holder) place.Put(holder, restMove + new Vector3(-move.x, move.y, move.z) * Reach, Quaternion.Euler(angles.x * Degrees, angles.z * Degrees, angles.y * Degrees) * restTurn, Mathf.Pow(Largest, size));
        }
    }
}
