using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>
    /// The soft vinyl look of a character that is still being put together. Fills a small volume around the head with the shade that hair,
    /// hat and chin throw on what lies close to them, and hands it to the materials. Merged characters keep that shade in the points of their mesh.
    /// </summary>
    public class VinylLook : MonoBehaviour
    {
        /// <summary>What a surface is made of, in the numbers of the shader.</summary>
        public enum Kind { Cloth, Skin, Hair, Glossy, EyeWhite, Iris }

        const int N = 64;
        const float Cell = 0.011f;
        static readonly Vector3 Corner = new Vector3(0, 0.80f, 0.01f) - Vector3.one * (N * Cell / 2);      // of the modelled pose
        static readonly int Box = Shader.PropertyToID("_HeadBox"), Map = Shader.PropertyToID("_ContactMap"), Contact = Shader.PropertyToID("_Contact");

        Texture3D volume;
        Color32[] cells;
        float[] under, near;        // the shade below the head, sharp for skin and clothes, wide for hair
        Transform head;
        Matrix4x4 restFromHead;
        readonly List<Material> materials = new List<Material>();
        static Mesh baked;

        public static Kind KindOf(string material, string module)
        {
            if (material == CharacterCustomizer.EyeWhite) return Kind.EyeWhite;
            if (material == CharacterCustomizer.IrisMaterial || material.StartsWith("Eye_")) return Kind.Iris;
            if (material == CharacterCustomizer.Skin || material == "EarInner" || material.StartsWith("Blush")) return Kind.Skin;
            if (material == CharacterCustomizer.Hair || material == CharacterCustomizer.Beard || material == CharacterCustomizer.Mustache || material == "EarFur" || material.StartsWith("Tail")) return Kind.Hair;
            if (material.StartsWith("Mech") || material.StartsWith("Gear") || material.StartsWith("Horn") || material == "HatVisor") return Kind.Glossy;
            if (module.Contains("Plate") || module.Contains("Armor") || module.StartsWith("SF_") || module.StartsWith("Hat_SF_") || module.Contains("Robot")) return Kind.Glossy;
            return Kind.Cloth;
        }

        /// <summary>Looks at the parts worn now. Call it after every change of shape.</summary>
        public void Refresh(Transform head, Matrix4x4 restFromHead, IEnumerable<Renderer> skin, IEnumerable<Renderer> around, Renderer eyes, IEnumerable<Material> all)
        {
            this.head = head; this.restFromHead = restFromHead;
            materials.Clear(); materials.AddRange(all);
            var hair = new float[N * N * N]; var lash = new float[N * N * N];
            var toCell = Matrix4x4.Scale(Vector3.one / Cell) * Matrix4x4.Translate(-Corner) * restFromHead * head.worldToLocalMatrix;
            foreach (var r in around) Fill(hair, r, toCell);
            if (eyes) Fill(lash, eyes, toCell, CharacterCustomizer.Lash);
            if (under == null)
            {
                // The head never changes, so this is done once.
                var chin = new float[N * N * N];
                foreach (var r in skin) Fill(chin, r, toCell);
                chin = Blur(chin);
                under = new float[N * N * N];
                for (int i = N * N * N - 1; i >= 0; i--) under[i] = Mathf.Max(chin[i], i / N % N == N - 1 ? 0 : under[i + N] * 0.84f);
                // Hair on itself would only show the cells as blotches; it takes the wide, smooth shade of the head instead.
                near = Blur(Blur(Blur(under)));
            }
            hair = Blur(hair); lash = Blur(lash);
            if (cells == null) cells = new Color32[N * N * N];
            var shadow = new float[N * N * N];
            // The studio light comes from above and in front of the face, whichever way the character turns.
            for (int z = N - 1; z >= 0; z--)
                for (int y = N - 1; y >= 0; y--)
                    for (int x = 0; x < N; x++)
                    {
                        int i = x + N * (y + N * z);
                        bool edge = y == N - 1 || z == N - 1;
                        shadow[i] = Mathf.Max(hair[i], edge ? 0 : shadow[i + N + N * N] * 0.74f);
                    }
            for (int i = N * N * N - 1; i >= 0; i--)
            {
                int y = i / N % N;
                lash[i] = Mathf.Max(lash[i], y == N - 1 ? 0 : lash[i + N] * 0.55f);
            }
            for (int i = 0; i < cells.Length; i++)
            {
                int x = i % N, y = i / N % N, z = i / N / N;
                int side = Mathf.Min(Mathf.Min(Mathf.Min(x, N - 1 - x), Mathf.Min(y, N - 1 - y)), Mathf.Min(z, N - 1 - z));
                float fade = Mathf.SmoothStep(0, 1, side / 12f);      // no visible end
                cells[i] = new Color32(Byte((shadow[i] - 0.06f) * 1.9f * fade), Byte((under[i] - 0.24f) * 2.4f * fade), Byte(near[i] * 1.7f * fade), Byte(lash[i] * 1.6f * fade));
            }
            if (!volume) volume = new Texture3D(N, N, N, TextureFormat.RGBA32, false) { name = "Contact", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            volume.SetPixels32(cells); volume.Apply(false);
            Hand();
        }

        static byte Byte(float x) => (byte)(Mathf.Clamp01(x) * 255);

        /// <summary>The shade at a point of the character standing as modelled, for merged meshes. The same as in the shader.</summary>
        public float ShadeAt(Kind kind, Vector3 world, Vector3 normal)
        {
            if (cells == null || !head) return 0;
            var p = (restFromHead * head.worldToLocalMatrix).MultiplyPoint3x4(world + normal * (kind == Kind.EyeWhite ? 0.006f : kind == Kind.Hair ? 0.012f : 0.013f));
            p = (p - Corner) / Cell - Vector3.one * 0.5f;
            int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y), z = Mathf.FloorToInt(p.z);
            if (x < 0 || y < 0 || z < 0 || x >= N - 1 || y >= N - 1 || z >= N - 1) return 0;
            var f = p - new Vector3(x, y, z);
            var sum = Vector4.zero;
            for (int k = 0; k < 8; k++)
            {
                int a = k & 1, b = k >> 1 & 1, c = k >> 2;
                var q = cells[x + a + N * (y + b + N * (z + c))];
                sum += new Vector4(q.r, q.g, q.b, q.a) * ((a == 1 ? f.x : 1 - f.x) * (b == 1 ? f.y : 1 - f.y) * (c == 1 ? f.z : 1 - f.z) / 255f);
            }
            return kind == Kind.Hair ? sum.z : kind == Kind.EyeWhite ? Mathf.Max(sum.x, sum.w) : Mathf.Max(sum.x, sum.y);
        }

        // Marks every cell a surface passes through.
        static void Fill(float[] to, Renderer r, Matrix4x4 toCell, string only = null)
        {
            if (!r || !r.enabled || !r.gameObject.activeInHierarchy) return;
            Mesh mesh;
            if (r is SkinnedMeshRenderer s)
            {
                if (!baked) baked = new Mesh { hideFlags = HideFlags.HideAndDontSave };
                s.BakeMesh(baked, true); mesh = baked;
            }
            else mesh = r.TryGetComponent<MeshFilter>(out var f) ? f.sharedMesh : null;
            if (!mesh) return;
            var v = mesh.vertices;
            int part = only == null ? -1 : System.Array.FindIndex(r.sharedMaterials, x => x.name == only);
            if (only != null && part < 0) return;
            var t = part < 0 ? mesh.triangles : mesh.GetTriangles(part);
            var m = toCell * r.transform.localToWorldMatrix;
            for (int i = 0; i < v.Length; i++) v[i] = m.MultiplyPoint3x4(v[i]);
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 a = v[t[i]], b = v[t[i + 1]] - a, c = v[t[i + 2]] - a;
                int steps = Mathf.Clamp(Mathf.CeilToInt(Mathf.Sqrt(Mathf.Max(b.sqrMagnitude, c.sqrMagnitude, (b - c).sqrMagnitude)) * 1.4f), 1, 60);
                for (int j = 0; j <= steps; j++)
                    for (int k = 0; k <= steps - j; k++)
                    {
                        var p = a + b * ((float)j / steps) + c * ((float)k / steps);
                        int x = (int)p.x, y = (int)p.y, z = (int)p.z;
                        if (p.x >= 0 && p.y >= 0 && p.z >= 0 && x < N && y < N && z < N) to[x + N * (y + N * z)] = 1;
                    }
            }
        }

        static float[] Blur(float[] a)
        {
            foreach (int step in new[] { 1, N, N * N })
            {
                var b = new float[a.Length];
                for (int i = 2 * N * N; i < a.Length - 2 * N * N; i++)
                    b[i] = a[i] * 0.375f + (a[i - step] + a[i + step]) * 0.25f + (a[i - 2 * step] + a[i + 2 * step]) * 0.0625f;
                a = b;
            }
            return a;
        }

        void LateUpdate() => Hand();

        void Hand()
        {
            if (!head || !volume) return;
            var box = Matrix4x4.Scale(Vector3.one / (N * Cell)) * Matrix4x4.Translate(-Corner) * restFromHead * head.worldToLocalMatrix;
            foreach (var m in materials)
            {
                if (!m) continue;
                m.SetMatrix(Box, box); m.SetTexture(Map, volume); m.SetFloat(Contact, 1);
            }
        }

        void OnDestroy() { if (volume) { if (Application.isPlaying) Destroy(volume); else DestroyImmediate(volume); } }
    }
}
