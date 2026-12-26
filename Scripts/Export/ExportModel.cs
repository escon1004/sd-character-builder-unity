using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SDCharacterBuilder.Export
{
    /// <summary>
    /// The finished character as plain data: T-pose, metres, facing +Z.
    /// X is already mirrored, so positions are right-handed as FBX and glTF want them.
    /// </summary>
    public class ExportModel
    {
        public class Bone { public string name; public int parent; public Vector3 position; public Quaternion rotation; public Transform source; }
        public class Mat { public string name; public Color color; public byte[] png; public bool clear, unlit; public string key; }
        public class Morph { public string name; public Vector3[] deltas; }
        public class Part
        {
            public string name;
            public Vector3[] vertices, normals;
            public Vector2[] uv;
            public BoneWeight[] weights;
            public List<int[]> triangles = new List<int[]>();
            public List<int> materials = new List<int>();
            public List<Morph> morphs = new List<Morph>();
        }

        public string name;
        public readonly List<Bone> bones = new List<Bone>();
        public readonly List<Mat> materials = new List<Mat>();
        public readonly List<Part> parts = new List<Part>();

        static Vector3 Flip(Vector3 v) => new Vector3(-v.x, v.y, v.z);
        static Quaternion Flip(Quaternion q) => new Quaternion(q.x, -q.y, -q.z, q.w);

        public static ExportModel From(CharacterCustomizer c, string name)
        {
            var m = new ExportModel { name = name };
            float arms = c.ArmsDown;
            c.ArmsDown = 0;                                   // rigs expect a T-pose
            c.CutIrises(true);
            try
            {
                var root = c.transform;
                var hips = root.GetComponentsInChildren<Transform>().First(t => t.name == "Hips");
                m.AddBone(hips, -1, root);
                foreach (var r in root.GetComponentsInChildren<Renderer>()) m.AddPart(r, root);
            }
            finally { c.CutIrises(false); c.ArmsDown = arms; }
            return m;
        }

        void AddBone(Transform t, int parent, Transform root)
        {
            int index = bones.Count;
            bones.Add(new Bone
            {
                name = t.name, parent = parent, source = t,
                position = Flip(root.InverseTransformPoint(t.position)),
                rotation = Flip(Quaternion.Inverse(root.rotation) * t.rotation)
            });
            foreach (Transform child in t)
                if (!child.GetComponent<Renderer>()) AddBone(child, index, root);
        }

        int BoneIndex(Transform t)
        {
            while (t)
            {
                int i = bones.FindIndex(b => b.source == t);
                if (i >= 0) return i;
                t = t.parent;
            }
            return 0;
        }

        void AddPart(Renderer r, Transform root)
        {
            var skinned = r as SkinnedMeshRenderer;
            var mesh = skinned ? skinned.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh;
            if (!mesh) return;
            int n = mesh.vertexCount;
            var v = mesh.vertices; var no = mesh.normals; var uv = mesh.uv;
            if (no.Length != n) no = new Vector3[n];
            if (uv.Length != n) uv = new Vector2[n];
            var part = new Part { name = r.name, uv = uv, vertices = new Vector3[n], normals = new Vector3[n], weights = new BoneWeight[n] };

            var dv = new Vector3[n]; var dn = new Vector3[n]; var dt = new Vector3[n];
            var expressions = new List<Morph>();
            for (int s = 0; s < mesh.blendShapeCount; s++)
            {
                string shape = mesh.GetBlendShapeName(s);
                shape = shape.Substring(shape.LastIndexOf('.') + 1);
                bool isExpression = shape != "" && CharacterCustomizer.ExpressionShapes.Contains(shape);
                float w = skinned.GetBlendShapeWeight(s) / 100f;
                if (!isExpression && w == 0) continue;
                mesh.GetBlendShapeFrameVertices(s, mesh.GetBlendShapeFrameCount(s) - 1, dv, dn, dt);
                if (isExpression) expressions.Add(new Morph { name = shape, deltas = (Vector3[])dv.Clone() });
                else for (int i = 0; i < n; i++) { v[i] += dv[i] * w; no[i] += dn[i] * w; }   // sliders become the real shape
            }

            Matrix4x4 toRoot = root.worldToLocalMatrix;
            bool hasSkin = skinned && skinned.bones.Length > 0;
            Matrix4x4[] pose; int[] map;
            BoneWeight[] src = hasSkin ? mesh.boneWeights : null;
            if (hasSkin)
            {
                var bind = mesh.bindposes; var bs = skinned.bones;
                pose = new Matrix4x4[bs.Length]; map = new int[bs.Length];
                for (int i = 0; i < bs.Length; i++) { pose[i] = toRoot * bs[i].localToWorldMatrix * bind[i]; map[i] = BoneIndex(bs[i]); }
            }
            else { pose = new[] { toRoot * r.transform.localToWorldMatrix }; map = new[] { BoneIndex(r.transform) }; }

            foreach (var e in expressions) part.morphs.Add(new Morph { name = e.name, deltas = new Vector3[n] });
            for (int i = 0; i < n; i++)
            {
                BoneWeight w = hasSkin ? src[i] : new BoneWeight { weight0 = 1 };
                var mat = new Matrix4x4();
                Add(ref mat, pose[w.boneIndex0], w.weight0);
                if (w.weight1 > 0) Add(ref mat, pose[w.boneIndex1], w.weight1);
                if (w.weight2 > 0) Add(ref mat, pose[w.boneIndex2], w.weight2);
                if (w.weight3 > 0) Add(ref mat, pose[w.boneIndex3], w.weight3);
                part.vertices[i] = Flip(mat.MultiplyPoint3x4(v[i]));
                part.normals[i] = Flip(mat.MultiplyVector(no[i]).normalized);
                for (int k = 0; k < expressions.Count; k++) part.morphs[k].deltas[i] = Flip(mat.MultiplyVector(expressions[k].deltas[i]));
                w.boneIndex0 = map[w.boneIndex0]; w.boneIndex1 = map[w.boneIndex1]; w.boneIndex2 = map[w.boneIndex2]; w.boneIndex3 = map[w.boneIndex3];
                part.weights[i] = w;
            }

            var mats = r.sharedMaterials;
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                var t = mesh.GetTriangles(s);
                if (t.Length == 0) continue;
                for (int i = 0; i < t.Length; i += 3) (t[i + 1], t[i + 2]) = (t[i + 2], t[i + 1]);   // mirrored, so turn the faces
                part.triangles.Add(t);
                part.materials.Add(AddMaterial(mats[Mathf.Min(s, mats.Length - 1)]));
            }
            if (part.triangles.Count > 0) parts.Add(part);
        }

        static void Add(ref Matrix4x4 sum, Matrix4x4 m, float w)
        {
            for (int i = 0; i < 16; i++) sum[i] += m[i] * w;
        }

        int AddMaterial(Material m)
        {
            Color c = m.GetColor("_BaseColor");
            var tex = m.GetTexture("_BaseMap");
            float strength = m.HasProperty("_MapStrength") ? m.GetFloat("_MapStrength") : 1;
            string key = m.name + c + (tex ? tex.name + strength : "");
            int found = materials.FindIndex(x => x.key == key);
            if (found >= 0) return found;
            string label = m.name;
            for (int i = 2; materials.Any(x => x.name == label); i++) label = m.name + "_" + i;
            materials.Add(new Mat
            {
                key = key, name = label, unlit = m.GetFloat("_Unlit") > 0.5f, clear = m.renderQueue >= 3000,
                png = tex ? Png(tex, c, strength) : null, color = tex ? Color.white : c
            });
            return materials.Count - 1;
        }

        // Copies through a render texture, so the source need not be readable. The tint goes into the picture.
        static byte[] Png(Texture tex, Color tint, float strength)
        {
            var rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var old = RenderTexture.active;
            Graphics.Blit(tex, rt);
            RenderTexture.active = rt;
            var t = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
            t.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0);
            RenderTexture.active = old;
            RenderTexture.ReleaseTemporary(rt);
            if (tint != Color.white || strength < 1)
            {
                var px = t.GetPixels();
                for (int i = 0; i < px.Length; i++) px[i] = new Color(Mathf.Lerp(1, px[i].r, strength), Mathf.Lerp(1, px[i].g, strength), Mathf.Lerp(1, px[i].b, strength), px[i].a) * tint;
                t.SetPixels(px);
            }
            t.Apply();
            var bytes = t.EncodeToPNG();
            if (Application.isPlaying) Object.Destroy(t); else Object.DestroyImmediate(t);
            return bytes;
        }
    }
}
