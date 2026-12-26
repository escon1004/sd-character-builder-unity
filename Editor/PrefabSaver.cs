using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SDCharacterBuilder.EditorTools
{
    /// <summary>Saves the character on screen as an ordinary prefab with its own material files.</summary>
    static class PrefabSaver
    {
        const string Folder = "Assets/SD Character Builder/Characters";

        [InitializeOnLoadMethod]
        static void Register()
        {
            Export.CharacterExport.PrefabSaver = Save;
            Export.CharacterExport.MergedPrefabSaver = SaveMerged;
        }

        // Next to the ordinary prefab of the same name, with files of its own.
        static string SaveMerged(CharacterCustomizer source, string name)
        {
            string dir = Folder + "/" + name + "/Merged";
            Directory.CreateDirectory(dir);
            AssetDatabase.Refresh();
            var made = CharacterMerger.Merge(source, name + "_Merged");
            try
            {
                made.transform.SetParent(null);
                made.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                var files = new Dictionary<Material, Material>(); var names = new HashSet<string>();
                foreach (var r in made.GetComponentsInChildren<Renderer>())
                {
                    var ms = r.sharedMaterials;
                    for (int i = 0; i < ms.Length; i++)
                    {
                        if (!files.TryGetValue(ms[i], out var m))
                        {
                            string label = ms[i].name;
                            for (int n = 2; !names.Add(label); n++) label = ms[i].name + "_" + n;
                            string path = dir + "/" + label + ".mat";
                            m = AssetDatabase.LoadAssetAtPath<Material>(path);
                            if (m) { EditorUtility.CopySerialized(ms[i], m); m.name = label; m.hideFlags = HideFlags.None; EditorUtility.SetDirty(m); }
                            else { m = new Material(ms[i]) { name = label, hideFlags = HideFlags.None }; AssetDatabase.CreateAsset(m, path); }
                            files[ms[i]] = m;
                        }
                        ms[i] = m;
                    }
                    r.sharedMaterials = ms;
                    var s = r as SkinnedMeshRenderer; var f = r.GetComponent<MeshFilter>();
                    var mesh = Object.Instantiate(s ? s.sharedMesh : f.sharedMesh);
                    mesh.name = r.name;
                    var kept = BrowSplitter.Store(mesh, dir + "/" + r.name + ".asset");
                    if (s) s.sharedMesh = kept; else f.sharedMesh = kept;
                }
                string file = Folder + "/" + name + "/" + name + "_Merged.prefab";
                PrefabUtility.SaveAsPrefabAsset(made.gameObject, file, out bool ok);
                AssetDatabase.SaveAssets();
                if (!ok) throw new IOException("prefab");
                return file;
            }
            finally { Object.DestroyImmediate(made.gameObject); }
        }

        static string Save(CharacterCustomizer source, string name)
        {
            source.StandStill();
            string dir = Folder + "/" + name;
            Directory.CreateDirectory(dir + "/Materials");
            AssetDatabase.Refresh();

            // Copied under a switched-off parent, otherwise the copy's Awake would rebuild the default character.
            var holder = new GameObject("~PrefabHolder");
            holder.SetActive(false);
            var copy = Object.Instantiate(source.gameObject, holder.transform);
            try
            {
                copy.name = name;
                copy.transform.localPosition = Vector3.zero;
                copy.transform.localRotation = Quaternion.identity;
                Object.DestroyImmediate(copy.GetComponent<CharacterCustomizer>());
                if (copy.TryGetComponent<VinylLook>(out var look)) Object.DestroyImmediate(look);
                foreach (var a in copy.GetComponentsInChildren<Animator>()) if (!a.avatar && !a.runtimeAnimatorController) Object.DestroyImmediate(a);      // only for trying motions
                // Leftovers of modules changed in this very frame are switched off, not gone yet.
                foreach (var t in copy.GetComponentsInChildren<Transform>(true))
                    if (t && !t.gameObject.activeSelf) Object.DestroyImmediate(t.gameObject);

                var made = new Dictionary<string, Material>(); var names = new HashSet<string>();
                foreach (var r in copy.GetComponentsInChildren<Renderer>())
                {
                    var ms = r.sharedMaterials;
                    for (int i = 0; i < ms.Length; i++)
                    {
                        var tex = ms[i].GetTexture("_BaseMap");
                        string key = ms[i].name + ms[i].GetColor("_BaseColor") + (tex ? tex.name : "");
                        if (!made.TryGetValue(key, out var m))
                        {
                            string label = ms[i].name;
                            for (int n = 2; !names.Add(label); n++) label = ms[i].name + "_" + n;
                            string path = dir + "/Materials/" + label + ".mat";
                            m = AssetDatabase.LoadAssetAtPath<Material>(path);
                            if (m) { EditorUtility.CopySerialized(ms[i], m); m.name = label; EditorUtility.SetDirty(m); }
                            else { m = new Material(ms[i]) { name = label }; AssetDatabase.CreateAsset(m, path); }
                            if (m.HasProperty("_Contact")) { m.SetFloat("_Contact", 0); m.SetTexture("_ContactMap", null); }      // that volume exists only here; merged prefabs keep the shade
                            made[key] = m;
                        }
                        ms[i] = m;
                    }
                    r.sharedMaterials = ms;

                    // Shapes changed with sliders or cut under a hat exist only in memory.
                    var s = r as SkinnedMeshRenderer; var f = r.GetComponent<MeshFilter>();
                    var worn = s ? s.sharedMesh : f ? f.sharedMesh : null;
                    if (worn && !AssetDatabase.Contains(worn))
                    {
                        Directory.CreateDirectory(dir + "/Meshes");
                        AssetDatabase.Refresh();
                        var mesh = Object.Instantiate(worn);
                        mesh.name = r.name;
                        var kept = BrowSplitter.Store(mesh, dir + "/Meshes/" + r.name + ".asset");
                        if (s) s.sharedMesh = kept; else f.sharedMesh = kept;
                    }
                }
                string file = dir + "/" + name + ".prefab";
                PrefabUtility.SaveAsPrefabAsset(copy, file, out bool ok);
                AssetDatabase.SaveAssets();
                if (!ok) throw new IOException("prefab");
                return file;
            }
            finally { Object.DestroyImmediate(holder); }
        }
    }
}
