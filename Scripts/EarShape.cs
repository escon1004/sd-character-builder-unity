using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>
    /// Adjusts the length and angle of an ear module through its blend shapes.
    /// Put it on the character root or on the ear itself; it finds the ear mesh in its children.
    /// Every slider is 0 at the modelled shape and reaches that ear's own safe limit at -1 and 1.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("SD Character Builder/Ear Shape")]
    public class EarShape : MonoBehaviour
    {
        const string Longer = "Ear_Longer", Shorter = "Ear_Shorter";
        const string Up = "Ear_Up", Down = "Ear_Down";
        const string Back = "Ear_Back", Forward = "Ear_Forward";

        [Tooltip("Ear mesh to adjust. Leave empty to find it in the children.")]
        [SerializeField] SkinnedMeshRenderer ear;

        [Tooltip("-1 = shorter, 1 = longer")]
        [SerializeField, Range(-1f, 1f)] float length;

        [Tooltip("-1 = down, 1 = up")]
        [SerializeField, Range(-1f, 1f)] float angle;

        [Tooltip("-1 = swept forward, 1 = swept back")]
        [SerializeField, Range(-1f, 1f)] float sweep;

        public float Length { get => length; set { length = Mathf.Clamp(value, -1f, 1f); Apply(); } }
        public float Angle { get => angle; set { angle = Mathf.Clamp(value, -1f, 1f); Apply(); } }
        public float Sweep { get => sweep; set { sweep = Mathf.Clamp(value, -1f, 1f); Apply(); } }

        /// <summary>Call after swapping the ear module. Null searches the children again.</summary>
        public void SetEar(SkinnedMeshRenderer newEar)
        {
            ear = newEar;
            Apply();
        }

        void OnEnable() => Apply();
        void OnValidate() => Apply();
        void OnDidApplyAnimationProperties() => Apply();

        public void Apply()
        {
            if (!ear) ear = FindEar();
            if (!ear || !ear.sharedMesh) return;

            SetPair(Longer, Shorter, length);
            SetPair(Up, Down, angle);
            SetPair(Back, Forward, sweep);
        }

        SkinnedMeshRenderer FindEar()
        {
            foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>())
                if (r.sharedMesh && ShapeIndex(r.sharedMesh, Longer) >= 0) return r;
            return null;
        }

        void SetPair(string positive, string negative, float value)
        {
            SetWeight(positive, Mathf.Max(0f, value));
            SetWeight(negative, Mathf.Max(0f, -value));
        }

        void SetWeight(string shape, float value)
        {
            int i = ShapeIndex(ear.sharedMesh, shape);
            if (i >= 0) ear.SetBlendShapeWeight(i, value * 100f);
        }

        // Importers may prefix the name ("Mesh.Ear_Up"), so match the end as well.
        static int ShapeIndex(Mesh mesh, string shape)
        {
            for (int i = 0; i < mesh.blendShapeCount; i++)
            {
                string n = mesh.GetBlendShapeName(i);
                if (n == shape || n.EndsWith("." + shape)) return i;
            }
            return -1;
        }
    }
}
