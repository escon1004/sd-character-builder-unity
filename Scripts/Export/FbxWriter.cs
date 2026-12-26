using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SDCharacterBuilder.Export
{
    /// <summary>Writes an ExportModel as a binary FBX 7.4 file with skeleton, skin, expressions and textures (inside the file and beside it).</summary>
    public static class FbxWriter
    {
        class Node
        {
            public readonly string name; public readonly object[] props; public readonly List<Node> children = new List<Node>();
            public Node(string n, params object[] p) { name = n; props = p; }
            public Node Add(string n, params object[] p) { var c = new Node(n, p); children.Add(c); return c; }
            /// <summary>One entry of a Properties70 block.</summary>
            public Node P(string n, string type, string label, string flags, params object[] v)
            {
                children.Add(new Node("P", new object[] { n, type, label, flags }.Concat(v).ToArray()));
                return this;
            }
        }

        public static void Write(ExportModel m, string path)
        {
            long next = 1000000;
            long Id() => next++;
            string N(string n, string cls) => n + "\0\u0001" + cls;

            var root = new Node("");
            var head = root.Add("FBXHeaderExtension");
            head.Add("FBXHeaderVersion", 1003); head.Add("FBXVersion", 7400); head.Add("EncryptionType", 0);
            var now = DateTime.Now;
            var stamp = head.Add("CreationTimeStamp");
            stamp.Add("Version", 1000); stamp.Add("Year", now.Year); stamp.Add("Month", now.Month); stamp.Add("Day", now.Day);
            stamp.Add("Hour", now.Hour); stamp.Add("Minute", now.Minute); stamp.Add("Second", now.Second); stamp.Add("Millisecond", 0);
            head.Add("Creator", "SD Character Builder");
            var info = head.Add("SceneInfo", N("GlobalInfo", "SceneInfo"), "UserData");
            info.Add("Type", "UserData"); info.Add("Version", 100);
            var meta = info.Add("MetaData"); meta.Add("Version", 100);
            foreach (var s in new[] { "Title", "Subject", "Author", "Keywords", "Revision", "Comment" }) meta.Add(s, "");
            info.Add("Properties70").P("DocumentUrl", "KString", "Url", "", "/character.fbx").P("SrcDocumentUrl", "KString", "Url", "", "/character.fbx");
            // The footer code below belongs to exactly this id and time.
            root.Add("FileId", new byte[] { 0x28, 0xb3, 0x2a, 0xeb, 0xb6, 0x24, 0xcc, 0xc2, 0xbf, 0xc8, 0xb0, 0x2a, 0xa9, 0x2b, 0xfc, 0xf1 });
            root.Add("CreationTime", "1970-01-01 10:00:00:000");
            root.Add("Creator", "SD Character Builder");

            var set = root.Add("GlobalSettings"); set.Add("Version", 1000);
            void I(Node p, string n, int v) => p.P(n, "int", "Integer", "", v);
            var gp = set.Add("Properties70");
            I(gp, "UpAxis", 1); I(gp, "UpAxisSign", 1); I(gp, "FrontAxis", 2); I(gp, "FrontAxisSign", 1); I(gp, "CoordAxis", 0); I(gp, "CoordAxisSign", 1);
            I(gp, "OriginalUpAxis", 1); I(gp, "OriginalUpAxisSign", 1);
            gp.P("UnitScaleFactor", "double", "Number", "", 100.0).P("OriginalUnitScaleFactor", "double", "Number", "", 100.0);   // metres

            var docs = root.Add("Documents"); docs.Add("Count", 1);
            var doc = docs.Add("Document", Id(), "Scene", "Scene");
            doc.Add("Properties70").P("SourceObject", "object", "", "").P("ActiveAnimStackName", "KString", "", "", "");
            doc.Add("RootNode", 0L);
            root.Add("References");
            var defs = root.Add("Definitions");
            var objects = root.Add("Objects");
            var links = root.Add("Connections");
            root.Add("Takes").Add("Current", "");
            void Link(long child, long parent) => links.Add("C", "OO", child, parent);

            // ---- skeleton
            long top = Id();
            var topNode = objects.Add("Model", top, N(m.name, "Model"), "Null");
            topNode.Add("Version", 232); topNode.Add("Properties70"); topNode.Add("Shading", true); topNode.Add("Culling", "CullingOff");
            Link(top, 0);
            var boneIds = m.bones.Select(b => Id()).ToArray();
            var globals = m.bones.Select(b => Matrix4x4.TRS(b.position, b.rotation, Vector3.one)).ToArray();
            for (int i = 0; i < m.bones.Count; i++)
            {
                var b = m.bones[i];
                Vector3 t = b.position; Quaternion q = b.rotation;
                if (b.parent >= 0)
                {
                    var p = m.bones[b.parent]; var inv = Quaternion.Inverse(p.rotation);
                    t = inv * (b.position - p.position); q = inv * b.rotation;
                }
                var e = EulerXYZ(Matrix4x4.Rotate(q));
                var n = objects.Add("Model", boneIds[i], N(b.name, "Model"), "LimbNode");
                n.Add("Version", 232);
                n.Add("Properties70").P("Lcl Translation", "Lcl Translation", "", "A", (double)t.x, (double)t.y, (double)t.z)
                    .P("Lcl Rotation", "Lcl Rotation", "", "A", e[0], e[1], e[2]);
                n.Add("Shading", true); n.Add("Culling", "CullingOff");
                Link(boneIds[i], b.parent >= 0 ? boneIds[b.parent] : top);
                long attr = Id();
                var a = objects.Add("NodeAttribute", attr, N(b.name, "NodeAttribute"), "LimbNode");
                a.Add("TypeFlags", "Skeleton"); a.Add("Properties70").P("Size", "double", "Number", "", 1.0);
                Link(attr, boneIds[i]);
            }

            // ---- materials
            var matIds = new List<long>();
            foreach (var mat in m.materials)
            {
                long id = Id(); matIds.Add(id);
                Color c = mat.color.linear;     // Blender and Unity's URP importer both read linear values
                var n = objects.Add("Material", id, N(mat.name, "Material"), "");
                n.Add("Version", 102); n.Add("ShadingModel", "lambert"); n.Add("MultiLayer", 0);
                n.Add("Properties70").P("DiffuseColor", "Color", "", "A", (double)c.r, (double)c.g, (double)c.b)
                    .P("DiffuseFactor", "Number", "", "A", 1.0).P("AmbientColor", "Color", "", "A", 0.0, 0.0, 0.0)
                    .P("TransparencyFactor", "Number", "", "A", 0.0).P("Opacity", "double", "Number", "", 1.0);
                if (mat.png == null) continue;
                AddTexture(mat.name, "DiffuseColor");
                // A second picture for the alpha: importers treat colour and mask pictures differently.
                if (mat.clear) AddTexture(mat.name + "_alpha", "TransparentColor");

                void AddTexture(string label, string slot)
                {
                    string file = label + ".png"; long tid = Id(), vid = Id();
                    File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(path), file), mat.png);
                    var v = objects.Add("Video", vid, N(label, "Video"), "Clip");
                    v.Add("Type", "Clip"); v.Add("Properties70").P("Path", "KString", "XRefUrl", "", file);
                    v.Add("UseMipMap", 0); v.Add("Filename", file); v.Add("RelativeFilename", file); v.Add("Content", mat.png);
                    var x = objects.Add("Texture", tid, N(label, "Texture"), "");
                    x.Add("Type", "TextureVideoClip"); x.Add("Version", 202); x.Add("TextureName", N(label, "Texture"));
                    x.Add("Properties70").P("UseMaterial", "bool", "", "", 1).P("AlphaSource", "enum", "", "", 2);
                    x.Add("Media", N(label, "Video")); x.Add("FileName", file); x.Add("RelativeFilename", file);
                    x.Add("ModelUVTranslation", 0.0, 0.0); x.Add("ModelUVScaling", 1.0, 1.0); x.Add("Texture_Alpha_Source", "None"); x.Add("Cropping", 0, 0, 0, 0);
                    Link(vid, tid); links.Add("C", "OP", tid, id, slot);
                }
            }

            // ---- meshes
            var meshNodes = new List<long>();
            foreach (var p in m.parts) meshNodes.Add(WritePart(m, p, objects, Link, Id, N, top, boneIds, globals, matIds));

            var pose = objects.Add("Pose", Id(), N(m.name, "Pose"), "BindPose");
            pose.Add("Type", "BindPose"); pose.Add("Version", 100); pose.Add("NbPoseNodes", 1 + meshNodes.Count + boneIds.Length);
            void PoseNode(long id, Matrix4x4 x) { var n = pose.Add("PoseNode"); n.Add("Node", id); n.Add("Matrix", Flat(x)); }
            PoseNode(top, Matrix4x4.identity);
            foreach (var id in meshNodes) PoseNode(id, Matrix4x4.identity);
            for (int i = 0; i < boneIds.Length; i++) PoseNode(boneIds[i], globals[i]);

            defs.Add("Version", 100); defs.Add("Count", objects.children.Count + 1);
            defs.Add("ObjectType", "GlobalSettings").Add("Count", 1);
            foreach (var g in objects.children.GroupBy(x => x.name)) defs.Add("ObjectType", g.Key).Add("Count", g.Count());

            using (var w = new BinaryWriter(File.Create(path)))
            {
                w.Write(Encoding.ASCII.GetBytes("Kaydara FBX Binary  ")); w.Write(new byte[] { 0, 0x1a, 0 }); w.Write(7400u);
                foreach (var n in root.children) Put(w, n, false);
                w.Write(new byte[13]);
                w.Write(new byte[] { 0xfa, 0xbc, 0xab, 0x09, 0xd0, 0xc8, 0xd4, 0x66, 0xb1, 0x76, 0xfb, 0x83, 0x1c, 0xf7, 0x26, 0x7e });
                w.Write(new byte[4]);
                int pad = (int)(16 - w.BaseStream.Position % 16);
                w.Write(new byte[pad]);
                w.Write(7400u); w.Write(new byte[120]);
                w.Write(new byte[] { 0xf8, 0x5a, 0x8c, 0x6a, 0xde, 0xf5, 0xd9, 0x7e, 0xec, 0xe9, 0x0c, 0xe3, 0x75, 0x8f, 0x29, 0x0b });
            }
        }

        static long WritePart(ExportModel m, ExportModel.Part p, Node objects, Action<long, long> link, Func<long> newId, Func<string, string, string> N,
            long top, long[] boneIds, Matrix4x4[] globals, List<long> matIds)
        {
            // Unity splits vertices at seams: join the ones that move together again.
            var index = new Dictionary<string, int>(); var map = new int[p.vertices.Length]; var keep = new List<int>();
            for (int i = 0; i < map.Length; i++)
            {
                var key = new StringBuilder(p.vertices[i].ToString("F6"));
                foreach (var s in p.morphs) key.Append(s.deltas[i].ToString("F5"));
                string k = key.ToString();
                if (!index.TryGetValue(k, out int at)) { index[k] = at = keep.Count; keep.Add(i); }
                map[i] = at;
            }

            long geo = newId(), node = newId();
            var g = objects.Add("Geometry", geo, N(p.name, "Geometry"), "Mesh");
            g.Add("Properties70"); g.Add("GeometryVersion", 124);
            g.Add("Vertices", keep.SelectMany(i => D(p.vertices[i])).ToArray());
            var corners = new List<int>(); var poly = new List<int>(); var faceMat = new List<int>();
            for (int s = 0; s < p.triangles.Count; s++)
            {
                var t = p.triangles[s];
                for (int i = 0; i < t.Length; i += 3)
                {
                    int a = map[t[i]], b = map[t[i + 1]], c = map[t[i + 2]];
                    if (a == b || b == c || a == c) continue;
                    poly.Add(a); poly.Add(b); poly.Add(~c);
                    corners.Add(t[i]); corners.Add(t[i + 1]); corners.Add(t[i + 2]);
                    faceMat.Add(s);
                }
            }
            g.Add("PolygonVertexIndex", poly.ToArray());
            var ln = g.Add("LayerElementNormal", 0);
            ln.Add("Version", 101); ln.Add("Name", ""); ln.Add("MappingInformationType", "ByPolygonVertex"); ln.Add("ReferenceInformationType", "Direct");
            ln.Add("Normals", corners.SelectMany(i => D(p.normals[i])).ToArray());
            var lu = g.Add("LayerElementUV", 0);
            lu.Add("Version", 101); lu.Add("Name", "UVMap"); lu.Add("MappingInformationType", "ByPolygonVertex"); lu.Add("ReferenceInformationType", "IndexToDirect");
            lu.Add("UV", p.uv.SelectMany(u => new[] { (double)u.x, u.y }).ToArray()); lu.Add("UVIndex", corners.ToArray());
            var lm = g.Add("LayerElementMaterial", 0);
            lm.Add("Version", 101); lm.Add("Name", ""); lm.Add("MappingInformationType", "ByPolygon"); lm.Add("ReferenceInformationType", "IndexToDirect");
            lm.Add("Materials", faceMat.ToArray());
            var layer = g.Add("Layer", 0); layer.Add("Version", 100);
            foreach (var s in new[] { "LayerElementNormal", "LayerElementUV", "LayerElementMaterial" })
            {
                var e = layer.Add("LayerElement"); e.Add("Type", s); e.Add("TypedIndex", 0);
            }

            var n = objects.Add("Model", node, N(p.name, "Model"), "Mesh");
            n.Add("Version", 232); n.Add("Properties70"); n.Add("Shading", true); n.Add("Culling", "CullingOff");
            link(node, top); link(geo, node);
            foreach (int i in p.materials) link(matIds[i], node);

            // ---- skin
            long skin = newId();
            var sk = objects.Add("Deformer", skin, N(p.name, "Deformer"), "Skin");
            sk.Add("Version", 101); sk.Add("Link_DeformAcuracy", 50.0);
            link(skin, geo);
            var use = new SortedDictionary<int, List<KeyValuePair<int, double>>>();
            void Use(int bone, int vertex, float weight)
            {
                if (weight <= 0) return;
                if (!use.TryGetValue(bone, out var l)) use[bone] = l = new List<KeyValuePair<int, double>>();
                l.Add(new KeyValuePair<int, double>(vertex, weight));
            }
            for (int i = 0; i < keep.Count; i++)
            {
                var w = p.weights[keep[i]];
                Use(w.boneIndex0, i, w.weight0); Use(w.boneIndex1, i, w.weight1); Use(w.boneIndex2, i, w.weight2); Use(w.boneIndex3, i, w.weight3);
            }
            foreach (var u in use)
            {
                long id = newId();
                var c = objects.Add("Deformer", id, N(m.bones[u.Key].name, "SubDeformer"), "Cluster");
                c.Add("Version", 100); c.Add("UserData", "", "");
                c.Add("Indexes", u.Value.Select(x => x.Key).ToArray()); c.Add("Weights", u.Value.Select(x => x.Value).ToArray());
                c.Add("Transform", Flat(globals[u.Key].inverse)); c.Add("TransformLink", Flat(globals[u.Key]));
                link(id, skin); link(boneIds[u.Key], id);
            }

            // ---- expressions
            if (p.morphs.Count > 0)
            {
                long blend = newId();
                objects.Add("Deformer", blend, N(p.name, "Deformer"), "BlendShape").Add("Version", 100);
                link(blend, geo);
                foreach (var s in p.morphs)
                {
                    var moved = Enumerable.Range(0, keep.Count).Where(i => s.deltas[keep[i]].sqrMagnitude > 1e-14f).ToArray();
                    if (moved.Length == 0) moved = new[] { 0 };
                    long ch = newId(), sh = newId();
                    var c = objects.Add("Deformer", ch, N(s.name, "SubDeformer"), "BlendShapeChannel");
                    c.Add("Version", 100); c.Add("DeformPercent", 0.0); c.Add("FullWeights", new[] { 100.0 });
                    var x = objects.Add("Geometry", sh, N(s.name, "Geometry"), "Shape");
                    x.Add("Properties70"); x.Add("Version", 100); x.Add("Indexes", moved);
                    x.Add("Vertices", moved.SelectMany(i => D(s.deltas[keep[i]])).ToArray()); x.Add("Normals", new double[moved.Length * 3]);
                    link(ch, blend); link(sh, ch);
                }
            }
            return node;
        }

        static double[] D(Vector3 v) => new double[] { v.x, v.y, v.z };

        static double[] Flat(Matrix4x4 m)
        {
            var d = new double[16];
            for (int i = 0; i < 16; i++) d[i] = m[i];      // column by column, as FBX stores it
            d[3] = d[7] = d[11] = 0; d[15] = 1;
            return d;
        }

        // Angles for R = Rz * Ry * Rx, the FBX default order.
        static double[] EulerXYZ(Matrix4x4 r)
        {
            double sy = -r.m20, x, y, z;
            if (Math.Abs(sy) < 0.999999) { y = Math.Asin(sy); x = Math.Atan2(r.m21, r.m22); z = Math.Atan2(r.m10, r.m00); }
            else { y = Math.Sign(sy) * Math.PI / 2; x = Math.Atan2(-r.m12, r.m11); z = 0; }
            const double k = 180 / Math.PI;
            return new[] { x * k, y * k, z * k };
        }

        // ---------------------------------------------------------------- binary

        static void Put(BinaryWriter w, Node n, bool last)
        {
            long start = w.BaseStream.Position;
            w.Write(0u); w.Write((uint)n.props.Length); w.Write(0u);
            var name = Encoding.ASCII.GetBytes(n.name);
            w.Write((byte)name.Length); w.Write(name);
            long props = w.BaseStream.Position;
            foreach (var p in n.props) PutProp(w, p);
            long propsEnd = w.BaseStream.Position;
            for (int i = 0; i < n.children.Count; i++) Put(w, n.children[i], i == n.children.Count - 1);
            if (n.children.Count > 0 || (n.props.Length == 0 && !last)) w.Write(new byte[13]);
            long end = w.BaseStream.Position;
            w.BaseStream.Position = start; w.Write((uint)end);
            w.BaseStream.Position = start + 8; w.Write((uint)(propsEnd - props));
            w.BaseStream.Position = end;
        }

        static void PutProp(BinaryWriter w, object p)
        {
            switch (p)
            {
                case bool b: w.Write((byte)'C'); w.Write((byte)(b ? 1 : 0)); break;
                case int i: w.Write((byte)'I'); w.Write(i); break;
                case long l: w.Write((byte)'L'); w.Write(l); break;
                case double d: w.Write((byte)'D'); w.Write(d); break;
                case string s: { var u = Encoding.UTF8.GetBytes(s); w.Write((byte)'S'); w.Write(u.Length); w.Write(u); break; }
                case byte[] r: w.Write((byte)'R'); w.Write(r.Length); w.Write(r); break;
                case int[] a: w.Write((byte)'i'); w.Write(a.Length); w.Write(0); w.Write(a.Length * 4); foreach (var x in a) w.Write(x); break;
                case double[] a: w.Write((byte)'d'); w.Write(a.Length); w.Write(0); w.Write(a.Length * 8); foreach (var x in a) w.Write(x); break;
                default: throw new ArgumentException("FBX property type " + p.GetType());
            }
        }
    }
}
