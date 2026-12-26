using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>Swings both wings to the front or back by turning their root bones, always mirrored.</summary>
    public class WingPose
    {
        public const string Angle = "Wing_Angle";
        const float Back = 45f, Front = 25f;      // degrees; further and the wings meet or cut into the back

        class Root { public Transform bone; public Quaternion rest; public float side; }
        readonly List<Root> roots = new List<Root>();

        public WingPose(SkinnedMeshRenderer wings)
        {
            foreach (var b in wings.bones)
                if (b && b.name.Contains("_Wing") && b.name.EndsWith("_Root") && !roots.Exists(r => r.bone == b))
                    roots.Add(new Root { bone = b, rest = b.localRotation, side = b.name.StartsWith("Left_") ? -1 : 1 });
        }

        public bool HasBones => roots.Count > 0;

        /// <summary>-1 = front, 1 = back. Always starts from the modelled pose.</summary>
        public void Apply(float value, Vector3 up)
        {
            float degrees = value * (value > 0 ? Back : Front);
            foreach (var r in roots) if (r.bone) r.bone.localRotation = r.rest;
            foreach (var r in roots) if (r.bone) r.bone.rotation = Quaternion.AngleAxis(r.side * degrees, up) * r.bone.rotation;
        }

        // ---------------------------------------------------------------- flapping

        class Joint { public Transform bone; public Quaternion rest; public Vector3 axis; public float share, lag; }

        List<Joint> joints;

        /// <summary>Remembers how the wings stand now. Call in the standing pose, before a motion starts.</summary>
        public void BeginFlap(Transform body)
        {
            joints = new List<Joint>();
            foreach (var r in roots)
                foreach (var t in r.bone.GetComponentsInChildren<Transform>())
                {
                    // The beat runs from the root to the tip: outer joints move less and later.
                    int part = t.name.EndsWith("_Root") ? 0 : t.name.EndsWith("_Middle") ? 1 : t.name.EndsWith("_Tip") ? 2 : -1;
                    if (part < 0) continue;
                    float side = t.name.StartsWith("Left") ? -1 : 1;
                    joints.Add(new Joint { bone = t, rest = t.localRotation, axis = t.parent.InverseTransformDirection(body.forward * side).normalized, share = part == 0 ? 1 : 0.55f, lag = part * 0.8f });
                }
        }

        /// <summary>Beat runs by one per flap; degrees up and down at the root.</summary>
        public void Flap(float beat, float degrees)
        {
            if (joints == null) return;
            foreach (var j in joints)
                if (j.bone) j.bone.localRotation = Quaternion.AngleAxis(Mathf.Sin(beat * 2 * Mathf.PI - j.lag) * degrees * j.share, j.axis) * j.rest;
        }
    }
}
