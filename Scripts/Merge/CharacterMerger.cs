using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace SDCharacterBuilder
{
    /// <summary>
    /// Makes one mesh out of a finished character, so that it is drawn in a few steps instead of one for every part and colour.
    /// Plain colours move into the points of the mesh and share one material; pictures and see-through parts keep their own.
    /// Skeleton, skin weights and expressions stay, sliders and hidden skin are baked in.
    /// </summary>
    public static class CharacterMerger
    {
        const string FlatName = "Merged";
        static readonly string[] Kept = CharacterCustomizer.ExpressionShapes.Where(s => s != "").Concat(IrisDisc.Looks).ToArray();
        static Material flat, flatVinyl;      // the same for every character

        /// <summary>
        /// The character as it looks now, as a new object at the same place. The source is not changed:
        /// switch it off, and to change clothes later, use it again and merge once more.
        /// </summary>
        public static MergedCharacter Merge(CharacterCustomizer source, string name = null)
        {
            source.StandStill();
            var shader = source.Vinyl ? source.Catalog.vinylShader : source.Catalog.shader;
            var look = source.RefreshLook();
            // Copied under a switched-off parent, otherwise the copy's Awake would rebuild the default character.
            var holder = new GameObject("~MergeHolder");
            holder.SetActive(false);
            try
            {
                var copy = Object.Instantiate(source.gameObject, holder.transform);
                copy.name = name ?? source.name + "_Merged";
                Object.DestroyImmediate(copy.GetComponent<CharacterCustomizer>());
                if (look) Object.DestroyImmediate(copy.GetComponent<VinylLook>());
                foreach (var a in copy.GetComponentsInChildren<Animator>()) if (!a.avatar && !a.runtimeAnimatorController) Object.DestroyImmediate(a);      // only for trying motions
                // Hidden under a hat, or leftovers of modules changed in this very frame.
                foreach (var t in copy.GetComponentsInChildren<Transform>(true))
                    if (t && !t.gameObject.activeSelf) Object.DestroyImmediate(t.gameObject);

                var made = copy.AddComponent<MergedCharacter>();
                var root = copy.transform;
                var old = copy.GetComponentsInChildren<Renderer>();
                var gear = old.Where(r => GearHolder(r)).GroupBy(GearHolder).ToList();
                var hips = root.GetComponentsInChildren<Transform>().First(t => t.name == "Hips");

                var toSource = source.transform.localToWorldMatrix * root.worldToLocalMatrix;
                var all = new Builder(root, shader, look, toSource);
                foreach (var r in old) if (!GearHolder(r)) all.Add(r);
                var go = new GameObject("Merged");
                go.transform.SetParent(root, false);
                var skin = go.AddComponent<SkinnedMeshRenderer>();
                skin.sharedMesh = all.Finish(copy.name, made.owned, out var materials);
                skin.sharedMaterials = materials;
                skin.bones = all.Bones;
                skin.rootBone = hips;
                skin.localBounds = Around(all.Bounds, hips, root);
                skin.shadowCastingMode = ShadowCastingMode.Off;
                foreach (var w in all.Weights)
                    for (int i = 0; i < skin.sharedMesh.blendShapeCount; i++)
                        if (skin.sharedMesh.GetBlendShapeName(i) == w.Key) skin.SetBlendShapeWeight(i, w.Value);
                made.Body = skin;

                // Each item stays an object of its own, so it can be put away or thrown.
                foreach (var item in gear)
                {
                    var one = new Builder(item.Key, shader, look, toSource);
                    foreach (var r in item) one.Add(r);
                    var held = new GameObject(item.Key.name + "_Merged");
                    held.transform.SetParent(item.Key, false);
                    held.AddComponent<MeshFilter>().sharedMesh = one.Finish(held.name, made.owned, out var ms, false);
                    var shown = held.AddComponent<MeshRenderer>();
                    shown.sharedMaterials = ms;
                    shown.shadowCastingMode = ShadowCastingMode.Off;
                }

                foreach (var r in old) Remove(r);
                foreach (var s in Enum.GetNames(typeof(SlotId)))      // the emptied holders of the parts
                {
                    var c = root.Find(s);
                    if (c && c.childCount == 0) Object.DestroyImmediate(c.gameObject);
                }
                root.SetParent(source.transform.parent, false);
                return made;
            }
            finally { if (Application.isPlaying) Object.Destroy(holder); else Object.DestroyImmediate(holder); }
        }

        static Transform GearHolder(Renderer r)
        {
            for (var t = r.transform; t; t = t.parent) if (GearPose.IsHolder(t)) return t;
            return null;
        }

        static void Remove(Renderer r)
        {
            if (!r) return;
            if (r.transform.childCount == 0 && r.GetComponents<Component>().All(c => c is Transform || c is Renderer || c is MeshFilter)) { Object.DestroyImmediate(r.gameObject); return; }
            var f = r.GetComponent<MeshFilter>();
            Object.DestroyImmediate(r);
            if (f) Object.DestroyImmediate(f);
        }

        // Room for raised arms, wings and jumps, so that it is never measured again while moving.
        static Bounds Around(Bounds standing, Transform hips, Transform root)
        {
            standing.Expand(standing.size.y * 0.8f);
            var to = hips.worldToLocalMatrix * root.localToWorldMatrix;
            var b = new Bounds(to.MultiplyPoint3x4(standing.center), Vector3.zero);
            for (int i = 0; i < 8; i++)
                b.Encapsulate(to.MultiplyPoint3x4(standing.center + Vector3.Scale(standing.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1))));
            return b;
        }

        static bool IsClear(Material m) => m.renderQueue >= (int)RenderQueue.Transparent;

        class Group { public Material material; public readonly List<int> corners = new List<int>(); }

        class Builder
        {
            readonly Transform root;
            readonly Shader shader;
            readonly List<Vector3> points = new List<Vector3>(), normals = new List<Vector3>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<Vector4> cloth = new List<Vector4>();      // for worn-out clothes, see SDWorn.hlsl
            float worn;
            readonly List<Color32> colors = new List<Color32>();
            readonly List<BoneWeight> weights = new List<BoneWeight>();
            readonly List<(Transform bone, Matrix4x4 bind)> bones = new List<(Transform, Matrix4x4)>();
            readonly Dictionary<string, Group> groups = new Dictionary<string, Group>();
            readonly Dictionary<string, List<(int at, Vector3 move, Vector3 turn)>> shapes = new Dictionary<string, List<(int, Vector3, Vector3)>>();
            public readonly Dictionary<string, float> Weights = new Dictionary<string, float>();

            readonly VinylLook look;            // null in the toon look
            readonly Matrix4x4 toSource;

            public Builder(Transform root, Shader shader, VinylLook look, Matrix4x4 toSource) { this.root = root; this.shader = shader; this.look = look; this.toSource = toSource; }
            public Transform[] Bones => bones.Select(b => b.bone).ToArray();
            public Bounds Bounds { get; private set; }

            public void Add(Renderer r)
            {
                var skinned = r as SkinnedMeshRenderer;
                var mesh = skinned ? skinned.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh;
                if (!mesh || !r.enabled) return;
                int n = mesh.vertexCount;
                var v = mesh.vertices; var no = mesh.normals; var t = mesh.uv;
                if (no.Length != n) no = new Vector3[n];
                if (t.Length != n) t = new Vector2[n];
                var lies = new List<Vector4>(); mesh.GetUVs(3, lies);

                var faces = new List<(string name, float weight, Vector3[] move, Vector3[] turn)>();
                for (int s = 0; s < mesh.blendShapeCount; s++)
                {
                    string shape = mesh.GetBlendShapeName(s);
                    shape = shape.Substring(shape.LastIndexOf('.') + 1);
                    bool face = Kept.Contains(shape);
                    float w = skinned.GetBlendShapeWeight(s) / 100f;
                    if (!face && w == 0) continue;
                    var move = new Vector3[n]; var turn = new Vector3[n];
                    mesh.GetBlendShapeFrameVertices(s, mesh.GetBlendShapeFrameCount(s) - 1, move, turn, null);
                    if (face) faces.Add((shape, w * 100, move, turn));
                    else for (int i = 0; i < n; i++) { v[i] += move[i] * w; no[i] += turn[i] * w; }      // sliders become the real shape
                }

                // Every part has a space of its own; all go into that of the character. The bind poses take the difference.
                bool hasSkin = skinned && skinned.bones.Length > 0;
                var bs = hasSkin ? skinned.bones : new[] { r.transform.parent };
                var bind = hasSkin ? mesh.bindposes : new[] { r.transform.parent.worldToLocalMatrix * r.transform.localToWorldMatrix };
                var src = hasSkin ? mesh.boneWeights : null;
                var toRoot = root.worldToLocalMatrix * r.transform.localToWorldMatrix;
                if (hasSkin)
                {
                    var used = new bool[bs.Length];
                    foreach (var w in src) { used[w.boneIndex0] = true; if (w.weight1 > 0) used[w.boneIndex1] = true; }
                    int known = Enumerable.Range(0, bs.Length).Where(i => used[i] && bones.Exists(b => b.bone == bs[i])).DefaultIfEmpty(-1).First();
                    if (known >= 0) toRoot = bones.Find(b => b.bone == bs[known]).bind.inverse * bind[known];
                    else { int first = Mathf.Max(0, Array.IndexOf(used, true)); toRoot = root.worldToLocalMatrix * bs[first].localToWorldMatrix * bind[first]; }
                }
                var back = toRoot.inverse;
                var forNormals = back.transpose;
                bool mirrored = toRoot.determinant < 0;
                var map = new int[bs.Length];
                for (int i = 0; i < map.Length; i++) map[i] = -1;
                int BoneAt(int i)
                {
                    if (map[i] >= 0) return map[i];
                    var pose = bind[i] * back;
                    int at = bones.FindIndex(b => b.bone == bs[i] && Same(b.bind, pose));
                    if (at < 0) { at = bones.Count; bones.Add((bs[i], pose)); }
                    return map[i] = at;
                }

                var ms = r.sharedMaterials;
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    var corners = mesh.GetTriangles(s);
                    if (corners.Length == 0) continue;
                    var m = ms[Mathf.Min(s, ms.Length - 1)];
                    var tex = m.GetTexture("_BaseMap");
                    Color own = m.GetColor("_BaseColor");
                    bool rag = lies.Count == n && m.IsKeywordEnabled("_WORN");
                    if (rag) worn = m.GetFloat("_Worn");
                    bool plain = !tex && !IsClear(m) && m.GetFloat("_Stencil") == 0;      // the white of the eye marks where the iris shows
                    string key = plain ? "" : m.name + own + (tex ? tex.name : "");
                    if (!groups.TryGetValue(key, out var g)) groups[key] = g = new Group { material = plain ? null : m };
                    // In a plain colour the fourth number says how much of the shade shows.
                    Color32 c = Color.white;
                    if (plain) { c = own; c.a = (byte)(m.GetFloat("_Unlit") > 0.5f ? 0 : 255); }

                    var kind = look ? (VinylLook.Kind)(int)m.GetFloat("_Kind") : 0;
                    bool shaded = look && m.GetFloat("_Contact") > 0.5f;
                    // In the vinyl look the unused UV of plain colours says what they are made of and how much light hair and chin take away.
                    Vector2 Made(int i)
                    {
                        if (!look) return Vector2.zero;
                        if (!shaded) return new Vector2((float)kind, 0);
                        var posed = r.transform.localToWorldMatrix;
                        if (hasSkin)
                        {
                            posed = Matrix4x4.zero;
                            void Join(int b, float w) { if (w <= 0) return; var x = bs[b].localToWorldMatrix * bind[b]; for (int k = 0; k < 16; k++) posed[k] += x[k] * w; }
                            Join(src[i].boneIndex0, src[i].weight0); Join(src[i].boneIndex1, src[i].weight1);
                            Join(src[i].boneIndex2, src[i].weight2); Join(src[i].boneIndex3, src[i].weight3);
                        }
                        posed = toSource * posed;
                        return new Vector2((float)kind, look.ShadeAt(kind, posed.MultiplyPoint3x4(v[i]), posed.MultiplyVector(no[i]).normalized));
                    }

                    var moved = new Dictionary<int, int>();      // points no face uses stay behind
                    int Point(int i)
                    {
                        if (moved.TryGetValue(i, out int at)) return at;
                        moved[i] = at = points.Count;
                        points.Add(toRoot.MultiplyPoint3x4(v[i]));
                        normals.Add(forNormals.MultiplyVector(no[i]).normalized);
                        uv.Add(tex ? t[i] : Made(i));
                        colors.Add(c);
                        cloth.Add(rag ? lies[i] : new Vector4(0, 0, 0, 99));
                        var w = hasSkin ? src[i] : new BoneWeight { weight0 = 1 };
                        w.boneIndex0 = BoneAt(w.boneIndex0);
                        w.boneIndex1 = w.weight1 > 0 ? BoneAt(w.boneIndex1) : 0;
                        w.boneIndex2 = w.weight2 > 0 ? BoneAt(w.boneIndex2) : 0;
                        w.boneIndex3 = w.weight3 > 0 ? BoneAt(w.boneIndex3) : 0;
                        weights.Add(w);
                        foreach (var f in faces)
                        {
                            if (!shapes.TryGetValue(f.name, out var list)) shapes[f.name] = list = new List<(int, Vector3, Vector3)>();
                            if (f.move[i] != Vector3.zero || f.turn[i] != Vector3.zero) list.Add((at, toRoot.MultiplyVector(f.move[i]), forNormals.MultiplyVector(f.turn[i]).normalized * f.turn[i].magnitude));
                        }
                        return at;
                    }
                    for (int i = 0; i < corners.Length; i += 3)
                    {
                        g.corners.Add(Point(corners[i]));
                        g.corners.Add(Point(corners[i + (mirrored ? 2 : 1)]));
                        g.corners.Add(Point(corners[i + (mirrored ? 1 : 2)]));
                    }
                }
                foreach (var f in faces) if (!Weights.TryGetValue(f.name, out var w) || f.weight > w) Weights[f.name] = f.weight;
            }

            static bool Same(Matrix4x4 a, Matrix4x4 b)
            {
                for (int i = 0; i < 16; i++) if (Mathf.Abs(a[i] - b[i]) > 1e-4f) return false;
                return true;
            }

            public Mesh Finish(string name, List<Object> owned, out Material[] materials, bool skin = true)
            {
                var mesh = new Mesh { name = name, indexFormat = points.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                mesh.SetVertices(points); mesh.SetNormals(normals); mesh.SetColors(colors); mesh.SetUVs(0, uv);
                if (worn > 0) mesh.SetUVs(3, cloth);
                if (skin) { mesh.boneWeights = weights.ToArray(); mesh.bindposes = bones.Select(b => b.bind).ToArray(); }
                var ordered = groups.Values.OrderBy(g => g.material ? g.material.renderQueue : 0).ToList();      // plain colours first
                mesh.subMeshCount = ordered.Count;
                for (int i = 0; i < ordered.Count; i++) mesh.SetTriangles(ordered[i].corners, i, false);
                foreach (var name2 in Kept)
                {
                    if (!shapes.TryGetValue(name2, out var list)) continue;
                    var move = new Vector3[points.Count]; var turn = new Vector3[points.Count];
                    foreach (var x in list) { move[x.at] = x.move; turn[x.at] = x.turn; }
                    mesh.AddBlendShapeFrame(name2, 100, move, turn, null);
                }
                mesh.RecalculateBounds();
                Bounds = mesh.bounds;
                owned.Add(mesh);
                materials = ordered.Select(g =>
                {
                    if (!g.material && worn > 0)
                    {
                        var rags = new Material(Flat()) { name = FlatName };
                        rags.SetFloat("_Wear", 1); rags.SetFloat("_Worn", worn); rags.EnableKeyword("_WORN");
                        owned.Add(rags);
                        return rags;
                    }
                    if (!g.material) return Flat();
                    var m = new Material(g.material) { name = g.material.name };
                    if (look) { m.SetFloat("_Baked", m.GetTexture("_BaseMap") ? 0 : 1); m.SetFloat("_Contact", 0); m.SetTexture("_ContactMap", null); }
                    owned.Add(m);
                    return m;
                }).ToArray();
                return mesh;

                Material Flat()
                {
                    ref var one = ref look ? ref flatVinyl : ref flat;
                    if (one) return one;
                    one = new Material(shader) { name = FlatName, hideFlags = HideFlags.DontSave };
                    one.SetFloat("_VertexColor", 1);
                    if (look) one.SetFloat("_Baked", 1);
                    return one;
                }
            }
        }
    }
}
