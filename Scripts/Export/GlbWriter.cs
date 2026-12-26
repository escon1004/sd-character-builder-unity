using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SDCharacterBuilder.Export
{
    /// <summary>Writes an ExportModel as a single binary glTF 2.0 file.</summary>
    public static class GlbWriter
    {
        public static void Write(ExportModel m, string path)
        {
            var bin = new MemoryStream();
            var w = new BinaryWriter(bin);
            var views = new List<string>(); var accessors = new List<string>();

            int View(Action write, int target)
            {
                while (bin.Length % 4 != 0) w.Write((byte)0);
                long start = bin.Length; write(); w.Flush();
                views.Add($"{{\"buffer\":0,\"byteOffset\":{start},\"byteLength\":{bin.Length - start}{(target > 0 ? ",\"target\":" + target : "")}}}");
                return views.Count - 1;
            }
            int Accessor(int view, int component, int count, string type, string extra = "")
            {
                accessors.Add($"{{\"bufferView\":{view},\"componentType\":{component},\"count\":{count},\"type\":\"{type}\"{extra}}}");
                return accessors.Count - 1;
            }
            int Vec3(Vector3[] v, bool bounds)
            {
                int view = View(() => { foreach (var p in v) { w.Write(p.x); w.Write(p.y); w.Write(p.z); } }, 34962);
                string extra = "";
                if (bounds)
                {
                    Vector3 a = v[0], b = v[0];
                    foreach (var p in v) { a = Vector3.Min(a, p); b = Vector3.Max(b, p); }
                    extra = $",\"min\":{A(a)},\"max\":{A(b)}";
                }
                return Accessor(view, 5126, v.Length, "VEC3", extra);
            }

            var images = new List<string>(); var textures = new List<string>(); var mats = new List<string>();
            foreach (var mat in m.materials)
            {
                string tex = "";
                if (mat.png != null)
                {
                    images.Add($"{{\"name\":{S(mat.name)},\"mimeType\":\"image/png\",\"bufferView\":{View(() => w.Write(mat.png), 0)}}}");
                    textures.Add($"{{\"source\":{images.Count - 1}}}");
                    tex = $",\"baseColorTexture\":{{\"index\":{textures.Count - 1}}}";
                }
                Color c = mat.color.linear;
                mats.Add($"{{\"name\":{S(mat.name)},\"doubleSided\":true,\"pbrMetallicRoughness\":{{\"baseColorFactor\":[{F(c.r)},{F(c.g)},{F(c.b)},{F(mat.color.a)}],\"metallicFactor\":0,\"roughnessFactor\":1{tex}}}"
                    + (mat.clear ? ",\"alphaMode\":\"BLEND\"" : "") + (mat.unlit ? ",\"extensions\":{\"KHR_materials_unlit\":{}}" : "") + "}");
            }

            // node 0 = character, then the bones, then the meshes
            var nodes = new List<string>(); var meshes = new List<string>();
            int firstMesh = 1 + m.bones.Count;
            nodes.Add($"{{\"name\":{S(m.name)},\"children\":[1{string.Concat(m.parts.Select((p, i) => "," + (firstMesh + i)))}]}}");
            for (int i = 0; i < m.bones.Count; i++)
            {
                var b = m.bones[i];
                Vector3 t = b.position; Quaternion q = b.rotation;
                if (b.parent >= 0)
                {
                    var p = m.bones[b.parent]; var inv = Quaternion.Inverse(p.rotation);
                    t = inv * (b.position - p.position); q = inv * b.rotation;
                }
                q.Normalize();
                var kids = Enumerable.Range(0, m.bones.Count).Where(k => m.bones[k].parent == i).Select(k => k + 1).ToArray();
                nodes.Add($"{{\"name\":{S(b.name)},\"translation\":{A(t)},\"rotation\":[{F(q.x)},{F(q.y)},{F(q.z)},{F(q.w)}]{(kids.Length > 0 ? ",\"children\":[" + string.Join(",", kids) + "]" : "")}}}");
            }

            foreach (var p in m.parts)
            {
                int n = p.vertices.Length;
                int pos = Vec3(p.vertices, true), nor = Vec3(p.normals, false);
                int uv = Accessor(View(() => { foreach (var x in p.uv) { w.Write(x.x); w.Write(1 - x.y); } }, 34962), 5126, n, "VEC2");
                int jo = Accessor(View(() => { foreach (var x in p.weights) { w.Write((ushort)(x.weight0 > 0 ? x.boneIndex0 : 0)); w.Write((ushort)(x.weight1 > 0 ? x.boneIndex1 : 0)); w.Write((ushort)(x.weight2 > 0 ? x.boneIndex2 : 0)); w.Write((ushort)(x.weight3 > 0 ? x.boneIndex3 : 0)); } }, 34962), 5123, n, "VEC4");
                int we = Accessor(View(() =>
                {
                    foreach (var x in p.weights)
                    {
                        float sum = x.weight0 + x.weight1 + x.weight2 + x.weight3;
                        w.Write(x.weight0 / sum); w.Write(x.weight1 / sum); w.Write(x.weight2 / sum); w.Write(x.weight3 / sum);
                    }
                }, 34962), 5126, n, "VEC4");
                var morphs = p.morphs.Select(x => $"{{\"POSITION\":{Vec3(x.deltas, true)}}}").ToArray();
                var prims = new List<string>();
                for (int s = 0; s < p.triangles.Count; s++)
                {
                    var tri = p.triangles[s];
                    int ix = Accessor(View(() => { foreach (int x in tri) w.Write(x); }, 34963), 5125, tri.Length, "SCALAR");
                    prims.Add($"{{\"attributes\":{{\"POSITION\":{pos},\"NORMAL\":{nor},\"TEXCOORD_0\":{uv},\"JOINTS_0\":{jo},\"WEIGHTS_0\":{we}}},\"indices\":{ix},\"material\":{p.materials[s]}{(morphs.Length > 0 ? ",\"targets\":[" + string.Join(",", morphs) + "]" : "")}}}");
                }
                string names = morphs.Length > 0 ? $",\"weights\":[{string.Join(",", p.morphs.Select(x => "0"))}],\"extras\":{{\"targetNames\":[{string.Join(",", p.morphs.Select(x => S(x.name)))}]}}" : "";
                meshes.Add($"{{\"name\":{S(p.name)},\"primitives\":[{string.Join(",", prims)}]{names}}}");
                nodes.Add($"{{\"name\":{S(p.name)},\"mesh\":{meshes.Count - 1},\"skin\":0}}");
            }

            int ibm = Accessor(View(() =>
            {
                foreach (var b in m.bones)
                {
                    var x = Matrix4x4.TRS(b.position, b.rotation, Vector3.one).inverse;
                    x.SetRow(3, new Vector4(0, 0, 0, 1));
                    for (int i = 0; i < 16; i++) w.Write(x[i]);
                }
            }, 0), 5126, m.bones.Count, "MAT4");
            while (bin.Length % 4 != 0) w.Write((byte)0);

            var j = new StringBuilder("{\"asset\":{\"version\":\"2.0\",\"generator\":\"SD Character Builder\"},\"scene\":0,\"scenes\":[{\"nodes\":[0]}]");
            void List(string key, List<string> items) { if (items.Count > 0) j.Append($",\"{key}\":[").Append(string.Join(",", items)).Append("]"); }
            if (m.materials.Any(x => x.unlit)) j.Append(",\"extensionsUsed\":[\"KHR_materials_unlit\"]");
            List("nodes", nodes); List("meshes", meshes); List("materials", mats); List("textures", textures); List("images", images);
            j.Append($",\"skins\":[{{\"skeleton\":1,\"inverseBindMatrices\":{ibm},\"joints\":[{string.Join(",", Enumerable.Range(1, m.bones.Count))}]}}]");
            List("accessors", accessors); List("bufferViews", views);
            j.Append($",\"buffers\":[{{\"byteLength\":{bin.Length}}}]}}");
            var json = Encoding.UTF8.GetBytes(j.ToString());
            int pad = (4 - json.Length % 4) % 4;

            using (var o = new BinaryWriter(File.Create(path)))
            {
                o.Write(0x46546C67u); o.Write(2u); o.Write((uint)(12 + 8 + json.Length + pad + 8 + bin.Length));
                o.Write((uint)(json.Length + pad)); o.Write(0x4E4F534Au); o.Write(json);
                for (int i = 0; i < pad; i++) o.Write((byte)' ');
                o.Write((uint)bin.Length); o.Write(0x004E4942u); o.Write(bin.ToArray());
            }
        }

        static string F(float f) => f.ToString("R", CultureInfo.InvariantCulture);
        static string A(Vector3 v) => $"[{F(v.x)},{F(v.y)},{F(v.z)}]";
        static string S(string s)
        {
            var b = new StringBuilder("\"");
            foreach (char c in s) if (c == '"' || c == '\\') b.Append('\\').Append(c); else if (c < 32) b.Append(' '); else b.Append(c);
            return b.Append('"').ToString();
        }
    }
}
