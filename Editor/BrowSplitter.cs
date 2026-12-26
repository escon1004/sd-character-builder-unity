using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SDCharacterBuilder.EditorTools
{
    /// <summary>
    /// Eye models are made with their eyebrows and pointed lashes.
    /// This makes three prefabs from each: eyes, the same eyes without points for male characters, and eyebrows.
    /// </summary>
    static class BrowSplitter
    {
        const string LashMaterial = "EyeBrowAndlash";
        enum Part { Eyes, MaleEyes, Brows }

        const float BrowHeight = 0.79f;      // eyebrows sit wholly above this, lashes do not

        public static void Split(string model, string folder, out GameObject eyes, out GameObject maleEyes)
        {
            Directory.CreateDirectory(folder);
            string id = Path.GetFileNameWithoutExtension(model);
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(model);
            eyes = Make(source, folder + "/" + id, Part.Eyes);
            maleEyes = Make(source, folder + "/" + id + "_Male", Part.MaleEyes);
            Make(source, folder + "/" + BrowId(id), Part.Brows);
        }

        public static string BrowId(string eyesId) => "Brows" + eyesId.Substring(eyesId.IndexOf('_'));

        static GameObject Make(GameObject source, string path, Part want)
        {
            bool brow = want == Part.Brows;
            var copy = Object.Instantiate(source, Vector3.zero, Quaternion.identity);
            copy.name = Path.GetFileName(path);
            try
            {
                var r = copy.GetComponentInChildren<SkinnedMeshRenderer>();
                var mesh = r.sharedMesh;
                FindPieces(mesh, r.transform.localToWorldMatrix, r.sharedMaterials, out var isBrow, out var isPoint);
                if (!isBrow.Any(x => x)) Debug.LogWarning("눈썹을 찾지 못했습니다: " + source.name);
                if (!isPoint.Any(x => x)) Debug.LogWarning("뾰족한 속눈썹을 찾지 못했습니다: " + source.name);
                var part = Subset(mesh, Enumerable.Range(0, isBrow.Length).Select(i => isBrow[i] == brow && !(want == Part.MaleEyes && isPoint[i])).ToArray(), brow);
                part.name = r.name = copy.name;

                string assetPath = path + ".asset";
                part = Store(part, assetPath);
                r.sharedMesh = part;
                if (brow)
                {
                    var lash = r.sharedMaterials.First(IsLash);
                    var m = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
                    if (!m) AssetDatabase.AddObjectToAsset(m = new Material(lash), assetPath);
                    m.CopyPropertiesFromMaterial(lash);
                    m.name = CharacterCustomizer.Brow;
                    EditorUtility.SetDirty(m);
                    r.sharedMaterials = new[] { m };
                }
                return PrefabUtility.SaveAsPrefabAsset(copy, path + ".prefab");
            }
            finally { Object.DestroyImmediate(copy); }
        }

        /// <summary>Tied hair is modelled with its hair tie; this makes one prefab of each.</summary>
        public static void SplitTie(string model, string folder, out GameObject hair, out GameObject tie)
        {
            Directory.CreateDirectory(folder);
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(model);
            hair = MakeHair(source, folder + "/" + source.name, false);
            tie = MakeHair(source, folder + "/HairTie_01_" + source.name, true);
        }

        static GameObject MakeHair(GameObject source, string path, bool tie)
        {
            var copy = Object.Instantiate(source, Vector3.zero, Quaternion.identity);
            copy.name = Path.GetFileName(path);
            try
            {
                // Hair with bones of its own is skinned, the rest is a plain mesh.
                var r = copy.GetComponentInChildren<Renderer>();
                var skinned = r as SkinnedMeshRenderer;
                var f = r.GetComponent<MeshFilter>();
                var mesh = skinned ? skinned.sharedMesh : f.sharedMesh;
                var kept = new bool[mesh.vertexCount];
                var materials = new List<Material>();
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    if (r.sharedMaterials[s].name.StartsWith("HairTie") != tie) continue;
                    materials.Add(r.sharedMaterials[s]);
                    foreach (int i in mesh.GetTriangles(s)) kept[i] = true;
                }
                if (materials.Count == 0) { Debug.LogWarning("머리끈을 찾지 못했습니다: " + source.name); return null; }
                var part = Subset(mesh, kept, true);
                part.name = r.name = copy.name;
                part = Store(part, path + ".asset");
                if (skinned) skinned.sharedMesh = part; else f.sharedMesh = part;
                r.sharedMaterials = materials.ToArray();
                return PrefabUtility.SaveAsPrefabAsset(copy, path + ".prefab");
            }
            finally { Object.DestroyImmediate(copy); }
        }

        /// <summary>Overwrites an existing file in place, so prefabs that use it keep their link.</summary>
        public static Mesh Store(Mesh mesh, string path)
        {
            var old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!old) { AssetDatabase.CreateAsset(mesh, path); return mesh; }
            // Not EditorUtility.CopySerialized: when the number of points changes it mixes old points with new faces.
            var all = Enumerable.Repeat(true, mesh.vertexCount).ToArray();
            Fill(old, mesh, all, false);
            old.name = mesh.name;
            EditorUtility.SetDirty(old);
            Object.DestroyImmediate(mesh);
            return old;
        }

        static bool IsLash(Material m) => m && m.name.StartsWith(LashMaterial);

        // Eyebrows are loose pieces of the lash material above the eyes. Points are the small loose pieces
        // round the lash line; a tall narrow one is not a point but the lower end of the line itself.
        static void FindPieces(Mesh mesh, Matrix4x4 toRoot, Material[] materials, out bool[] isBrow, out bool[] isPoint)
        {
            var v = mesh.vertices;
            var group = new int[v.Length];
            var at = new Dictionary<Vector3, int>();
            for (int i = 0; i < v.Length; i++) { if (!at.TryGetValue(v[i], out var first)) at[v[i]] = first = i; group[i] = first; }
            int Root(int i) { while (group[i] != i) i = group[i] = group[group[i]]; return i; }

            var lash = new HashSet<int>();
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                var t = mesh.GetTriangles(s);
                for (int i = 0; i < t.Length; i += 3) { group[Root(t[i])] = Root(t[i + 1]); group[Root(t[i + 1])] = Root(t[i + 2]); }
                if (IsLash(materials[s])) lash.UnionWith(t);
            }
            var sum = new Dictionary<int, Vector2>();
            var box = new Dictionary<int, Bounds>();
            for (int i = 0; i < v.Length; i++)
            {
                var p = toRoot.MultiplyPoint3x4(v[i]);
                sum.TryGetValue(Root(i), out var a); sum[Root(i)] = a + new Vector2(p.y, 1);
                if (!box.TryGetValue(Root(i), out var b)) b = new Bounds(p, Vector3.zero);
                b.Encapsulate(p); box[Root(i)] = b;
            }
            isBrow = new bool[v.Length]; isPoint = new bool[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                if (!lash.Contains(i)) continue;
                var a = sum[Root(i)]; var size = box[Root(i)].size;
                isBrow[i] = a.x / a.y > BrowHeight;
                isPoint[i] = !isBrow[i] && size.x < 0.04f && size.y < size.x * 1.6f;
            }
        }

        static Mesh Subset(Mesh mesh, bool[] kept, bool dropEmpty)
        {
            var m = new Mesh();
            Fill(m, mesh, kept, dropEmpty);
            return m;
        }

        static void Fill(Mesh m, Mesh mesh, bool[] kept, bool dropEmpty)
        {
            var keep = Enumerable.Range(0, mesh.vertexCount).Where(i => kept[i]).ToArray();
            var map = new int[mesh.vertexCount];
            for (int i = 0; i < keep.Length; i++) map[keep[i]] = i;
            T[] Pick<T>(T[] a) => a.Length == 0 ? a : keep.Select(i => a[i]).ToArray();

            m.Clear(); m.ClearBlendShapes();
            m.indexFormat = mesh.indexFormat; m.vertices = Pick(mesh.vertices); m.normals = Pick(mesh.normals); m.tangents = Pick(mesh.tangents); m.uv = Pick(mesh.uv);
            m.colors32 = Pick(mesh.colors32); m.bindposes = mesh.bindposes;
            if (mesh.boneWeights.Length > 0) m.boneWeights = Pick(mesh.boneWeights);

            var subs = new List<int[]>();
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                var t = mesh.GetTriangles(s);
                var o = new List<int>();
                for (int i = 0; i < t.Length; i += 3)
                    if (kept[t[i]]) { o.Add(map[t[i]]); o.Add(map[t[i + 1]]); o.Add(map[t[i + 2]]); }
                if (!dropEmpty || o.Count > 0) subs.Add(o.ToArray());
            }
            m.subMeshCount = subs.Count;
            for (int s = 0; s < subs.Count; s++) m.SetTriangles(subs[s], s);

            int n = mesh.vertexCount;
            for (int s = 0; s < mesh.blendShapeCount; s++)
            {
                Vector3[] dv = new Vector3[n], dn = new Vector3[n], dt = new Vector3[n];
                mesh.GetBlendShapeFrameVertices(s, mesh.GetBlendShapeFrameCount(s) - 1, dv, dn, dt);
                m.AddBlendShapeFrame(mesh.GetBlendShapeName(s), 100, Pick(dv), Pick(dn), Pick(dt));
            }
            m.RecalculateBounds();
        }
    }
}
