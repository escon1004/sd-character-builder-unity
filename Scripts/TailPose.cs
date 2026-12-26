using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>Raises and curls a tail by turning its bones. It only moves up and down, never sideways.</summary>
    public class TailPose
    {
        public const string Angle = "Bend_Angle", Curve = "Bend_Curve";
        const float Raise = 20f, Lower = 30f, CurlUp = 10f, CurlDown = 15f;     // degrees; the curl counts for every bone after the first

        readonly List<Transform> chain = new List<Transform>();
        readonly List<Quaternion> rest = new List<Quaternion>();

        public TailPose(SkinnedMeshRenderer tail)
        {
            var found = new List<Transform>();
            foreach (var b in tail.bones) if (b && b.name.StartsWith("Tail_") && !found.Contains(b)) found.Add(b);
            found.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            foreach (var b in found) { chain.Add(b); rest.Add(b.localRotation); }
        }

        public bool HasBones => chain.Count > 0;

        /// <summary>Both values run from -1 to 1. Always starts from the modelled pose.</summary>
        public void Apply(float angle, float curve, Vector3 right)
        {
            for (int i = 0; i < chain.Count; i++) if (chain[i]) chain[i].localRotation = rest[i];
            float first = angle * (angle > 0 ? Raise : Lower), next = curve * (curve > 0 ? CurlUp : CurlDown);
            for (int i = 0; i < chain.Count; i++)
                if (chain[i]) chain[i].rotation = Quaternion.AngleAxis(i == 0 ? first : next, right) * chain[i].rotation;
        }
    }
}
